using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Workforce time and attendance reports video, one method per "clip" of storyboard.json. The site is seeded
/// outside the capture (two teams, five staff members, punches, approved timesheets, attendance exceptions, predictability
/// pay); see README.md.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-punches", PunchesAsync),
        ("04-lines", LinesAsync),
        ("05-exceptions", ExceptionsAsync),
        ("06-pay", PayAsync),
    ];

    // The block of a form field: its label, the box and its hint.
    private static ILocator Block(Scene scene, string id)
        => scene.Page.Locator("#" + id).Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'ocat-limited-wrapper') or contains(@class,'mb-3')][1]");

    private static async Task ToAsync(Scene scene, ILocator target, int pause = 400)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(pause);
    }

    // Opens the groups of the admin menu that are closed, then clicks the item: what "Open Workforce, Time Management, Attendance" does.
    private static async Task MenuPathAsync(Scene scene, string[] groups, string href)
    {
        var nav = scene.Page.Locator("#left-nav");

        foreach (var group in groups)
        {
            var button = nav.Locator("button.nav-group-label, button.item-label").Filter(new() { HasTextRegex = new Regex($"^\\s*{Regex.Escape(group)}\\s*$") }).First;

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 400);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(nav.Locator($"a[href$='{href}']").First);
    }

    // A number box starts with its default value: clear it first, so the typed value replaces it.
    private static async Task TypeNumberAsync(Scene scene, string id, string value)
    {
        await scene.Page.Locator("#" + id).FillAsync("");
        await scene.TypeAsync(scene.Page.Locator("#" + id), value, delay: 120);
    }

    private static ILocator RowOf(Scene scene, params string[] texts)
    {
        var rows = scene.Page.Locator("li.list-group-item.item, tr");

        foreach (var text in texts)
        {
            rows = rows.Filter(new() { HasTextString = text });
        }

        return rows.Last;
    }

    // Signs the scene's browser in as another user, between two steps (the cut is invisible): the cookies of that state file replace the current ones.
    private static async Task SwitchToAsync(Scene scene, string statePath)
    {
        using var document = System.Text.Json.JsonDocument.Parse(File.ReadAllText(statePath));
        var cookies = new List<Cookie>();

        foreach (var c in document.RootElement.GetProperty("cookies").EnumerateArray())
        {
            cookies.Add(new Cookie
            {
                Name = c.GetProperty("name").GetString(),
                Value = c.GetProperty("value").GetString(),
                Domain = c.GetProperty("domain").GetString(),
                Path = c.GetProperty("path").GetString(),
                HttpOnly = c.GetProperty("httpOnly").GetBoolean(),
                Secure = c.GetProperty("secure").GetBoolean(),
            });
        }

        await scene.Context.ClearCookiesAsync();
        await scene.Context.AddCookiesAsync(cookies);
    }

    private static async Task ActionsAsync(Scene scene, string worker, string action)
    {
        var row = RowOf(scene, worker);
        await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 800);
        await scene.ClickAndWaitForNavigationAsync(row.Locator("a.dropdown-item").Filter(new() { HasTextString = action }).First);
    }

    private static ILocator DataField(Scene scene, string key) => scene.Page.Locator($".report-designer-field[data-field-key='{key}']").First;

    private static ILocator Preview(Scene scene) => scene.Page.Locator(".report-designer-preview").First;

    // Opens the Report Builder list, starts a report and adds a data set of the group Workforce.
    private static async Task NewReportAsync(Scene scene, string dataSet, bool viaMenu)
    {
        if (viaMenu)
        {
            await MenuPathAsync(scene, ["Reports"], "/Admin/reports/designs");
        }

        await scene.ClickAndWaitForNavigationAsync(Link(scene, "New Report"));
        await scene.Page.Locator(".report-designer-data").First.WaitForAsync();
        await scene.PauseAsync(800);
        await scene.ClickAsync(scene.Page.Locator("button.leftbar-compactor").First, pauseAfter: 700);
        await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex("Add data set", RegexOptions.IgnoreCase) }).First, pauseAfter: 900);
        await scene.ClickAsync(scene.Page.Locator(".modal.show nav .nav-link").Filter(new() { HasTextRegex = new Regex(@"^\s*Workforce") }).First, pauseAfter: 900);
        var card = scene.Page.Locator(".modal.show .card").Filter(new() { Has = scene.Page.Locator(".card-title", new() { HasTextRegex = new Regex($"^\\s*{Regex.Escape(dataSet)}\\s*$") }) }).First;
        await ShowAsync(scene, card, dataSet, 1800);
        await scene.ClickAsync(card.Locator(".card-footer button"), pauseAfter: 600);
        await scene.Page.Locator(".report-designer-field").First.WaitForAsync();
        await scene.PauseAsync(1200);
    }

    private static async Task ShowFieldsAsync(Scene scene, string prefix, params (string Key, string Label)[] fields)
    {
        foreach (var (key, label) in fields)
        {
            var field = DataField(scene, prefix + "." + key);
            await ToAsync(scene, field, 250);
            await ShowAsync(scene, field, label, 1000);
        }
    }

    private static async Task AddToColumnsAsync(Scene scene, params string[] labels)
    {
        foreach (var label in labels)
        {
            await scene.ClickAsync(scene.Page.Locator($"button[aria-label='Add to columns: {label}']").First, pauseAfter: 900);
        }
    }

    private static async Task ShowPreviewAsync(Scene scene, int hold = 3000)
    {
        await scene.PauseAsync(1500);
        await ToAsync(scene, Preview(scene), 600);
        await ShowAsync(scene, Preview(scene), "Preview", hold);
    }

    private static async Task PunchesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/time-clock-policies");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pun-1", async () =>
        {
            await NewReportAsync(scene, "Punches", true);
        });

        await scene.StepAsync("pun-2", async () =>
        {
            await ShowFieldsAsync(scene, "Punches", ("Kind", "Punch"), ("Utc", "When"), ("Source", "From"), ("WithinGeofence", "At the site"));
        });

        await scene.StepAsync("pun-3", async () =>
        {
            await ShowFieldsAsync(scene, "Punches", ("Corrects", "Corrects a punch"), ("Removes", "Removes a punch"), ("Reason", "Reason"));
            await AddToColumnsAsync(scene, "Team", "From", "Number of rows");
            await ShowPreviewAsync(scene);
        });
    }

    private static async Task LinesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/reports/designs");
        await scene.StartCaptureAsync();

        await scene.StepAsync("line-1", async () =>
        {
            await NewReportAsync(scene, "Timesheet lines", false);
            await ShowFieldsAsync(scene, "Timesheetlines", ("Date", "Day"), ("PayCodeId", "Pay code ID"), ("Hours", "Hours"), ("Source", "From"));
        });

        await scene.StepAsync("line-2", async () =>
        {
            await ShowFieldsAsync(scene, "Timesheetlines", ("PeriodStart", "Period start"), ("Status", "Status"));
            await scene.ClickAsync(scene.Page.Locator("button[aria-label='Add to filters: Period start']").First, pauseAfter: 1000);
            var pill = scene.Page.Locator(".report-designer-shelf-zone[data-shelf=filters] .report-designer-pill").Filter(new() { HasTextString = "Period start" }).First;
            await scene.ClickAsync(pill, pauseAfter: 900);
            var properties = scene.Page.Locator(".report-designer-properties").First;
            var condition = properties.Locator("select").Filter(new() { Has = scene.Page.Locator("option", new() { HasTextString = "does not contain" }) }).First;
            await scene.ClickAsync(condition, pauseAfter: 700);
            await condition.SelectOptionAsync(new SelectOptionValue { Label = "is" });
            await scene.PauseAsync(500);
            await scene.TypeAsync(properties.Locator("input[type=text]").First, "2026-11-09", delay: 110);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(1500);
            await ShowAsync(scene, properties, "Period start is the previous period", 2200);
        });

        await scene.StepAsync("line-3", async () =>
        {
            await AddToColumnsAsync(scene, "Team", "Hours");
            await ShowPreviewAsync(scene);
        });
    }

    private static async Task ExceptionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/reports/designs");
        await scene.StartCaptureAsync();

        await scene.StepAsync("exc-1", async () =>
        {
            await NewReportAsync(scene, "Attendance exceptions", false);
            await ShowFieldsAsync(scene, "Attendanceexceptions", ("Kind", "Exception"), ("Date", "Day"), ("Minutes", "Minutes"), ("Points", "Points"), ("Status", "Status"));
        });

        await scene.StepAsync("exc-2", async () =>
        {
            await AddToColumnsAsync(scene, "Team", "Exception", "Number of rows");
            await ShowPreviewAsync(scene);
        });

        await scene.StepAsync("exc-3", async () =>
        {
            var raised = DataField(scene, "Attendanceexceptions.CreatedUtc");
            await ToAsync(scene, raised, 300);
            await ShowAsync(scene, raised, "Raised", 1600);
            await AddToColumnsAsync(scene, "Raised");
            var pill = scene.Page.Locator(".report-designer-shelf-zone[data-shelf=columns] .report-designer-pill").Filter(new() { HasTextString = "Raised" }).First;
            await scene.ClickAsync(pill, pauseAfter: 900);
            var transform = scene.Page.Locator(".report-designer-properties select").Filter(new() { Has = scene.Page.Locator("option", new() { HasTextString = "Quarter" }) }).First;
            await scene.ClickAsync(transform, pauseAfter: 700);
            await transform.SelectOptionAsync(new SelectOptionValue { Label = "Week" });
            await ShowPreviewAsync(scene);
        });
    }

    private static async Task PayAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/reports/designs");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pp-1", async () =>
        {
            await NewReportAsync(scene, "Predictability pay", false);
            await ShowFieldsAsync(scene, "Predictabilitypay", ("ChangeKind", "Change"), ("ShiftStartUtc", "Shift start"), ("NoticeHours", "Notice (hours)"), ("Hours", "Premium (hours)"));
        });

        await scene.StepAsync("pp-2", async () =>
        {
            await ShowFieldsAsync(scene, "Predictabilitypay", ("Status", "Status"));
            await AddToColumnsAsync(scene, "Team", "Premium (hours)");
            await ShowPreviewAsync(scene);
        });
    }
}

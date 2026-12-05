using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Workforce pay codes and payroll export video, one method per "clip" of storyboard.json. The site is seeded
/// outside the capture (a pay schedule, the policy Contoso hourly staff, the team Customer Support, two staff members with pay
/// rates and an approved previous pay period); see README.md.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-codes", CodesAsync),
        ("04-differential", DifferentialAsync),
        ("05-policy", PolicyAsync),
        ("06-rates", RatesAsync),
        ("07-lock", LockAsync),
        ("08-export", ExportAsync),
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

    private static async Task PickFilterAsync(Scene scene, int index, string option)
    {
        var filter = scene.Page.Locator(".btn-group.filter").Nth(index);
        await scene.ClickAsync(filter.Locator("button.dropdown-toggle"), pauseAfter: 900);
        var item = filter.Locator(".dropdown-menu.show a.dropdown-item").Filter(new() { HasTextRegex = new Regex($"^\\s*{Regex.Escape(option)}\\s*$") }).First;
        await scene.ClickAndWaitForNavigationAsync(item);
    }

    private static ILocator Cancel(Scene scene) => scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Cancel\s*$") }).Last;

    private static async Task CodesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/time-clock-policies");
        await scene.StartCaptureAsync();

        await scene.StepAsync("code-1", async () =>
        {
            await MenuPathAsync(scene, ["Payroll", "Management"], "/Admin/payroll/setup/pay-codes");
            await scene.PauseAsync(600);

            foreach (var code in new[] { "Regular hours", "Overtime ×", "Double time ×", "Paid time off ×", "Predictability pay ×", "Holiday hours", "Weekend hours", "Unpaid time" })
            {
                await ShowAsync(scene, RowOf(scene, code), null, 750);
            }
        });

        await scene.StepAsync("code-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Overtime ×").Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            await ShowAsync(scene, Block(scene, "PayCode_Code"), "Code", 1200);
            await ShowAsync(scene, Block(scene, "PayCode_Name"), "Name", 1000);
            await ShowAsync(scene, Block(scene, "PayCode_Class"), "Class", 1200);
            var kind = scene.Page.Locator("#PayCode_Kind");
            await scene.ClickAsync(kind, pauseAfter: 900);
            await kind.SelectOptionAsync(new SelectOptionValue { Label = "Overtime" });
            await scene.PauseAsync(500);
            await ShowAsync(scene, Block(scene, "PayCode_Kind"), "Pays for", 1600);
            await ShowAsync(scene, Block(scene, "PayCode_Multiplier"), "Multiplier", 2200);
        });

        await scene.StepAsync("code-3", async () =>
        {
            await ShowAsync(scene, Block(scene, "PayCode_ExportCode"), "Export code", 2400);
            await ShowAsync(scene, scene.Page.Locator("label[for='PayCode_Enabled']"), "In use", 1500);
            await scene.ClickAndWaitForNavigationAsync(Cancel(scene));
            await scene.PauseAsync(600);
        });
    }

    private static async Task DifferentialAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/payroll/setup/pay-codes");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dif-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Add Pay Code"));
            await scene.TypeAsync(scene.Page.Locator("#PayCode_Code"), "NIGHT", delay: 110);
            await scene.TypeAsync(scene.Page.Locator("#PayCode_Name"), "Night premium", delay: 70);
            await scene.ClickAsync(scene.Page.Locator("#PayCode_Class"), pauseAfter: 700);
            await scene.Page.Locator("#PayCode_Class").SelectOptionAsync(new SelectOptionValue { Label = "Earning" });
            var kind = scene.Page.Locator("#PayCode_Kind");
            await scene.ClickAsync(kind, pauseAfter: 900);
            await kind.SelectOptionAsync(new SelectOptionValue { Label = "A shift differential (a premium for hours in a window)" });
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("dif-2", async () =>
        {
            await scene.PauseAsync(500);
            await scene.TypeAsync(scene.Page.Locator("#PayCode_PremiumPerHour"), "2.50", delay: 140);
            await ShowAsync(scene, Block(scene, "PayCode_PremiumPerHour"), "Premium an hour", 2400);
        });

        await scene.StepAsync("dif-3", async () =>
        {
            var hint = scene.Page.GetByText("Only for a code that pays a shift differential").First;
            await ToAsync(scene, hint);
            await ShowAsync(scene, hint, "Only for a shift differential", 2200);
            await scene.ClickAsync(scene.Page.Locator("#PayCode_WindowStart"), pauseAfter: 300);
            await scene.Page.Locator("#PayCode_WindowStart").FillAsync("22:00");
            await scene.PauseAsync(500);
            await scene.ClickAsync(scene.Page.Locator("#PayCode_WindowEnd"), pauseAfter: 300);
            await scene.Page.Locator("#PayCode_WindowEnd").FillAsync("06:00");
            await ShowAsync(scene, scene.Page.GetByText("An end before the start runs past midnight").First, "Past midnight", 2200);

            foreach (var day in new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" })
            {
                await scene.ClickAsync(scene.Page.Locator($"label[for='PayCode_Weekdays-{day}']"), pauseAfter: 250);
            }

            await ShowAsync(scene, scene.Page.GetByText("The day the window starts").First, "On", 2200);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await ShowAsync(scene, RowOf(scene, "NIGHT"), "The new code", 1500);
        });
    }

    private static async Task PolicyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/payroll/setup/pay-codes");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ot-1", async () =>
        {
            await MenuPathAsync(scene, ["Workforce", "Time Management"], "/Admin/workforce/time-clock-policies");
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Contoso hourly staff").Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            await ToAsync(scene, Block(scene, "WeeklyOvertimeHours"), 900);
            await ShowAsync(scene, Block(scene, "WeeklyOvertimeHours"), "Overtime after", 1600);
            await TypeNumberAsync(scene, "DailyOvertimeHours", "8");
            await ShowAsync(scene, Block(scene, "DailyOvertimeHours"), "Daily overtime after", 1400);
            await TypeNumberAsync(scene, "DailyDoubleTimeHours", "12");
            await ShowAsync(scene, Block(scene, "DailyDoubleTimeHours"), "Double time after", 1400);
        });

        await scene.StepAsync("ot-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("label[for='SeventhDayOvertime']"), pauseAfter: 600);
            await ShowAsync(scene, Block(scene, "SeventhDayOvertime"), "Seventh day in a row", 2200);
            var note = scene.Page.GetByText("Overtime counts regular hours only").First;
            await ToAsync(scene, note);
            await ShowAsync(scene, note, "No hour counted twice", 2600);
        });

        await scene.StepAsync("ot-3", async () =>
        {
            var holidays = scene.Page.Locator("#Holidays");
            await ToAsync(scene, holidays, 900);
            await scene.ClickAsync(holidays, pauseAfter: 400);
            await scene.TypeAsync(holidays, "2026-12-25", delay: 90);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.TypeAsync(holidays, "2027-01-01", delay: 90);
            await ShowAsync(scene, Block(scene, "Holidays"), "Holidays", 1800);
            await scene.ClickAsync(scene.Page.Locator("label[for='weekend-Saturday']"), pauseAfter: 400);
            await scene.ClickAsync(scene.Page.Locator("label[for='weekend-Sunday']"), pauseAfter: 400);
            await ShowAsync(scene, scene.Page.GetByText("Regular hours worked on these days").First.Locator("xpath=ancestor::div[1]"), "Weekend days", 2200);
            await scene.ClickAndWaitForNavigationAsync(Cancel(scene));
        });

        await scene.StepAsync("ot-4", async () =>
        {
            await ShowAsync(scene, RowOf(scene, "Contoso hourly staff"), "Contoso hourly staff", 2000);
            await ShowAsync(scene, RowOf(scene, "Warehouse nights"), "Warehouse nights", 2600);
            var row = RowOf(scene, "Warehouse nights");
            await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 900);
            await scene.ClickAsync(row.Locator("a.dropdown-item").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-content").First, "Delete this policy?", 2400);
            await scene.ClickAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextString = "Cancel" }).First, pauseAfter: 700);
        });
    }

    private static async Task RatesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/time-clock-policies");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rate-1", async () =>
        {
            await MenuPathAsync(scene, ["Staff"], "/Admin/staff");
            await ActionsAsync(scene, "Jamie Chen", "Time Clock");
            var rates = scene.Page.GetByText("Pay Rates").First;
            await ToAsync(scene, rates, 900);
            await ShowAsync(scene, rates.Locator("xpath=ancestor::*[self::div or self::section][2]"), "Pay Rates", 3000);
        });

        await scene.StepAsync("rate-2", async () =>
        {
            var line = scene.Page.GetByText("Pay is changed in the staff member").First;
            await ToAsync(scene, line);
            await ShowAsync(scene, line, "Changed on the Pay card", 2400);
            await ShowAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Open the staff member" }).First, "Open the staff member", 1800);
        });
    }

    private static async Task LockAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/time-clock-policies");
        await scene.StartCaptureAsync();

        await scene.StepAsync("lock-1", async () =>
        {
            await MenuPathAsync(scene, ["Workforce", "Time Management"], "/Admin/workforce/timesheets");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button, a").Filter(new() { HasTextString = "Make This Period" }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("lock-2", async () =>
        {
            await PickFilterAsync(scene, 0, "16 Nov – 29 Nov 2026");
            await scene.PauseAsync(1200);
            var lockButton = scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex(@"Lock \d+ approved") }).First;
            await ShowAsync(scene, lockButton, "Lock", 1500);
            await scene.ClickAsync(lockButton, pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-content").First, "Lock the period", 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Lock\s*$") }).First);
            await scene.PauseAsync(1500);
        });
    }

    private static ILocator Node(Scene scene, string title) => scene.Page.Locator(".dpd-node").Filter(new() { Has = scene.Page.Locator(".dpd-node-title").Filter(new() { HasTextRegex = new Regex($"^\\s*{Regex.Escape(title)}\\s*$") }) }).First;

    private static async Task OpenNodeAsync(Scene scene, string title, int hold)
    {
        await scene.ClickAsync(Node(scene, title).Locator(".dpd-node-edit"), pauseAfter: hold);
    }

    private static async Task ExportAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/time-clock-policies");
        await scene.StartCaptureAsync();

        await scene.StepAsync("exp-1", async () =>
        {
            await MenuPathAsync(scene, ["Tools"], "/Admin/Recipes");
            var title = scene.Page.Locator("span.list-item-search-text").Filter(new() { HasTextString = "Payroll: export pay inputs" }).First;
            await ToAsync(scene, title, 700);
            await ShowAsync(scene, title.Locator("xpath=ancestor::div[contains(@class,'col')][1]"), "The recipe", 3200);
            await scene.ClickAsync(scene.Page.Locator("a[href*='payroll-pay-inputs-export']").First, pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-content").First, "Run the recipe", 1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Yes\s*$") }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("exp-2", async () =>
        {
            await MenuPathAsync(scene, ["Workforce", "Time Management"], "/Admin/workforce/timesheets");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Export to Payroll"));
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Edit']").Filter(new() { HasTextString = "Edit" }).First);
            await scene.Page.Locator(".dpd-node").First.WaitForAsync();
            await scene.ClickAsync(scene.Page.Locator("button[title='Collapse the toolbox']"), pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("button[title='Fit to the steps']"), pauseAfter: 1500);
            await OpenNodeAsync(scene, "Pay inputs", 2200);
            await OpenNodeAsync(scene, "Mark exported", 2200);
            await OpenNodeAsync(scene, "A row per person, period, code and rate", 2200);
        });

        await scene.StepAsync("exp-3", async () =>
        {
            await OpenNodeAsync(scene, "Columns", 3200);
            await scene.ClickAsync(scene.Page.Locator("button[title='Close the panel']"), pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("button[title='Fit to the steps']"), pauseAfter: 800);
            await scene.ClickAsync(scene.Page.Locator(".dpd-port.is-output.is-files").First, pauseAfter: 1800);
            await scene.ClickAsync(scene.Page.Locator(".dpd-quick-add-name").Filter(new() { HasTextString = "Save to the media library" }).First, pauseAfter: 2000);
        });

        await scene.StepAsync("exp-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button[title='Close the panel']"), pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("button.btn-primary").Filter(new() { HasTextRegex = new Regex(@"^\s*Publish\s*$") }).First, pauseAfter: 1800);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Run\s*$") }).First, pauseAfter: 1000);
            await scene.Page.GetByText("Succeeded").First.WaitForAsync(new() { Timeout = 60000 });
            await scene.PauseAsync(2500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Open the run" }).First);
            await scene.PauseAsync(3200);
        });

        await scene.StepAsync("exp-5", async () =>
        {
            await MenuPathAsync(scene, ["Workforce", "Time Management"], "/Admin/workforce/timesheets");
            await PickFilterAsync(scene, 0, "16 Nov – 29 Nov 2026");
            await ShowAsync(scene, RowOf(scene, "Jamie Chen"), "Locked and Exported", 2400);
            await ShowAsync(scene, RowOf(scene, "Priya Patel"), "Locked and Exported", 2000);
        });

        await scene.StepAsync("exp-6", async () =>
        {
            await MenuPathAsync(scene, ["Workforce", "Time Management"], "/Admin/workforce/payroll-export");
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator(".alert").First, "Past exports", 2600);
            await scene.PauseAsync(1500);
        });
    }
}

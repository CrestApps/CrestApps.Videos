using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Workforce time clock video, one method per "clip" of storyboard.json. The site is seeded outside the
/// capture (users, the team Customer Support, three staff members, and the punches of earlier days); see README.md.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-policy", PolicyAsync),
        ("04-team", TeamAsync),
        ("05-clock", ClockAsync),
        ("06-timesheet", TimesheetAsync),
        ("07-corrections", CorrectionsAsync),
        ("08-approve", ApproveAsync),
    ];

    // The block of a form field: its label, the box and its hint.
    private static ILocator Block(Scene scene, string id)
        => scene.Page.Locator("#" + id).Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'ocat-limited-wrapper') or contains(@class,'mb-3')][1]");

    private static async Task ToAsync(Scene scene, ILocator target, int pause = 400)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(pause);
    }

    // Opens the groups of the admin menu that are closed, then clicks the item: what "Open Workforce, Time Management, Time Clock Policies" does.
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

    private static async Task PickAsync(Scene scene, string id, string label, int pauseAfter = 600)
    {
        var select = scene.Page.Locator("#" + id);
        await scene.ClickAsync(select, pauseAfter: 300);
        await select.SelectOptionAsync(new SelectOptionValue { Label = label });
        await scene.PauseAsync(pauseAfter);
    }

    // A number box starts with its default value: clear it first, so the typed value replaces it.
    private static async Task TypeNumberAsync(Scene scene, string id, string value)
    {
        await scene.Page.Locator("#" + id).FillAsync("");
        await scene.TypeAsync(scene.Page.Locator("#" + id), value, delay: 120);
    }

    private static async Task FillDateAsync(Scene scene, string id, string iso)
    {
        var box = scene.Page.Locator("#" + id);
        await scene.ClickAsync(box, pauseAfter: 300);
        await box.FillAsync(iso);
        await scene.PauseAsync(500);
    }

    // The Monday of last week (the pay periods of the seed start there).
    private static string PeriodStart()
    {
        var today = DateTime.Today;
        var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        return monday.AddDays(-7).ToString("yyyy-MM-dd");
    }

    private static async Task PolicyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/payroll/setup/pay-schedules");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pol-1", async () =>
        {
            await ShowAsync(scene, Menu(scene, "/Admin/payroll/setup/pay-schedules"), "Payroll > Management > Pay Schedules", 1200);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Add Pay Schedule"));
            await scene.TypeAsync(scene.Page.Locator("#PaySchedule_Name"), "Every two weeks", delay: 70);
            await PickAsync(scene, "PaySchedule_Frequency", "Every two weeks");
            await FillDateAsync(scene, "PaySchedule_AnchorDate", PeriodStart());
            await PickAsync(scene, "PaySchedule_WeekStart", "Monday");
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });

        await scene.StepAsync("pol-2", async () =>
        {
            await MenuPathAsync(scene, ["Workforce", "Time Management"], "/Admin/workforce/time-clock-policies");
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Add Policy"));
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Contoso hourly staff", delay: 70);
            await PickAsync(scene, "PayPeriodCalendarId", "Every two weeks");
            await ToAsync(scene, scene.Page.Locator("#RoundingMinutes"));
            await PickAsync(scene, "RoundingMinutes", "5 minutes");
            await ShowAsync(scene, scene.Page.Locator("#RoundingDirection"), "Which way to round", 1500);
        });

        await scene.StepAsync("pol-3", async () =>
        {
            await ToAsync(scene, scene.Page.Locator("#EarlyGraceMinutes"));
            await TypeNumberAsync(scene, "EarlyGraceMinutes", "5");
            await ShowAsync(scene, Block(scene, "EarlyGraceMinutes"), "Early grace", 1400);
            await TypeNumberAsync(scene, "LateGraceMinutes", "5");
            await ShowAsync(scene, Block(scene, "LateGraceMinutes"), "Late grace", 1400);
        });

        await scene.StepAsync("pol-4", async () =>
        {
            var sources = Block(scene, "source-Web");
            await ToAsync(scene, sources);
            await ShowAsync(scene, sources, "Workers can punch from", 2600);
            var missed = scene.Page.Locator("#MissedPunchHandling");
            await ToAsync(scene, missed);
            await scene.ClickAsync(missed, pauseAfter: 500);
            await ShowAsync(scene, Block(scene, "MissedPunchHandling"), "A forgotten clock-out", 1800);
        });

        await scene.StepAsync("pol-4b", async () =>
        {
            await ToAsync(scene, scene.Page.Locator("#BlockEarlyPunchInMinutes"));
            await ShowAsync(scene, Block(scene, "BlockEarlyPunchInMinutes"), "Earliest clock-in", 2500);
        });

        await scene.StepAsync("pol-5", async () =>
        {
            await ToAsync(scene, scene.Page.Locator("#AutoMealAfterHours"));
            await TypeNumberAsync(scene, "AutoMealAfterHours", "6");
            await TypeNumberAsync(scene, "AutoMealMinutes", "30");
            await ToAsync(scene, scene.Page.Locator("#WeeklyOvertimeHours"));
            await TypeNumberAsync(scene, "WeeklyOvertimeHours", "40");
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });
    }

    private static async Task TeamAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/teams");
        await scene.StartCaptureAsync();

        await scene.StepAsync("team-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Customer Support").Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            var policy = scene.Page.Locator("#Team_TimeClockPolicyId");
            await ToAsync(scene, policy);
            await PickAsync(scene, "Team_TimeClockPolicyId", "Contoso hourly staff");
            await ShowAsync(scene, Block(scene, "Team_TimeClockPolicyId"), "Time clock policy", 2200);
        });

        await scene.StepAsync("team-2", async () =>
        {
            await ToAsync(scene, scene.Page.Locator("#Team_Latitude"));
            await scene.TypeAsync(scene.Page.Locator("#Team_Latitude"), "47.606200", delay: 90);
            await scene.TypeAsync(scene.Page.Locator("#Team_Longitude"), "-122.332100", delay: 90);
            await ShowAsync(scene, Block(scene, "Team_Latitude"), "Site coordinates", 2000);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });

        await scene.StepAsync("team-3", async () =>
        {
            await scene.NavigateAsync("/Admin/workforce/time-clock-policies");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Contoso hourly staff").Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            await ToAsync(scene, scene.Page.Locator("#RequireGeofence"));
            await scene.ClickAsync(scene.Page.Locator("label[for='RequireGeofence']"), pauseAfter: 600);
            await ShowAsync(scene, Block(scene, "GeofenceRadiusMeters"), "Site radius", 2500);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Cancel"));
        });
    }

    private static Task<Scene> NewJamieSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => NewGuestSceneAsync(browser, directory, durations, Path.Combine(Root, "state-jamie.json"));

    // The seed raised a "A punch is missing" notification for every punch added one at a time: keep that list out of the picture.
    private const string HideNotifications = "document.addEventListener('DOMContentLoaded', () => { for (const card of document.querySelectorAll('.card.mt-3')) { const title = card.querySelector('h2'); if (title && /^notifications$/i.test(title.textContent.trim())) card.style.display = 'none'; } });";

    private static string Today() => DateTime.Today.ToString("yyyy-MM-dd");

    private static async Task PunchAsync(Scene scene, string button, int pauseAfter = 1500)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex($"^\\s*{Regex.Escape(button)}\\s*$") }).First);
        await scene.PauseAsync(pauseAfter);
    }

    private static async Task ClockAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewJamieSceneAsync(browser, directory, durations);
        await scene.Context.AddInitScriptAsync(HideNotifications);

        await scene.OpenAsync("/Admin/my-work");
        await scene.StartCaptureAsync();

        var card = scene.Page.Locator(".my-work-clock");

        await scene.StepAsync("clock-1", async () =>
        {
            await ShowAsync(scene, Menu(scene, "/Admin/my-work"), "My Work > Home", 1200);
            await ShowAsync(scene, card, "Time clock", 1800);
            await PunchAsync(scene, "Clock In", 1200);
            await ShowAsync(scene, scene.Page.Locator(".my-work-clock"), "Clocked in", 1800);
        });

        await scene.StepAsync("clock-2", async () =>
        {
            await PunchAsync(scene, "Start Break", 2200);
            await PunchAsync(scene, "End Break", 1000);
            await PunchAsync(scene, "Start Meal", 1800);
            await PunchAsync(scene, "End Meal", 1000);
        });

        await scene.StepAsync("clock-3", async () =>
        {
            await PunchAsync(scene, "Clock Out", 1500);
            await ShowAsync(scene, scene.Page.Locator(".my-work-clock"), "Clocked out", 1800);
        });
    }

    private static async Task TimesheetAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewJamieSceneAsync(browser, directory, durations);
        await scene.Context.AddInitScriptAsync(HideNotifications);

        await scene.OpenAsync("/Admin/my-work");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ts-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/my-work/timesheet"));
            await ShowAsync(scene, scene.Page.Locator("h2.h5").Locator("xpath=.."), "The pay period and its status", 1800);
            await ShowAsync(scene, scene.Page.Locator("div.fs-5").First.Locator("xpath=.."), "Hours", 1500);
            await scene.ScrollAsync(0, 500);
            await scene.PauseAsync(1200);
            await scene.ScrollAsync(0, -500);
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator("a.btn-outline-secondary.btn-sm").First, "Previous Period", 1500);
        });

        var form = scene.Page.Locator("form[action$='/timesheet/correction']");

        await scene.StepAsync("ts-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".text-warning-emphasis").First, "Missed punch", 1800);
            await form.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await scene.ClickAsync(form.Locator("select[name=kind]"), pauseAfter: 400);
            await form.Locator("select[name=kind]").SelectOptionAsync("Out");
            await scene.PauseAsync(400);
            await scene.ClickAsync(form.Locator("input[name=date]"), pauseAfter: 300);
            await form.Locator("input[name=date]").FillAsync(DateTime.Today.AddDays(-DateOffsetToMonday()).ToString("yyyy-MM-dd"));
            await scene.ClickAsync(form.Locator("input[name=time]"), pauseAfter: 300);
            await form.Locator("input[name=time]").FillAsync("17:00");
            await scene.TypeAsync(form.Locator("input[name=reason]"), "Left without clocking out", delay: 55);
        });

        await scene.StepAsync("ts-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(form.Locator("button[type=submit]"));
            var asked = scene.Page.GetByText("Punches You Asked For").First;
            await asked.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, asked.Locator("xpath=.."), "Waiting for your manager", 2500);
        });
    }

    // Days from today back to the Monday that starts the seeded period's first working day (the day with the missed punch).
    private static int DateOffsetToMonday()
    {
        var today = DateTime.Today;
        var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7)).AddDays(-7);
        return (int)(today - monday).TotalDays;
    }

    private static ILocator RowOf(Scene scene, string text) => scene.Page.Locator("li.list-group-item, tr").Filter(new() { HasTextString = text }).Last;

    private static async Task CorrectionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/staff");
        await scene.StartCaptureAsync();

        await scene.StepAsync("cor-1", async () =>
        {
            await MenuPathAsync(scene, ["Workforce", "Time Management"], "/Admin/workforce/timesheets");
            await ShowAsync(scene, scene.Page.Locator("form select").First.Locator("xpath=ancestor::form[1]"), "Pay period, Team and Status", 2000);
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "jamie.chen").Locator("a").Filter(new() { HasTextString = "Open" }).Last);
        });

        await scene.StepAsync("cor-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("div.fs-5").First.Locator("xpath=.."), "Totals by pay code", 1500);
            await ShowAsync(scene, scene.Page.Locator("table").First, "Day, punches and hours", 2000);
            var asked = scene.Page.GetByText("Punches the Worker Asked For").First;
            await asked.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add It" }).First, pauseAfter: 800);
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("cor-3", async () =>
        {
            var add = scene.Page.Locator("form[action$='/punches/add']");
            await add.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await scene.ClickAsync(add.Locator("select[name=kind]"), pauseAfter: 400);
            await add.Locator("select[name=kind]").SelectOptionAsync("BreakStart");
            await scene.PauseAsync(300);
            await scene.ClickAsync(add.Locator("input[name=time]"), pauseAfter: 300);
            await add.Locator("input[name=time]").FillAsync("10:30");
            await scene.TypeAsync(add.Locator("input[name=reason]"), "Team meeting ran over", delay: 55);
            await scene.PauseAsync(800);
            var yesterday = DateTime.Today.AddDays(-1).ToString("ddd d MMM", System.Globalization.CultureInfo.InvariantCulture);
            var line = scene.Page.Locator("details").Filter(new() { HasTextString = yesterday + ", 5:00 PM" }).First;
            await line.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(line.Locator("summary"), pauseAfter: 600);
            await line.Locator("input[name=time]").FillAsync("17:15");
            await scene.TypeAsync(line.Locator("input[name=reason]"), "Stayed for a customer call", delay: 55);
            await scene.ClickAndWaitForNavigationAsync(line.Locator("button").Filter(new() { HasTextString = "Change" }).First);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("cor-4", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("table i.fa-pen, table .fa-pen, table [title*='manager']").First, "Changed by a manager");
            await scene.PauseAsync(1600);
            await scene.ClearHighlightsAsync();
            var lines = scene.Page.Locator("form[action$='/lines/add']");
            await lines.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await scene.ClickAsync(lines.Locator("select[name=payCodeId]"), pauseAfter: 400);
            await lines.Locator("select[name=payCodeId]").SelectOptionAsync(new SelectOptionValue { Label = "HOL — Holiday" });
            await scene.PauseAsync(300);
            await scene.TypeAsync(lines.Locator("input[name=hours]"), "8", delay: 100);
            await scene.TypeAsync(lines.Locator("input[name=note]"), "Public holiday", delay: 55);
            await scene.ClickAndWaitForNavigationAsync(lines.Locator("button[type=submit]"));
            await scene.PauseAsync(600);
            var badge = scene.Page.Locator("table .badge").Filter(new() { HasTextString = "Added" }).First;
            await badge.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, badge.Locator("xpath=ancestor::tr[1]"), "Added line", 2200);
        });
    }

    // Signs the scene's browser in as the administrator, between two steps (the cut is invisible): the cookies of state.json replace the worker's.
    private static async Task SwitchToAdminAsync(Scene scene)
    {
        using var document = System.Text.Json.JsonDocument.Parse(File.ReadAllText(StatePath));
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

    // Priya Patel submits her timesheet off camera, so that a second timesheet is waiting for the manager.
    private static async Task PriyaSubmitsAsync(IBrowser browser)
    {
        await using var context = await browser.NewContextAsync(new() { StorageStatePath = Path.Combine(Root, "state-priya.json"), ViewportSize = new() { Width = 1280, Height = 800 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync(BaseUrl + "/Admin/my-work/timesheet", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.Locator("#attest").CheckAsync();
        await page.Locator("form[action$='/submit'] button[type=submit]").ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private static async Task ApproveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await PriyaSubmitsAsync(browser);

        await using var scene = await NewJamieSceneAsync(browser, directory, durations);
        await scene.Context.AddInitScriptAsync(HideNotifications);
        await scene.OpenAsync("/Admin/my-work/timesheet");
        await scene.StartCaptureAsync();

        await scene.StepAsync("apr-1", async () =>
        {
            var form = scene.Page.Locator("form[action$='/submit']");
            await form.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await scene.ClickAsync(form.Locator("#attest"), pauseAfter: 800);
            await scene.ClickAndWaitForNavigationAsync(form.Locator("button[type=submit]"));
            await scene.PauseAsync(1500);
        });

        await SwitchToAdminAsync(scene);

        await scene.StepAsync("apr-2", async () =>
        {
            await scene.NavigateAsync("/Admin/workforce/timesheets");
            await ShowAsync(scene, RowOf(scene, "jamie.chen"), "Submitted", 1800);
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "jamie.chen").Locator("a").Filter(new() { HasTextString = "Review" }).Last);
            await ShowAsync(scene, scene.Page.GetByText("attested").First, "The worker's confirmation", 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Approve" }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("apr-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("button, a").Filter(new() { HasTextString = "Reopen" }).First, "Reopen", 1800);
            await scene.NavigateAsync("/Admin/workforce/timesheets");
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "priya.patel").Locator("a").Filter(new() { HasTextString = "Review" }).Last);
            var back = scene.Page.Locator("summary, a, button").Filter(new() { HasTextString = "Send back" }).First;
            await scene.ClickAsync(back, pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.Locator("button").Filter(new() { HasTextString = "Send Back" }).First, "What to fix", 1800);
            await scene.NavigateAsync("/Admin/workforce/timesheets");
            await scene.ClickAsync(RowOf(scene, "priya.patel").Locator("input[type=checkbox]").First, pauseAfter: 500);
            await scene.ClickAsync(RowOf(scene, "marcus.hill").Locator("input[type=checkbox]").First, pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 1200);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("apr-4", async () =>
        {
            await scene.NavigateAsync("/Admin/workforce/timesheets");
            var period = scene.Page.Locator("select").Filter(new() { Has = scene.Page.Locator("option", new() { HasTextString = "9 Nov" }) }).First;
            await scene.ClickAsync(period, pauseAfter: 400);
            await scene.WaitForNavigationAsync(() => period.EvaluateAsync("(s) => { const o = [...s.options].find(x => x.text.includes('9 Nov')); s.value = o.value; s.dispatchEvent(new Event('change', { bubbles: true })); }"));
            await scene.PauseAsync(800);
            var lockButton = scene.Page.Locator("button, a").Filter(new() { HasTextString = "Lock 1 approved timesheet" }).First;
            await scene.ClickAsync(lockButton, pauseAfter: 1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Lock\s*$") }).First);
            await scene.PauseAsync(1500);
        });
    }
}

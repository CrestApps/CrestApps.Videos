using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Workforce attendance video, one method per "clip" of storyboard.json. The site is seeded outside the
/// capture (users, the team Customer Support with its policy, four staff members, published shifts and the punches of the
/// last days); see README.md.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-policy", PolicyAsync),
        ("04-list", ListAsync),
        ("05-timesheet", TimesheetAsync),
        ("06-worker", WorkerAsync),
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

    // Opens a bootstrap-select filter of the Attendance list and picks an option, as a click on the list and one on the option.
    private static async Task PickFilterAsync(Scene scene, int index, string option, bool navigates)
    {
        var filter = scene.Page.Locator(".btn-group.filter").Nth(index);
        await scene.ClickAsync(filter.Locator("button.dropdown-toggle"), pauseAfter: 900);
        var item = filter.Locator(".dropdown-menu.show a.dropdown-item").Filter(new() { HasTextRegex = new Regex($"^\\s*{Regex.Escape(option)}\\s*$") }).First;

        if (navigates)
        {
            await scene.ClickAndWaitForNavigationAsync(item);
        }
        else
        {
            await scene.ClickAsync(item, pauseAfter: 300);
        }
    }

    // Works the days out again with the points: a timesheet is calculated when it is opened.
    private static async Task RefreshTimesheetsAsync(Scene scene)
    {
        var page = await scene.Context.NewPageAsync();
        await page.GotoAsync(BaseUrl + "/Admin/workforce/timesheets", new() { WaitUntil = WaitUntilState.NetworkIdle });
        var hrefs = await page.Locator("a[href*='/Admin/workforce/timesheets/']").EvaluateAllAsync<string[]>("els => [...new Set(els.map(e => e.getAttribute('href')).filter(h => /timesheets\\/[0-9a-z]{20,}$/.test(h)))]");

        foreach (var href in hrefs)
        {
            await page.GotoAsync(BaseUrl + href, new() { WaitUntil = WaitUntilState.NetworkIdle });
        }

        await page.CloseAsync();
    }

    private static async Task PolicyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/schedules");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pts-1", async () =>
        {
            await MenuPathAsync(scene, ["Workforce", "Time Management"], "/Admin/workforce/time-clock-policies");
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Contoso hourly staff").Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            await ToAsync(scene, scene.Page.Locator("#LateGraceMinutes"));
            await ShowAsync(scene, Block(scene, "LateGraceMinutes"), "Late grace", 2200);
            await ToAsync(scene, scene.Page.Locator("#LongMealMinutes"));
            await ShowAsync(scene, Block(scene, "LongMealMinutes"), "Longest meal", 2200);
        });

        await scene.StepAsync("pts-2", async () =>
        {
            await ToAsync(scene, scene.Page.Locator("#points-Late"));
            await ShowAsync(scene, scene.Page.Locator("#points-Late").Locator("xpath=ancestor::div[contains(@class,'card')][1]"), "Attendance Points", 1800);
            await TypeNumberAsync(scene, "points-Late", "1");
            await TypeNumberAsync(scene, "points-MissedPunch", "0.5");
            await TypeNumberAsync(scene, "points-NoShow", "2");
            await ShowAsync(scene, scene.Page.GetByText("Points each exception earns").First, "Leave a box empty for none", 2200);
        });

        await scene.StepAsync("pts-3", async () =>
        {
            await TypeNumberAsync(scene, "PointsWindowDays", "180");
            await TypeNumberAsync(scene, "PointsThreshold", "3");
            await ShowAsync(scene, Block(scene, "PointsThreshold"), "Tell the manager at", 2200);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });

        await RefreshTimesheetsAsync(scene);
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/time-clock-policies");
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await MenuPathAsync(scene, ["Workforce", "Time Management"], "/Admin/workforce/attendance");
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item.item").First.Locator("xpath=.."), "Each row is an exception", 2400);
        });

        await scene.StepAsync("list-2", async () =>
        {
            var late = RowOf(scene, "jamie.chen", "Late start");
            await ShowAsync(scene, late.Locator(".tags").First, "Minutes, points, status and team", 3200);
            foreach (var index in new[] { 0, 1, 2 })
            {
                await scene.ClickAsync(scene.Page.Locator(".btn-group.filter").Nth(index).Locator("button.dropdown-toggle"), pauseAfter: 1700);
                await scene.Page.Keyboard.PressAsync("Escape");
                await scene.PauseAsync(300);
            }
        });

        await scene.StepAsync("list-3", async () =>
        {
            await scene.ClickAsync(RowOf(scene, "sofia.garcia", "No-show").Locator("input[type=checkbox]").First, pauseAfter: 250);
            await scene.ClickAsync(RowOf(scene, "priya.patel", "Long meal").Locator("input[type=checkbox]").First, pauseAfter: 300);
            await scene.ClickAsync(scene.Page.Locator("#bulk-action-menu-button"), pauseAfter: 600);
            await scene.ClickAsync(scene.Page.Locator("#actions .dropdown-item").Filter(new() { HasTextString = "Confirm" }).First, pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Ok\s*$") }).First);
            await scene.PauseAsync(400);
            await scene.ClickAsync(RowOf(scene, "priya.patel", "Late start", "Thu 3 Dec").Locator("input[type=checkbox]").First, pauseAfter: 250);
            await scene.ClickAsync(RowOf(scene, "priya.patel", "Late start", "Wed 2 Dec").Locator("input[type=checkbox]").First, pauseAfter: 300);
            await scene.ClickAsync(scene.Page.Locator("#bulk-action-menu-button"), pauseAfter: 600);
            await scene.ClickAsync(scene.Page.Locator("#actions .dropdown-item").Filter(new() { HasTextString = "Excuse" }).First, pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Ok\s*$") }).First);
            await PickFilterAsync(scene, 2, "All", true);
            await scene.PauseAsync(400);
        });

        await scene.StepAsync("list-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "jamie.chen", "Late start").Locator("a").Filter(new() { HasTextString = "Timesheet" }).First);
            var day = RowOf(scene, "Late start");
            await day.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, day, "The punches behind the exception", 2200);
        });
    }

    private static async Task TimesheetAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/attendance?status=all");
        await scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = "jamie.chen" }).Filter(new() { HasTextString = "Late start" }).Locator("a").Filter(new() { HasTextString = "Timesheet" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sheet-1", async () =>
        {
            var day = RowOf(scene, "Late start");
            await day.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, day, "The exception, with its punches", 2400);
            await scene.ClickAndWaitForNavigationAsync(day.Locator("button[value=Confirm]").First);
            await scene.PauseAsync(1000);
            var confirmed = RowOf(scene, "Late start");
            await confirmed.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(400);
            await ShowAsync(scene, confirmed, "Confirmed", 1800);
        });

        await scene.StepAsync("sheet-2", async () =>
        {
            var missed = RowOf(scene, "Missed punch");
            await missed.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, missed, "A missed punch", 1800);
            var form = scene.Page.Locator("form[action$='/punches/add']");
            await ToAsync(scene, form);
            await form.Locator("select[name=kind]").SelectOptionAsync(new SelectOptionValue { Label = "Clocked out" });
            await scene.ClickAsync(form.Locator("select[name=kind]"), pauseAfter: 300);
            await form.Locator("input[name=date]").FillAsync(DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd"));
            await form.Locator("input[name=time]").FillAsync("17:00");
            await scene.TypeAsync(form.Locator("input[name=reason]"), "Forgot to clock out", delay: 55);
            await scene.ClickAndWaitForNavigationAsync(form.Locator("button[type=submit]"));
            await scene.PauseAsync(600);
            var friday = scene.Page.Locator("tr").Filter(new() { HasTextString = "Fri" }).Filter(new() { HasTextString = "4 Dec" }).First;
            await friday.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, friday, "The corrected day", 2200);
        });

        await SwitchToAsync(scene, Path.Combine(Root, "state-marcus.json"));

        await scene.StepAsync("sheet-3", async () =>
        {
            await scene.NavigateAsync("/Admin/my-work/approvals");
            var attendance = scene.Page.GetByText("Attendance").First;
            await ToAsync(scene, attendance);
            await ShowAsync(scene, scene.Page.Locator("a, button").Filter(new() { HasTextString = "Confirm" }).First.Locator("xpath=ancestor::*[self::li or self::div][2]"), "Open exceptions of the team", 3000);
        });
    }

    // Off camera: Sofia Garcia's open late start is excused, and a new late start, later than her others, takes her total to the
    // limit, so that her line manager is told (the notice is sent when a newly raised exception reaches the limit).
    private static async Task ReachLimitAsync(IBrowser browser)
    {
        await using var context = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1280, Height = 800 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync(BaseUrl + "/Admin/workforce/attendance?status=all", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.Locator("li.list-group-item.item").Filter(new() { HasTextString = "sofia.garcia" }).Filter(new() { HasTextString = "Late start" }).Locator("a").Filter(new() { HasTextString = "Timesheet" }).First.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.Locator("tr").Filter(new() { HasTextString = "Late start" }).Locator("button[value=Excuse]").First.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var form = page.Locator("form[action$='/punches/add']");
        await form.Locator("select[name=kind]").SelectOptionAsync(new SelectOptionValue { Label = "Clocked in" });
        await form.Locator("input[name=date]").FillAsync(DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd"));
        await form.Locator("input[name=time]").FillAsync("10:00");
        await form.Locator("input[name=reason]").FillAsync("Seed");
        await form.Locator("button[type=submit]").ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        form = page.Locator("form[action$='/punches/add']");
        await form.Locator("select[name=kind]").SelectOptionAsync(new SelectOptionValue { Label = "Clocked out" });
        await form.Locator("input[name=date]").FillAsync(DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd"));
        await form.Locator("input[name=time]").FillAsync("17:00");
        await form.Locator("input[name=reason]").FillAsync("Seed");
        await form.Locator("button[type=submit]").ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.CloseAsync();
    }

    private static async Task WorkerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ReachLimitAsync(browser);
        await scene.OpenAsync("/Admin/workforce/attendance");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wrk-1", async () =>
        {
            await MenuPathAsync(scene, ["Staff"], "/Admin/staff");
            var row = RowOf(scene, "sofia.garcia");
            await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a.dropdown-item").Filter(new() { HasTextString = "Time Clock" }).First);
            await ShowAsync(scene, scene.Page.GetByText("Now").First.Locator("xpath=ancestor::*[self::div or self::li][2]"), "Now, policy and points", 4000);
        });

        await scene.StepAsync("wrk-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Attendance\s*$") }).Last);
            await scene.PauseAsync(1500);
            await scene.Page.GoBackAsync();
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Timesheet\s*$") }).First, "Timesheet", 1800);
        });

        await SwitchToAsync(scene, Path.Combine(Root, "state-marcus.json"));

        await scene.StepAsync("wrk-3", async () =>
        {
            await scene.NavigateAsync("/Admin/my-work");
            await scene.PauseAsync(2500);
        });
    }
}

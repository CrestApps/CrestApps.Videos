using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Timesheets in My Work video, one method per "clip" of storyboard.json. The site is seeded outside the
/// capture (the clock site of the time clock video, with Jamie Chen's punches of the current pay period); see README.md.
/// Each clip signs in as the user it needs, and the clips run in order from one copy of the site: Jamie asks for a punch,
/// Marcus adds it, Jamie submits, Marcus sends the timesheet back, and so on.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-status", StatusAsync),
        ("04-ask", AskAsync),
        ("05-punch", PunchAsync),
        ("06-approve", ApproveAsync),
        ("07-sent-back", SentBackAsync),
        ("08-settings", SettingsAsync),
    ];

    // Opens the groups of the admin menu that are closed, then clicks the item: what "Open Workforce, Time Management, Timesheets" does.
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

    private static string MondayThisWeek()
    {
        var today = DateTime.Today;

        return today.AddDays(-(((int)today.DayOfWeek + 6) % 7)).ToString("yyyy-MM-dd");
    }

    private static string LastTuesday() => DateTime.Parse(MondayThisWeek()).AddDays(-6).ToString("yyyy-MM-dd");

    private static ILocator Item(Scene scene, string text) => scene.Page.Locator("li.list-group-item, div.list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Heading(Scene scene, string text) => scene.Page.Locator("h2, h3").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator CardOf(Scene scene, string heading) => Heading(scene, heading).Locator("xpath=ancestor::div[contains(@class,'card')][1]");

    private static ILocator Notification(Scene scene, string title) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = title }).First;

    private static ILocator Button(Scene scene, string text) => scene.Page.Locator("button, summary").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator Correction(Scene scene) => scene.Page.Locator("form[action$='/timesheet/correction']");

    private static async Task StatusAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "jamie.chen");

        await scene.OpenAsync("/Admin/my-work");
        await scene.StartCaptureAsync();

        await scene.StepAsync("st-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/my-work/timesheet"));
            await ShowAsync(scene, scene.Page.Locator("h2.h5").Locator("xpath=.."), null, 1800);
            await ShowAsync(scene, scene.Page.Locator("span.badge").First, "Open: the hours can still change", 1800);
        });

        await scene.StepAsync("st-2", async () =>
        {
            var boxes = scene.Page.Locator("div.border.rounded.px-3.py-2.text-center");

            for (var index = 0; index < await boxes.CountAsync(); index++)
            {
                await ShowAsync(scene, boxes.Nth(index), null, 1100);
            }
        });

        await scene.StepAsync("st-3", async () =>
        {
            await ShowAsync(scene, Item(scene, "Monday 7 Dec"), "Punches and hours of a day", 2400);
            await ShowAsync(scene, Item(scene, "Friday 11 Dec"), "Hours added by hand", 2200);
            var missed = Item(scene, "Monday 14 Dec");
            await missed.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, missed, "A day that doesn't add up", 2600);
        });
    }

    private static async Task AskAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "jamie.chen");

        await scene.OpenAsync("/Admin/my-work");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ask-1", async () =>
        {
            await ShowAsync(scene, Notification(scene, "A punch is missing"), "A notification on My Work, Home", 2200);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/my-work/timesheet"));
            var card = CardOf(scene, "Forgot to punch?");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, card, "Forgot to punch?", 1600);
        });

        await scene.StepAsync("ask-2", async () =>
        {
            var form = Correction(scene);
            await scene.SelectAsync(form.Locator("select[name=kind]"), "Out");
            await scene.ClickAsync(form.Locator("input[name=date]"), pauseAfter: 300);
            await form.Locator("input[name=date]").FillAsync(MondayThisWeek());
            await scene.PauseAsync(500);
            await scene.ClickAsync(form.Locator("input[name=time]"), pauseAfter: 300);
            await form.Locator("input[name=time]").FillAsync("17:00");
            await scene.PauseAsync(500);
            await scene.TypeAsync(form.Locator("input[name=reason]"), "Left without clocking out", delay: 55);
            await scene.ClickAndWaitForNavigationAsync(form.Locator("button[type=submit]"));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("ask-3", async () =>
        {
            var asked = Heading(scene, "Punches You Asked For");
            await asked.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, asked.Locator("xpath=.."), "Waiting for your manager", 2400);
            var submit = CardOf(scene, "Submit Your Timesheet");
            await submit.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, submit.Locator("p.text-warning-emphasis"), "Ask for missed punches before you submit", 2400);
        });
    }

    private static async Task PunchAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "marcus.hill");

        await scene.OpenAsync("/Admin/my-work");
        await scene.StartCaptureAsync();

        await scene.StepAsync("mp-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/my-work/approvals"));
            var missed = Heading(scene, "Missed Punches");
            await missed.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, missed.Locator("xpath=following-sibling::div[1]"), "Jamie's request", 2600);
        });

        await scene.StepAsync("mp-2", async () =>
        {
            var row = Heading(scene, "Missed Punches").Locator("xpath=following-sibling::div[1]");
            await ShowAsync(scene, Button(scene, "Decline"), "Decline leaves the timesheet as it is", 1800);
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Add It"));
            await scene.PauseAsync(2200);
            await SwitchUserAsync(scene, browser, "jamie.chen");
            await scene.NavigateAsync("/Admin/my-work");
            await ShowAsync(scene, Notification(scene, "Your punch was added"), "Jamie is told", 2400);
        });
    }

    private static async Task ApproveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "jamie.chen");

        await scene.OpenAsync("/Admin/my-work/timesheet");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ap-1", async () =>
        {
            var submit = CardOf(scene, "Submit Your Timesheet");
            await submit.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await scene.ClickAsync(submit.Locator("#attest"), pauseAfter: 800);
            await scene.ClickAndWaitForNavigationAsync(submit.Locator("button[type=submit]"));
            await scene.PauseAsync(1200);
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await ShowAsync(scene, scene.Page.Locator("h2.h5").Locator("xpath=.."), "Sent to your manager", 2200);
        });

        await SwitchUserAsync(scene, browser, "marcus.hill");

        await scene.StepAsync("ap-2", async () =>
        {
            await scene.NavigateAsync("/Admin/my-work/approvals");
            var heading = Heading(scene, "Timesheets");
            await ShowAsync(scene, heading.Locator("xpath=following-sibling::div[1]"), "Submitted timesheets", 1800);
            var rows = heading.Locator("xpath=following-sibling::div[contains(@class,'card')]");
            await ShowAsync(scene, rows.Nth(0), null, 1400);
            await scene.MoveToAsync(rows.Filter(new() { HasTextString = "Jamie Chen" }).First.Locator("button").First);
            await scene.PauseAsync(1400);
        });

        await scene.StepAsync("ap-3", async () =>
        {
            var jamie = scene.Page.Locator("div.card").Filter(new() { HasTextString = "Jamie Chen" }).Filter(new() { HasTextString = "Review" }).Last;
            await scene.ClickAndWaitForNavigationAsync(jamie.Locator("a").Filter(new() { HasTextString = "Review" }).First);
            await ShowAsync(scene, scene.Page.GetByText("attested").First, "The worker's confirmation", 2000);
            await scene.ClickAsync(Button(scene, "Send back"), pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator("#reject-reason"), "Add the meal you took last Tuesday", delay: 55);
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Send Back"));
            await scene.PauseAsync(1800);
        });

        await SwitchUserAsync(scene, browser, "admin");

        await scene.StepAsync("ap-4", async () =>
        {
            await MenuPathAsync(scene, ["Workforce", "Time Management"], "/Admin/workforce/timesheets");
            var status = scene.Page.Locator("select[name=status]");
            await scene.ClickAsync(status, pauseAfter: 400);
            await scene.WaitForNavigationAsync(() => status.SelectOptionAsync(new SelectOptionValue { Label = "Submitted" }));
            await scene.PauseAsync(1800);
            await MenuPathAsync(scene, ["Staff"], "/Admin/staff");
            var row = scene.Page.Locator("li.list-group-item, tr").Filter(new() { HasTextString = "Jamie Chen" }).Last;
            await scene.ClickAsync(row.Locator("button").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 900);
            var action = scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = new Regex("^\\s*Timesheet\\s*$") }).First;
            await ShowAsync(scene, action, null, 1500);
            await scene.ClickAndWaitForNavigationAsync(action);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task SentBackAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "jamie.chen");

        await scene.OpenAsync("/Admin/my-work");
        await scene.StartCaptureAsync();

        await scene.StepAsync("back-1", async () =>
        {
            await ShowAsync(scene, Notification(scene, "Your timesheet was sent back"), "Jamie is told", 2200);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/my-work/timesheet"));
            await ShowAsync(scene, scene.Page.Locator("span.badge").First, "Sent back to you", 1600);
            await ShowAsync(scene, scene.Page.Locator(".alert").First, "What to fix", 2200);
        });

        await scene.StepAsync("back-2", async () =>
        {
            var form = Correction(scene);
            await form.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);

            foreach (var (kind, time) in new[] { ("MealStart", "13:00"), ("MealEnd", "13:30") })
            {
                await scene.SelectAsync(form.Locator("select[name=kind]"), kind);
                await scene.ClickAsync(form.Locator("input[name=date]"), pauseAfter: 300);
                await form.Locator("input[name=date]").FillAsync(LastTuesday());
                await scene.ClickAsync(form.Locator("input[name=time]"), pauseAfter: 300);
                await form.Locator("input[name=time]").FillAsync(time);
                await scene.TypeAsync(form.Locator("input[name=reason]"), "Lunch, forgot to punch", delay: 45);
                await scene.ClickAndWaitForNavigationAsync(form.Locator("button[type=submit]"));
                await scene.PauseAsync(1200);
                await form.ScrollIntoViewIfNeededAsync();
            }

            // Marcus adds both punches, off camera.
            await scene.OffCameraAsync(async () =>
            {
                await using var context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 800 } });
                await context.AddCookiesAsync(await SignInCookiesAsync(browser, "marcus.hill"));
                var page = await context.NewPageAsync();

                for (var attempt = 0; attempt < 2; attempt++)
                {
                    await page.GotoAsync(BaseUrl + "/Admin/my-work/approvals", new() { WaitUntil = WaitUntilState.NetworkIdle });
                    await page.Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Add It\\s*$") }).First.ClickAsync();
                    await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                }
            });

            await scene.NavigateAsync("/Admin/my-work/timesheet");
            await ShowAsync(scene, Item(scene, "Tuesday 8 Dec"), "The meal is there", 2000);
            var submit = CardOf(scene, "Submit Your Timesheet");
            await submit.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await scene.ClickAsync(submit.Locator("#attest"), pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(submit.Locator("button[type=submit]"));
            await scene.PauseAsync(1500);
        });

        await SwitchUserAsync(scene, browser, "marcus.hill");

        await scene.StepAsync("back-3", async () =>
        {
            await scene.NavigateAsync("/Admin/my-work/approvals");
            var jamie = scene.Page.Locator("div.card").Filter(new() { HasTextString = "Jamie Chen" }).Filter(new() { HasTextString = "Review" }).Last;
            await scene.ClickAndWaitForNavigationAsync(jamie.Locator("button").Filter(new() { HasTextString = "Approve" }).First);
            await scene.PauseAsync(1800);
            await SwitchUserAsync(scene, browser, "jamie.chen");
            await scene.NavigateAsync("/Admin/my-work");
            await ShowAsync(scene, Notification(scene, "Your timesheet was approved"), "Approved", 2200);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/my-work/timesheet"));
            await ShowAsync(scene, scene.Page.Locator("span.badge").First, "Approved", 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[aria-label='Previous Period']"));
            await ShowAsync(scene, scene.Page.Locator("span.badge").First, "Paid: the period is locked for payroll", 2400);
        });
    }

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "jamie.chen");

        await scene.OpenAsync("/Admin/my-work");
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/my-work/settings"));
            await ShowAsync(scene, scene.Page.Locator("fieldset.ocat-card-channels"), "Channels", 1800);
            var topics = scene.Page.Locator("fieldset.ocat-card-topics");
            await topics.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, topics.Locator("label").Filter(new() { HasTextString = "My timesheet needs me" }).First, null, 1800);
            await ShowAsync(scene, topics.Locator("label").Filter(new() { HasTextString = "Something about my attendance" }).First, null, 1800);
            await ShowAsync(scene, topics.Locator("span.hint"), null, 2000);
        });
    }
}

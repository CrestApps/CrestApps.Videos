using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of "Time Off: Refused, Approved, Waitlisted, Removed and Declined": one method per clip of storyboard.json. The clips build on each other, so record them in order, from the s2 snapshot.
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-refused", RefusedAsync),
        ("04-auto", AutoAsync),
        ("05-waitlist", WaitlistAsync),
        ("06-removed", RemovedAsync),
        ("07-decide", DecideAsync),
    ];

    public static async Task RecordAsync(IBrowser browser, string outputRoot, IReadOnlyDictionary<string, double> durations, string[] names)
    {
        var selected = names is ["all"] ? s_clips : s_clips.Where(clip => names.Contains(clip.Name)).ToArray();

        foreach (var (name, record) in selected)
        {
            Console.WriteLine($"Recording {name}");
            await record(browser, Path.Combine(outputRoot, name), durations);
        }
    }

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static Task<Scene> NewSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath, Path.GetDirectoryName(directory), durations);

    private static async Task OpenDashboardAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
    }

    // Clicks the menu (when the item is not showing) and then the item.
    private static async Task GoToAsync(Scene scene, string menu, string item)
    {
        var link = scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(item) + "\\s*$") }).First;

        if (!await link.IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.Locator("#left-nav").GetByText(menu, new() { Exact = true }).First, pauseAfter: 700);
        }

        await scene.ClickAndWaitForNavigationAsync(link);
        await scene.PauseAsync(1200);
    }

    private static Task GoToCalendarsAsync(Scene scene, string item) => GoToAsync(scene, "Calendars", item);

    private static async Task ShowAsync(Scene scene, ILocator locator, string caption = null, int milliseconds = 1800)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(locator, caption);
        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    private static async Task SetAsync(Scene scene, ILocator field, string value)
    {
        await scene.ClickAsync(field, pauseAfter: 250);
        await field.FillAsync(value);
        await scene.PauseAsync(500);
    }

    // Picks an option of a native select by the text it starts with.
    private static async Task PickAsync(Scene scene, ILocator select, string startsWith, int pauseAfter = 800)
    {
        var label = await select.EvaluateAsync<string>("(s, t) => [...s.options].find(o => o.text.replace(/\\u00a0/g, ' ').trim().startsWith(t)).text", startsWith);
        await scene.SelectAsync(select, label, pauseAfter);
    }

    // The same, for a select that posts the page back when it changes.
    private static async Task PickAndReloadAsync(Scene scene, ILocator select, string startsWith)
    {
        var label = await select.EvaluateAsync<string>("(s, t) => [...s.options].find(o => o.text.replace(/\\u00a0/g, ' ').trim().startsWith(t)).text", startsWith);
        await scene.MoveToAsync(select);
        await scene.PauseAsync(300);
        await scene.WaitForNavigationAsync(async () => await select.SelectOptionAsync(label));
        await scene.PauseAsync(800);
    }

    private static ILocator Row(Scene scene, string text)
        => scene.Page.Locator("li.item").Filter(new() { HasTextString = text }).First;

    private static ILocator Card(Scene scene, string heading)
        => scene.Page.Locator(".card").Filter(new() { HasTextString = heading }).Last;

    private static ILocator ButtonNamed(Scene scene, string text)
        => scene.Page.Locator("button, a.btn").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static async Task ClickButtonAsync(Scene scene, string text)
    {
        await scene.ClickAndWaitForNavigationAsync(ButtonNamed(scene, text));
        await scene.PauseAsync(1000);
    }

    private static ILocator Badge(Scene scene, string text)
        => scene.Page.Locator(".badge").Filter(new() { HasTextString = text }).First;

    private static async Task SaveAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:has-text('Save')").First);
        await scene.PauseAsync(1500);
    }

    // Content, Teams, Edit on Service Desk, and the select of the Shift Planning card, picked and saved.
    private static async Task SetTeamRuleAsync(Scene scene, string selectId, string option)
    {
        await GoToAsync(scene, "Content", "Teams");
        await scene.ClickAndWaitForNavigationAsync(Row(scene, "Service Desk").Locator("a:has-text('Edit')").First);
        await scene.PauseAsync(800);
        await scene.Page.Locator("legend", new() { HasTextString = "Shift Planning" }).First.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(600);
        var select = scene.Page.Locator(selectId);
        await scene.HighlightAsync(select.Locator("xpath=.."));
        await PickAsync(scene, select, option, 1800);
        await scene.ClearHighlightsAsync();
        await SaveAsync(scene);
    }

    // Workforce, Time Management, then the item (each menu is opened when it is closed).
    private static async Task GoToTimeAsync(Scene scene, string item)
    {
        var link = scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(item) + "\\s*$") }).First;

        if (!await link.IsVisibleAsync())
        {
            var management = scene.Page.Locator("#left-nav").GetByText("Time Management", new() { Exact = true }).First;

            if (!await management.IsVisibleAsync())
            {
                await scene.ClickAsync(scene.Page.Locator("#left-nav").GetByText("Workforce", new() { Exact = true }).First, pauseAfter: 700);
            }

            await scene.ClickAsync(management, pauseAfter: 700);
        }

        await scene.ClickAndWaitForNavigationAsync(link);
        await scene.PauseAsync(1200);
    }

    private static async Task RequestFormAsync(Scene scene)
    {
        await GoToTimeAsync(scene, "Time-Off Requests");
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:has-text('Request Time Off')").First);
        await scene.PauseAsync(800);
    }

    private static async Task FillRequestAsync(Scene scene, string worker, string type, string from, string to)
    {
        await PickAsync(scene, scene.Page.Locator("#WorkerId"), worker, 1400);
        await PickAsync(scene, scene.Page.Locator("#TypeId"), type, 900);
        await SetAsync(scene, scene.Page.Locator("#StartDate"), from);
        await SetAsync(scene, scene.Page.Locator("#EndDate"), to);
    }

    private static ILocator Message(Scene scene)
        => scene.Page.Locator(".validation-summary-errors, .alert-danger, .alert-warning, .alert-success").First;

    private static ILocator StatusFilter(Scene scene)
        => scene.Page.Locator("select").Filter(new() { Has = scene.Page.Locator("option", new() { HasTextString = "Declined" }) }).First;

    private static async Task FilterStatusAsync(Scene scene, string status)
    {
        var filter = StatusFilter(scene);
        await scene.MoveToAsync(filter);
        await scene.PauseAsync(300);
        await scene.WaitForNavigationAsync(async () => await filter.SelectOptionAsync(new SelectOptionValue { Label = status }));
        await scene.PauseAsync(1500);
    }

    private static async Task ViewRequestAsync(Scene scene, string worker, string text)
    {
        await scene.ClickAndWaitForNavigationAsync(Row(scene, worker + " " + text).Locator("a:has-text('View')").First);
        await scene.PauseAsync(900);
    }

    private static async Task RefusedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ref-1", async () =>
        {
            await RequestFormAsync(scene);
            await FillRequestAsync(scene, "Jamie Chen", "Vacation", "2027-12-20", "2027-12-21");
            await ClickButtonAsync(scene, "Submit");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Message(scene), null, 2800);
        });

        await scene.StepAsync("ref-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#StartDate"), "2027-01-04");
            await SetAsync(scene, scene.Page.Locator("#EndDate"), "2027-01-15");
            await ClickButtonAsync(scene, "Submit");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Message(scene), null, 3000);
        });

        await scene.StepAsync("ref-3", async () =>
        {
            await PickAsync(scene, scene.Page.Locator("#WorkerId"), "Daniel Okafor", 1400);
            await SetAsync(scene, scene.Page.Locator("#StartDate"), "2026-12-30");
            await SetAsync(scene, scene.Page.Locator("#EndDate"), "2026-12-31");
            await ClickButtonAsync(scene, "Submit");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Message(scene), null, 3000);
            await ClickButtonAsync(scene, "Cancel");
            await scene.PauseAsync(1500);
        });
    }

    private static async Task AutoAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("auto-1", async () =>
        {
            await RequestFormAsync(scene);
            await FillRequestAsync(scene, "Sofia Reyes", "Vacation", "2026-12-28", "2026-12-28");
            await ClickButtonAsync(scene, "Check First");
            await ShowAsync(scene, Card(scene, "What This Request Would Do"), null, 3500);
        });

        await scene.StepAsync("auto-2", async () =>
        {
            await ClickButtonAsync(scene, "Submit");
            await scene.PauseAsync(1200);
            var toast = scene.Page.GetByText("The time off is approved").First;
            if (await toast.IsVisibleAsync())
            {
                await ShowAsync(scene, toast, null, 1800);
            }

            await ShowAsync(scene, Badge(scene, "Approved by the allotment"), null, 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".breadcrumb a:has-text('Time Off')").First);
            await scene.PauseAsync(1000);
            await FilterStatusAsync(scene, "Approved");
            await ShowAsync(scene, Row(scene, "Sofia Reyes"), null, 2600);
        });
    }

    private static async Task WaitlistAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("wait-1", async () =>
        {
            await RequestFormAsync(scene);
            await FillRequestAsync(scene, "Jamie Chen", "Vacation", "2026-12-28", "2026-12-28");
            await ClickButtonAsync(scene, "Check First");
            await ShowAsync(scene, Card(scene, "What This Request Would Do"), null, 3500);
            await ClickButtonAsync(scene, "Submit");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Badge(scene, "Waitlisted"), null, 2500);
        });

        await scene.StepAsync("wait-2", async () =>
        {
            await GoToTimeAsync(scene, "Time-Off Requests");
            await FilterStatusAsync(scene, "Approved");
            await ViewRequestAsync(scene, "Sofia Reyes", "Vacation");
            var plans = Card(scene, "Plans changed?");
            await plans.ScrollIntoViewIfNeededAsync();
            await scene.TypeAsync(plans.Locator("textarea, input[type=text]").First, "Trip postponed.");
            await scene.PauseAsync(600);
            await ClickButtonAsync(scene, "Cancel the Time Off");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Badge(scene, "Canceled"), null, 2200);
        });

        await scene.StepAsync("wait-3", async () =>
        {
            await GoToTimeAsync(scene, "Time-Off Requests");
            await FilterStatusAsync(scene, "Approved");
            await ShowAsync(scene, Row(scene, "Jamie Chen"), null, 2000);
            await ViewRequestAsync(scene, "Jamie Chen", "Vacation");
            await ShowAsync(scene, Badge(scene, "Approved"), null, 2600);
        });
    }

    private static async Task RemovedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rem-1", async () =>
        {
            await GoToAsync(scene, "Content", "Teams");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Service Desk").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(800);
            await scene.Page.Locator("legend", new() { HasTextString = "Shift Planning" }).First.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            var select = scene.Page.Locator("#Team_TimeOffShiftHandling");
            await scene.HighlightAsync(select.Locator("xpath=.."));
            await PickAsync(scene, select, "Keep them", 1500);
            await PickAsync(scene, select, "Take them off", 1800);
            await ShowAsync(scene, select.Locator("xpath=..").Locator(".hint, .form-text, small").First, null, 2200);
            await scene.ClearHighlightsAsync();
            await SaveAsync(scene);
        });

        await scene.StepAsync("rem-2", async () =>
        {
            await RequestFormAsync(scene);
            await FillRequestAsync(scene, "Sofia Reyes", "Vacation", "2026-12-29", "2026-12-29");
            await ClickButtonAsync(scene, "Submit");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Card(scene, "Shifts on these days"), null, 3000);
        });

        await scene.StepAsync("rem-3", async () =>
        {
            await GoToCalendarsAsync(scene, "Shift Schedules");
            var row = Row(scene, "week of");
            await scene.ClickAsync(row.Locator("button:has-text('Actions'), a:has-text('Actions')").First, pauseAfter: 800);
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a:has-text('Change Log')").First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("li.item").First, null, 2800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".breadcrumb a:has-text('Service Desk')").First);
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.GetByText("Week 1 of 2").Locator("xpath=following::*[self::button or self::a][1]"), pauseAfter: 1500);
            await ShowAsync(scene, scene.Page.Locator("tr, .wf-row, .row").Filter(new() { HasTextString = "Sofia Reyes" }).Last, null, 2500);
        });

        await scene.StepAsync("rem-4", async () =>
        {
            await GoToTimeAsync(scene, "Time-Off Requests");
            await FilterStatusAsync(scene, "Approved");
            await ViewRequestAsync(scene, "Sofia Reyes", "Vacation");
            await ClickButtonAsync(scene, "Cancel the Time Off");
            await scene.PauseAsync(1200);
            await GoToCalendarsAsync(scene, "Shift Schedules");
            var row = Row(scene, "week of");
            await scene.ClickAsync(row.Locator("button:has-text('Actions'), a:has-text('Actions')").First, pauseAfter: 800);
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a:has-text('Change Log')").First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("li.item").First, null, 2400);
            await ShowAsync(scene, scene.Page.Locator("li.item").Nth(1), null, 2400);
        });
    }

    private static async Task DecideAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("out-1", async () =>
        {
            await GoToTimeAsync(scene, "Time-Off Requests");
            await ShowAsync(scene, Row(scene, "Daniel Okafor"), null, 1800);
            await ViewRequestAsync(scene, "Daniel Okafor", "Sick time");
            var decide = Card(scene, "Decide");
            await scene.TypeAsync(decide.Locator("textarea, input[type=text]").First, "Please book this outside your shift.");
            await scene.PauseAsync(600);
            await ClickButtonAsync(scene, "Decline");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Badge(scene, "Declined"), null, 2400);
        });

        await scene.StepAsync("out-2", async () =>
        {
            await GoToTimeAsync(scene, "Time-Off Requests");
            await ViewRequestAsync(scene, "Sofia Reyes", "Sick time");
            await ClickButtonAsync(scene, "Withdraw");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Badge(scene, "Withdrawn"), null, 2200);
        });

        await scene.StepAsync("out-3", async () =>
        {
            await GoToTimeAsync(scene, "Time-Off Requests");
            await FilterStatusAsync(scene, "Declined");
            await ShowAsync(scene, Row(scene, "Daniel Okafor"), null, 1800);
            await FilterStatusAsync(scene, "Canceled");
            await ShowAsync(scene, Row(scene, "Sofia Reyes"), null, 1800);
            await FilterStatusAsync(scene, "Withdrawn");
            await ShowAsync(scene, Row(scene, "Sofia Reyes"), null, 2800);
        });
    }
}

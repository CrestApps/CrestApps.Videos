using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of "Open Shift Rules and Shift Swaps", one method per "clip" of storyboard.json. The clips build on each
/// other (the Saturday shift filled in 03-first is the one given away in 06-back), so record them in this order, from
/// the snapshot made after the seed.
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
        ("03-first", FirstAsync),
        ("04-seniority", SeniorityAsync),
        ("05-swap", SwapAsync),
        ("06-back", BackAsync),
        ("07-log", LogAsync),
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

    private static async Task PostOpenShiftAsync(Scene scene, string date)
    {
        await GoToCalendarsAsync(scene, "Open Shifts");
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:has-text('Post an Open Shift')").First);
        await scene.PauseAsync(800);
        await PickAsync(scene, scene.Page.Locator("#TeamId"), "Service Desk");
        await SetAsync(scene, scene.Page.Locator("#Date"), date);
        await SetAsync(scene, scene.Page.Locator("#Start"), "10:00");
        await SetAsync(scene, scene.Page.Locator("#End"), "14:00");
    }

    private static async Task OfferTradeAsync(Scene scene, string worker, string kind, string shift, string colleague, string note)
    {
        await GoToCalendarsAsync(scene, "Shift Trades");
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:has-text('Offer a Trade')").First);
        await scene.PauseAsync(800);
        await PickAndReloadAsync(scene, scene.Page.Locator("#WorkerId"), worker);
        await PickAndReloadAsync(scene, scene.Page.Locator("#Kind"), kind);
        await PickAsync(scene, scene.Page.Locator("#ShiftEventId"), shift, 1000);
        await PickAndReloadAsync(scene, scene.Page.Locator("#TargetWorkerId"), colleague);
        if (kind.StartsWith("Swap"))
        {
            await PickAsync(scene, scene.Page.Locator("#TargetShiftEventId"), "Fri 25 Dec", 1000);
        }

        await PickAsync(scene, scene.Page.Locator("#ShiftEventId"), shift, 600);
        if (note != null)
        {
            await scene.TypeAsync(scene.Page.Locator("#Note"), note);
            await scene.PauseAsync(500);
        }

        await ClickButtonAsync(scene, "Offer");
        await scene.PauseAsync(1200);
    }

    private static async Task FirstAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("first-1", async () =>
        {
            await SetTeamRuleAsync(scene, "#Team_OpenShiftClaimPolicy", "The first eligible worker");
        });

        await scene.StepAsync("first-2", async () =>
        {
            await PostOpenShiftAsync(scene, "2026-12-26");
            await scene.TypeAsync(scene.Page.Locator("#Notes"), "Saturday phone line.");
            await scene.PauseAsync(500);
            await ClickButtonAsync(scene, "Post");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".breadcrumb a:has-text('Open Shifts')").First);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Row(scene, "Sat 26 Dec"), null, 2500);
        });

        await scene.StepAsync("first-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Sat 26 Dec").Locator("a:has-text('View')").First);
            await scene.PauseAsync(900);
            var give = Card(scene, "Give it to someone");
            await PickAsync(scene, give.Locator("select"), "Daniel Okafor");
            await ClickButtonAsync(scene, "Record a Claim");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Filled" }).First, null, 1600);
            await ShowAsync(scene, Card(scene, "Claims"), null, 2400);
        });
    }

    private static async Task SeniorityAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sen-1", async () =>
        {
            await SetTeamRuleAsync(scene, "#Team_OpenShiftClaimPolicy", "The most senior claimant");
            await PostOpenShiftAsync(scene, "2026-12-27");
            await ClickButtonAsync(scene, "Post");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Badge(scene, "Awarded"), "Awarded", 2600);
        });

        await scene.StepAsync("sen-2", async () =>
        {
            var give = Card(scene, "Give it to someone");
            await PickAsync(scene, give.Locator("select"), "Sofia Reyes");
            await ClickButtonAsync(scene, "Record a Claim");
            await PickAsync(scene, Card(scene, "Give it to someone").Locator("select"), "Jamie Chen");
            await ClickButtonAsync(scene, "Record a Claim");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Card(scene, "Claims"), null, 3200);
        });

        await scene.StepAsync("sen-3", async () =>
        {
            var claims = Card(scene, "Claims");
            await ShowAsync(scene, claims.Locator("button:has-text('Approve')").First, null, 1500);
            await ShowAsync(scene, claims.Locator("button:has-text('Decline')").First, null, 1500);
            await ShowAsync(scene, Badge(scene, "Awarded"), null, 2500);
        });
    }

    private static async Task SwapAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("swap-1", async () =>
        {
            await SetTeamRuleAsync(scene, "#Team_ShiftTradesNeedApproval", "They apply when");
        });

        await scene.StepAsync("swap-2", async () =>
        {
            await GoToCalendarsAsync(scene, "Shift Trades");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:has-text('Offer a Trade')").First);
            await scene.PauseAsync(800);
            await PickAndReloadAsync(scene, scene.Page.Locator("#WorkerId"), "Jamie Chen");
            await PickAndReloadAsync(scene, scene.Page.Locator("#Kind"), "Swap it");
            await PickAsync(scene, scene.Page.Locator("#ShiftEventId"), "Mon 21 Dec", 1000);
            await PickAndReloadAsync(scene, scene.Page.Locator("#TargetWorkerId"), "Sofia Reyes");
            await PickAsync(scene, scene.Page.Locator("#ShiftEventId"), "Mon 21 Dec", 600);
            await PickAsync(scene, scene.Page.Locator("#TargetShiftEventId"), "Fri 25 Dec", 1000);
            await scene.TypeAsync(scene.Page.Locator("#Note"), "Jamie has an appointment on Monday.");
            await scene.PauseAsync(500);
            await ClickButtonAsync(scene, "Offer");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("swap-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "swaps" }).First, null, 2200);
            await ShowAsync(scene, Badge(scene, "Offered"), null, 1500);
            await ShowAsync(scene, Card(scene, "Accept for the colleague"), null, 2400);
            await ClickButtonAsync(scene, "Accept for Sofia Reyes");
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Badge(scene, "Approved"), null, 1800);
        });
    }

    private static async Task BackAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("back-1", async () =>
        {
            await OfferTradeAsync(scene, "Daniel Okafor", "Give the shift", "Sat 26 Dec", "Jamie Chen", null);
            await ShowAsync(scene, ButtonNamed(scene, "Turn Down for Jamie Chen"), null, 1500);
            await ShowAsync(scene, ButtonNamed(scene, "Take Back for Daniel Okafor"), null, 1500);
            await ShowAsync(scene, ButtonNamed(scene, "Decline"), null, 1500);
            await ClickButtonAsync(scene, "Turn Down for Jamie Chen");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Badge(scene, "Turned down"), null, 1800);
        });

        await scene.StepAsync("back-2", async () =>
        {
            await OfferTradeAsync(scene, "Daniel Okafor", "Give the shift", "Sat 26 Dec", "Sofia Reyes", null);
            await ClickButtonAsync(scene, "Take Back for Daniel Okafor");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".breadcrumb a:has-text('Shift Trades')").First);
            await scene.PauseAsync(1200);
            var filter = scene.Page.Locator("select").Filter(new() { HasTextString = "Any status" }).First;
            await ShowAsync(scene, filter.Locator("xpath=.."), null, 1500);
            await scene.WaitForNavigationAsync(async () => await filter.SelectOptionAsync(new SelectOptionValue { Label = "Canceled" }));
            await scene.PauseAsync(1800);
            await scene.WaitForNavigationAsync(async () => await scene.Page.Locator("select").Filter(new() { HasTextString = "Any status" }).First.SelectOptionAsync(new SelectOptionValue { Index = 0 }));
            await scene.PauseAsync(1500);
        });
    }

    private static async Task LogAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("log-1", async () =>
        {
            await GoToCalendarsAsync(scene, "Shift Schedules");
            var row = Row(scene, "week of");
            await scene.ClickAsync(row.Locator("button:has-text('Actions'), a:has-text('Actions')").First, pauseAfter: 800);
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a:has-text('Change Log')").First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("li.item").First, null, 2200);
            await ShowAsync(scene, scene.Page.Locator("li.item").Nth(1), null, 2200);
        });

        await scene.StepAsync("off-1", async () =>
        {
            await GoToCalendarsAsync(scene, "Shift Schedules");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Later draft").Locator("a:has-text('Plan')").First);
            await scene.PauseAsync(1200);
            var off = scene.Page.Locator(".badge").Filter(new() { HasTextString = "Off team" }).First;
            await ShowAsync(scene, off, "Off team", 2400);
            await scene.ClickAsync(scene.Page.Locator("tr, .wf-row, .row").Filter(new() { HasTextString = "Elena Rossi" }).Last.Locator("a:has-text('09:00'), button:has-text('09:00'), .wf-shift").First, pauseAfter: 1500);
            await scene.PauseAsync(1500);
            await ClickButtonAsync(scene, "Cancel");
        });
    }
}

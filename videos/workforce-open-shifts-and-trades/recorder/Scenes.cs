using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Open Shifts and Shift Trades" video, one method per "clip" of storyboard.json. The clips build on each
/// other (the Saturday shift given in 04-open, the Sunday claims approved in 05-claims, the trade of 06-trade approved in
/// 07-approve), so record them in this order, from the snapshot made after the seed.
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
        ("03-settings", SettingsAsync),
        ("04-open", OpenAsync),
        ("05-claims", ClaimsAsync),
        ("06-trade", TradeAsync),
        ("07-approve", ApproveAsync),
        ("08-permissions", PermissionsAsync),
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

    private static Task<Scene> NewSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath, Path.GetDirectoryName(directory), durations);

    // Opens the dashboard, before the capture starts: the menu is closed there.
    private static async Task OpenDashboardAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
    }

    // Clicks the menu (when the item is not showing) and then the item.
    private static async Task GoToAsync(Scene scene, string menu, string item)
    {
        var link = scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(item) + "\\s*$") }).First;

        if (!await link.IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.GetByText(menu, new() { Exact = true }).First, pauseAfter: 700);
        }

        await scene.ClickAsync(link, pauseAfter: 200);
        await scene.PauseAsync(1200);
    }

    private static Task GoToCalendarsAsync(Scene scene, string item) => GoToAsync(scene, "Calendars", item);

    private static ILocator Hint(Scene scene, string text)
        => scene.Page.Locator(".hint, .form-text, span.text-muted, small, p.small").Filter(new() { HasTextString = text }).First;

    private static async Task ShowAsync(Scene scene, ILocator locator, int milliseconds = 1800)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(locator);
        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    private static async Task SetAsync(Scene scene, ILocator field, string value)
    {
        await scene.ClickAsync(field, pauseAfter: 250);
        await field.FillAsync(value);
        await scene.PauseAsync(500);
    }

    // Picks an option of a native select by the text it starts with (a headless browser draws no open list).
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

    private static ILocator ButtonNamed(Scene scene, string text)
        => scene.Page.Locator("button, a.btn").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static async Task ClickButtonAsync(Scene scene, string text)
    {
        await scene.ClickAndWaitForNavigationAsync(ButtonNamed(scene, text));
        await scene.PauseAsync(1000);
    }

    // Opens a shift of the Open Shifts list.
    private static async Task ViewShiftAsync(Scene scene, string text)
    {
        await scene.ClickAndWaitForNavigationAsync(Row(scene, text).Locator("a:has-text('View')").First);
        await scene.PauseAsync(900);
    }

    private static ILocator Claim(Scene scene, string worker)
        => scene.Page.Locator("li.list-group-item").Filter(new() { Has = scene.Page.Locator("strong", new() { HasTextString = worker }) }).First;

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await GoToAsync(scene, "Content", "Teams");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Service Desk").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(800);
            var legend = scene.Page.Locator("legend", new() { HasTextString = "Shift Planning" }).First;
            await legend.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator("#Team_OpenShiftClaimPolicy").Locator("xpath=.."), 2200);
        });

        await scene.StepAsync("set-2", async () =>
        {
            var claim = scene.Page.Locator("#Team_OpenShiftClaimPolicy");
            await scene.HighlightAsync(claim.Locator("xpath=.."));

            foreach (var option in new[] { "As the parent team", "Whoever a manager approves", "The first eligible worker", "The most senior claimant", "Whoever a manager approves" })
            {
                await PickAsync(scene, claim, option, 1700);
            }

            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("set-3", async () =>
        {
            var trades = scene.Page.Locator("#Team_ShiftTradesNeedApproval");
            await scene.HighlightAsync(trades.Locator("xpath=.."));

            foreach (var option in new[] { "As the parent team", "A manager approves them", "They apply when", "A manager approves them" })
            {
                await PickAsync(scene, trades, option, 1700);
            }

            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:has-text('Save')").First);
            await scene.PauseAsync(2000);
        });
    }

    private static async Task OpenAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("open-1", async () =>
        {
            await GoToCalendarsAsync(scene, "Open Shifts");
            await ShowAsync(scene, Row(scene, "Fri 11 Dec"), 2200);
            await ShowAsync(scene, Row(scene, "Sun 13 Dec"), 2200);
        });

        await scene.StepAsync("open-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:has-text('Post an Open Shift')").First);
            await scene.PauseAsync(800);
            await PickAsync(scene, scene.Page.Locator("#TeamId"), "Service Desk");
            await SetAsync(scene, scene.Page.Locator("#Date"), "2026-12-12");
            await ShowAsync(scene, scene.Page.Locator("#TemplateId").Locator("xpath=.."), 2000);
            await SetAsync(scene, scene.Page.Locator("#Start"), "10:00");
            await SetAsync(scene, scene.Page.Locator("#End"), "14:00");
            await scene.TypeAsync(scene.Page.Locator("#Notes"), "Cover for the Saturday phone line.");
            await scene.PauseAsync(500);
            await ClickButtonAsync(scene, "Post");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("open-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".badge").First, 1500);
            var worker = scene.Page.Locator("#assign-form select");
            await ShowAsync(scene, worker, 1500);
            await ShowAsync(scene, Hint(scene, "Only the workers who can take it"), 2200);
        });

        await scene.StepAsync("open-4", async () =>
        {
            await PickAsync(scene, scene.Page.Locator("#assign-form select"), "Daniel Okafor");
            await ClickButtonAsync(scene, "Give the Shift");
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator(".badge", new() { HasTextString = "Given to" }).First, 1800);
        });
    }

    private static async Task ClaimsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("claim-1", async () =>
        {
            await GoToCalendarsAsync(scene, "Open Shifts");
            await ViewShiftAsync(scene, "Sun 13 Dec 10:00");
            await ShowAsync(scene, ButtonNamed(scene, "Record a Claim"), 1500);
            await ShowAsync(scene, Claim(scene, "Sofia Reyes"), 2800);
            await ShowAsync(scene, Claim(scene, "Daniel Okafor"), 2500);
        });

        await scene.StepAsync("claim-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Claim(scene, "Daniel Okafor").Locator("button:has-text('Approve')").First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").First, 1800);
            await GoToCalendarsAsync(scene, "Open Shifts");
            await ViewShiftAsync(scene, "Fri 11 Dec");
            await ShowAsync(scene, ButtonNamed(scene, "Stop Offering"), 2500);
        });
    }

    private static async Task TradeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("trade-1", async () =>
        {
            await GoToCalendarsAsync(scene, "Shift Trades");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:has-text('Offer a Trade')").First);
            await scene.PauseAsync(800);
            await PickAndReloadAsync(scene, scene.Page.Locator("#WorkerId"), "Sofia Reyes");
            await ShowAsync(scene, scene.Page.Locator("#Kind").Locator("xpath=.."), 2200);
        });

        await scene.StepAsync("trade-2", async () =>
        {
            var shift = scene.Page.Locator("#ShiftEventId");
            await ShowAsync(scene, Hint(scene, "Their published shifts"), 1500);
            await PickAsync(scene, shift, "Sun", 1000);
            await ShowAsync(scene, scene.Page.Locator("#TargetWorkerId").Locator("xpath=.."), 1800);
            await PickAndReloadAsync(scene, scene.Page.Locator("#Kind"), "Swap it");
            await scene.PauseAsync(1500);
            await PickAndReloadAsync(scene, scene.Page.Locator("#Kind"), "Give the shift");
            await PickAsync(scene, scene.Page.Locator("#ShiftEventId"), "Sun", 1000);
            await scene.TypeAsync(scene.Page.Locator("#Note"), "Family visit on Sunday.");
            await scene.PauseAsync(500);
            await ClickButtonAsync(scene, "Offer");
            await scene.PauseAsync(1500);
        });
    }

    private static async Task ApproveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/shift-trades");
        var href = await scene.Page.Locator("li.item a:has-text('View')").First.GetAttributeAsync("href");
        await scene.OpenAsync(href);
        await scene.StartCaptureAsync();

        await scene.StepAsync("appr-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".badge").First, 1500);
            var who = scene.Page.Locator(".card").Filter(new() { HasTextString = "Who can pick it up" }).First;
            await ShowAsync(scene, who, 3000);
            await ClickButtonAsync(scene, "Accept for Jamie Chen");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("appr-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".badge", new() { HasTextString = "Waiting for approval" }).First, 1800);
            await ShowAsync(scene, ButtonNamed(scene, "Approve"), 1200);
            await ShowAsync(scene, ButtonNamed(scene, "Take Back for Sofia Reyes"), 1200);
            await ShowAsync(scene, ButtonNamed(scene, "Decline"), 1800);
        });

        await scene.StepAsync("appr-3", async () =>
        {
            await ClickButtonAsync(scene, "Approve");
            await scene.PauseAsync(1800);
            await GoToCalendarsAsync(scene, "Calendar");
            await scene.PauseAsync(1200);
            var next = scene.Page.Locator("button[aria-label='Next Week']").First;
            for (var i = 0; i < 4 && !await scene.Page.GetByText("13 Sun", new() { Exact = true }).IsVisibleAsync(); i++)
            {
                await scene.ClickAsync(next, pauseAfter: 1200);
            }
            await scene.PauseAsync(800);
            var shift = scene.Page.GetByText("Jamie Chen").First;
            await shift.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1500);
            await ShowAsync(scene, shift, 2500);
        });
    }

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await GoToAsync(scene, "Access Control", "Roles");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Team manager").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Manage open shifts" }).First, 2500);
            await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Approve shift trades" }).First, 2500);
        });
    }
}

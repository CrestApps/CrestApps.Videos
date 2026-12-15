using System.Diagnostics;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Messaging Routing Rules: Who Gets the Conversation" video, one method per "clip" of storyboard.json.
/// They run on the Contoso site described in README.md (the agents, queues, numbers, the Sales team and the two rules
/// "Lead replies to sales" and "Everything else"). admin is the only user who signs in on camera. Nothing a clip does on
/// the rule form is saved.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-queue", QueueAsync),
        ("04-people", PeopleAsync),
        ("05-pick", PickAsync),
        ("06-available", AvailableAsync),
        ("07-chain", ChainAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator Box(Scene scene, string id) => scene.Page.Locator("#MessagingRoutingRule_" + id);

    // The block of a field: its label, the control and the hint.
    private static ILocator FieldOf(Scene scene, string id)
        => Box(scene, id).Locator("xpath=ancestor::div[contains(@class,'mb-3') or contains(@class,'ocat-wrapper') or contains(@class,'form-group')][1]");

    private static ILocator CheckOf(Scene scene, string id)
        => Box(scene, id).Locator("xpath=ancestor::div[contains(@class,'form-check')][1]");

    // The button of a multiple list (bootstrap-select) and its open list.
    private static ILocator ListButton(Scene scene, string id) => scene.Page.Locator($"button[data-id='MessagingRoutingRule_{id}']");

    private static ILocator ListMenu(Scene scene) => scene.Page.Locator("div.dropdown-menu.show").Filter(new() { Visible = true }).First;

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator(".card, .ocat-card, div:has(> .card-header)").Filter(new() { Has = scene.Page.Locator(".card-header, h5, h4, h3", new() { HasTextString = title }) }).First;

    private static async Task ReplaceAsync(Scene scene, ILocator box, string text)
    {
        await scene.ClickAsync(box, pauseAfter: 250);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, text);
    }

    private static async Task ScrollToAsync(Scene scene, ILocator target, double margin = 220)
    {
        await target.WaitForAsync();

        for (var i = 0; i < 8; i++)
        {
            var box = await target.BoundingBoxAsync();
            var height = await scene.Page.EvaluateAsync<double>("() => window.innerHeight");

            if (box is null || (box.Y >= 120 && box.Y + Math.Min(box.Height, 200) <= height - 140))
            {
                return;
            }

            var before = await scene.Page.EvaluateAsync<double>("() => window.scrollY");
            await ScrollAsync(scene, 0, Math.Clamp(box.Y - margin, -900, 900));
            var after = await scene.Page.EvaluateAsync<double>("() => window.scrollY");

            if (Math.Abs(after - before) < 1)
            {
                return;
            }
        }
    }

    // Opens a multiple list, ticks nothing and closes it again.
    private static async Task PeekListAsync(Scene scene, string id, string caption)
    {
        await ScrollToAsync(scene, ListButton(scene, id));
        await scene.ClickAsync(ListButton(scene, id), pauseAfter: 700);
        await scene.HighlightAsync(ListMenu(scene), caption);
        await scene.PauseAsync(1600);
        await scene.ClearHighlightsAsync();
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(500);
    }

    private static async Task ChooseInListAsync(Scene scene, string id, string text)
    {
        await ScrollToAsync(scene, ListButton(scene, id));
        await scene.ClickAsync(ListButton(scene, id), pauseAfter: 700);
        await scene.ClickAsync(ListMenu(scene).Locator("a.dropdown-item", new() { HasTextString = text }).First, pauseAfter: 900);
    }

    private static async Task CloseListAsync(Scene scene)
    {
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(600);
    }

    private const string EverythingElse = "Everything else";

    // A native list, drawn open as a list box for the capture (a headless browser draws no open native list): each entry is
    // marked in turn with its caption, and the list goes back to what it was.
    private static async Task WalkSelectAsync(Scene scene, string id, params (int Index, string Caption, int Hold)[] entries)
    {
        var box = Box(scene, id);
        await ScrollToAsync(scene, box);
        await scene.MoveToAsync(box);
        var original = await box.EvaluateAsync<int>("s => s.selectedIndex");
        await box.EvaluateAsync("s => { s.size = s.options.length; }");
        await scene.PauseAsync(600);

        foreach (var (index, caption, hold) in entries)
        {
            await box.EvaluateAsync("(s, i) => { s.selectedIndex = i; }", index);
            await ShowAsync(scene, box, caption, hold);
        }

        await box.EvaluateAsync("(s, i) => { s.selectedIndex = i; s.removeAttribute('size'); }", original);
        await scene.PauseAsync(500);
    }

    private static async Task OpenRuleAsync(Scene scene, string name)
    {
        await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/messaging/routing-rules"));
        await scene.Page.WaitForSelectorAsync("li.list-group-item", new() { Timeout = 30000 });
        await scene.PauseAsync(800);
        await scene.ClickAndWaitForNavigationAsync(Row(scene, name).Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
        await scene.Page.WaitForSelectorAsync("#MessagingRoutingRule_CandidateSource", new() { Timeout = 30000, State = WaitForSelectorState.Attached });
        await scene.PauseAsync(800);
    }

    private static async Task OpenRuleQuietlyAsync(Scene scene, string name)
    {
        await scene.OpenAsync("/Admin/messaging/routing-rules");
        await scene.Page.WaitForSelectorAsync("li.list-group-item", new() { Timeout = 30000 });
        await scene.ClickAndWaitForNavigationAsync(Row(scene, name).Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
        await scene.Page.WaitForSelectorAsync("#MessagingRoutingRule_CandidateSource", new() { Timeout = 30000, State = WaitForSelectorState.Attached });
        await scene.PauseAsync(800);
    }

    private static async Task QueueAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/messaging");
        await scene.Page.WaitForSelectorAsync("a.list-group-item", new() { Timeout = 30000 });
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("q-1", async () =>
        {
            await ShowAsync(scene, Menu(scene, "/Admin/messaging/routing-rules"), "Messaging > Routing Rules", 1400);
            await OpenRuleAsync(scene, EverythingElse);
            await ScrollToAsync(scene, Box(scene, "CandidateSource"), 260);
            await ShowAsync(scene, scene.Page.GetByText("Who Gets the Conversation").First, "Who Gets the Conversation", 1500);
            await WalkSelectAsync(scene, "CandidateSource", (1, "Every agent who works a queue (now)", 1000), (0, "Agents signed in to a queue", 2200));
            await scene.SelectAsync(Box(scene, "CandidateSource"), "Agents signed in to a queue", 900);
            await ShowAsync(scene, FieldOf(scene, "CandidateQueueId"), "The Queue field stays", 1800);
        });

        await scene.StepAsync("q-2", async () =>
        {
            await scene.SelectAsync(Box(scene, "CandidateSource"), "Every agent who works a queue", 900);
            await ShowAsync(scene, Box(scene, "CandidateSource"), "Every agent who works a queue", 2800);
        });

        await scene.StepAsync("q-3", async () =>
        {
            await WalkSelectAsync(scene, "CandidateQueueId", (0, "The conversation's own queue", 1700), (1, "Sales", 1000), (2, "Support", 1000), (0, "The conversation's own queue", 800));
            await ShowAsync(scene, scene.Page.GetByText("A conversation that belongs to no queue").First, "A conversation with no queue takes the agents of any queue", 3600);
        });

        await scene.StepAsync("q-4", async () =>
        {
            await scene.SelectAsync(Box(scene, "CandidateQueueId"), "Sales", 1000);
            await ShowAsync(scene, Box(scene, "CandidateQueueId"), "Only the Sales queue", 2800);
            await scene.SelectAsync(Box(scene, "CandidateQueueId"), "The conversation's own queue", 1000);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task PeopleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenRuleQuietlyAsync(scene, EverythingElse);
        await ScrollToAsync(scene, Box(scene, "CandidateSource"), 260);
        await scene.StartCaptureAsync();

        await scene.StepAsync("p-1", async () =>
        {
            await scene.SelectAsync(Box(scene, "CandidateSource"), "Members of teams", 900);
            await PeekListAsync(scene, "TeamIds", "Sales team");
            await ShowAsync(scene, scene.Page.GetByText("The members of these teams and of the teams under them.").First, "Members of the teams, and the teams under them", 3000);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.Page.WaitForSelectorAsync("#MessagingRoutingRule_CandidateSource", new() { Timeout = 30000, State = WaitForSelectorState.Attached });
            await scene.PauseAsync(800);
            var message = scene.Page.GetByText("Choose at least one team.").First;
            await ScrollToAsync(scene, message, 300);
            await ShowAsync(scene, message, "Nothing is saved", 3200);
        });

        await scene.StepAsync("p-2", async () =>
        {
            await scene.SelectAsync(Box(scene, "CandidateSource"), "Users in roles", 900);
            await PeekListAsync(scene, "RoleNames", "Roles");
            await scene.SelectAsync(Box(scene, "CandidateSource"), "Specific users", 900);
            var picker = scene.Page.Locator("button").Filter(new() { HasTextString = "Select users" }).First;
            await ScrollToAsync(scene, picker, 300);
            await scene.ClickAsync(picker, pauseAfter: 900);
            await scene.TypeAsync(scene.Page.GetByPlaceholder("Search users"), "pri");
            await scene.PauseAsync(1200);
            await scene.ClickAsync(ListMenu(scene).Locator("a.dropdown-item", new() { HasTextString = "Priya Patel" }).First, pauseAfter: 1200);
            await CloseListAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("p-3", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Only users with an agent profile can get conversations.").First, "Only users with an agent profile", 3600);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task PickAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenRuleQuietlyAsync(scene, EverythingElse);
        await ScrollToAsync(scene, Box(scene, "Strategy"), 300);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pick-1", async () =>
        {
            await WalkSelectAsync(scene, "Strategy", (0, "Round robin: in turn", 3200));
        });

        await scene.StepAsync("pick-2", async () =>
        {
            await WalkSelectAsync(scene, "Strategy", (1, "Fewest open conversations", 2200), (2, "Least busy: conversations and live calls", 3000));
        });

        await scene.StepAsync("pick-3", async () =>
        {
            await ShowAsync(scene, CheckOf(scene, "OnlyAvailableAgents"), "Only agents available for messaging", 4000);
        });

        await scene.StepAsync("pick-4", async () =>
        {
            await ShowAsync(scene, CheckOf(scene, "RespectMaxConcurrent"), "Skip agents at their conversation limit", 3600);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Cancel"));
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task AvailableAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/messaging");
        await scene.Page.WaitForSelectorAsync("#messaging-available-toggle", new() { Timeout = 30000 });
        await scene.PauseAsync(1500);
        await scene.MoveToAsync(900, 600);
        await scene.StartCaptureAsync();

        var toggle = scene.Page.Locator("#messaging-available-toggle");
        var block = toggle.Locator("xpath=ancestor::*[contains(@class,'form-check')][1]");

        await scene.StepAsync("av-1", async () =>
        {
            await ShowAsync(scene, block, "Available: on", 2600);
            await scene.MoveToAsync(toggle);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("av-2", async () =>
        {
            await scene.ClickAsync(toggle, pauseAfter: 1800);
            await ShowAsync(scene, block, "Off: no more routed conversations", 1800);
            await scene.ClickAsync(toggle, pauseAfter: 1500);
            await ShowAsync(scene, block, "On again", 1600);
        });

        await scene.ClearHighlightsAsync();
    }

    private static void ReceiveText(string from, string to, string text)
    {
        using var process = Process.Start(new ProcessStartInfo("python", $"C:/cavideo/r4/L6/post_sms.py {from} {to} \"{text}\"") { CreateNoWindow = true, UseShellExecute = false });
        process?.WaitForExit();
    }

    private static async Task ChainAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        // The agent who gets the text: admin, with the inbox open in another window and Available on, as an agent has it.
        await using var inbox = await NewSceneAsync(browser, Path.Combine(Path.GetDirectoryName(directory)!, "07-chain-inbox"), durations);
        await inbox.OpenAsync("/Admin/messaging");
        await inbox.Page.WaitForSelectorAsync("#messaging-available-toggle", new() { Timeout = 30000 });

        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/messaging");
        await scene.Page.WaitForSelectorAsync("a.list-group-item", new() { Timeout = 30000 });
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ch-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/messaging/routing-rules"));
            await scene.Page.WaitForSelectorAsync("li.list-group-item", new() { Timeout = 30000 });
            await scene.MoveToAsync(1100, 700);
            await scene.PauseAsync(900);
            await ShowAsync(scene, Row(scene, "Lead replies to sales"), "Order 10: the Sales team", 2800);
            await ShowAsync(scene, Row(scene, EverythingElse), "Order 20: every conversation", 2800);
            await scene.HighlightAsync(Row(scene, "Lead replies to sales").Locator(".metadata .badge").First, "10");
            await scene.HighlightAsync(Row(scene, EverythingElse).Locator(".metadata .badge").First, "20");
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("ch-2", async () =>
        {
            await scene.OffCameraAsync(() =>
            {
                ReceiveText("+14155550123", "+14155550200", "Can someone call me about the spring sale?");
                return scene.PauseAsync(9000);
            });
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/messaging"));
            await scene.Page.WaitForSelectorAsync("a.list-group-item", new() { Timeout = 30000 });
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("a.list-group-item").Filter(new() { HasTextString = "0123" }).First, pauseAfter: 2000);
            await ShowAsync(scene, scene.Page.GetByText("Assigned to Alex Morgan").First.Locator("xpath=.."), "Assigned to Alex Morgan by Everything else", 3600);
        });

        await scene.StepAsync("ch-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/messaging/routing-rules"));
            await scene.Page.WaitForSelectorAsync("li.list-group-item", new() { Timeout = 30000 });
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Lead replies to sales").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.Page.WaitForSelectorAsync("#MessagingRoutingRule_OnWaiting", new() { Timeout = 30000, State = WaitForSelectorState.Attached });
            await scene.PauseAsync(800);
            await ScrollToAsync(scene, CheckOf(scene, "OnWaiting"), 300);
            await ShowAsync(scene, CheckOf(scene, "OnWaiting"), "Tries again every minute after its wait", 2600);
            await ShowAsync(scene, FieldOf(scene, "WaitingMinutes"), "Wait (minutes): 5", 2600);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Cancel"));
        });

        await scene.ClearHighlightsAsync();
    }
}

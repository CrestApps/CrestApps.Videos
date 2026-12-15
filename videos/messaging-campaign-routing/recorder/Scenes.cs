using System.Diagnostics;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Messaging: Route Text Replies by Campaign" video, one method per "clip" of storyboard.json. They run on the
/// Contoso site described in README.md (the contact Marcus Hill with an open Spring Tune-Up activity, the workflow
/// "Text after a missed call", and two routing rules that are disabled). admin is the only user who signs in on camera.
/// 04-rule saves the rule that 05-inbox then uses.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-task", TaskAsync),
        ("04-rule", RuleAsync),
        ("05-inbox", InboxAsync),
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

    private static ILocator FilterButton(Scene scene) => scene.Page.Locator("button:has(.fa-filter)").First;

    private static ILocator FilterMenu(Scene scene) => scene.Page.Locator(".dropdown-menu.show").First;

    private static ILocator MenuItem(Scene scene, string text) => FilterMenu(scene).GetByText(text).First;

    private static ILocator Picker(Scene scene, string id) => scene.Page.Locator("#messaging-filter-" + id);

    private static ILocator Chips(Scene scene) => scene.Page.Locator("[data-inbox-narrowing-chips]").First;

    private static ILocator TaskField(Scene scene, string id)
        => scene.Page.Locator("#SendTextMessageTask_" + id).Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]");

    // The fields of the task live in a panel under the diagram: wheel it until the block sits in the middle of the panel.
    private static async Task PanelScrollToAsync(Scene scene, ILocator target, double wantedY = 660)
    {
        await target.WaitForAsync();
        await scene.MoveToAsync(840, 680);

        for (var i = 0; i < 12; i++)
        {
            var box = await target.BoundingBoxAsync();

            if (box is null || Math.Abs(box.Y - wantedY) < 40)
            {
                return;
            }

            var before = await scene.Page.EvaluateAsync<double>("() => [...document.querySelectorAll('*')].reduce((s, e) => s + (e.scrollTop || 0), 0)");
            await scene.ScrollAsync(0, Math.Clamp(box.Y - wantedY, -260, 260));
            await scene.PauseAsync(250);
            var after = await scene.Page.EvaluateAsync<double>("() => [...document.querySelectorAll('*')].reduce((s, e) => s + (e.scrollTop || 0), 0)");

            if (Math.Abs(after - before) < 1)
            {
                return;
            }
        }
    }

    private static async Task TaskAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/messaging");
        await scene.Page.WaitForSelectorAsync("a.list-group-item", new() { Timeout = 30000 });
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("task-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#left-nav button.nav-group-label").Filter(new() { HasTextString = "Design" }).First, pauseAfter: 700);
            await ShowAsync(scene, Menu(scene, "/Admin/Workflows/Types"), "Design > Workflows", 1500);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Workflows/Types"));
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Text after a missed call").Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            var node = scene.Page.Locator("div,li").Filter(new() { HasTextString = "Send Text Message" }).Filter(new() { Has = scene.Page.GetByText("Done", new() { Exact = true }) }).Last;
            await node.WaitForAsync(new() { Timeout = 30000 });
            await scene.PauseAsync(1500);
            await scene.DoubleClickAsync(node, pauseAfter: 1400);
            await scene.Page.WaitForSelectorAsync("#SendTextMessageTask_From", new() { Timeout = 30000 });
            await PanelScrollToAsync(scene, TaskField(scene, "From"), 640);
            await ShowAsync(scene, TaskField(scene, "From"), "From", 1500);
            await PanelScrollToAsync(scene, TaskField(scene, "To"), 640);
            await ShowAsync(scene, TaskField(scene, "To"), "To", 1500);
            await PanelScrollToAsync(scene, TaskField(scene, "Body"), 640);
            await ShowAsync(scene, TaskField(scene, "Body"), "Message", 1500);
            await PanelScrollToAsync(scene, TaskField(scene, "UserName"), 640);
            await ShowAsync(scene, TaskField(scene, "UserName"), "Agent: optional", 2200);
        });

        await scene.StepAsync("task-2", async () =>
        {
            await PanelScrollToAsync(scene, TaskField(scene, "Campaign"), 640);
            await ShowAsync(scene, scene.Page.Locator("#SendTextMessageTask_Campaign"), "Campaign: empty", 2600);
            await ShowAsync(scene, TaskField(scene, "Campaign").Locator(".hint"), "The campaign the text is sent for", 3200);
        });

        await scene.StepAsync("task-3", async () =>
        {
            await PanelScrollToAsync(scene, TaskField(scene, "Campaign").Locator(".hint"), 625);
            await ShowAsync(scene, TaskField(scene, "Campaign").Locator(".hint"), "Empty uses the campaign of the activity that started the workflow", 5000);
            await scene.ClickAsync(scene.Page.Locator("button:has(.fa-xmark), button:has(.fa-times), button[aria-label='Close']").First, pauseAfter: 900);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task RuleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/messaging");
        await scene.Page.WaitForSelectorAsync("a.list-group-item", new() { Timeout = 30000 });
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rule-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/messaging/routing-rules"));
            await scene.Page.WaitForSelectorAsync("li.list-group-item", new() { Timeout = 30000 });
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Add Routing Rule"));
            await scene.Page.WaitForSelectorAsync("#MessagingRoutingRule_DisplayText", new() { Timeout = 30000 });
            await scene.PauseAsync(800);
            await scene.TypeAsync(Box(scene, "DisplayText"), "Spring Tune-Up replies");
            await ReplaceAsync(scene, Box(scene, "Order"), "5");
            await ScrollToAsync(scene, ListButton(scene, "CampaignIds"), 320);
            await ChooseInListAsync(scene, "CampaignIds", "Spring Tune-Up");
        });

        await scene.StepAsync("rule-2", async () =>
        {
            await ShowAsync(scene, ListMenu(scene), "The campaigns of the site", 2000);
            await scene.ClickAsync(ListMenu(scene).Locator("button").Filter(new() { HasTextString = "Deselect All" }).First, pauseAfter: 900);
            await ShowAsync(scene, ListButton(scene, "CampaignIds"), "Any campaign, or none", 2800);

            if (!await scene.Page.Locator("div.dropdown-menu.show").Filter(new() { Visible = true }).First.IsVisibleAsync())
            {
                await scene.ClickAsync(ListButton(scene, "CampaignIds"), pauseAfter: 700);
            }

            await scene.ClickAsync(ListMenu(scene).Locator("a.dropdown-item", new() { HasTextString = "Spring Tune-Up" }).First, pauseAfter: 900);
            await CloseListAsync(scene);
        });

        await scene.StepAsync("rule-3", async () =>
        {
            await ScrollToAsync(scene, Box(scene, "CandidateSource"), 260);
            await scene.SelectAsync(Box(scene, "CandidateSource"), "Members of teams", 900);
            await ChooseInListAsync(scene, "TeamIds", "Sales team");
            await CloseListAsync(scene);
            await ShowAsync(scene, FieldOf(scene, "TeamIds"), "Sales team", 1600);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.Page.WaitForSelectorAsync("li.list-group-item", new() { Timeout = 30000 });
            await scene.PauseAsync(2600);
        });

        await scene.ClearHighlightsAsync();
    }

    private static void ReceiveText(string from, string to, string text)
    {
        using var process = Process.Start(new ProcessStartInfo("python", $"C:/cavideo/r4/L6/post_sms.py {from} {to} \"{text}\"") { CreateNoWindow = true, UseShellExecute = false });
        process?.WaitForExit();
    }

    private static async Task InboxAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/messaging/routing-rules");
        ReceiveText("+14155550131", "+14155550200", "Yes please, book my tune-up for Friday.");
        await scene.PauseAsync(9000);
        await scene.OpenAsync("/Admin/messaging");
        await scene.Page.WaitForSelectorAsync("a.list-group-item", new() { Timeout = 30000 });
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("inbox-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("a.list-group-item").First, pauseAfter: 2200);
            await ShowAsync(scene, scene.Page.GetByText("by the routing rule").First, "Which rule, and to whom", 3600);
        });

        await scene.StepAsync("inbox-2", async () =>
        {
            await scene.ClickAsync(FilterButton(scene), pauseAfter: 600);
            await scene.ClickAsync(MenuItem(scene, "More Filters"), pauseAfter: 900);
            await ShowAsync(scene, Picker(scene, "campaign"), "Campaign", 1800);
            await scene.SelectAsync(Picker(scene, "campaign"), "Spring Tune-Up", pauseAfter: 400);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1800);
            await ShowAsync(scene, Chips(scene), "Spring Tune-Up", 2200);
        });

        await scene.StepAsync("inbox-3", async () =>
        {
            await scene.HighlightAsync(Chips(scene).Locator("a", new() { HasTextString = "Spring Tune-Up" }).First, "Remove this filter");
            await scene.PauseAsync(1600);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Chips(scene).Locator("a", new() { HasTextString = "Spring Tune-Up" }).First, pauseAfter: 600);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(2200);
        });

        await scene.ClearHighlightsAsync();
    }
}

using System.Diagnostics;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Messaging: Routing Rules" video, one method per "clip" of storyboard.json. They run on the Contoso
/// site described in README.md (the agents, queues, numbers and the Sales team, and no routing rule yet). admin is the
/// only user who signs in on camera. The rule is built across 03 to 06: each clip opens the form again and fills in,
/// without the camera, what the clips before it entered.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-general", GeneralAsync),
        ("04-when", WhenAsync),
        ("05-scope", ScopeAsync),
        ("06-who", WhoAsync),
        ("07-result", ResultAsync),
        ("08-list", ListAsync),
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

    private static async Task OpenFormAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/messaging/routing-rules/create");
        await scene.Page.WaitForSelectorAsync("#MessagingRoutingRule_DisplayText", new() { Timeout = 30000 });
        await scene.PauseAsync(1000);
    }

    // What 03 and 05 entered, put in without the camera.
    private static async Task FillQuietlyAsync(Scene scene, bool scope)
    {
        await Box(scene, "DisplayText").FillAsync("Lead replies to sales");
        await Box(scene, "Description").FillAsync("Texts to the Sales line go to the sales team");
        await Box(scene, "Order").FillAsync("10");

        if (scope)
        {
            await Box(scene, "ServiceAddresses").EvaluateAsync("select => { [...select.options].forEach(o => o.selected = o.text.startsWith('Sales line')); select.dispatchEvent(new Event('change', { bubbles: true })); }");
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

    private static async Task GeneralAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/messaging");
        await scene.Page.WaitForSelectorAsync("a.list-group-item", new() { Timeout = 30000 });
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("gen-1", async () =>
        {
            await ShowAsync(scene, Menu(scene, "/Admin/messaging/routing-rules"), "Messaging > Routing Rules", 1800);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/messaging/routing-rules"));
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("Rules that give conversations nobody owns").First, "Tried from the lowest order up", 2400);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Add Routing Rule"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("gen-2", async () =>
        {
            await scene.TypeAsync(Box(scene, "DisplayText"), "Lead replies to sales");
            await scene.PauseAsync(600);
            await scene.TypeAsync(Box(scene, "Description"), "Texts to the Sales line go to the sales team");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("gen-3", async () =>
        {
            await ReplaceAsync(scene, Box(scene, "Order"), "10");
            await ShowAsync(scene, FieldOf(scene, "Order"), "The lowest order is tried first", 2600);
        });

        await scene.StepAsync("gen-4", async () =>
        {
            await ShowAsync(scene, CheckOf(scene, "Enabled"), "A disabled rule is never tried", 2600);
        });
    }

    private static async Task WhenAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenFormAsync(scene);
        await FillQuietlyAsync(scene, scope: false);
        await scene.StartCaptureAsync();

        await scene.StepAsync("when-1", async () =>
        {
            await ScrollToAsync(scene, CheckOf(scene, "OnContactReplied"), 180);
            await ShowAsync(scene, CheckOf(scene, "OnContactReplied"), "Replies to texts nobody owns", 2400);
        });

        await scene.StepAsync("when-2", async () =>
        {
            await ShowAsync(scene, CheckOf(scene, "OnNewConversation"), "A new conversation", 2600);
        });

        await scene.StepAsync("when-3", async () =>
        {
            await ShowAsync(scene, CheckOf(scene, "OnStartedWithoutAgent"), "Left off", 2600);
        });

        await scene.StepAsync("when-4", async () =>
        {
            await scene.HighlightAsync(CheckOf(scene, "OnWaiting"), "Still waiting for a person");
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, FieldOf(scene, "WaitingMinutes"), "Wait (minutes)", 1600);
            await scene.ClickAsync(Box(scene, "OnWaiting"), pauseAfter: 1200);
            await scene.ClickAsync(Box(scene, "OnWaiting"), pauseAfter: 1400);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task ScopeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenFormAsync(scene);
        await FillQuietlyAsync(scene, scope: false);
        await scene.StartCaptureAsync();

        await scene.StepAsync("scope-1", async () =>
        {
            await ScrollToAsync(scene, scene.Page.GetByText("Leave a list empty to take every value.").First, 200);
            await ShowAsync(scene, scene.Page.GetByText("Leave a list empty to take every value.").First, "An empty list takes every value", 2200);
            await ShowAsync(scene, ListButton(scene, "Channels"), "Every channel", 1200);
            await ShowAsync(scene, ListButton(scene, "ServiceAddresses"), "Every number and address", 1200);
            await ShowAsync(scene, ListButton(scene, "QueueIds"), "Any queue, or none", 1200);
            await ShowAsync(scene, ListButton(scene, "CampaignIds"), "Any campaign, or none", 1200);
        });

        await scene.StepAsync("scope-2", async () =>
        {
            await PeekListAsync(scene, "Channels", "SMS");
            await ChooseInListAsync(scene, "ServiceAddresses", "Sales line");
            await scene.HighlightAsync(ListMenu(scene), "The Sales line");
            await scene.PauseAsync(1600);
            await scene.ClearHighlightsAsync();
            await CloseListAsync(scene);
        });

        await scene.StepAsync("scope-3", async () =>
        {
            await PeekListAsync(scene, "QueueIds", "Sales, Support");
            await ChooseInListAsync(scene, "CampaignIds", "Spring Tune-Up");
            await scene.PauseAsync(900);
            await scene.ClickAsync(ListMenu(scene).Locator("button.bs-deselect-all").First, pauseAfter: 1200);
            await CloseListAsync(scene);
            await ShowAsync(scene, ListButton(scene, "ServiceAddresses"), "Only the Sales line is chosen", 2000);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task WhoAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenFormAsync(scene);
        await FillQuietlyAsync(scene, scope: true);
        await scene.StartCaptureAsync();

        await scene.StepAsync("who-1", async () =>
        {
            await ScrollToAsync(scene, Box(scene, "CandidateSource"), 220);
            await ShowAsync(scene, FieldOf(scene, "CandidateSource"), "Where the agents come from", 2200);
            await ShowAsync(scene, FieldOf(scene, "Strategy"), "How one is picked", 2200);
        });

        await scene.StepAsync("who-2", async () =>
        {
            await scene.SelectAsync(Box(scene, "CandidateSource"), "Members of teams", pauseAfter: 900);
            await ChooseInListAsync(scene, "TeamIds", "Sales team");
            await CloseListAsync(scene);
            await ShowAsync(scene, FieldOf(scene, "Strategy"), "Round robin", 1800);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(2200);
        });

        await scene.ClearHighlightsAsync();
    }

    private static void ReceiveText(string from, string to, string text)
    {
        using var process = Process.Start(new ProcessStartInfo("python", $"C:/cavideo/r4/L6/post_sms.py {from} {to} \"{text}\"") { CreateNoWindow = true, UseShellExecute = false });
        process?.WaitForExit();
    }

    private static async Task ResultAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/messaging/routing-rules");
        ReceiveText("+14155550122", "+14155550200", "Hi, I got your offer. Is it still on?");
        await scene.PauseAsync(9000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("res-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/messaging"));
            await scene.Page.WaitForSelectorAsync("a.list-group-item", new() { Timeout = 30000 });
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("a.list-group-item").Filter(new() { HasTextString = "0122" }).First, pauseAfter: 2000);
            await ShowAsync(scene, scene.Page.GetByText("Assigned to Priya Patel").First, "Assigned to Priya Patel", 2400);
        });

        await scene.StepAsync("res-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("by the routing rule").First, "Why, and when", 3200);
        });

        await scene.StepAsync("res-3", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Assigned to Priya Patel").First.Locator("xpath=.."), "The conversation stays in the Sales queue", 3000);
        });
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/messaging/routing-rules");
        await scene.Page.WaitForSelectorAsync("li.list-group-item", new() { Timeout = 30000 });
        await scene.MoveToAsync(1100, 700);
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await ShowAsync(scene, Row(scene, "Lead replies to sales"), "Who, how, and in what order", 2800);
            await ShowAsync(scene, Row(scene, "Everything else"), "At send, and Disabled", 2800);
        });

        await scene.StepAsync("list-2", async () =>
        {
            var search = scene.Page.Locator("input[type=search], input[placeholder*='Search'], input[name='Options.Search']").First;
            await scene.TypeAsync(search, "lead");
            await scene.WaitForNavigationAsync(() => scene.Page.Keyboard.PressAsync("Enter"));
            await scene.PauseAsync(2200);
            await search.FillAsync(string.Empty);
            await scene.WaitForNavigationAsync(() => scene.Page.Keyboard.PressAsync("Enter"));
            await scene.PauseAsync(1200);
            search = scene.Page.Locator("input[type=search], input[placeholder*='Search'], input[name='Options.Search']").First;
            await ShowAsync(scene, Row(scene, "Lead replies to sales").Locator("a, button").Filter(new() { HasTextString = "Edit" }).First, "Edit", 1500);
            await ShowAsync(scene, Row(scene, "Lead replies to sales").Locator("a, button").Filter(new() { HasTextString = "Delete" }).First, "Delete", 1500);
        });

        await scene.ClearHighlightsAsync();
    }
}

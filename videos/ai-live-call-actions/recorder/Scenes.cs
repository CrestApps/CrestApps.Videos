using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Act on a Live AI Call" video, one method per "clip" of storyboard.json. Every clip is an activity
/// editor in the workflow designer: no call is placed and no model is called. The site is seeded by seed.recipe.json.
/// </summary>
public static partial class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    // A throwaway local site: see references/recording.md.
    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-action", ActionAsync),
        ("04-transfer", TransferAsync),
        ("07-create", CreateAsync),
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

    private static ILocator Field(Scene scene, string suffix) => scene.Page.Locator($".wfd-activity-panel [id$='_{suffix}']").First;

    // Replaces what a text box holds, typing visibly.
    private static async Task RetypeAsync(Scene scene, ILocator box, string text, int delay = 40)
    {
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.PressAsync("Control+A");
        await box.PressAsync("Delete");

        if (text.Length > 0)
        {
            await box.PressSequentiallyAsync(text, new() { Delay = delay });
        }
    }

    private static async Task OpenWorkflowAsync(Scene scene, string name)
    {
        await EditWorkflowAsync(scene, name);
        await PrepareDesignerAsync(scene);
    }

    // ----- 03: AI Call Action -----

    private static async Task ActionAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignerAsync(scene, "Watch for cancellations");
        await scene.StartCaptureAsync();

        await scene.StepAsync("act-1", async () =>
        {
            await scene.HighlightAsync(Node(scene, "AI Conversation Turn"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await DropActivityAsync(scene, "AI Call Action", 820, 250);
        });

        await scene.StepAsync("act-2", async () =>
        {
            var action = Field(scene, "Action");
            await scene.SelectAsync(action, "Message the AI", 1200);
            await RetypeAsync(scene, Field(scene, "Value"), "Offer the 10% retention discount.", 35);
        });

        await scene.StepAsync("act-3", async () =>
        {
            await scene.SelectAsync(Field(scene, "Action"), "Hand the call to an agent", 900);
            await RetypeAsync(scene, Field(scene, "Value"), "priya.patel", 45);
            await scene.PauseAsync(900);
            await scene.SelectAsync(Field(scene, "Action"), "Transfer the call to a phone number", 900);
            await RetypeAsync(scene, Field(scene, "Value"), "+1 555 010 0142", 45);
        });

        await scene.StepAsync("act-4", async () =>
        {
            await scene.SelectAsync(Field(scene, "Action"), "Answer with another AI profile", 900);
            await RetypeAsync(scene, Field(scene, "Value"), string.Empty);
            await scene.SelectAsync(Field(scene, "Action"), "End the call", 1100);
            await scene.SelectAsync(Field(scene, "Action"), "Message the AI", 700);
            await RetypeAsync(scene, Field(scene, "Value"), "Offer the 10% retention discount.", 18);
            await ApplyAsync(scene);
            await CloseDrawerAsync(scene);
        });

        await scene.StepAsync("act-5", async () =>
        {
            await ConnectAsync(scene, Port(Node(scene, "AI Conversation Turn"), "Done"), Node(scene, "AI Call Action"));
            await scene.HighlightAsync(Port(Node(scene, "AI Call Action"), "Done"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Port(Node(scene, "AI Call Action"), "Failed"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true }), pauseAfter: 1200);
        });
    }

    // ----- 04: Transfer AI Call -----

    private static async Task TransferAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignerAsync(scene, "Watch for cancellations");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tr-1", async () =>
        {
            await DropActivityAsync(scene, "Transfer AI Call", 1130, 250);
            await RetypeAsync(scene, Field(scene, "PhoneNumber"), "+1 555 010 0142", 45);
            await scene.HighlightAsync(Field(scene, "Mode"));
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("tr-2", async () =>
        {
            var how = Field(scene, "Mode");
            await scene.SelectAsync(how, "Cold: connect the caller and drop off", 1500);
            await scene.SelectAsync(how, "Screened: ask whoever answers whether they can take it", 1800);
            await scene.SelectAsync(how, "Warm: brief whoever answers, then connect", 1000);
        });

        await scene.StepAsync("tr-3", async () =>
        {
            await RetypeAsync(scene, Field(scene, "Briefing"), "Jamie Chen is calling about a cancelled appointment and wants a refund.", 22);
            await scene.PauseAsync(800);
            await RetypeAsync(scene, Field(scene, "Introduction"), "You're through to our billing team now.", 35);
        });

        await scene.StepAsync("tr-4", async () =>
        {
            var ring = Field(scene, "RingTimeoutSeconds");
            await ring.ScrollIntoViewIfNeededAsync();
            await RetypeAsync(scene, ring, "25", 80);
            await scene.HighlightAsync(Field(scene, "HoldAudio"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            var show = Field(scene, "ShowCallerNumber");
            await show.ScrollIntoViewIfNeededAsync();
            await scene.MoveToAsync(show);
            await scene.PauseAsync(1200);
            await ApplyAsync(scene);
            await CloseDrawerAsync(scene);
            await ConnectAsync(scene, Port(Node(scene, "AI Call Action"), "Done"), Node(scene, "Transfer AI Call"));
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true }), pauseAfter: 1200);
        });
    }

    // ----- 07: Create AI Activity -----

    private static async Task CreateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignerAsync(scene, "Call back web leads");
        await scene.StartCaptureAsync();

        await scene.StepAsync("cr-1", async () =>
        {
            await DropActivityAsync(scene, "Create AI Activity", 820, 250);
            var channel = Field(scene, "Channel");
            await scene.SelectAsync(channel, "Text message", 1000);
            await scene.SelectAsync(channel, "Phone call", 800);
            await scene.SelectAsync(Field(scene, "AIProfileId"), "Contoso assistant", 900);
        });

        await scene.StepAsync("cr-2", async () =>
        {
            var from = Field(scene, "ChannelEndpointId");
            await from.ScrollIntoViewIfNeededAsync();
            await scene.SelectAsync(from, "The default number", 900);
            await Field(scene, "Destination").FillAsync("{{ Workflow.Input.Phone }}");
            await scene.HighlightAsync(Field(scene, "Destination"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            var variables = Field(scene, "Variables");
            await variables.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(variables, pauseAfter: 200);
            await variables.PressSequentiallyAsync("first_name: Jamie", new() { Delay = 40 });
            await variables.PressAsync("Enter");
            await variables.PressSequentiallyAsync("reason: web lead", new() { Delay = 40 });
        });

        await scene.StepAsync("cr-3", async () =>
        {
            await ApplyAsync(scene);
            await CloseDrawerAsync(scene);
            await ConnectAsync(scene, Port(Node(scene, "Http Request"), "Done"), Node(scene, "Create AI Activity"));
            await scene.HighlightAsync(Port(Node(scene, "Create AI Activity"), "Done"));
            await scene.PauseAsync(1400);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Port(Node(scene, "Create AI Activity"), "Failed"));
            await scene.PauseAsync(1400);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true }), pauseAfter: 1200);
        });
    }
}

using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Route, Decline and Follow AI Conversations" video, one method per "clip" of storyboard.json. Every clip is an activity
/// editor in the workflow designer or the features list: no call is placed and no model is called. The site is seeded by seed.recipe.json.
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
        ("03-features", FeaturesAsync),
        ("04-profile", ProfileAsync),
        ("05-decline", DeclineAsync),
        ("06-outcomes", OutcomesAsync),
        ("07-activity", ActivityAsync),
        ("08-events", EventsAsync),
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

    private static ILocator PublishButton(Scene scene) => scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true });

    // ----- 03: the features -----

    private static async Task FeaturesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Features");
        await scene.StartCaptureAsync();

        ILocator Row(string feature)
            => scene.Page.Locator(".list-group-item").Filter(new() { Has = scene.Page.Locator($"#btn-enable-{feature}, #btn-disable-{feature}") }).First;

        async Task ShowAsync(string search, string feature, int hold)
        {
            var box = scene.Page.Locator("#search-box");
            await box.FillAsync(string.Empty);
            await scene.TypeAsync(box, search, delay: 50);
            await scene.HighlightAsync(Row(feature));
            await scene.PauseAsync(hold);
            await scene.ClearHighlightsAsync();
        }

        await scene.StepAsync("feat-1", async () =>
        {
            await ShowAsync("Workflows", "OrchardCore_Workflows", 2200);
            await ShowAsync("AI Chat", "CrestApps_OrchardCore_AI_Chat", 1500);
            await scene.HighlightAsync(Row("CrestApps_OrchardCore_AI_Chat"));
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("feat-2", async () =>
        {
            await scene.PauseAsync(2200);
            await ShowAsync("AI Tool Instances", "CrestApps_OrchardCore_AI_ToolInstances", 1200);
            await scene.HighlightAsync(Row("CrestApps_OrchardCore_AI_ToolInstances"));
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("feat-3", async () =>
        {
            await ShowAsync("Contact Center", "CrestApps_OrchardCore_ContactCenter", 2600);
            await ShowAsync("Omnichannel Activities", "CrestApps_OrchardCore_Omnichannel_Activities", 1200);
            await scene.HighlightAsync(Row("CrestApps_OrchardCore_Omnichannel_Activities"));
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 04: Use AI Profile -----

    private static async Task ProfileAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignerAsync(scene, "Route gold customers");
        await scene.StartCaptureAsync();

        await scene.StepAsync("use-1", async () =>
        {
            await scene.HighlightAsync(Node(scene, "AI Conversation Starting"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await DropActivityAsync(scene, "Use AI Profile", 830, 250);
        });

        await scene.StepAsync("use-2", async () =>
        {
            await scene.SelectAsync(Field(scene, "ProfileId"), "Contoso VIP assistant", 1200);
        });

        await scene.StepAsync("use-3", async () =>
        {
            var version = Field(scene, "ProfileVersion");
            await version.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(version);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("use-4", async () =>
        {
            await ApplyAsync(scene);
            await CloseDrawerAsync(scene);
            await ConnectAsync(scene, Port(Node(scene, "AI Conversation Starting"), "Done"), Node(scene, "Use AI Profile"));
            await scene.HighlightAsync(Port(Node(scene, "Use AI Profile"), "Done"));
            await scene.PauseAsync(1400);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Port(Node(scene, "Use AI Profile"), "Not starting"));
            await scene.PauseAsync(1400);
            await scene.ClearHighlightsAsync();
        });
    }

    // ----- 05: Decline Conversation -----

    private static async Task DeclineAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignerAsync(scene, "Route gold customers");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dec-1", async () =>
        {
            await DropActivityAsync(scene, "Decline Conversation", 1130, 250);
        });

        await scene.StepAsync("dec-2", async () =>
        {
            await RetypeAsync(scene, Field(scene, "Reason"), "The number is on Contoso's block list.", 35);
        });

        await scene.StepAsync("dec-3", async () =>
        {
            await ApplyAsync(scene);
            await CloseDrawerAsync(scene);
            await scene.HighlightAsync(Port(Node(scene, "Decline Conversation"), "Done"));
            await scene.PauseAsync(1400);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Port(Node(scene, "Decline Conversation"), "Not starting"));
            await scene.PauseAsync(1400);
            await scene.ClearHighlightsAsync();
        });
    }

    // ----- 06: outcomes -----

    private static async Task<string> WorkflowPathAsync(Scene scene, string name)
    {
        var href = await scene.Page.Locator("a[href*='/Admin/Workflows/Types/Edit/']").Filter(new() { HasTextString = name }).First.GetAttributeAsync("href");

        return href.Replace(BaseUrl, string.Empty);
    }

    private static async Task OutcomesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.Page.EvaluateAsync("() => localStorage.setItem('orchardcore:workflows-designer:activity-panel-height', '400')");
        var booking = await WorkflowPathAsync(scene, "Booking flow");
        await OpenDesignerAsync(scene, "Greet known customers");
        await scene.StartCaptureAsync();

        await scene.StepAsync("out-1", async () =>
        {
            var vars = Node(scene, "Set Conversation Variables");
            await scene.HighlightAsync(Port(vars, "Done"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Port(vars, "No conversation"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await OpenNodeEditorAsync(scene, vars);
            var box = Field(scene, "Variables");
            await scene.ClickAsync(box, pauseAfter: 200);
            await box.PressAsync("Control+End");
            await box.PressAsync("Enter");
            await box.PressSequentiallyAsync("promo:", new() { Delay = 70 });
        });

        await scene.StepAsync("out-2", async () =>
        {
            await CloseDrawerAsync(scene);
            await scene.NavigateAsync(booking);
            await PrepareDesignerAsync(scene);
            await scene.HighlightAsync(Node(scene, "Verify identity"));
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("out-3", async () =>
        {
            var verify = Node(scene, "Verify identity");
            await scene.MoveToAsync(Port(verify, "Failed"));
            await scene.PauseAsync(1800);
            await scene.MoveToAsync(Port(verify, "Not in a conversation"));
        });
    }

    // ----- 07: Create AI Activity, the optional fields -----

    private static async Task ActivityAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignerAsync(scene, "Call back web leads");

        // The task's required fields are filled off camera.
        var task = Node(scene, "Create AI Activity");
        await OpenNodeEditorAsync(scene, task);
        await Field(scene, "AIProfileId").SelectOptionAsync(new SelectOptionValue { Label = "Contoso assistant" });
        await Field(scene, "Destination").FillAsync("{{ Workflow.Input.Phone }}");
        await Drawer(scene).GetByRole(AriaRole.Button, new() { Name = "Apply", Exact = true }).ClickAsync();
        await Task.Delay(800);
        await Drawer(scene).Locator("button[title='Close the activity panel']").ClickAsync();
        await Task.Delay(500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ca-1", async () =>
        {
            await OpenNodeEditorAsync(scene, task);
            var contact = Field(scene, "ContactContentItemId");
            await contact.ScrollIntoViewIfNeededAsync();
        });

        await scene.StepAsync("ca-2", async () =>
        {
            await scene.HighlightAsync(Field(scene, "ContactContentItemId"));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("ca-3", async () =>
        {
            await RetypeAsync(scene, Field(scene, "SubjectContentType"), "WebLeadCall", 55);
            await RetypeAsync(scene, Field(scene, "CampaignId"), "spring-open-house", 45);
        });

        await scene.StepAsync("ca-4", async () =>
        {
            await ApplyAsync(scene);
            await CloseDrawerAsync(scene);
            await scene.HighlightAsync(Port(task, "Done"));
            await scene.PauseAsync(1400);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Port(task, "Failed"));
            await scene.PauseAsync(1400);
            await scene.ClearHighlightsAsync();
        });
    }

    // ----- 08: Contact Center Event -----

    private static async Task EventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignerAsync(scene, "Follow AI calls");
        await scene.StartCaptureAsync();

        await scene.StepAsync("evt-1", async () =>
        {
            await DropActivityAsync(scene, "Contact Center Event", 470, 250);
            var type = Field(scene, "EventType");
            await type.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
            await scene.PauseAsync(400);
            await scene.HighlightAsync(type);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(type, "AI call answered", 900);
            await scene.SelectAsync(type, "AI answerer detected", 900);
        });

        await scene.StepAsync("evt-2", async () =>
        {
            var type = Field(scene, "EventType");
            await scene.SelectAsync(type, "AI call answered", 2200);
            await scene.SelectAsync(type, "AI answerer detected", 2200);
        });

        await scene.StepAsync("evt-3", async () =>
        {
            var type = Field(scene, "EventType");
            await scene.SelectAsync(type, "AI handoff requested", 2200);
            await scene.SelectAsync(type, "AI conversation ended", 2200);
        });

        await scene.StepAsync("evt-4", async () =>
        {
            var type = Field(scene, "EventType");
            await scene.SelectAsync(type, "AI voice agent did not give the recording disclosure", 2500);
            await scene.SelectAsync(type, "Secure capture started", 1100);
            await scene.SelectAsync(type, "Secure capture completed", 1100);
            await scene.SelectAsync(type, "Secure capture cancelled", 1100);
            await scene.SelectAsync(type, "AI conversation ended", 700);
            await ApplyAsync(scene);
            await CloseDrawerAsync(scene);
        });
    }
}

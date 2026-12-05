using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Automate AI Conversations with Workflows" video, one method per "clip" of storyboard.json.
/// The site is seeded by seed.recipe.json (see README.md), so there is no PrepareAsync.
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
        ("03-starting", StartingAsync),
        ("04-variables", VariablesAsync),
        ("05-tool", ToolAsync),
        ("06-flow", FlowAsync),
        ("07-react", ReactAsync),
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

    // Waits until the chat has the expected number of messages and the last one has stopped growing.
    private static async Task WaitForReplyAsync(Scene scene, int expectedItems)
    {
        await scene.Page.WaitForFunctionAsync("(n) => document.querySelectorAll('.ai-chat-message-item').length >= n", expectedItems, new PageWaitForFunctionOptions { Timeout = 120_000 });
        string last = null;
        var stable = 0;

        for (var i = 0; i < 120 && stable < 4; i++)
        {
            await Task.Delay(500);
            var text = await scene.Page.Locator(".ai-chat-message-item").Last.InnerTextAsync();
            stable = text == last && text.Length > 20 ? stable + 1 : 0;
            last = text;
        }
    }

    private static async Task SendAsync(Scene scene, string prompt)
    {
        await scene.TypeAsync(scene.Page.Locator("#AIChatSession_UserPrompt"), prompt, delay: 45);
        await scene.ClickAsync(scene.Page.Locator("#AIChatSession_SendButton"), pauseAfter: 300);
    }

    // ----- 03: a workflow before the conversation starts -----

    private static async Task StartingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Workflows/Types");
        await CompactMenuAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("start-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Workflows/Types/Create']").First);
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Greet known customers", delay: 28);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create and open the designer" }));
            await PrepareDesignerAsync(scene);
            await DropActivityAsync(scene, "Conversation Starting", 470, 250);
        });

        await scene.StepAsync("start-2", async () =>
        {
            await scene.SelectAsync(scene.Page.Locator("#AIConversationStartingEvent_Channel"), "Phone calls", 900);
            await scene.SelectAsync(scene.Page.Locator("#AIConversationStartingEvent_Channel"), "Any channel", 600);
            await scene.SelectAsync(scene.Page.Locator("#AIConversationStartingEvent_ProfileId"), "Contoso assistant", 900);
            await scene.SelectAsync(scene.Page.Locator("#AIConversationStartingEvent_ProfileId"), "Any profile", 600);
            await ApplyAsync(scene);
            await CloseDrawerAsync(scene);
        });

        await scene.StepAsync("start-3", async () =>
        {
            await DropActivityAsync(scene, "Set Conversation", 830, 250);
            var variables = scene.Page.Locator("#SetConversationVariablesTask_Variables");
            await scene.ClickAsync(variables, pauseAfter: 200);
            await variables.PressSequentiallyAsync("first_name: Jamie", new() { Delay = 45 });
            await variables.PressAsync("Enter");
            await variables.PressSequentiallyAsync("tier: gold", new() { Delay = 45 });
            await ApplyAsync(scene);
            await CloseDrawerAsync(scene);
            await ConnectAsync(scene, Port(Node(scene, "AI Conversation Starting"), "Done"), Node(scene, "Set Conversation Variables"));
        });

        await scene.StepAsync("start-4", async () =>
        {
            var search = scene.Page.Locator("#wfd-toolbox-search");
            await search.FillAsync(string.Empty);
            await scene.TypeAsync(search, "Use AI", delay: 45);
            await scene.HighlightAsync(scene.Page.Locator(".wfd-toolbox-card").First);
            await scene.PauseAsync(2800);
            await scene.ClearHighlightsAsync();
            await search.FillAsync(string.Empty);
            await scene.TypeAsync(search, "Decline", delay: 45);
            await scene.HighlightAsync(scene.Page.Locator(".wfd-toolbox-card").First);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("start-5", async () =>
        {
            await scene.Page.Locator("#wfd-toolbox-search").FillAsync(string.Empty);
            await OpenNodeEditorAsync(scene, Node(scene, "AI Conversation Starting"));
            await scene.HighlightAsync(scene.Page.Locator("#AIConversationStartingEvent_ProfileId ~ .hint, #AIConversationStartingEvent_ProfileId").First.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')]").First);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await CloseDrawerAsync(scene);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true }), pauseAfter: 1200);
        });
    }

    // ----- 04: use the variables -----

    private static async Task VariablesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var profileId = await ProfileIdAsync(scene.Page, BaseUrl);
        await scene.OpenAsync("/Admin/ai/profiles");
        await CompactMenuAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("var-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/ai/profile/edit/']").First);
            var instructions = scene.Page.Locator(".ocat-end:has(#AIProfile_SystemMessage) .CodeMirror");
            await instructions.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(instructions, offsetY: 60, pauseAfter: 200);
            await scene.Page.Keyboard.PressAsync("Control+End");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.Keyboard.TypeAsync("You are talking to {{ Variables.first_name }}, a {{ Variables.tier }} customer. Greet them by first name.", new() { Delay = 22 });
            await scene.HighlightAsync(instructions);
            await scene.PauseAsync(1600);
            await scene.ClearHighlightsAsync();
            await SaveFormAsync(scene);
        });

        await scene.StepAsync("var-2", async () =>
        {
            await scene.NavigateAsync($"/Admin/ai/chat/session/{profileId}");
            await CompactMenuAsync(scene);
            await SendAsync(scene, "Hi, can you help me?");
            await scene.OffCameraAsync(() => WaitForReplyAsync(scene, 2));
        });
    }

    // ----- 05: a workflow as a tool -----

    private static async Task ToolAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var profileId = await ProfileIdAsync(scene.Page, BaseUrl);
        await scene.OpenAsync("/Admin/Workflows/Types");
        await CompactMenuAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tool-1", async () =>
        {
            await EditWorkflowAsync(scene, "Find appointment times");
            await PrepareDesignerAsync(scene);
            await scene.HighlightAsync(Node(scene, "AI Tool Called"));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Nodes(scene).Last);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await OpenNodeEditorAsync(scene, Nodes(scene).Last);
            await scene.PauseAsync(1800);
            await CloseDrawerAsync(scene);
        });

        await scene.StepAsync("tool-2", async () =>
        {
            await scene.NavigateAsync("/Admin/ai/tool-instances");
            await scene.ClickAsync(scene.Page.Locator("button.create").First, pauseAfter: 900);
            var add = scene.Page.Locator("a[href$='/Admin/ai/tool-instance/create/Workflow']");
            await scene.HighlightAsync(add);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(add);
            await scene.TypeAsync(scene.Page.Locator("#AIToolInstance_Name"), "find_appointment_times", delay: 45);
            await scene.TypeAsync(scene.Page.Locator("#AIToolInstance_Description"), "Finds free appointment times on a date the customer asks for. Use it when the customer wants to book or move an appointment.", delay: 14);
        });

        await scene.StepAsync("tool-3", async () =>
        {
            await scene.SelectAsync(scene.Page.Locator("#AIToolInstance_WorkflowTypeId"), "Find appointment times", 800);
            await scene.HighlightAsync(scene.Page.Locator("#AIToolInstance_TimeoutSeconds").Locator("xpath=.."));
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("tool-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#addParameter"), pauseAfter: 800);
            await scene.TypeAsync(scene.Page.Locator("[name='AIToolInstance.Parameters[0].Name']"), "date", delay: 60);
            var fill = scene.Page.Locator("[name='AIToolInstance.Parameters[0].Fill']");
            await scene.SelectAsync(fill, "From context", 1400);
            await scene.SelectAsync(fill, "AI model provides", 600);
            await scene.SelectAsync(scene.Page.Locator("[name='AIToolInstance.Parameters[0].BindingTarget']"), "Workflow argument", 600);
            await scene.TypeAsync(scene.Page.Locator("[name='AIToolInstance.Parameters[0].Description']"), "The date the customer asks for", delay: 30);
        });

        await scene.StepAsync("tool-5", async () =>
        {
            await scene.WaitForNavigationAsync(() => scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).Last));
            await scene.PauseAsync(1200);
            await scene.NavigateAsync($"/Admin/ai/profile/edit/{profileId}");
            await scene.ClickAsync(scene.Page.Locator(".nav-link:has-text('Capabilities')").First, pauseAfter: 700);
            var tool = scene.Page.Locator("label").Filter(new() { HasTextString = "find_appointment_times" }).First;
            await scene.ClickAsync(tool, pauseAfter: 700);
            await SaveFormAsync(scene);
        });

        await scene.StepAsync("tool-6", async () =>
        {
            await scene.NavigateAsync($"/Admin/ai/chat/session/{profileId}");
            await CompactMenuAsync(scene);
            await SendAsync(scene, "Do you have a free time on Friday?");
            await scene.OffCameraAsync(() => WaitForReplyAsync(scene, 2));
        });
    }

    // ----- 06: guide it stage by stage -----

    private static async Task FlowAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var profileId = await ProfileIdAsync(scene.Page, BaseUrl);
        await scene.OpenAsync("/Admin/Workflows/Types");
        await CompactMenuAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("flow-1", async () =>
        {
            await EditWorkflowAsync(scene, "Booking flow");
            await PrepareDesignerAsync(scene);
            await scene.HighlightAsync(Node(scene, "AI Conversation Flow Started"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await DropActivityAsync(scene, "Conversation Stage", 760, 200);
        });

        await scene.StepAsync("flow-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#AIConversationStageTask_StageName"), "Verify identity", delay: 45);
            await scene.TypeAsync(scene.Page.Locator("#AIConversationStageTask_Instructions"), "Ask for the customer's date of birth and compare it with the one on file before you discuss any appointment.", delay: 14);
        });

        await scene.StepAsync("flow-3", async () =>
        {
            var waysOut = scene.Page.Locator(".wfd-activity-panel textarea[id$='Outcomes']");
            await waysOut.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(waysOut, pauseAfter: 200);
            await waysOut.PressSequentiallyAsync("Verified: the date of birth matches", new() { Delay = 30 });
            await waysOut.PressAsync("Enter");
            await waysOut.PressSequentiallyAsync("Failed: the customer cannot confirm it after two tries", new() { Delay = 30 });
            await ApplyAsync(scene);
            await CloseDrawerAsync(scene);
        });

        await scene.StepAsync("flow-4", async () =>
        {
            await ConnectAsync(scene, Port(Node(scene, "AI Conversation Flow Started"), "Done"), Node(scene, "Verify identity"));
            await ConnectAsync(scene, Port(Node(scene, "Verify identity"), "Verified"), Node(scene, "Book appointment"));
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true }), pauseAfter: 1200);
        });

        await scene.StepAsync("flow-5", async () =>
        {
            await scene.NavigateAsync($"/Admin/ai/profile/edit/{profileId}");
            await CompactMenuAsync(scene);
            var flow = scene.Page.Locator("#AIProfile_WorkflowTypeId");
            await flow.ScrollIntoViewIfNeededAsync();
            await scene.SelectAsync(flow, "Booking flow", 900);
            await scene.HighlightAsync(scene.Page.Locator("#AIProfile_Flexible").Locator("xpath=ancestor::div[contains(@class,'form-check') or contains(@class,'mb-3')][1]"));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await SaveFormAsync(scene);
        });
    }

    // ----- 07: react during and after -----

    private static async Task ReactAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Workflows/Types");
        await CompactMenuAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("react-1", async () =>
        {
            await EditWorkflowAsync(scene, "Watch for cancellations");
            await PrepareDesignerAsync(scene);
            await DropActivityAsync(scene, "Conversation Turn", 470, 250);
            var turns = scene.Page.Locator(".wfd-activity-panel select[id$='_Role']").First;
            await scene.SelectAsync(turns, "What the customer says", 900);
        });

        await scene.StepAsync("react-2", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator(".wfd-activity-panel select[id$='_ProfileId']").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await ApplyAsync(scene);
            await CloseDrawerAsync(scene);
        });

        await scene.StepAsync("react-3", async () =>
        {
            var search = scene.Page.Locator("#wfd-toolbox-search");
            await search.FillAsync(string.Empty);
            await scene.ClickAsync(scene.Page.Locator(".wfd-toolbox-category-title").Filter(new() { HasTextString = "AI Chat" }).First, pauseAfter: 1800);
            await scene.ClickAsync(scene.Page.Locator(".wfd-toolbox-category-title").Filter(new() { HasTextString = "AI Chat" }).First, pauseAfter: 400);
            await DropActivityAsync(scene, "Contact Center Event", 830, 250);
            var eventType = scene.Page.Locator(".wfd-activity-panel select[id$='_EventType']").First;
            await scene.SelectAsync(eventType, "AI call answered", 1500);
            await scene.SelectAsync(eventType, "AI conversation ended", 1500);
            await scene.SelectAsync(eventType, "AI handoff requested", 1500);
        });
    }
}

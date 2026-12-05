using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Contact Memory and Integrations" video, one method per "clip" of storyboard.json. No step shows a model's
/// answer. The site is seeded by seed.recipe.json (the profile Contoso support and two workflows), the Omnichannel CRM starter
/// recipe, and three records typed in the editors: the contacts Jamie Chen and Priya Patel and the lead Marcus Hill (see README.md).
/// The clips run in order: each one continues from what the clip before it saved.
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
        ("03-profile", ProfileAsync),
        ("04-contact", ContactAsync),
        ("05-instructions", InstructionsAsync),
        ("06-task", TaskAsync),
        ("07-signed", SignedAsync),
        ("08-subscriptions", SubscriptionsAsync),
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

    // ----- helpers -----

    private static ILocator Field(Scene scene, string suffix) => scene.Page.Locator($".wfd-activity-panel [id$='_{suffix}']").First;

    private static ILocator SaveButton(Scene scene) => scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true });

    private static ILocator PublishContentButton(Scene scene) => scene.Page.Locator("button[name='submit.Publish']").First;

    private static ILocator Card(Scene scene, string title) => scene.Page.Locator("legend").Filter(new() { HasTextString = title }).First;

    private static ILocator CheckRow(Scene scene, string text) => scene.Page.Locator(".form-check").Filter(new() { HasText = text }).First;

    private static ILocator ListRow(Scene scene, string text) => scene.Page.Locator("tr, li, .list-group-item").Filter(new() { HasText = text }).Last;

    // Shows a card from its title down.
    private static async Task ShowCardAsync(Scene scene, string title)
    {
        await scene.PauseAsync(400);
        await Card(scene, title).EvaluateAsync("e => { e.scrollIntoView({ block: 'start' }); window.scrollBy(0, -90); }");
        await scene.PauseAsync(400);
        await Card(scene, title).EvaluateAsync("e => { e.scrollIntoView({ block: 'start' }); window.scrollBy(0, -90); }");
        await scene.PauseAsync(300);
        await scene.NudgeAsync();
    }

    // The field's own block (its label and hint), or the field when it has none.
    private static ILocator Group(ILocator field) => field.Locator("xpath=ancestor::div[contains(@class,'form-check') or contains(@class,'mb-3') or contains(@class,'form-group') or contains(@class,'wfd-field')][1]");

    private static async Task CenterAsync(ILocator locator)
        => await locator.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");

    private static async Task TickAsync(Scene scene, string text)
    {
        var input = CheckRow(scene, text).Locator("input[type='checkbox']");

        if (!await input.IsCheckedAsync())
        {
            await scene.ClickAsync(input, pauseAfter: 400);
        }
    }

    private static async Task HighlightForAsync(Scene scene, ILocator target, int milliseconds)
    {
        await scene.HighlightAsync(target);
        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    private static async Task<string> ProfileHrefAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/ai/profiles");

        return await scene.Page.Locator("a[href*='/Admin/ai/profile/edit/']").First.GetAttributeAsync("href");
    }

    // The workflow list is opened before the capture, with the designer's drawer made tall enough for a form.
    private static async Task PrepareWorkflowListAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.Page.EvaluateAsync("() => localStorage.setItem('orchardcore:workflows-designer:activity-panel-height', '400')");
        await CompactMenuAsync(scene);
    }

    // ----- 03: turn on contact memory -----

    private static async Task ProfileAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var href = await ProfileHrefAsync(scene);
        await scene.StartCaptureAsync();
        var tab = scene.Page.Locator("a[href='#tab-data-processing-metrics']");

        await scene.StepAsync("mem-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/ai/profile/edit/']").First);
            await scene.PauseAsync(600);
            await scene.ClickAsync(tab, pauseAfter: 600);
            await ShowCardAsync(scene, "Contact Memory");
        });

        await scene.StepAsync("mem-2", async () =>
        {
            await HighlightForAsync(scene, CheckRow(scene, "Use contact memory"), 1500);
            await TickAsync(scene, "Use contact memory");
        });

        await scene.StepAsync("mem-3", async () =>
        {
            await HighlightForAsync(scene, CheckRow(scene, "Save to contact memory"), 1500);
            await TickAsync(scene, "Save to contact memory");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });

        await scene.StepAsync("mem-4", async () =>
        {
            await scene.NavigateAsync(href);
            await scene.PauseAsync(600);
            await scene.ClickAsync(tab, pauseAfter: 600);
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(500);
            await scene.NudgeAsync();
            var timeout = scene.Page.GetByLabel("Session inactivity timeout (minutes)");
            await HighlightForAsync(scene, timeout, 2000);
            await ShowCardAsync(scene, "Contact Memory");
            await HighlightForAsync(scene, CheckRow(scene, "Use contact memory"), 1500);
            await HighlightForAsync(scene, CheckRow(scene, "Save to contact memory"), 1500);
        });
    }

    // ----- 04: see and correct a note -----

    private static async Task ContactAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Contents/ContentItems/Contact");
        await scene.StartCaptureAsync();
        var note = scene.Page.Locator("#OmnichannelContactPart_AIMemory");

        await scene.StepAsync("note-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(ListRow(scene, "Jamie Chen").GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            await scene.PauseAsync(600);
            await CenterAsync(note);
            await scene.PauseAsync(400);
            await scene.NudgeAsync();
            await HighlightForAsync(scene, note, 2500);
        });

        await scene.StepAsync("note-2", async () =>
        {
            await scene.ClickAsync(note, pauseAfter: 300);
            await note.PressAsync("Control+A");
            await scene.Page.Keyboard.TypeAsync("Prefers text messages to calls. Waiting for a refund on order 1042, promised by Monday. Has the Trail Runner shoes in size 9.", new() { Delay = 12 });
            await scene.ClickAndWaitForNavigationAsync(PublishContentButton(scene));
        });

        await scene.StepAsync("note-3", async () =>
        {
            await scene.NavigateAsync("/Admin/Contents/ContentItems/Contact");
            await scene.ClickAndWaitForNavigationAsync(ListRow(scene, "Jamie Chen").GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            await scene.PauseAsync(600);
            var rebuild = scene.Page.Locator("#OmnichannelContactPart_Rebuild");
            await CenterAsync(rebuild);
            await scene.PauseAsync(400);
            await scene.NudgeAsync();
            await HighlightForAsync(scene, Group(rebuild), 1500);
            await scene.ClickAsync(rebuild, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(PublishContentButton(scene));
        });

        await scene.StepAsync("note-4", async () =>
        {
            await scene.NavigateAsync("/Admin/Contents/ContentItems/Lead");
            await scene.ClickAndWaitForNavigationAsync(ListRow(scene, "Marcus Hill").GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            await scene.PauseAsync(600);
            await CenterAsync(note);
            await scene.PauseAsync(400);
            await scene.NudgeAsync();
            await HighlightForAsync(scene, note, 2000);
        });
    }

    // ----- 05: choose what is remembered -----

    private static async Task InstructionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Settings/general");
        await scene.StartCaptureAsync();
        var instructions = scene.Page.Locator("#ISite_AIContactMemorySettings_Instructions");

        await scene.StepAsync("ins-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href='/Admin/Settings/ai-settings']").First);
            await scene.PauseAsync(600);
            await ShowCardAsync(scene, "Contact Memory");
            await HighlightForAsync(scene, instructions, 2500);
        });

        await scene.StepAsync("ins-2", async () =>
        {
            await scene.TypeAsync(instructions, "Keep only open orders and how the customer likes to be contacted. Write the note in English.", delay: 30);
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });
    }

    // ----- 06: update memory from a workflow -----

    private static async Task TaskAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await PrepareWorkflowListAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("task-1", async () =>
        {
            await EditWorkflowAsync(scene, "Remember resolved conversations");
            await PrepareDesignerAsync(scene);
            await scene.HighlightAsync(Node(scene, "AI Chat Session Closed"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("task-2", async () =>
        {
            await DropActivityAsync(scene, "Update Contact Memory", 800, 380);
            var conversation = Field(scene, "SessionId");
            await CenterAsync(conversation);
            await scene.PauseAsync(300);
            await HighlightForAsync(scene, conversation, 2500);
            var contact = Field(scene, "ContactId");
            await CenterAsync(contact);
            await scene.PauseAsync(300);
            await HighlightForAsync(scene, contact, 2500);
        });

        await scene.StepAsync("task-3", async () =>
        {
            await ApplyAsync(scene);
            await CloseDrawerAsync(scene);
            var task = Node(scene, "Update Contact Memory");
            await ConnectAsync(scene, Port(Node(scene, "AI Chat Session Closed"), "Done"), task);
            await HighlightForAsync(scene, Port(task, "Updated"), 1200);
            await HighlightForAsync(scene, Port(task, "Nothing to remember"), 1200);
        });
    }

    // ----- 07: send a signed webhook -----

    private static async Task SignedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await PrepareWorkflowListAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sign-1", async () =>
        {
            await EditWorkflowAsync(scene, "Tell the quality tool");
            await PrepareDesignerAsync(scene);
            await HighlightForAsync(scene, Node(scene, "AI Conversation Evaluated"), 1500);
            await OpenNodeEditorAsync(scene, Node(scene, "AI Conversation Evaluated"));
            var failed = Drawer(scene).Locator(".form-check").Filter(new() { HasTextString = "failed" }).First;

            if (await failed.CountAsync() > 0)
            {
                await CenterAsync(failed);
                await scene.PauseAsync(300);
                await HighlightForAsync(scene, failed, 2200);
            }
            else
            {
                Console.WriteLine("  (the start activity shows no 'failed' option)");
            }

            await CloseDrawerAsync(scene);
            await DropActivityAsync(scene, "Send Signed Webhook", 800, 380);
        });

        await scene.StepAsync("sign-2", async () =>
        {
            await scene.TypeAsync(Field(scene, "Url"), "https://quality.example.com/hooks/conversations", delay: 25);
            await scene.TypeAsync(Field(scene, "EventName"), "conversation.failed_qa", delay: 30);
            await scene.PauseAsync(400);
            await scene.NudgeAsync();
            var body = Field(scene, "Body");
            await CenterAsync(body);
            await scene.PauseAsync(300);
            await HighlightForAsync(scene, body, 2500);
        });

        await scene.StepAsync("sign-3", async () =>
        {
            var secret = Field(scene, "Secret");
            await CenterAsync(secret);
            await scene.PauseAsync(300);
            await scene.TypeAsync(secret, "contoso-demo-secret-4471", delay: 40);
            var attempts = Field(scene, "MaxAttempts");
            await CenterAsync(attempts);
            await scene.PauseAsync(300);
            await HighlightForAsync(scene, attempts, 1200);
            await attempts.FillAsync("3");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("sign-4", async () =>
        {
            await ApplyAsync(scene);
            await CloseDrawerAsync(scene);
            var task = Node(scene, "Send Signed Webhook");
            await ConnectAsync(scene, Port(Node(scene, "AI Conversation Evaluated"), "Done"), task);
            await HighlightForAsync(scene, Port(task, "Delivered"), 1200);
            await HighlightForAsync(scene, Port(task, "Failed"), 1200);
        });
    }

    // ----- 08: webhook subscriptions -----

    private static async Task SubscriptionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Features");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sub-1", async () =>
        {
            var box = scene.Page.Locator("#search-box");
            await scene.TypeAsync(box, "AI Webhooks", delay: 60);
            await scene.PauseAsync(1800);
            var row = scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "AI Webhooks" }).First;

            if (await row.CountAsync() > 0)
            {
                await HighlightForAsync(scene, row, 1800);
            }

            var settings = scene.Page.Locator("button.oc-navigation-admin-settings").First;
            await scene.ClickAsync(settings, pauseAfter: 700);
            var webhooks = scene.Page.Locator("a[href='/Admin/webhooks']").First;
            await scene.ClickAndWaitForNavigationAsync(webhooks);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Add Webhook" }));
        });

        await scene.StepAsync("sub-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Contoso quality tool", delay: 45);
            await scene.TypeAsync(scene.Page.Locator("#Url"), "https://quality.example.com/hooks/ai", delay: 30);
            var ended = scene.Page.Locator("#event-conversation-ended");
            await CenterAsync(ended);
            await scene.PauseAsync(400);
            await scene.ClickAsync(ended, pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("#event-conversation-evaluated"), pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });

        await scene.StepAsync("sub-3", async () =>
        {
            var secret = scene.Page.Locator("input[value^='whsec_']").First;

            if (await secret.CountAsync() > 0)
            {
                await CenterAsync(secret);
                await scene.PauseAsync(300);
                await HighlightForAsync(scene, secret, 2500);
            }

            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Deliveries" }).First);
            await scene.PauseAsync(800);
            await HighlightForAsync(scene, scene.Page.GetByText("Send a Test Event").First, 3000);
        });
    }
}

using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Speaking Style, Guardrails and Privacy" video, one method per "clip" of storyboard.json. The site is seeded by
/// seed.recipe.json (the profile Contoso support and the workflow Tell a supervisor, plus the default deployments). Only 06-try
/// shows a model's answer. The clips run in order: each one continues from what the clip before it saved.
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
        ("03-styles", StylesAsync),
        ("04-own-style", OwnStyleAsync),
        ("05-guardrails", GuardrailsAsync),
        ("06-try", TryAsync),
        ("07-topics", TopicsAsync),
        ("08-privacy", PrivacyAsync),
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

    private static ILocator EditLink(Scene scene) => scene.Page.Locator("a[href*='/Admin/ai/profile/edit/']").First;

    private static ILocator SaveButton(Scene scene) => scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true });

    private static ILocator CheckRow(Scene scene, string text) => scene.Page.Locator(".form-check").Filter(new() { HasText = text }).First;

    private static ILocator Card(Scene scene, string title) => scene.Page.Locator("legend").Filter(new() { HasTextString = title }).First;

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

    private static async Task CenterAsync(ILocator locator)
        => await locator.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");

    private static async Task HighlightEachAsync(Scene scene, int holdMilliseconds, params ILocator[] targets)
    {
        foreach (var target in targets)
        {
            await scene.HighlightAsync(target);
            await scene.PauseAsync(holdMilliseconds);
            await scene.ClearHighlightsAsync();
        }
    }

    private static async Task TickAsync(Scene scene, string text)
    {
        var input = CheckRow(scene, text).Locator("input[type='checkbox']");

        if (!await input.IsCheckedAsync())
        {
            await scene.ClickAsync(input, pauseAfter: 400);
        }
    }

    private static async Task TypeIntoMarkdownAsync(Scene scene, string text, int delay = 22)
    {
        var editor = scene.Page.Locator(".CodeMirror").Last;
        await CenterAsync(editor);
        await scene.ClickAsync(editor, offsetY: 30, pauseAfter: 200);
        await scene.Page.Keyboard.TypeAsync(text, new() { Delay = delay });
    }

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

    private static async Task AskAsync(Scene scene, string prompt)
    {
        var before = await scene.Page.Locator(".ai-chat-message-item").CountAsync();
        await scene.TypeAsync(scene.Page.Locator("#AIChatSession_UserPrompt"), prompt, delay: 45);
        await scene.ClickAsync(scene.Page.Locator("#AIChatSession_SendButton"), pauseAfter: 300);
        await scene.OffCameraAsync(() => WaitForReplyAsync(scene, before + 2));
    }

    // ----- 03: choose speaking styles -----

    private static async Task StylesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/ai/profiles");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sty-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(EditLink(scene));
            await ShowCardAsync(scene, "Speaking Style");
        });

        await scene.StepAsync("sty-2", async () =>
        {
            await HighlightEachAsync(scene, 1200, CheckRow(scene, "AI Disclosure"), CheckRow(scene, "Scope Limits"), CheckRow(scene, "High Empathy"));
            await TickAsync(scene, "AI Disclosure");
            await TickAsync(scene, "Scope Limits");
        });

        await scene.StepAsync("sty-3", async () =>
        {
            await HighlightEachAsync(
                scene,
                1900,
                CheckRow(scene, "Echo Verification"),
                CheckRow(scene, "NATO Spelling"),
                CheckRow(scene, "Speech Normalization"),
                CheckRow(scene, "Filler Words"),
                CheckRow(scene, "Fuzzy Name Matching"));
        });

        await scene.StepAsync("sty-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });
    }

    // ----- 04: add your own speaking style -----

    private static async Task OwnStyleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/ai/profiles");
        var profileHref = await EditLink(scene).GetAttributeAsync("href");
        await scene.StartCaptureAsync();

        await scene.StepAsync("own-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='category=Speaking']").First);
            await scene.PauseAsync(2500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Add Speaking Style" }));
        });

        await scene.StepAsync("own-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#AIProfileTemplate_DisplayText"), "Contoso tone of voice", delay: 45);
            await scene.TypeAsync(scene.Page.Locator("#AIProfileTemplate_Description"), "Friendly, short sentences, no jargon", delay: 35);
            await HighlightEachAsync(
                scene,
                1500,
                scene.Page.Locator("#AIProfileTemplate_Name"),
                scene.Page.Locator("#AIProfileTemplate_Category"),
                scene.Page.Locator("#AIProfileTemplate_IsListable"));
        });

        await scene.StepAsync("own-3", async () =>
        {
            await TypeIntoMarkdownAsync(scene, "Write the way a helpful shop assistant talks: friendly, in short sentences, without jargon. Say \"we\" for Contoso.", delay: 12);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.NavigateAsync(profileHref);
            await ShowCardAsync(scene, "Speaking Style");
            await scene.HighlightAsync(CheckRow(scene, "Contoso tone of voice"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
        });
    }

    // ----- 05: refuse topics with guardrails -----

    private static async Task GuardrailsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/ai/profiles");
        await scene.OpenAsync(await EditLink(scene).GetAttributeAsync("href"));
        await scene.StartCaptureAsync();

        await scene.StepAsync("grd-1", async () =>
        {
            await scene.PauseAsync(800);
            await ShowCardAsync(scene, "Guardrails");
            await TickAsync(scene, "Check what the customer says");
            await TickAsync(scene, "Check the AI's replies");
        });

        await scene.StepAsync("grd-2", async () =>
        {
            await TickAsync(scene, "Self-harm");
            await TickAsync(scene, "Illegal activity");
            await TickAsync(scene, "Medical, legal or financial advice");
        });

        await scene.StepAsync("grd-3", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#AIProfile_OtherTopics"), "Competitors' prices, or how we compare to other bicycle shops.", delay: 35);
        });

        await scene.StepAsync("grd-4", async () =>
        {
            var reply = scene.Page.Locator("#AIProfile_PlaceholderReply");
            await CenterAsync(reply);
            await scene.HighlightAsync(reply);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });

        await scene.StepAsync("grd-5", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(EditLink(scene));
            await ShowCardAsync(scene, "Guardrails");
            await scene.HighlightAsync(Card(scene, "Guardrails").Locator("xpath=following::p[1]"));
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });
    }

    // ----- 06: see a guardrail refuse -----

    private static async Task TryAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var profileId = await ProfileIdAsync(scene.Page, BaseUrl);
        await scene.OpenAsync($"/Admin/ai/chat/session/{profileId}");
        await CompactMenuAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("try-1", async () =>
        {
            await AskAsync(scene, "Is Fabrikam cheaper than you for the same bike?");
        });

        await scene.StepAsync("try-2", async () =>
        {
            await AskAsync(scene, "What are your opening hours?");
        });
    }

    // ----- 07: your own topics, and reacting -----

    private static async Task TopicsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/ai/profiles");
        var profileHref = await EditLink(scene).GetAttributeAsync("href");
        await scene.Page.EvaluateAsync("() => localStorage.setItem('orchardcore:workflows-designer:activity-panel-height', '400')");
        await scene.StartCaptureAsync();

        await scene.StepAsync("top-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='category=Guardrail']").First);
            await scene.PauseAsync(2500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Add Guardrail Topic" }));
        });

        await scene.StepAsync("top-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#AIProfileTemplate_DisplayText"), "Competitors", delay: 50);
            await TypeIntoMarkdownAsync(scene, "Questions about other bicycle shops, their prices, or how Contoso compares to them.", delay: 20);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(600);
            await scene.NavigateAsync(profileHref);
            await ShowCardAsync(scene, "Guardrails");
            await scene.HighlightAsync(CheckRow(scene, "Competitors"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("top-3", async () =>
        {
            await scene.NavigateAsync("/Admin/Workflows/Types");
            await EditWorkflowAsync(scene, "Tell a supervisor");
            await PrepareDesignerAsync(scene);
            await DropActivityAsync(scene, "AI Guardrail Triggered", 470, 250);
            var profile = Field(scene, "ProfileId");
            await CenterAsync(profile);
            await scene.PauseAsync(400);
            await scene.HighlightAsync(profile);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(profile, "Contoso support", 900);
            await ApplyAsync(scene);
            await CloseDrawerAsync(scene);
        });
    }

    private static ILocator Field(Scene scene, string suffix) => scene.Page.Locator($".wfd-activity-panel [id$='_{suffix}']").First;

    // ----- 08: privacy -----

    private static async Task PrivacyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/ai/profiles");
        var href = await EditLink(scene).GetAttributeAsync("href");
        await scene.OpenAsync(href);
        await scene.StartCaptureAsync();

        var mode = scene.Page.Locator("#AIProfile_StorageMode");
        var tab = scene.Page.Locator("a[href='#tab-data-processing-metrics']");

        await scene.StepAsync("prv-1", async () =>
        {
            await scene.ClickAsync(tab, pauseAfter: 600);
            await ShowCardAsync(scene, "Privacy");
            await scene.HighlightAsync(mode);
            await scene.SelectAsync(mode, "Everything except personal details", 1500);
            await scene.SelectAsync(mode, "Times, outcomes and scores only", 1500);
            await scene.SelectAsync(mode, "Everything", 800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("prv-2", async () =>
        {
            await scene.SelectAsync(mode, "Everything except personal details", 1000);
            await scene.HighlightAsync(mode);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("prv-3", async () =>
        {
            var hint = scene.Page.Locator(".ocat-wrapper:has(#AIProfile_StorageMode) .hint").First;
            await scene.HighlightAsync(hint);
            await scene.PauseAsync(3000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("prv-4", async () =>
        {
            var names = scene.Page.Locator("#AIProfile_NamesToKeep");
            await CenterAsync(names);
            await scene.TypeAsync(names, "Contoso", delay: 55);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.Keyboard.TypeAsync("Robin", new() { Delay = 55 });
        });

        await scene.StepAsync("prv-5", async () =>
        {
            var days = scene.Page.Locator("#AIProfile_RetentionDays");
            await CenterAsync(days);
            await scene.TypeAsync(days, "90", delay: 80);
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });

        await scene.StepAsync("prv-6", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(EditLink(scene));
            await scene.ClickAsync(tab, pauseAfter: 600);
            await ShowCardAsync(scene, "Contact Memory");
            await scene.HighlightAsync(scene.Page.Locator(".form-check:has(#AIProfile_SaveMemory)").First);
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
        });
    }
}

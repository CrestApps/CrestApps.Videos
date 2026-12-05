using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Supervise Live AI Calls video, one method per "clip" of storyboard.json. The site is
/// seeded outside the capture (a queue, an entitlement for admin, the Supervisor role and the Contoso supervisor assistant: see README.md).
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
        ("03-panel", PanelAsync),
        ("07-assistant", AssistantAsync),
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

    // ----- Helpers -----

    // Visits pages before the capture starts, so their first (slow) load is not in the video.
    private static async Task WarmAsync(Scene scene, params string[] paths)
    {
        foreach (var path in paths)
        {
            await scene.OpenAsync(path);
        }
    }

    // Clicks a button that submits a form or a link that loads a page; the wait for the next page is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 90000 }), 200);
        await scene.PauseAsync(400);
    }

    private static ILocator Nav(Scene scene) => scene.Page.Locator("#left-nav");

    private static ILocator Exactly(ILocator scope, string selector, string text) => scope.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    // Opens the groups of the admin menu on the way, then clicks the link.
    private static async Task ClickMenuAsync(Scene scene, string[] groups, string linkText)
    {
        var nav = Nav(scene);

        foreach (var group in groups)
        {
            var button = Exactly(nav, "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 250);
            }
        }

        await SubmitAsync(scene, Exactly(nav, "a", linkText));
        await scene.PauseAsync(400);
    }

    private static async Task ScrollToAsync(Scene scene, ILocator locator, double offset = 160)
    {
        await scene.MoveToAsync(640, 420);

        for (var pass = 0; pass < 3; pass++)
        {
            var top = await locator.EvaluateAsync<double>("e => e.getBoundingClientRect().top");
            var delta = top - offset;

            if (Math.Abs(delta) < 30)
            {
                return;
            }

            await scene.ScrollAsync(0, delta, (int)Math.Clamp(Math.Abs(delta) / 90, 8, 70));
        }
    }

    private static ILocator ItemRow(Scene scene, string text) => scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = text }).First;

    // A row whose title link is exactly the text (so "Contoso support assistant" is not its version copy).
    private static ILocator ExactRow(Scene scene, string title) => scene.Page.Locator(".list-group-item").Filter(new() { Has = scene.Page.Locator("a, h5, h6, span").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }) }).First;

    private static ILocator EditLink(ILocator row) => row.Locator("a").Filter(new() { HasTextString = "Edit" }).First;

    private static async Task OpenRowMenuAsync(Scene scene, ILocator row)
    {
        await scene.ClickAsync(row.Locator("button.dropdown-toggle").First, pauseAfter: 500);
    }

    private static ILocator MenuItem(ILocator row, string text) => row.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id);

    private static ILocator Hint(Scene scene, string text) => scene.Page.GetByText(text).First;

    private static ILocator CardOf(Scene scene, string title) => scene.Page.Locator("main .card").Filter(new() { Has = scene.Page.Locator(".card-header, .card-title, h2, h3, h4, h5, legend").Filter(new() { HasTextString = title }) }).First;

    private static async Task FillAsync(Scene scene, string id, string text, int delay = 40)
    {
        var field = Field(scene, id);
        await scene.TypeAsync(field, text, delay);
        await scene.PauseAsync(250);
    }

    private static async Task HighlightForAsync(Scene scene, ILocator locator, int ms, string? caption = null)
    {
        await scene.HighlightAsync(locator, caption);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    // ----- helpers for the forms -----

    private static async Task PickProfileAsync(Scene scene, string selectId, string profile)
    {
        await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle[data-id='" + selectId + "']"), pauseAfter: 700);
        await scene.ClickAsync(scene.Page.Locator(".bootstrap-select .dropdown-menu.show li a").Filter(new() { HasTextString = profile }).First, pauseAfter: 500);
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(400);
    }

    private static ILocator LabelOf(Scene scene, string id) => scene.Page.Locator("label[for='" + id + "']").First;

    // The hint under a field: the first small text element that carries the text.
    private static ILocator HintOf(Scene scene, string text) => scene.Page.Locator("main .form-text, main .hint, main small, main .text-muted").Filter(new() { HasTextString = text }).First;

    private static async Task SaveAsync(Scene scene)
    {
        await SubmitAsync(scene, scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
        await scene.PauseAsync(900);
    }

    // ----- 03-panel -----

    private static ILocator Panel(Scene scene) => scene.Page.Locator("[data-cc-ai-calls-panel]").First;

    private static async Task PanelAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/contact-center/dashboard");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pan-1", async () =>
        {
            await ClickMenuAsync(scene, ["Interaction Center"], "Live Dashboard");
            await scene.PauseAsync(1500);
            await ScrollToAsync(scene, Panel(scene).Locator(".cc-panel__header").First, 140);
            await HighlightForAsync(scene, Panel(scene).Locator(".cc-panel__header").First, 1800);
        });

        await scene.StepAsync("pan-2", async () =>
        {
            foreach (var header in await Panel(scene).Locator("th").AllAsync())
            {
                if (!await header.IsVisibleAsync() || (await header.InnerTextAsync()).Trim().Length == 0)
                {
                    continue;
                }

                await HighlightForAsync(scene, header, 1200);
            }
        });

        await scene.StepAsync("pan-3", async () =>
        {
            await HighlightForAsync(scene, Panel(scene).Locator("[data-cc-ai-calls-empty]").First, 4000);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 07-assistant -----

    private static ILocator ToolSearch(Scene scene) => scene.Page.Locator("input.tool-search-input:visible").First;

    private static ILocator ToolGroup(Scene scene, string group) => scene.Page.Locator(".tool-group[data-group-name='" + group + "']").First;

    private static ILocator ToolItem(Scene scene, string tool) => scene.Page.Locator(".tool-item[data-tool-name='" + tool + "']").First;

    private static ILocator ToolBox(Scene scene, string tool) => ToolItem(scene, tool).Locator("input").First;

    private static async Task AskAsync(Scene scene, string question)
    {
        await scene.TypeAsync(scene.Page.Locator("#AIChatSession_UserPrompt"), question, delay: 14);
        await scene.ClickAsync(scene.Page.Locator("#AIChatSession_SendButton"), pauseAfter: 400);
    }

    // Waits off camera until the answer has finished: the page text stays the same for five seconds.
    private static async Task WaitAnswerAsync(Scene scene, int answers)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.WaitForFunctionAsync("(n) => document.querySelectorAll('.ai-chat-message-heading-assistant').length >= n", answers, new() { Timeout = 180_000 });
            var last = -1;

            for (var i = 0; i < 60; i++)
            {
                await Task.Delay(5000);
                var length = await scene.Page.EvaluateAsync<int>("() => document.body.innerText.length");

                if (length == last)
                {
                    break;
                }

                last = length;
            }
        });
        await scene.PauseAsync(1500);
    }

    private static async Task AssistantAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/profiles");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ast-1", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Profiles");
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Contoso supervisor assistant")));
            await scene.ClickAsync(scene.Page.Locator("a[href='#tab-capabilities']"), pauseAfter: 900);
            await ScrollToAsync(scene, ToolSearch(scene), 220);
            await HighlightForAsync(scene, ToolSearch(scene), 1200);
            await scene.TypeAsync(ToolSearch(scene), "live AI voice", 70);
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("ast-2", async () =>
        {
            await HighlightForAsync(scene, ToolItem(scene, "List Live AI Voice Calls"), 3600);
            await HighlightForAsync(scene, ToolItem(scene, "Get Live AI Voice Call Transcript"), 3600);
            await HighlightForAsync(scene, ToolItem(scene, "Send Note to Live AI Voice Call"), 4400);
        });

        await scene.StepAsync("ast-3", async () =>
        {
            await scene.ClickAsync(ToolBox(scene, "List Live AI Voice Calls"), pauseAfter: 500);
            await scene.ClickAsync(ToolBox(scene, "Get Live AI Voice Call Transcript"), pauseAfter: 500);
            await scene.ClickAsync(ToolBox(scene, "Send Note to Live AI Voice Call"), pauseAfter: 700);
            await SaveAsync(scene);

            var row = ItemRow(scene, "Contoso supervisor assistant");
            await OpenRowMenuAsync(scene, row);
            await SubmitAsync(scene, row.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = new Regex("^\\s*New chat\\s*$", RegexOptions.IgnoreCase) }).First);
            await AskAsync(scene, "Which calls is the AI on right now?");
            await WaitAnswerAsync(scene, 1);
        });

        await scene.StepAsync("ast-4", async () =>
        {
            await scene.PauseAsync(4000);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 08-permissions -----

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Roles/Index");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("who-1", async () =>
        {
            await ClickMenuAsync(scene, ["Access Control"], "Roles");
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Supervisor")));
            await scene.TypeAsync(Field(scene, "search-box"), "Monitor the Contact Center", delay: 60);
            await scene.PauseAsync(900);
            await HighlightForAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Monitor the Contact Center in real time" }).First, 4200);
        });

        await scene.StepAsync("who-2", async () =>
        {
            var search = Field(scene, "search-box");
            await search.FillAsync(string.Empty);
            await scene.TypeAsync(search, "Take over", delay: 70);
            await scene.PauseAsync(900);
            await HighlightForAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Take over, end, transfer and record live Contact Center calls" }).First, 4600);
        });

        await scene.ClearHighlightsAsync();
    }
}

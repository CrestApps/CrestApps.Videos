using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the AI at a glance video, one method per "clip" of storyboard.json. The site is seeded outside the capture
/// (three profiles, a persona, a tool instance, an MCP connection, default deployments: see README.md).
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
        ("03-connections", ConnectionsAsync),
        ("04-profiles", ProfilesAsync),
        ("05-chat", ChatAsync),
        ("06-knowledge", KnowledgeAsync),
        ("07-settings", SettingsAsync),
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

    // Clicks a button that submits a form; the wait for the next page is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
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

    private static ILocator EditLink(ILocator row) => row.Locator("a").Filter(new() { HasTextString = "Edit" }).First;

    private static ILocator Modal(Scene scene) => scene.Page.Locator(".modal.show");

    // ----- Clips -----

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator MainButton(Scene scene, string text) => scene.Page.Locator("main button, main a.btn").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static async Task HoldAsync(Scene scene, ILocator target, int ms = 1800)
    {
        await scene.HighlightAsync(target);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    private static async Task ConnectionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/provider/connections", "/Admin/ai/deployments");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("conn-1", async () =>
        {
            await scene.PauseAsync(400);
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Provider Connections");
            await HoldAsync(scene, Row(scene, "Azure"), 1800);
            await scene.ClickAsync(MainButton(scene, "Add Connection"), pauseAfter: 1500);
            await scene.HighlightAsync(Modal(scene).Locator(".modal-body").First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Modal(scene).Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Cancel\\s*$") }).First, pauseAfter: 600);
        });

        await scene.StepAsync("conn-2", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Deployments");
            await scene.HighlightAsync(Row(scene, "gpt-4.1-mini"));
            await scene.HighlightAsync(Row(scene, "text-embedding-3-small"));
            await scene.PauseAsync(3000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("conn-3", async () =>
        {
            await HoldAsync(scene, MainButton(scene, "Add Deployment"), 3000);
        });
    }

    private static async Task ProfilesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/profiles");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("prof-1", async () =>
        {
            await scene.PauseAsync(400);
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Profiles");
            await scene.HighlightAsync(Row(scene, "Support assistant"));
            await scene.HighlightAsync(Row(scene, "Summarize a ticket"));
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("prof-2", async () =>
        {
            await scene.ClickAsync(MainButton(scene, "Add Profile"), pauseAfter: 1500);
            var start = Modal(scene).Locator(".card").First;
            await HoldAsync(scene, start, 1800);
            var blank = Modal(scene).Locator(".card").Filter(new() { HasTextString = "Blank profile" }).First;
            await blank.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(blank);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("prof-3", async () =>
        {
            await scene.ClearHighlightsAsync();
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(800);
            await scene.HighlightAsync(Nav(scene).Locator("a[href$='/Admin/ai/templates']").First);
            await scene.HighlightAsync(Nav(scene).Locator("a[href$='/Admin/ai/personas']").First);
            await scene.PauseAsync(3500);
            await scene.ClearHighlightsAsync();
        });
    }

    private static async Task ChatAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/profiles", "/Admin/ai/chat-interactions");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("chat-1", async () =>
        {
            await scene.PauseAsync(400);
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Profiles");
            var row = Row(scene, "Support assistant");
            await scene.ClickAsync(row.Locator("button").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 700);
            await SubmitAsync(scene, row.Locator("a").Filter(new() { HasTextString = "New Chat" }).First);
            await scene.PauseAsync(800);
            await scene.TypeAsync(scene.Page.Locator("#AIChatSession_UserPrompt"), "What can you help me with?", 40);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator(".ai-chat-msg-role-assistant").First.WaitForAsync(new() { Timeout = 90000 });
                var last = string.Empty;
                for (var i = 0; i < 40; i++)
                {
                    await Task.Delay(1500);
                    var now = await scene.Page.Locator(".ai-chat-messages").First.InnerTextAsync();
                    if (now == last && now.Length > 20) { break; }
                    last = now;
                }
            }, 200);
            await scene.PauseAsync(4000);
        });

        await scene.StepAsync("chat-2", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Chat Interactions");
            await SubmitAsync(scene, MainButton(scene, "New Chat"));
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("chat-3", async () =>
        {
            await scene.PauseAsync(3500);
        });
    }

    private static async Task KnowledgeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/data-sources", "/Admin/ai/tool-instances", "/Admin/ai/mcp/connections");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("know-1", async () =>
        {
            await scene.PauseAsync(400);
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Data Sources");
            await HoldAsync(scene, MainButton(scene, "Add Data Source"), 3500);
        });

        await scene.StepAsync("know-2", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Tool Instances");
            await HoldAsync(scene, Row(scene, "Order Lookup API"), 1500);
            await HoldAsync(scene, MainButton(scene, "Add Tool Instance"), 1800);
        });

        await scene.StepAsync("know-3", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence", "Model Context Protocol"], "MCP Hosts");
            await HoldAsync(scene, Row(scene, "Contoso tools"), 3500);
        });
    }

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Settings/ai-settings");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await scene.PauseAsync(400);
            await ClickMenuAsync(scene, ["Settings"], "Artificial Intelligence");
            await scene.PauseAsync(1500);
            await scene.ScrollAsync(0, 200, 40);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("set-2", async () =>
        {
            var card = scene.Page.Locator("main .card, main fieldset").Filter(new() { HasTextString = "Default chat deployment" }).First;
            await ScrollToAsync(scene, card, 140);
            await HoldAsync(scene, scene.Page.GetByText("Default chat deployment").First, 3500);
        });

        await scene.StepAsync("set-3", async () =>
        {
            await scene.ScrollAsync(0, 700, 60);
            await scene.PauseAsync(3000);
        });
    }
}

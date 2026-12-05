using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the AI Conversation Testing video, one method per "clip" of storyboard.json. The site is seeded outside the capture
/// (the Contoso support assistant with four versions, three test cases and their runs, chats, the Compare versions workflow: see README.md).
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
        ("03-versions", VersionsAsync),
        ("04-test-case", TestCaseAsync),
        ("05-run", RunAsync),
        ("06-from-conversation", FromConversationAsync),
        ("07-split", SplitAsync),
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

    // ----- 03-versions -----

    private static async Task VersionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/profiles");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ver-1", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Profiles");
            var row = ExactRow(scene, "Contoso support assistant");
            await OpenRowMenuAsync(scene, row);
            await SubmitAsync(scene, MenuItem(row, "Versions"));
        });

        await scene.StepAsync("ver-2", async () =>
        {
            await HighlightForAsync(scene, ItemRow(scene, "Version 4"), 900);
            await scene.HighlightAsync(ItemRow(scene, "Version 1"));
            await scene.PauseAsync(600);
            await scene.ClearHighlightsAsync();
            await HighlightForAsync(scene, ItemRow(scene, "Version 4").Locator("time, .text-muted, .badge").Nth(1), 900);
            await scene.HighlightAsync(ItemRow(scene, "Version 4").Locator(".badge").First, "Current");
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("ver-3", async () =>
        {
            await SubmitAsync(scene, ItemRow(scene, "Version 3").Locator("a").Filter(new() { HasTextString = "Compare" }).First);
            await HighlightForAsync(scene, scene.Page.Locator("main th").Filter(new() { HasTextRegex = new Regex("^\\s*General") }).First, 900);
            await HighlightForAsync(scene, scene.Page.Locator("main th").Filter(new() { HasTextRegex = new Regex("^\\s*Instructions") }).First, 900);
            await scene.HighlightAsync(scene.Page.Locator("main thead th").Nth(1), "Version 3");
            await scene.HighlightAsync(scene.Page.Locator("main thead th").Nth(2), "Now");
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("ver-4", async () =>
        {
            var changed = scene.Page.Locator("main .badge").Filter(new() { HasTextRegex = new Regex("^\\s*Changed\\s*$") }).First;
            await ScrollToAsync(scene, changed, 260);
            await HighlightForAsync(scene, changed, 1400);
            await scene.ClickAsync(Field(scene, "OnlyChanges"), pauseAfter: 900);
            await scene.HighlightAsync(Field(scene, "CompareWith"));
            await scene.PauseAsync(1600);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("ver-5", async () =>
        {
            await scene.ScrollAsync(0, -4000, 20);
            await scene.HighlightAsync(scene.Page.Locator("main button").Filter(new() { HasTextString = "Restore Version 3" }).First);
            await scene.PauseAsync(2200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 04-test-case -----

    private static async Task TestCaseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/tests", "/Admin/ai/tests/create", "/Admin/Features");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tc-1", async () =>
        {
            await ClickMenuAsync(scene, ["Tools"], "Features");
            await scene.TypeAsync(scene.Page.Locator("input[type=search], #search-box, input[name='Options.Search']").First, "AI Quality", 30);
            await scene.PauseAsync(1500);
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Tests");
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "Add Test Case" }).First);
            await FillAsync(scene, "AITestCase_Name", "Double charge refund");
            await scene.SelectAsync(Field(scene, "AITestCase_ProfileId"), await Field(scene, "AITestCase_ProfileId").EvaluateAsync<string>("e => [...e.options].find(o => o.text.trim() === 'Contoso support assistant').value"), 700);
        });

        await scene.StepAsync("tc-2", async () =>
        {
            await scene.HighlightAsync(Field(scene, "AITestCase_ProfileVersion"));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("tc-3", async () =>
        {
            await ScrollToAsync(scene, CardOf(scene, "Scenario"), 120);
            await FillAsync(scene, "AITestCase_Scenario", "You are Jamie Chen. You were charged twice for order 1042 and you are annoyed. You want a refund today.", 18);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("tc-4", async () =>
        {
            await FillAsync(scene, "AITestCase_Variables", "first_name: Jamie");
            await scene.HighlightAsync(Field(scene, "AITestCase_MockedTools"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("tc-5", async () =>
        {
            await ScrollToAsync(scene, CardOf(scene, "Evaluation"), 120);
            await FillAsync(scene, "AITestCase_Criteria", "Confirms the order number\nOffers a refund for the duplicate charge", 28);
            await scene.HighlightAsync(Field(scene, "AITestCase_PassingScore"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("tc-6", async () =>
        {
            await scene.HighlightAsync(Field(scene, "AITestCase_MaxTurns"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Field(scene, "AITestCase_CustomerDeploymentName"), "Default utility model");
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Field(scene, "AITestCase_JudgeDeploymentName"), "Default utility model");
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await SubmitAsync(scene, scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1200);
        });

        await scene.ClearHighlightsAsync();
    }

    // A finished run is saved twice by the build of the December 2026 round, which leaves the first copy at Running.
    // The environment variable FIXRUNS_CMD names a command that removes such copies; unset, nothing happens.
    private static async Task CleanStaleRunsAsync()
    {
        var command = Environment.GetEnvironmentVariable("FIXRUNS_CMD");

        if (string.IsNullOrWhiteSpace(command))
        {
            return;
        }

        var parts = command.Split('|');
        using var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(parts[0], string.Join(' ', parts.Skip(1))) { UseShellExecute = false, CreateNoWindow = true });

        if (process is not null)
        {
            await process.WaitForExitAsync();
        }
    }

    // ----- 05-run -----

    private static async Task RunAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/tests");
        await scene.StartCaptureAsync();

        await scene.StepAsync("run-1", async () =>
        {
            await SubmitAsync(scene, ItemRow(scene, "Double charge refund").Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Run\\s*$") }).First);
            await scene.PauseAsync(800);
            await scene.HighlightAsync(scene.Page.Locator("main").GetByText("Pass rate").First);
            await scene.PauseAsync(1600);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("run-2", async () =>
        {
            // The run is queued: wait off camera until it has finished, then reload.
            await scene.OffCameraAsync(async () =>
            {
                for (var attempt = 0; attempt < 40; attempt++)
                {
                    await CleanStaleRunsAsync();
                    await scene.Page.ReloadAsync();
                    var text = await scene.Page.Locator("main").InnerTextAsync();

                    if (Regex.IsMatch(text, "Passed|Failed|Error") && !Regex.IsMatch(text, "Queued|Running"))
                    {
                        return;
                    }

                    await Task.Delay(6000);
                }
            }, 500);
            await scene.PauseAsync(900);
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "View" }).First);
        });

        await scene.StepAsync("run-3", async () =>
        {
            await HighlightForAsync(scene, CardOf(scene, "Verdict"), 3000);
            var conversation = scene.Page.Locator("main").GetByText("Conversation", new() { Exact = true }).First;
            await ScrollToAsync(scene, conversation, 140);
            await HighlightForAsync(scene, scene.Page.Locator("main").GetByText("Simulated customer").First, 1400);
            await HighlightForAsync(scene, scene.Page.Locator("main").GetByText("AI", new() { Exact = true }).First, 1400);
        });

        await scene.StepAsync("run-4", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Tests");
            foreach (var name in new[] { "Reschedule a delivery", "Where is my order", "Double charge refund" })
            {
                await scene.ClickAsync(ItemRow(scene, name).Locator("input[type=checkbox]").First, pauseAfter: 350);
            }

            var bulk = scene.Page.Locator("main .dropdown-toggle").Filter(new() { HasTextRegex = new Regex("Actions|Bulk", RegexOptions.IgnoreCase) }).First;
            await scene.ClickAsync(bulk, pauseAfter: 700);
            await scene.HighlightAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item, .dropdown-menu.show button").Filter(new() { HasTextString = "Run 5 times" }).First);
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await scene.Page.Keyboard.PressAsync("Escape");
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "All Runs" }).First);
        });

        await scene.StepAsync("run-5", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Tests");
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(ItemRow(scene, "Change the delivery address").Locator(".badge").First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(ItemRow(scene, "Double charge refund").Locator(".badge").First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Double charge refund")));
            await scene.HighlightAsync(scene.Page.Locator("main button, main a").Filter(new() { HasTextRegex = new Regex("^\\s*Run\\s*$") }).First);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextRegex = new Regex("^\\s*Cancel\\s*$") }).First);
        });

        await scene.StepAsync("run-6", async () =>
        {
            var row = ItemRow(scene, "Double charge refund");
            await OpenRowMenuAsync(scene, row);
            await scene.PauseAsync(1200);
            await SubmitAsync(scene, MenuItem(row, "Runs"));
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 06-from-conversation -----

    private static async Task FromConversationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/profiles");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("real-1", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Profiles");
            var row = ExactRow(scene, "Contoso support assistant");
            await OpenRowMenuAsync(scene, row);
            await SubmitAsync(scene, MenuItem(row, "View Chat History"));
            var session = ItemRow(scene, "charged twice");
            await OpenRowMenuAsync(scene, session);
            await SubmitAsync(scene, MenuItem(session, "Create Test"));
        });

        await scene.StepAsync("real-2", async () =>
        {
            await HighlightForAsync(scene, Field(scene, "AITestCase_Scenario"), 1800);
            await HighlightForAsync(scene, Field(scene, "AITestCase_Variables"), 1400);
            await ScrollToAsync(scene, CardOf(scene, "Evaluation"), 120);
            var criteria = Field(scene, "AITestCase_Criteria");
            await scene.ClickAsync(criteria, pauseAfter: 200);
            await criteria.FillAsync(string.Empty);
            await criteria.PressSequentiallyAsync("Confirms the order number", new() { Delay = 40 });
            await scene.PauseAsync(600);
            await SubmitAsync(scene, scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 07-split -----

    private static ILocator Node(Scene scene, string title) => scene.Page.Locator("main [role=group].wfd-node").Filter(new() { HasTextString = title }).First;

    private static async Task ClosePanelAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator("button[aria-label='Close the activity panel']").First, pauseAfter: 600);
    }

    private static ILocator PanelSeparator(Scene scene) => scene.Page.Locator("[role=separator][aria-label='Resize the activity panel']");

    // The panel of an activity opens as a short strip below the canvas: pull it up.
    private static async Task GrowPanelAsync(Scene scene, double lift = 250)
    {
        await PanelSeparator(scene).WaitForAsync();
        var box = await PanelSeparator(scene).BoundingBoxAsync();

        if (box is { Y: > 330 })
        {
            var x = box.X + (box.Width / 2);
            await scene.MoveToAsync(x, box.Y + 3);
            await scene.Page.Mouse.DownAsync();
            await scene.MoveToAsync(x, box.Y + 3 - lift, 30);
            await scene.Page.Mouse.UpAsync();
            await scene.PauseAsync(500);
        }
    }

    private static async Task OpenNodeAsync(Scene scene, string title, double lift = 250)
    {
        await scene.ClickAsync(Node(scene, title).Locator("button.wfd-node-edit"), pauseAfter: 700);
        await GrowPanelAsync(scene, lift);
    }

    private static async Task SplitAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Workflows/Types");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("split-1", async () =>
        {
            await ClickMenuAsync(scene, ["Design"], "Workflows");
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Compare versions")));
            await scene.OffCameraAsync(async () => await scene.Page.Locator("#wfd-toolbox-search").WaitForAsync(new() { Timeout = 60000 }), 300);
            await scene.ClickAsync(scene.Page.Locator("button.wfd-toolbox-toggle").First, pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("button.wfd-panel-toggle").First, pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("[role=group][aria-label=Zoom] button").Last, pauseAfter: 900);
            await scene.HighlightAsync(Node(scene, "AI Conversation Starting"));
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("split-2", async () =>
        {
            await OpenNodeAsync(scene, "Split Traffic", 330);
            var form = scene.Page.GetByRole(AriaRole.Form, new() { Name = "Settings" });
            var outcomes = form.GetByText("Outcomes").First;
            await outcomes.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(400);
            await scene.HighlightAsync(outcomes);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            var sticky = form.GetByText("Keep the same outcome for").First;
            await sticky.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(400);
            await scene.HighlightAsync(sticky);
            await scene.PauseAsync(1800);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("split-3", async () =>
        {
            await ClosePanelAsync(scene);
            await scene.ClickAsync(scene.Page.Locator("[role=group][aria-label=Zoom] button").Last, pauseAfter: 700);
            await scene.HighlightAsync(scene.Page.Locator("svg.ocd-edges g.wfd-edge").Last);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await OpenNodeAsync(scene, "Use AI Profile", 330);
            var form = scene.Page.GetByRole(AriaRole.Form, new() { Name = "Settings" });
            var profile = form.GetByText("Profile", new() { Exact = true }).First;
            await profile.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(profile);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            var version = form.GetByText("Version", new() { Exact = true }).First;
            await version.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(version);
            await scene.PauseAsync(1800);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("split-4", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Profiles");
            await scene.HighlightAsync(ItemRow(scene, "version 3"));
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.ClearHighlightsAsync();
    }
}

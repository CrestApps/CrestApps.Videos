using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the AI Quality in Workflows, Assistant Tools and Reports video, one method per "clip" of storyboard.json. The site is
/// seeded outside the capture (the scored site of ai-conversation-scoring, the Contoso quality assistant, four workflows and a role: see README.md).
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
        ("03-simulate", SimulateAsync),
        ("04-metric", MetricAsync),
        ("05-alert-events", AlertEventsAsync),
        ("06-tools", ToolsAsync),
        ("07-reports", ReportsAsync),
        ("08-permission", PermissionAsync),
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
    // ----- 05-alerts -----

    private static async Task SelectByTextAsync(Scene scene, string id, string text, int pause = 700)
    {
        var value = await Field(scene, id).EvaluateAsync<string>("(e, t) => [...e.options].find(o => o.text.trim() === t).value", text);
        await scene.SelectAsync(Field(scene, id), value, pause);
    }
    // ----- workflow editor helpers -----

    private static ILocator Node(Scene scene, string title) => scene.Page.Locator("main [role=group].wfd-node").Filter(new() { HasTextString = title }).First;

    private static ILocator PanelSeparator(Scene scene) => scene.Page.Locator("[role=separator][aria-label='Resize the activity panel']");

    private static async Task ClosePanelAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator("button[aria-label='Close the activity panel']").First, pauseAfter: 600);
    }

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

    private static ILocator FitZoom(Scene scene) => scene.Page.Locator("[role=group][aria-label=Zoom] button").Last;

    private static async Task OpenEditorAsync(Scene scene, string workflow, bool collapse = true)
    {
        await SubmitAsync(scene, EditLink(ItemRow(scene, workflow)));
        await scene.OffCameraAsync(async () => await scene.Page.Locator("main [role=group].wfd-node").First.WaitForAsync(new() { Timeout = 60000 }), 300);

        if (collapse)
        {
            // The editor remembers a collapsed activity list and side panel from the workflow before.
            if (await scene.Page.Locator("#wfd-toolbox-search").IsVisibleAsync())
            {
                await scene.ClickAsync(scene.Page.Locator("button.wfd-toolbox-toggle").First, pauseAfter: 500);
                await scene.ClickAsync(scene.Page.Locator("button.wfd-panel-toggle").First, pauseAfter: 500);
            }

            await scene.ClickAsync(FitZoom(scene), pauseAfter: 900);
        }
    }

    private static async Task HighlightLabelAsync(Scene scene, string label, int ms, bool exact = true)
    {
        var form = scene.Page.GetByRole(AriaRole.Form, new() { Name = "Settings" });
        var text = form.GetByText(label, new() { Exact = exact }).First;
        await text.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(300);
        await HighlightForAsync(scene, text, ms);
    }

    // ----- toolbox and designer helpers -----

    private static ILocator ToolboxTab(Scene scene, string name) => scene.Page.Locator(".wfd-toolbox label").Filter(new() { HasTextRegex = new Regex("^\\s*" + name + "\\s*$") }).First;

    private static ILocator AddCard(Scene scene, string title) => scene.Page.Locator("button[aria-label='Add " + title + "']").First;

    private static ILocator GroupTitle(Scene scene, string title) => scene.Page.Locator(".wfd-toolbox-category-title").Filter(new() { HasTextString = title }).First;

    private static ILocator Outcome(ILocator node, string name) => node.Locator("button[aria-label^='Outcome " + name + ":']").First;

    // The editor with its activity list open and the variables panel closed, so the canvas has the room.
    private static async Task PrepareEditorAsync(Scene scene)
    {
        if (!await scene.Page.Locator("#wfd-toolbox-search").IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.Locator("button.wfd-toolbox-toggle").First, pauseAfter: 500);
        }

        if (await scene.Page.GetByText("The variables of this workflow").First.IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.Locator("button.wfd-panel-toggle").First, pauseAfter: 500);
        }
    }

    // Closes the activity list and the variables panel, whichever of them the editor remembers as open, and fits the canvas.
    private static async Task CollapseEditorAsync(Scene scene)
    {
        if (await scene.Page.Locator("#wfd-toolbox-search").IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.Locator("button.wfd-toolbox-toggle").First, pauseAfter: 500);
        }

        if (await scene.Page.GetByText("The variables of this workflow").First.IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.Locator("button.wfd-panel-toggle").First, pauseAfter: 500);
        }

        await scene.ClickAsync(FitZoom(scene), pauseAfter: 900);
    }

    // Opens a workflow whose canvas may be empty.
    private static async Task OpenAnyEditorAsync(Scene scene, string workflow)
    {
        await SubmitAsync(scene, EditLink(ItemRow(scene, workflow)));
        await scene.OffCameraAsync(async () => await scene.Page.Locator("button.wfd-toolbox-toggle").First.WaitForAsync(new() { Timeout = 60000 }), 600);
    }

    private static ILocator ApplyButton(Scene scene) => scene.Page.GetByRole(AriaRole.Button, new() { Name = "Apply", Exact = true }).First;

    private static async Task ScrollPanelToAsync(Scene scene, ILocator field)
    {
        await field.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(500);
    }

    // ----- 03-simulate -----

    private static async Task SimulateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Workflows/Types");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sim-1", async () =>
        {
            await ClickMenuAsync(scene, ["Design"], "Workflows");
            await OpenEditorAsync(scene, "Release tests", collapse: false);
            await PrepareEditorAsync(scene);
            await HighlightForAsync(scene, Node(scene, "Timer Event"), 2000);
            await scene.ClickAsync(ToolboxTab(scene, "Tasks"), pauseAfter: 700);
            await HighlightForAsync(scene, GroupTitle(scene, "AI Conversations"), 1400);
            await scene.ClickAsync(AddCard(scene, "Simulate AI Conversation"), pauseAfter: 900);
            await GrowPanelAsync(scene, 330);
        });

        await scene.StepAsync("sim-2", async () =>
        {
            await HighlightForAsync(scene, LabelOf(scene, "SimulateConversationTask_ProfileId"), 1200);
            await SelectByTextAsync(scene, "SimulateConversationTask_ProfileId", "Contoso support assistant", 900);
            await ScrollPanelToAsync(scene, Field(scene, "SimulateConversationTask_Scenario"));
            await FillAsync(scene, "SimulateConversationTask_Scenario", "You are Jamie Chen. You were charged twice for order 1042 and you are annoyed. You want a refund today.", 22);
            await ScrollPanelToAsync(scene, Field(scene, "SimulateConversationTask_Variables"));
            await FillAsync(scene, "SimulateConversationTask_Variables", "first_name: Jamie");
        });

        await scene.StepAsync("sim-3", async () =>
        {
            await ScrollPanelToAsync(scene, Field(scene, "SimulateConversationTask_Criteria"));
            await FillAsync(scene, "SimulateConversationTask_Criteria", "Confirms the order number\nOffers a refund for the duplicate charge", 25);
            await ScrollPanelToAsync(scene, Field(scene, "SimulateConversationTask_MaxTurns"));
            await HighlightForAsync(scene, LabelOf(scene, "SimulateConversationTask_MaxTurns"), 1800);
            await HighlightForAsync(scene, LabelOf(scene, "SimulateConversationTask_PassingScore"), 1800);
        });

        await scene.StepAsync("sim-4", async () =>
        {
            await ScrollPanelToAsync(scene, Field(scene, "SimulateConversationTask_Label"));
            await FillAsync(scene, "SimulateConversationTask_Label", "Release tests");
            await ScrollPanelToAsync(scene, Field(scene, "SimulateConversationTask_JudgeDeploymentName"));
            await HighlightForAsync(scene, Field(scene, "SimulateConversationTask_CustomerDeploymentName"), 1800);
            await HighlightForAsync(scene, Field(scene, "SimulateConversationTask_JudgeDeploymentName"), 1800);
        });

        await scene.StepAsync("sim-5", async () =>
        {
            await scene.ClickAsync(ApplyButton(scene), pauseAfter: 1400);
            await ClosePanelAsync(scene);
            await scene.ClickAsync(FitZoom(scene), pauseAfter: 900);
            var task = Node(scene, "Simulate AI Conversation");
            var notify = Node(scene, "Notify Specific Users Task");
            await scene.DragToAsync(Outcome(Node(scene, "Timer Event"), "Done"), task);
            await scene.DragToAsync(Outcome(task, "Failed"), notify);
            await scene.DragToAsync(Outcome(task, "Error"), notify, 0, 12);
            await scene.PauseAsync(1800);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 04-metric -----

    private static async Task MetricAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Workflows/Types");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("met-1", async () =>
        {
            await ClickMenuAsync(scene, ["Design"], "Workflows");
            await OpenEditorAsync(scene, "QA failure alert");
            await HighlightForAsync(scene, Node(scene, "Timer Event"), 1600);
            await OpenNodeAsync(scene, "Check AI Conversation Metric", 330);
            await HighlightForAsync(scene, LabelOf(scene, "CheckConversationMetricTask_Metric"), 1500);
        });

        await scene.StepAsync("met-2", async () =>
        {
            var metric = "CheckConversationMetricTask_Metric";
            await HighlightForAsync(scene, HintOf(scene, "Rates are percentages"), 2200);

            foreach (var option in new[] { "Resolution rate (%)", "Rated down (%)", "QA failures (%)", "Unsupported answers (%)", "AI calls handed to a person (%)", "QA failures (%)" })
            {
                await SelectByTextAsync(scene, metric, option, 1100);
            }
        });

        await scene.StepAsync("met-3", async () =>
        {
            var profile = "CheckConversationMetricTask_ProfileId";
            await ScrollPanelToAsync(scene, Field(scene, profile));
            await HighlightForAsync(scene, Field(scene, profile), 1200);
            await SelectByTextAsync(scene, profile, "All profiles", 800);
            await SelectByTextAsync(scene, profile, "Contoso support assistant", 900);

            var condition = "CheckConversationMetricTask_Condition";
            await ScrollPanelToAsync(scene, Field(scene, condition));
            await HighlightForAsync(scene, LabelOf(scene, condition), 1200);

            foreach (var option in new[] { "Is below the threshold", "Rises by more than the threshold, in % of the window before", "Falls by more than the threshold, in % of the window before", "Is above the threshold" })
            {
                await SelectByTextAsync(scene, condition, option, 1100);
            }

            await ScrollPanelToAsync(scene, Field(scene, "CheckConversationMetricTask_Threshold"));
            await HighlightForAsync(scene, Field(scene, "CheckConversationMetricTask_Threshold"), 1800);
        });

        await scene.StepAsync("met-4", async () =>
        {
            await ScrollPanelToAsync(scene, Field(scene, "CheckConversationMetricTask_MinimumSampleSize"));
            await HighlightForAsync(scene, Field(scene, "CheckConversationMetricTask_WindowMinutes"), 2000);
            await HighlightForAsync(scene, Field(scene, "CheckConversationMetricTask_MinimumSampleSize"), 2000);
        });

        await scene.StepAsync("met-5", async () =>
        {
            await ClosePanelAsync(scene);
            await scene.ClickAsync(FitZoom(scene), pauseAfter: 900);
            var node = Node(scene, "Check AI Conversation Metric");

            foreach (var outcome in new[] { "Alert started", "Resolved", "Still alerting", "Normal" })
            {
                await HighlightForAsync(scene, node.GetByText(outcome, new() { Exact = true }).First, 1300);
            }

            await HighlightForAsync(scene, scene.Page.Locator("svg.ocd-edges g.wfd-edge").First, 1500);
            await HighlightForAsync(scene, scene.Page.Locator("svg.ocd-edges g.wfd-edge").Last, 1500);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 05-alert-events -----

    private static async Task AlertEventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/alerts", "/Admin/Workflows/Types");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("evt-1", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Alert Rules");
            await HighlightForAsync(scene, ItemRow(scene, "Support QA failures"), 1300);
            await HighlightForAsync(scene, ItemRow(scene, "Slow answers"), 1300);
            await ClickMenuAsync(scene, ["Design"], "Workflows");
            await OpenAnyEditorAsync(scene, "Alert follow-up");
            await PrepareEditorAsync(scene);
            await scene.ClickAsync(ToolboxTab(scene, "Events"), pauseAfter: 700);
            await HighlightForAsync(scene, GroupTitle(scene, "AI Conversations"), 1400);
            await scene.ClickAsync(AddCard(scene, "AI Alert Triggered"), pauseAfter: 900);
            await GrowPanelAsync(scene, 300);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(ApplyButton(scene), pauseAfter: 1200);
            await ClosePanelAsync(scene);
        });

        await scene.StepAsync("evt-2", async () =>
        {
            await scene.ClickAsync(ToolboxTab(scene, "Tasks"), pauseAfter: 700);
            await scene.ClickAsync(AddCard(scene, "Notify Specific Users Task"), pauseAfter: 900);
            await GrowPanelAsync(scene, 300);
            await FillAsync(scene, "NotifyUserTask_UserNames", "admin", 30);
            await FillAsync(scene, "NotifyUserTask_Subject", "An alert needs a look", 18);
            await scene.ClickAsync(ApplyButton(scene), pauseAfter: 1200);
            await ClosePanelAsync(scene);
            await scene.ClickAsync(FitZoom(scene), pauseAfter: 900);
            await scene.DragToAsync(Outcome(Node(scene, "AI Alert Triggered"), "Done"), Node(scene, "Notify Specific Users Task"));
            await scene.PauseAsync(1500);
            await ClickMenuAsync(scene, ["Design"], "Workflows");
            await OpenEditorAsync(scene, "Alert cleared", collapse: false);
            await CollapseEditorAsync(scene);
            await HighlightForAsync(scene, Node(scene, "AI Alert Resolved"), 2200);
        });

        await scene.StepAsync("evt-3", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Alert Rules");
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Support QA failures")));
            await ScrollToAsync(scene, Field(scene, "AIAlertRule_NotifyEmails"), 300);
            await HighlightForAsync(scene, Field(scene, "AIAlertRule_NotifyEmails"), 1800);
            await HighlightForAsync(scene, HintOf(scene, "Addresses emailed"), 2600);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 06-tools -----

    private static ILocator ToolSearch(Scene scene) => scene.Page.Locator("input.tool-search-input:visible").First;

    private static ILocator ToolGroup(Scene scene, string group) => scene.Page.Locator(".tool-group[data-group-name='" + group + "']").First;

    private static ILocator ToolBox(Scene scene, string tool) => scene.Page.Locator(".tool-item[data-tool-name='" + tool + "'] input").First;

    private static async Task ToolsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/profiles");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tool-1", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Profiles");
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Contoso quality assistant")));
            await scene.ClickAsync(scene.Page.Locator("a[href='#tab-capabilities']"), pauseAfter: 900);
            await ScrollToAsync(scene, ToolSearch(scene), 220);
            await HighlightForAsync(scene, ToolSearch(scene), 1500);
            await FillSearchAsync(scene, "AI test");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("tool-2", async () =>
        {
            await FillSearchAsync(scene, string.Empty);
            await scene.PauseAsync(600);
            await ScrollToAsync(scene, ToolGroup(scene, "AI Quality"), 150);
            await HighlightForAsync(scene, ToolGroup(scene, "AI Quality"), 3800);
            await ScrollToAsync(scene, ToolGroup(scene, "AI Conversations"), 150);
            await HighlightForAsync(scene, ToolGroup(scene, "AI Conversations"), 3200);
        });

        await scene.StepAsync("tool-3", async () =>
        {
            await ScrollToAsync(scene, ToolGroup(scene, "AI Conversations"), 150);
            await scene.ClickAsync(ToolBox(scene, "List AI Conversations"), pauseAfter: 600);
            await scene.ClickAsync(ToolBox(scene, "View AI Conversation"), pauseAfter: 600);
            await ScrollToAsync(scene, ToolGroup(scene, "AI Quality"), 150);
            await scene.ClickAsync(Field(scene, "selectAll_AI-Quality"), pauseAfter: 900);
            await HighlightForAsync(scene, ToolGroup(scene, "AI Quality"), 1800);
            await SaveAsync(scene);
        });

        await scene.StepAsync("tool-4", async () =>
        {
            var row = ItemRow(scene, "Contoso quality assistant");
            await OpenRowMenuAsync(scene, row);
            await SubmitAsync(scene, row.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = new Regex("^\\s*New chat\\s*$", RegexOptions.IgnoreCase) }).First);
            await AskAsync(scene, "How did the Contoso support assistant do this week?");
            await WaitAnswerAsync(scene, 1);
        });

        await scene.StepAsync("tool-5", async () =>
        {
            await AskAsync(scene, "List the test cases, then run \"Double charge refund\".");
            await WaitAnswerAsync(scene, 2);
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Tests");
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextRegex = new Regex("^\\s*All Runs\\s*$") }).First);
            await HighlightForAsync(scene, scene.Page.Locator(".list-group-item").Nth(1), 2600);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task FillSearchAsync(Scene scene, string text)
    {
        var search = ToolSearch(scene);

        if (text.Length == 0)
        {
            await search.FillAsync(string.Empty);
            await scene.PauseAsync(300);

            return;
        }

        await scene.TypeAsync(search, text, 70);
    }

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

    // ----- 07-reports -----

    private static ILocator DesignerTab(Scene scene, string name) => scene.Page.Locator("[data-report-designer] .nav-link").Filter(new() { HasTextString = name });

    private static ILocator DataField(Scene scene, string key) => scene.Page.Locator(".report-designer-field[data-field-key=\"Conversationevaluations." + key + "\"]");

    private static ILocator Shelf(Scene scene, string kind) => scene.Page.Locator(".report-designer-shelf-zone[data-shelf=" + kind + "]");

    private static ILocator DataGroup(Scene scene, string name) => scene.Page.Locator(".report-designer-field-group").Filter(new() { HasTextRegex = new Regex("^\\s*" + name + "\\s*$", RegexOptions.IgnoreCase) }).First;

    private static async Task ShowFieldsAsync(Scene scene, params string[] keys)
    {
        foreach (var key in keys)
        {
            await DataField(scene, key).ScrollIntoViewIfNeededAsync();
            await HighlightForAsync(scene, DataField(scene, key), 1100);
        }
    }

    private static async Task ReportsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/reports/designs");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await ClickMenuAsync(scene, ["Reports"], "Report Builder");
            await SubmitAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "New Report" }).First);
            await scene.Page.EvaluateAsync("() => { localStorage.removeItem('crestapps-report-designer-layout'); if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
            await scene.PauseAsync(800);
            await scene.ClickAsync(DesignerTab(scene, "Settings"), pauseAfter: 400);
            await scene.TypeAsync(scene.Page.Locator(".report-designer-settings input[type=text]").First, "Scores by profile version", delay: 40);
            await scene.ClickAsync(DesignerTab(scene, "Design"), pauseAfter: 500);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add data set", Exact = true }).First, pauseAfter: 900);
            var modal = scene.Page.Locator(".modal.show");
            await scene.ClickAsync(modal.Locator(".nav-link").Filter(new() { HasTextString = "AI chat" }).First, pauseAfter: 700);
            var card = modal.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-title", new() { HasTextRegex = new Regex("^\\s*Conversation evaluations\\s*$") }) }).First;
            await HighlightForAsync(scene, card, 1600);
            await scene.ClickAsync(card.Locator(".card-footer button").First, pauseAfter: 1500);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await HighlightForAsync(scene, DataGroup(scene, "Evaluation"), 1200);
            await ShowFieldsAsync(scene, "ProfileName", "ProfileVersion", "Label", "EvaluatedUtc", "Simulated");
        });

        await scene.StepAsync("rep-3", async () =>
        {
            await DataGroup(scene, "Result").ScrollIntoViewIfNeededAsync();
            await HighlightForAsync(scene, DataGroup(scene, "Result"), 1000);
            await ShowFieldsAsync(scene, "Score", "Passed", "Resolved", "Sentiment", "CriteriaMet");
            await DataGroup(scene, "Issues").ScrollIntoViewIfNeededAsync();
            await HighlightForAsync(scene, DataGroup(scene, "Issues"), 1000);
            await ShowFieldsAsync(scene, "IssueCount", "UnresolvedIssues", "HallucinationIssues");
        });

        await scene.StepAsync("rep-4", async () =>
        {
            await DataField(scene, "ProfileVersion").ScrollIntoViewIfNeededAsync();
            await scene.DragToAsync(DataField(scene, "ProfileVersion"), Shelf(scene, "columns"), 330);
            await scene.PauseAsync(600);
            var groupBy = scene.Page.Locator(".report-designer-properties .mb-2").Filter(new() { Has = scene.Page.Locator("label", new() { HasTextString = "Aggregate" }) }).First;
            await scene.SelectAsync(groupBy.Locator("select"), "None", pauseAfter: 900);
            await DataField(scene, "Score").ScrollIntoViewIfNeededAsync();
            await scene.DragToAsync(DataField(scene, "Score"), Shelf(scene, "columns"), 330);
            await scene.PauseAsync(800);
            var aggregate = scene.Page.Locator(".report-designer-properties .mb-2").Filter(new() { Has = scene.Page.Locator("label", new() { HasTextString = "Aggregate" }) }).First;
            await HighlightForAsync(scene, aggregate, 1200);
            await scene.SelectAsync(aggregate.Locator("select"), "Average", pauseAfter: 1400);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add data set", Exact = true }).First, pauseAfter: 900);
            var modal = scene.Page.Locator(".modal.show");
            await scene.ClickAsync(modal.Locator(".nav-link").Filter(new() { HasTextString = "AI chat" }).First, pauseAfter: 700);
            var sessions = modal.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-title", new() { HasTextRegex = new Regex("^\\s*Chat sessions\\s*$") }) }).First;
            await sessions.ScrollIntoViewIfNeededAsync();
            await HighlightForAsync(scene, sessions, 2400);
            await scene.ClickAsync(modal.Locator(".btn-close, button[data-bs-dismiss=modal]").First, pauseAfter: 900);
            var rows = scene.Page.GetByText(new Regex(@"^\d+ result rows?$")).First;
            await scene.MoveToAsync(rows);
            await scene.ScrollAsync(0, 260, steps: 6);
            await scene.PauseAsync(2200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 08-permission -----

    private static async Task PermissionAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Roles/Index");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await ClickMenuAsync(scene, ["Access Control"], "Roles");
            await SubmitAsync(scene, EditLink(ItemRow(scene, "AI quality lead")));
            await scene.TypeAsync(Field(scene, "search-box"), "Manage AI", delay: 70);
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.Locator("input[id='Checkbox.ManageAIQuality']"), pauseAfter: 900);
            await HighlightForAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Manage AI tests, QA cohorts and alert rules" }).First, 1800);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            var profiles = scene.Page.Locator("input[id='Checkbox.ManageAIProfiles']");
            await profiles.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(profiles, pauseAfter: 900);
            await HighlightForAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Manage AI profiles" }).First, 1800);
            await SubmitAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex("^\\s*Save\\s*$") }).First);
            await scene.PauseAsync(2600);
        });

        await scene.ClearHighlightsAsync();
    }
}

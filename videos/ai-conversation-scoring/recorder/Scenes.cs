using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the AI Conversation Scoring video, one method per "clip" of storyboard.json. The site is seeded outside the capture
/// (the Contoso support assistant, a dozen closed and scored chats, two cohorts, an alert rule and three workflows: see README.md).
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
        ("03-cohort", CohortAsync),
        ("04-dashboard", DashboardAsync),
        ("05-alerts", AlertsAsync),
        ("06-workflow", WorkflowAsync),
        ("07-rerun", RerunAsync),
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

    // ----- 03-cohort -----

    private static async Task CohortAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/qa/cohorts", "/Admin/ai/qa/cohorts/create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("coh-1", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "QA");
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "Add Cohort" }).First);
            await FillAsync(scene, "AIQACohort_Name", "Support weekly QA");
            await HighlightForAsync(scene, LabelOf(scene, "AIQACohort_Enabled"), 2200);
        });

        await scene.StepAsync("coh-2", async () =>
        {
            await PickProfileAsync(scene, "AIQACohort_ProfileIds", "Contoso support assistant");
            await HighlightForAsync(scene, Field(scene, "AIQACohort_SamplePercent"), 1600);
            await HighlightForAsync(scene, HintOf(scene, "The share of conversations scored"), 1800);
        });

        await scene.StepAsync("coh-3", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "AIQACohort_Criteria"), 260);
            await FillAsync(scene, "AIQACohort_Criteria", "Confirms the order number before giving its status\nOffers a next step before ending", 25);
            await HighlightForAsync(scene, HintOf(scene, "One per line"), 1500);
            await HighlightForAsync(scene, Field(scene, "AIQACohort_PassingScore"), 1500);
        });

        await scene.StepAsync("coh-4", async () =>
        {
            await HighlightForAsync(scene, LabelOf(scene, "AIQACohort_CheckKnowledge"), 2200);
        });

        await scene.StepAsync("coh-5", async () =>
        {
            await HighlightForAsync(scene, Field(scene, "AIQACohort_JudgeDeploymentName"), 1800, "Default utility model");
            await SaveAsync(scene);
        });

        await scene.StepAsync("coh-6", async () =>
        {
            var row = ItemRow(scene, "Support weekly QA");

            foreach (var badge in await row.Locator(".badge").AllAsync())
            {
                await HighlightForAsync(scene, badge, 900);
            }

            await HighlightForAsync(scene, ItemRow(scene, "Returns QA").Locator(".badge").First, 1200);
            await OpenRowMenuAsync(scene, row);
            await scene.HighlightAsync(MenuItem(row, "Delete"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(MenuItem(row, "Delete"), pauseAfter: 900);
            await scene.PauseAsync(1800);
            await scene.Page.Locator(".modal.show button, .modal.show a").Filter(new() { HasTextRegex = new Regex("^\\s*Cancel\\s*$") }).First.ClickAsync();
            await scene.PauseAsync(600);
        });

        await scene.ClearHighlightsAsync();
    }


    // ----- 04-dashboard -----

    private static ILocator ReportSection(Scene scene, string title) => scene.Page.Locator("main section.report-section").Filter(new() { Has = scene.Page.Locator("h2").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$", RegexOptions.IgnoreCase) }) }).First;

    private static ILocator MetricCard(Scene scene, string label) => scene.Page.Locator("main .card.h-100").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label), RegexOptions.IgnoreCase) }).First;

    private static async Task DashboardAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/qa/cohorts", "/Admin/Reports/view/ai-qa-dashboard", "/Admin/reports/designs");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dash-1", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "QA");
            var row = ItemRow(scene, "All support conversations");
            await HighlightForAsync(scene, row.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Dashboard\\s*$") }).First, 1500);
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextRegex = new Regex("^\\s*QA Dashboard\\s*$") }).First);
            await scene.OffCameraAsync(async () => await scene.Page.Locator("main section.report-section").First.WaitForAsync(new() { Timeout = 60000 }), 600);
        });

        await scene.StepAsync("dash-2", async () =>
        {
            foreach (var label in new[] { "Scored", "Average score", "Passed", "Resolved" })
            {
                await HighlightForAsync(scene, MetricCard(scene, label), 1100);
            }

            await ScrollToAsync(scene, ReportSection(scene, "Scored by day"), 150);
            await HighlightForAsync(scene, ReportSection(scene, "Scored by day"), 1800);
            await ScrollToAsync(scene, ReportSection(scene, "By day"), 150);
            await HighlightForAsync(scene, ReportSection(scene, "By day"), 1800);
        });

        await scene.StepAsync("dash-3", async () =>
        {
            await ScrollToAsync(scene, ReportSection(scene, "Issues found"), 150);
            await HighlightForAsync(scene, ReportSection(scene, "Issues found"), 2200);
            await HighlightForAsync(scene, ReportSection(scene, "Sentiment at the end"), 2200);
        });

        await scene.StepAsync("dash-4", async () =>
        {
            await ScrollToAsync(scene, ReportSection(scene, "Top questions"), 150);
            await HighlightForAsync(scene, ReportSection(scene, "Top questions"), 2400);
            await ScrollToAsync(scene, ReportSection(scene, "Lowest scores"), 150);
            await HighlightForAsync(scene, ReportSection(scene, "Lowest scores").Locator("h2"), 1200);
            await HighlightForAsync(scene, ReportSection(scene, "Lowest scores").Locator("tbody tr a").First, 2000);
        });

        await scene.StepAsync("dash-5", async () =>
        {
            await scene.ScrollAsync(0, -4000, 25);
            var filter = scene.Page.Locator("main select.form-select").First;
            await HighlightForAsync(scene, filter, 2200);
            await ClickMenuAsync(scene, ["Reports"], "Report Builder");
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "New Report" }).First);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add data set" }).First, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator("nav[aria-label='Data sources'] button").Filter(new() { HasTextString = "AI chat" }).First, pauseAfter: 800);
            var dataSet = scene.Page.Locator("h3, h4, h5, h6").Filter(new() { HasTextRegex = new Regex("^\\s*Conversation evaluations\\s*$") }).First;
            await dataSet.ScrollIntoViewIfNeededAsync();
            await HighlightForAsync(scene, dataSet, 2200);
            await scene.ClickAsync(dataSet.Locator("xpath=ancestor::*[.//button[normalize-space()='Add']][1]").Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Add\\s*$") }).First, pauseAfter: 1200);
            await scene.PauseAsync(600);

            foreach (var field in new[] { "Profile version", "Score", "Passed" })
            {
                await HighlightForAsync(scene, scene.Page.Locator("main").GetByText(field, new() { Exact = true }).First, 1100);
            }
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 05-alerts -----

    private static async Task SelectByTextAsync(Scene scene, string id, string text, int pause = 700)
    {
        var value = await Field(scene, id).EvaluateAsync<string>("(e, t) => [...e.options].find(o => o.text.trim() === t).value", text);
        await scene.SelectAsync(Field(scene, id), value, pause);
    }

    private static async Task AlertsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/alerts", "/Admin/ai/alerts/create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("alert-1", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Alert Rules");
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "Add Alert Rule" }).First);
            await FillAsync(scene, "AIAlertRule_Name", "Support QA failures");
            await HighlightForAsync(scene, LabelOf(scene, "AIAlertRule_Enabled"), 1600);
            await SelectByTextAsync(scene, "AIAlertRule_Metric", "QAFailureRate", 900);
            await HighlightForAsync(scene, HintOf(scene, "Rates are percentages"), 1800);
        });

        await scene.StepAsync("alert-2", async () =>
        {
            await SelectByTextAsync(scene, "AIAlertRule_ProfileId", "Contoso support assistant", 900);
            await HighlightForAsync(scene, Field(scene, "AIAlertRule_Condition"), 1500);
            await SelectByTextAsync(scene, "AIAlertRule_Condition", "is above the threshold", 700);
            await Field(scene, "AIAlertRule_Threshold").FillAsync(string.Empty);
            await FillAsync(scene, "AIAlertRule_Threshold", "20");
        });

        await scene.StepAsync("alert-3", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "AIAlertRule_WindowMinutes"), 230);
            await HighlightForAsync(scene, Field(scene, "AIAlertRule_WindowMinutes"), 1500);
            await HighlightForAsync(scene, Field(scene, "AIAlertRule_MinimumSampleSize"), 1500);
            await HighlightForAsync(scene, HintOf(scene, "A window with fewer"), 1500);
            await HighlightForAsync(scene, Field(scene, "AIAlertRule_CheckEveryMinutes"), 1500);
        });

        await scene.StepAsync("alert-4", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "AIAlertRule_NotifyEmails"), 300);
            await FillAsync(scene, "AIAlertRule_NotifyEmails", "qa@example.com");
            await HighlightForAsync(scene, HintOf(scene, "Addresses emailed"), 2000);
            await SaveAsync(scene);
        });

        await scene.StepAsync("alert-5", async () =>
        {
            await HighlightForAsync(scene, ItemRow(scene, "Support QA failures").Locator(".badge").First, 1500);
            await HighlightForAsync(scene, ItemRow(scene, "Slow answers").Locator(".badge").First, 1500);
            await HighlightForAsync(scene, ItemRow(scene, "Support QA failures"), 1600);
            var row = ItemRow(scene, "Slow answers");
            await OpenRowMenuAsync(scene, row);
            await scene.HighlightAsync(MenuItem(row, "Delete"));
            await scene.PauseAsync(1600);
            await scene.ClearHighlightsAsync();
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
        });

        await scene.ClearHighlightsAsync();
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

    // ----- 06-workflow -----

    private static async Task WorkflowAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Workflows/Types");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wf-1", async () =>
        {
            await ClickMenuAsync(scene, ["Design"], "Workflows");
            await OpenEditorAsync(scene, "Weekly QA");
            await HighlightForAsync(scene, Node(scene, "AI Chat Session Closed"), 1800);
            await HighlightForAsync(scene, Node(scene, "Split Traffic"), 1600);
            await HighlightForAsync(scene, Node(scene, "Split Traffic").GetByText("Evaluate", new() { Exact = true }).First, 1200);
            await HighlightForAsync(scene, Node(scene, "Split Traffic").GetByText("Skip", new() { Exact = true }).First, 1200);
        });

        await scene.StepAsync("wf-2", async () =>
        {
            await OpenNodeAsync(scene, "Evaluate AI Conversation", 330);
            await HighlightLabelAsync(scene, "Criteria", 1500);
            await HighlightLabelAsync(scene, "Passing score", 1300);
            await HighlightLabelAsync(scene, "Label", 1300);
            await HighlightLabelAsync(scene, "Conversation", 1800);
            await ClosePanelAsync(scene);
            await scene.ClickAsync(FitZoom(scene), pauseAfter: 700);

            foreach (var outcome in new[] { "Passed", "Failed", "Not evaluated" })
            {
                await HighlightForAsync(scene, Node(scene, "Evaluate AI Conversation").GetByText(outcome, new() { Exact = true }).First, 1000);
            }

            await HighlightForAsync(scene, scene.Page.Locator("svg.ocd-edges g.wfd-edge").Last, 1800);
        });

        await scene.StepAsync("wf-3", async () =>
        {
            await ClickMenuAsync(scene, ["Design"], "Workflows");
            await OpenEditorAsync(scene, "QA failed");
            await OpenNodeAsync(scene, "AI Conversation Evaluated", 330);
            await HighlightLabelAsync(scene, "Profile", 1500);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Form, new() { Name = "Settings" }).Locator("select").First, pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await HighlightLabelAsync(scene, "Only conversations that failed", 2200, exact: false);
        });

        await scene.StepAsync("wf-4", async () =>
        {
            await ClickMenuAsync(scene, ["Design"], "Workflows");
            await HighlightForAsync(scene, ItemRow(scene, "Weekly QA"), 1500);
            await HighlightForAsync(scene, ItemRow(scene, "QA failed"), 1500);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 07-rerun -----

    private static async Task RerunAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Workflows/Types");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("re-1", async () =>
        {
            await ClickMenuAsync(scene, ["Design"], "Workflows");
            await OpenEditorAsync(scene, "Analyze again", collapse: false);
            await scene.ClickAsync(scene.Page.Locator(".wfd-toolbox label").Filter(new() { HasTextRegex = new Regex("^\\s*Tasks\\s*$") }).First, pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator("main button").Filter(new() { HasTextRegex = new Regex("^\\s*AI Conversations") }).First, pauseAfter: 700);
            var task = scene.Page.Locator("main").GetByText("Rerun AI Conversation Analysis", new() { Exact = true }).First;
            await task.ScrollIntoViewIfNeededAsync();
            await HighlightForAsync(scene, task, 2400);
            await scene.ClickAsync(scene.Page.Locator("button.wfd-toolbox-toggle").First, pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("button.wfd-panel-toggle").First, pauseAfter: 500);
            await scene.ClickAsync(FitZoom(scene), pauseAfter: 900);
        });

        await scene.StepAsync("re-2", async () =>
        {
            await OpenNodeAsync(scene, "Rerun AI Conversation Analysis", 330);
            await HighlightLabelAsync(scene, "Conversation", 2000);
            await ClosePanelAsync(scene);
            await scene.ClickAsync(FitZoom(scene), pauseAfter: 700);

            foreach (var outcome in new[] { "Done", "Nothing to analyze", "Not found" })
            {
                await HighlightForAsync(scene, Node(scene, "Rerun AI Conversation Analysis").GetByText(outcome, new() { Exact = true }).First, 1000);
            }

            await HighlightForAsync(scene, Node(scene, "For Each"), 1800);
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();
    }
}

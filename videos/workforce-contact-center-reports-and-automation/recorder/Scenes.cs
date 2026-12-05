using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Contact Center Workforce: Reports and Automation video, one method per "clip" of storyboard.json.
/// The site is seeded outside the capture (the Customer Care team with its agents, saved adherence days, an active forecast, a Workforce assistant
/// AI profile, an empty deployment plan, and no workflow or report: see README.md).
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
        ("03-reports", ReportsAsync),
        ("04-workflow", WorkflowAsync),
        ("05-ai", AiAsync),
        ("07-deploy", DeployAsync),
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

    // ----- Report Builder -----

    private static ILocator Modal(Scene scene) => scene.Page.Locator(".modal.show");

    private static ILocator ReportField(Scene scene, string label) => scene.Page.Locator(".report-designer-field").Filter(new() { Has = scene.Page.Locator("span.flex-grow-1").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$") }) }).First;

    private static ILocator Pills(Scene scene) => scene.Page.Locator("[data-shelf=columns] .report-designer-pill");

    private static async Task OpenDataSetPickerAsync(Scene scene, string category)
    {
        await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Add data set\\s*$") }).First, pauseAfter: 900);
        await scene.ClickAsync(Modal(scene).Locator("nav[aria-label='Data sources'] button").Filter(new() { HasTextRegex = new Regex("^\\s*" + category + "\\s*\\d*\\s*$") }).First, pauseAfter: 700);
    }

    private static ILocator DataSetCard(Scene scene, string title) => Modal(scene).Locator(".card").Filter(new() { Has = scene.Page.Locator("h5, h6, .card-title, strong").Filter(new() { HasTextRegex = new Regex("^\\s*" + title + "\\s*$") }) }).First;

    private static async Task AddDataSetAsync(Scene scene, int index)
    {
        await scene.ClickAsync(Modal(scene).Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Add\\s*$") }).Nth(index), pauseAfter: 1500);
    }

    // Drags a field onto Columns; if the drop does not take, the field's own button does the same.
    private static async Task ToColumnsAsync(Scene scene, string label, bool drag = true)
    {
        var field = ReportField(scene, label);
        await field.ScrollIntoViewIfNeededAsync();
        var before = await Pills(scene).CountAsync();

        if (drag)
        {
            await scene.DragToAsync(field, scene.Page.Locator("[data-shelf=columns]"));
            await scene.PauseAsync(300);
        }

        if (await Pills(scene).CountAsync() == before)
        {
            await scene.MoveToAsync(field.Locator("button[aria-label^='Add to columns']"));
            await field.Locator("button[aria-label^='Add to columns']").ClickAsync();
        }

        Console.WriteLine($"  column {label}: {before} -> {await Pills(scene).CountAsync()}");
        await scene.PauseAsync(450);
    }

    // ----- Report Builder -----

    private static ILocator DataSetAddButton(Scene scene, string title) => DataSetCard(scene, title).Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Add\s*$") }).First;

    // Opens the designer on a new report and adds one data set of the group Workforce.
    private static async Task StartReportAsync(Scene scene, string dataSet)
    {
        await scene.NavigateAsync("/Admin/reports/builder/create");
        await scene.PauseAsync(400);
        await OpenDataSetPickerAsync(scene, "Workforce");
        await scene.PauseAsync(300);
        await scene.ClickAsync(DataSetAddButton(scene, dataSet), pauseAfter: 1500);
    }

    private static async Task ToPreviewAsync(Scene scene)
    {
        await scene.Page.Locator(".report-designer-preview").First.EvaluateAsync("e => e.scrollIntoView({ behavior: 'smooth', block: 'start' })");
        await scene.PauseAsync(900);
    }

    private static async Task ShowFieldsAsync(Scene scene, params string[] labels)
    {
        foreach (var label in labels)
        {
            var field = ReportField(scene, label);
            await field.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(field);
            await scene.PauseAsync(420);
            await scene.ClearHighlightsAsync();
        }
    }

    private static async Task ReportsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/reports/designs", "/Admin/reports/builder/create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await ClickMenuAsync(scene, ["Reports"], "Report Builder");
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "New Report" }).First);
            await scene.PauseAsync(400);
            await OpenDataSetPickerAsync(scene, "Workforce");
            await scene.PauseAsync(200);
            await scene.HighlightAsync(DataSetCard(scene, "Adherence days"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await scene.ClickAsync(DataSetAddButton(scene, "Adherence days"), pauseAfter: 1500);
            await ShowFieldsAsync(scene, "Worker", "Team", "Day", "Adherence %", "Conformance %");
            await ToColumnsAsync(scene, "Team", drag: false);
            await ToColumnsAsync(scene, "Day", drag: false);
            await ToColumnsAsync(scene, "Adherence %", drag: false);
            var aggregate = scene.Page.Locator(".report-designer-properties select").Filter(new() { Has = scene.Page.Locator("option", new() { HasTextString = "Average" }) }).First;
            await scene.SelectAsync(aggregate, "Average", 600);
            await ToPreviewAsync(scene);
        });

        await scene.StepAsync("rep-3", async () =>
        {
            await StartReportAsync(scene, "Adherence segments");
            await ShowFieldsAsync(scene, "Scheduled activity", "Agent state", "In adherence", "Minutes");
            await ToColumnsAsync(scene, "Scheduled activity", drag: false);
            await ToColumnsAsync(scene, "In adherence", drag: false);
            await ToColumnsAsync(scene, "Minutes", drag: false);
            await ToPreviewAsync(scene);
        });

        await scene.StepAsync("rep-4", async () =>
        {
            await StartReportAsync(scene, "Forecast intervals");
            await ShowFieldsAsync(scene, "Planning group", "Status", "Contacts", "Agents needed");
            await ToColumnsAsync(scene, "Day", drag: false);
            await ToColumnsAsync(scene, "Contacts", drag: false);
            await scene.ClickAsync(scene.Page.Locator("button[aria-label='Add to filters: Status']").First, pauseAfter: 700);
            var pill = scene.Page.Locator(".report-designer-shelf-zone[data-shelf=filters] .report-designer-pill").Filter(new() { HasTextString = "Status" }).First;
            await scene.ClickAsync(pill, pauseAfter: 600);
            var properties = scene.Page.Locator(".report-designer-properties").First;
            var condition = properties.Locator("select").Filter(new() { Has = scene.Page.Locator("option", new() { HasTextString = "does not contain" }) }).First;
            await scene.SelectAsync(condition, "is", 500);
            await scene.TypeAsync(properties.Locator("input[type=text]").First, "Active", delay: 90);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(900);
            await ToPreviewAsync(scene);
        });

        await scene.StepAsync("rep-5", async () =>
        {
            await ToPreviewAsync(scene);
            await scene.PauseAsync(2500);
        });
    }

    // ----- Workflows -----

    private static async Task CreateWorkflowAsync(Scene scene, string name)
    {
        await ClickMenuAsync(scene, ["Design"], "Workflows");
        await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "Create Workflow" }).First);
        await scene.PauseAsync(200);
        await scene.TypeAsync(scene.Page.Locator("input[name=Name]"), name, 28);
        await scene.PauseAsync(150);
        await scene.ClickAsync(scene.Page.Locator("main form button[type=submit]").Filter(new() { HasTextString = "Create and open the designer" }).First, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.Locator("#wfd-toolbox-search").WaitForAsync(new() { Timeout = 60000 }), 300);
        await scene.PauseAsync(300);
    }

    private static async Task ShowKindAsync(Scene scene, string kind)
    {
        await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Group, new() { Name = "Kind of activities" }).GetByText(kind, new() { Exact = true }).First, pauseAfter: 500);
    }

    private static async Task ExpandCategoryAsync(Scene scene, string category)
    {
        var button = scene.Page.Locator($"button[data-cy='toolbox-category-{category}']");

        if (await button.GetAttributeAsync("aria-expanded") != "true")
        {
            await scene.ClickAsync(button, pauseAfter: 700);
        }

        await button.ScrollIntoViewIfNeededAsync();
    }

    private static ILocator ActivityCard(Scene scene, string name) => scene.Page.Locator($"button[aria-label='Add {name}']").First;

    // The toolbox has a sticky header: bring a card to the middle of the list, clear of it.
    private static async Task CenterCardAsync(Scene scene, string name)
    {
        await ActivityCard(scene, name).EvaluateAsync("e => e.scrollIntoView({ block: 'center', behavior: 'instant' })");
        await scene.PauseAsync(900);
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

    private static async Task AddActivityAsync(Scene scene, string name, bool grow = true, double lift = 250)
    {
        var card = ActivityCard(scene, name);
        for (var attempt = 0; attempt < 3; attempt++)
        {
            await CenterCardAsync(scene, name);
            await scene.ClickAsync(card, pauseAfter: 600);

            try
            {
                await PanelSeparator(scene).WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 3000 });
                break;
            }
            catch (TimeoutException)
            {
            }
        }

        if (grow)
        {
            await GrowPanelAsync(scene, lift);
        }
    }

    private static ILocator ActivityForm(Scene scene) => scene.Page.GetByRole(AriaRole.Form, new() { Name = "Settings" });

    private static ILocator Node(Scene scene, string title) => scene.Page.Locator("main [role=group].wfd-node").Filter(new() { HasTextString = title }).First;

    private static async Task ClosePanelAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator("button[aria-label='Close the activity panel']").First, pauseAfter: 600);
    }

    private static async Task ApplyAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex("^\\s*Apply\\s*$") }).Last, pauseAfter: 900);
    }

    private static async Task WorkflowAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Workflows/Types", "/Admin/Workflows/Types/Create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wf-1", async () =>
        {
            await CreateWorkflowAsync(scene, "Out of adherence alert");
            await ShowKindAsync(scene, "Events");
            await ExpandCategoryAsync(scene, "Workforce");
            await CenterCardAsync(scene, "Agent Out Of Adherence");
            await scene.HighlightAsync(ActivityCard(scene, "Agent Out Of Adherence"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await AddActivityAsync(scene, "Agent Out Of Adherence");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("wf-2", async () =>
        {
            await scene.PauseAsync(6000);
        });

        await scene.StepAsync("wf-3", async () =>
        {
            var teams = scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "Nothing selected" }).Last;
            await scene.ClickAsync(teams, pauseAfter: 600);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = "Customer Care" }).First, pauseAfter: 600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await scene.HighlightAsync(scene.Page.GetByText("a parent team doesn't include its sub-teams", new() { Exact = false }).First);
            await scene.PauseAsync(2400);
            await scene.ClearHighlightsAsync();
            await ApplyAsync(scene);
            await ClosePanelAsync(scene);
        });

        await scene.StepAsync("wf-4", async () =>
        {
            await ShowKindAsync(scene, "Tasks");
            await ExpandCategoryAsync(scene, "UI");
            await CenterCardAsync(scene, "Notify Task");
            await scene.HighlightAsync(ActivityCard(scene, "Notify Task"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await AddActivityAsync(scene, "Notify Task", grow: false);
            await scene.TypeAsync(ActivityForm(scene).GetByLabel("Message").First, "An agent is out of adherence.", 28);
            await ApplyAsync(scene);
            await ClosePanelAsync(scene);
            await scene.ClickAsync(scene.Page.Locator("[role=group][aria-label=Zoom] button").Last, pauseAfter: 900);
            await scene.DragToAsync(Node(scene, "Agent Out Of Adherence").Locator(".wfd-port").Filter(new() { HasTextString = "Done" }).First, Node(scene, "Notify"));
            await scene.PauseAsync(1200);
        });
    }

    // ----- AI profile -----

    private static ILocator ToolGroup(Scene scene, string name) => scene.Page.Locator($"#tab-capabilities .tool-group[data-group-name='{name}'] h5").First;

    private static ILocator Tool(Scene scene, string name) => scene.Page.Locator($".tool-item[data-tool-name=\"{name}\"]").First;

    private static async Task AiAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/profiles");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ai-1", async () =>
        {
            await scene.PauseAsync(500);
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Profiles");
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Workforce assistant")));
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("a[href='#tab-capabilities']").First, pauseAfter: 900);
            await ScrollToAsync(scene, ToolGroup(scene, "Workforce"), 130);
            await scene.HighlightAsync(ToolGroup(scene, "Workforce"), "Workforce");
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("ai-2", async () =>
        {
            await scene.HighlightAsync(Tool(scene, "Who's out of adherence"));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Tool(scene, "Forecast summary"));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Tool(scene, "Who's out of adherence").Locator("input[type=checkbox]"), pauseAfter: 600);
            await scene.ClickAsync(Tool(scene, "Forecast summary").Locator("input[type=checkbox]"), pauseAfter: 600);
            await scene.PauseAsync(1200);
            await SubmitAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).First);
            await scene.PauseAsync(800);
        });
    }

    // ----- Deployment plan -----

    private static async Task AddStepAsync(Scene scene, string filter, string title)
    {
        await scene.ClickAsync(scene.Page.Locator("main button").Filter(new() { HasTextRegex = new Regex(@"^\s*Add Step\s*$") }).First, pauseAfter: 1000);
        await scene.TypeAsync(Modal(scene).Locator("input[type=search]").First, filter);
        await scene.PauseAsync(600);
        await scene.HighlightAsync(StepCard(scene, title));
        await scene.PauseAsync(1500);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator StepCard(Scene scene, string title) => Modal(scene).Locator(".card").Filter(new() { HasTextString = title }).First;

    private static async Task ChooseStepAsync(Scene scene, string title)
    {
        await SubmitAsync(scene, StepCard(scene, title).Locator("a").First);
        await scene.PauseAsync(900);
    }

    private static async Task DeployAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/DeploymentPlan/Index");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await scene.PauseAsync(500);
            await ClickMenuAsync(scene, ["Tools", "Deployments"], "Plans");
            await SubmitAsync(scene, scene.Page.Locator("main a[href*='/Admin/DeploymentPlan/Display/']").First);
            await scene.PauseAsync(600);
            await AddStepAsync(scene, "Forecasting", "Forecasting setup");
            await ChooseStepAsync(scene, "Forecasting setup");
            await SubmitAsync(scene, scene.Page.Locator("main form button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await AddStepAsync(scene, "Adherence", "Adherence rule sets");
            await ChooseStepAsync(scene, "Adherence rule sets");
            await SubmitAsync(scene, scene.Page.Locator("main form button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("dep-3", async () =>
        {
            await AddStepAsync(scene, "time stages", "Contact Center time stages");
            await ChooseStepAsync(scene, "Contact Center time stages");
            await SubmitAsync(scene, scene.Page.Locator("main form button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
            await scene.PauseAsync(1500);
        });
    }
}

using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Workforce Reports and Automation" video, one method per "clip" of storyboard.json. The site is the one README.md
/// describes: a fresh Contoso site with only the features of the video turned on, and the Workforce sample not yet run.
/// Signed in as admin. 06-ask and chapters 01 and 02 are slides.
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    // A throwaway local site: see references/recording.md.
    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-start", StartAsync),
        ("04-reports", ReportsAsync),
        ("05-workflows", WorkflowsAsync),
        ("06-ai", AiAsync),
        ("07-deployment", DeploymentAsync),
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

    private static async Task ShowAsync(Scene scene, ILocator target, int hold = 1500, string caption = null)
    {
        await scene.HighlightAsync(target, caption);
        await scene.PauseAsync(hold);
        await scene.ClearHighlightsAsync();
    }

    // ----- 03: get started and the sample -----

    private static ILocator Step(Scene scene, string title)
        => scene.Page.Locator("#ta-main li, #ta-main .list-group-item").Filter(new() { HasTextString = title }).Last;

    private static async Task StartAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Recipes", "/Admin/workforce/get-started");

        // Start with the Tools group of the menu closed.
        var tools = Exactly(Nav(scene), "button", "Tools");

        if (await tools.GetAttributeAsync("aria-expanded") == "true")
        {
            await tools.ClickAsync();
            await scene.PauseAsync(400);
        }

        await scene.StartCaptureAsync();

        await scene.StepAsync("start-1", async () =>
        {
            await scene.MoveToAsync(640, 300);

            foreach (var title in new[] { "Build the team tree", "Add workers", "Plan shifts", "Set up time off", "Choose labor rules", "Turn on the time clock", "Open My Work" })
            {
                await ShowAsync(scene, Step(scene, title), 1050);
            }
        });

        await scene.StepAsync("start-2", async () =>
        {
            var first = Step(scene, "Build the team tree");
            await ShowAsync(scene, first.GetByText("Teams: 0"), 1700);
            await ShowAsync(scene, first.GetByRole(AriaRole.Link, new() { Name = "Teams", Exact = true }), 1500);
            var plan = Step(scene, "Plan shifts");
            await ShowAsync(scene, plan.Locator(".badge").First, 1700);
            await ShowAsync(scene, plan.GetByRole(AriaRole.Link, new() { Name = "Features", Exact = true }), 1700);
        });

        await scene.StepAsync("start-3", async () =>
        {
            await ClickMenuAsync(scene, ["Tools"], "Recipes");
            await scene.PauseAsync(500);
            await ScrollToAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Workforce sample" }).Last, 420);
            await scene.HighlightAsync(scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Workforce sample" }).Last);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("#btn-run-WorkforceSample"), pauseAfter: 1100);
            await scene.ClickAsync(scene.Page.Locator("#modalOkButton"), pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("has been run successfully").First.WaitForAsync(new() { Timeout = 120000 }), 200);
            await scene.PauseAsync(600);
            await scene.HighlightAsync(scene.Page.GetByText("has been run successfully").First);
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("start-4", async () =>
        {
            await scene.NavigateAsync("/Admin/workforce/get-started");
            await scene.PauseAsync(600);

            foreach (var title in new[] { "Build the team tree", "Add workers", "Set up time off", "Choose labor rules", "Turn on the time clock" })
            {
                await ShowAsync(scene, Step(scene, title).Locator(".badge").First, 1100);
            }

            await ShowAsync(scene, Step(scene, "Plan shifts"), 1400);
        });
    }

    // ----- 04: reports -----

    private static ILocator Modal(Scene scene) => scene.Page.Locator(".modal.show");

    private static ILocator ReportField(Scene scene, string label) => scene.Page.Locator(".report-designer-field").Filter(new() { Has = scene.Page.Locator("span.flex-grow-1").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$") }) }).First;

    private static ILocator Pills(Scene scene) => scene.Page.Locator("[data-shelf=columns] .report-designer-pill");

    private static async Task OpenDataSetPickerAsync(Scene scene, string category)
    {
        await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Add data set\\s*$") }).First, pauseAfter: 900);
        await scene.ClickAsync(Modal(scene).Locator("nav[aria-label='Data sources'] button").Filter(new() { HasTextRegex = new Regex("^\\s*" + category + "\\s*\\d*\\s*$") }).First, pauseAfter: 700);
    }

    private static ILocator DataSetCard(Scene scene, string title) => Modal(scene).Locator(".card").Filter(new() { Has = scene.Page.Locator("h5, h6, .card-title, strong").Filter(new() { HasTextRegex = new Regex("^\\s*" + title + "\\s*$") }) }).First;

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

        await scene.PauseAsync(250);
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
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Add data set\\s*$") }).First, pauseAfter: 900);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await scene.ClickAsync(Modal(scene).Locator("nav[aria-label='Data sources'] button").Filter(new() { HasTextRegex = new Regex("^\\s*Workforce\\s*\\d*\\s*$") }).First, pauseAfter: 800);

            foreach (var title in new[] { "Workers", "Schedule changes", "Punches", "Timesheet lines", "Attendance exceptions", "Time-off requests", "Predictability pay" })
            {
                var card = DataSetCard(scene, title);
                await card.ScrollIntoViewIfNeededAsync();
                await ShowAsync(scene, card, 1000);
            }
        });

        await scene.StepAsync("rep-3", async () =>
        {
            await scene.ClickAsync(DataSetCard(scene, "Workers").Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Add\\s*$") }).First, pauseAfter: 900);
            await ToColumnsAsync(scene, "Main team");
            await ToColumnsAsync(scene, "Employment");
            await ToColumnsAsync(scene, "Number of rows", drag: false);
            await scene.PauseAsync(300);
        });

        await scene.StepAsync("rep-4", async () =>
        {
            await ShowAsync(scene, ReportField(scene, "Worker"), 1800);
            await ShowAsync(scene, ReportField(scene, "Main team"), 1800);
            await scene.PauseAsync(1500);
        });
    }

    // ----- 05: workflows -----

    private static async Task CreateWorkflowAsync(Scene scene, string name)
    {
        await ClickMenuAsync(scene, ["Design"], "Workflows");
        await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "Create Workflow" }).First);
        await scene.PauseAsync(200);
        await scene.TypeAsync(scene.Page.Locator("input[name=Name]"), name, 12);
        await scene.PauseAsync(100);
        await scene.ClickAsync(scene.Page.Locator("main form button[type=submit]").Filter(new() { HasTextString = "Create and open the designer" }).First, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.Locator("#wfd-toolbox-search").WaitForAsync(new() { Timeout = 60000 }), 300);
        await scene.PauseAsync(200);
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
    private static async Task CenterCardAsync(Scene scene, string name, int pause = 450)
    {
        await ActivityCard(scene, name).EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(pause);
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

    private static async Task WorkflowsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Workflows/Types", "/Admin/Workflows/Types/Create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wf-1", async () =>
        {
            await ClickMenuAsync(scene, ["Design"], "Workflows");
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "Create Workflow" }).First);
            await scene.TypeAsync(scene.Page.Locator("input[name=Name]"), "Tell the manager about a no-show", 12);
            await scene.ClickAsync(scene.Page.Locator("main form button[type=submit]").Filter(new() { HasTextString = "Create and open the designer" }).First, pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.Locator("#wfd-toolbox-search").WaitForAsync(new() { Timeout = 60000 }), 300);
            await ShowKindAsync(scene, "Events");
            await ExpandCategoryAsync(scene, "Workforce");

            foreach (var name in new[] { "Time Off Requested", "Schedule Published", "Punched In", "Timesheet Submitted", "Shift Assigned" })
            {
                await CenterCardAsync(scene, name, 200);
                await ShowAsync(scene, ActivityCard(scene, name), 450);
            }
        });

        await scene.StepAsync("wf-1b", async () =>
        {
            foreach (var name in new[] { "Time Off Approved", "Time Off Declined", "Time Off Canceled", "Time Off Waitlist Promoted", "Punched Out", "Timesheet Approved", "Shift Changed", "Shift Removed", "Open Shift Posted", "Attendance Points Threshold Reached" })
            {
                await CenterCardAsync(scene, name, 200);
                await ShowAsync(scene, ActivityCard(scene, name), 450);
            }
        });

        await scene.StepAsync("wf-2", async () =>
        {
            await AddActivityAsync(scene, "Attendance Exception Raised");
            var teams = scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "Nothing selected" }).Last;
            await scene.ClickAsync(teams, pauseAfter: 600);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = "Customer Support" }).First, pauseAfter: 600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.GetByText("Optional. Start the workflow only for these teams").First, 1900);
            await ApplyAsync(scene);
        });

        await scene.StepAsync("wf-3", async () =>
        {
            await ClosePanelAsync(scene);
            await ShowKindAsync(scene, "Tasks");
            await AddActivityAsync(scene, "Email Task", lift: 345);
            await ClosePanelAsync(scene);

            // Fit the canvas to show both, then connect the event's Done outcome to the task.
            await scene.ClickAsync(scene.Page.Locator("[role=group][aria-label=Zoom] button").Last, pauseAfter: 700);
            await scene.DragToAsync(Node(scene, "Attendance Exception Raised").Locator("button.wfd-port[data-outcome=Done] .wfd-port-dot"), Node(scene, "Email Task"));
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("wf-4", async () =>
        {
            await scene.ClickAsync(Node(scene, "Email Task").Locator("button.wfd-node-edit"), pauseAfter: 900);
            await scene.TypeAsync(ActivityForm(scene).Locator("input[name='EmailTask.RecipientsExpression']"), "marcus.hill@example.com", 18);
            await scene.TypeAsync(ActivityForm(scene).Locator("input[name='EmailTask.SubjectExpression']"), "Attendance exception in Customer Support", 14);
            await ApplyAsync(scene);
            await ClosePanelAsync(scene);
            await ShowAsync(scene, Node(scene, "Attendance Exception Raised"), 1200);
            await ShowAsync(scene, Node(scene, "Email Task"), 1200);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true }).First, pauseAfter: 1200);
        });
    }

    // ----- 06: AI profile -----

    private static ILocator ToolGroup(Scene scene, string name) => scene.Page.Locator($"#tab-capabilities .tool-group[data-group-name='{name}'] h5").First;

    private static ILocator Tool(Scene scene, string name) => scene.Page.Locator($".tool-item[data-tool-name='{name}']").First;

    private static async Task CenterAsync(Scene scene, ILocator locator)
    {
        await locator.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(250);
        await scene.NudgeAsync();
    }

    private static ILocator Agent(Scene scene, string name) => scene.Page.Locator($".agent-item[data-agent-name='{name}']").First;

    private static ILocator WorkforceTool(Scene scene, string name) => scene.Page.Locator($".tool-group[data-group-name='Workforce'] .tool-item[data-tool-name='{name}']").First;

    private static async Task AiAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/profiles");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ai-1", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Profiles");
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Workforce assistant")));
            await scene.ClickAsync(scene.Page.Locator("a[href='#tab-capabilities']").First, pauseAfter: 700);
            await CenterAsync(scene, Agent(scene, "My Work Agent"));
            await ShowAsync(scene, Agent(scene, "My Work Agent"), 1800);
            await CenterAsync(scene, ToolGroup(scene, "Workforce"));
            await ShowAsync(scene, ToolGroup(scene, "Workforce"), 1800);
        });

        await scene.StepAsync("ai-2", async () =>
        {
            foreach (var tool in new[] { "Who is working", "My schedule", "My time-off balance", "Request time off", "Find cover", "Decide time-off request", "Prepare timesheets" })
            {
                await CenterAsync(scene, WorkforceTool(scene, tool));
                await ShowAsync(scene, WorkforceTool(scene, tool), 650);
            }

            foreach (var tool in new[] { "Who is working", "My schedule", "Request time off" })
            {
                await CenterAsync(scene, WorkforceTool(scene, tool));
                await scene.ClickAsync(WorkforceTool(scene, tool).Locator("input[type=checkbox]"), pauseAfter: 350);
            }

            await SubmitAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex("^\\s*Save\\s*$") }).First);
            await scene.PauseAsync(800);
        });
    }

    // ----- 07: deployment plan -----

    private static ILocator StepCard(Scene scene, string type)
        => Modal(scene).Locator($"a[href*='type={type}']").First.Locator("xpath=ancestor::*[contains(@class,'card')][1]");

    private static async Task OpenStepsAsync(Scene scene, string filter)
    {
        await scene.ClickAsync(scene.Page.Locator("main button").Filter(new() { HasTextRegex = new Regex("^\\s*Add Step\\s*$") }).First, pauseAfter: 900);
        await scene.TypeAsync(Modal(scene).Locator("input[type=search]").First, filter, 30);
        await scene.PauseAsync(600);
    }

    private static async Task DeploymentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/DeploymentPlan/Index", "/Admin/DeploymentPlan/Create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await ClickMenuAsync(scene, ["Tools", "Deployments"], "Plans");
            await SubmitAsync(scene, scene.Page.Locator("main a[href*='/Admin/DeploymentPlan/Create']").First);
            await scene.TypeAsync(scene.Page.Locator("input[name=Name]"), "Workforce setup", 12);
            await SubmitAsync(scene, scene.Page.Locator("main form button[type=submit]").Last);
            await OpenStepsAsync(scene, "Workforce");
            await ShowAsync(scene, StepCard(scene, "WorkforceSettingsDeploymentStep"), 500);
            await ShowAsync(scene, StepCard(scene, "WorkforceDeploymentStep"), 500);
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await SubmitAsync(scene, Modal(scene).Locator("a[href*='type=WorkforceSettingsDeploymentStep']").First);
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.GetByText("Exports shift templates, rotations and coverage requirements").First, 3500);
            await SubmitAsync(scene, scene.Page.Locator("main form button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("dep-3", async () =>
        {
            await OpenStepsAsync(scene, "Workforce");
            await SubmitAsync(scene, Modal(scene).Locator("a[href*='type=WorkforceDeploymentStep']").First);
            await scene.PauseAsync(500);
            await scene.ClickAsync(scene.Page.Locator("#WorkforceDeploymentStep_IncludeWorkers"), pauseAfter: 700);
            await ShowAsync(scene, scene.Page.GetByText("Sensitive details, such as the date of birth, are left out.").First, 2200);
            await SubmitAsync(scene, scene.Page.Locator("main form button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
            await scene.PauseAsync(1500);
        });
    }
}

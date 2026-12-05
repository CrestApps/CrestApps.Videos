using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Staff, Teams and Skills: Reports, Workflows and Deployment video, one method per "clip" of storyboard.json.
/// The site is seeded outside the capture (the staff, teams and skills of the earlier videos, one manager change, a Staff assistant
/// AI profile, and no workflow, report or deployment plan: see README.md).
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
        ("04-staff-events", StaffEventsAsync),
        ("05-skills-events", SkillsEventsAsync),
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

        await scene.PauseAsync(450);
    }

    private static async Task ReportsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/reports/designs", "/Admin/reports/builder/create", "/Admin/Reports/view/skills-skill-holders");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await ClickMenuAsync(scene, ["Reports"], "Report Builder");
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "New Report" }).First);
            await scene.PauseAsync(400);
            await OpenDataSetPickerAsync(scene, "Staff");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await AddDataSetAsync(scene, 0);

            // Walk down the fields of the data set, then back up.
            var list = ReportField(scene, "Job title");
            await scene.MoveToAsync(list);
            await scene.ScrollAsync(0, 330, 16);
            await scene.PauseAsync(1000);
            await scene.ScrollAsync(0, -330, 16);

            await ToColumnsAsync(scene, "Main team");
            await ToColumnsAsync(scene, "Employment");
            await scene.MoveToAsync(ReportField(scene, "Employment"));
            await scene.ScrollAsync(0, 400, 16);
            await ToColumnsAsync(scene, "Number of rows", drag: false);
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("rep-3", async () =>
        {
            await scene.NavigateAsync("/Admin/reports/builder/create");
            await scene.PauseAsync(400);
            await OpenDataSetPickerAsync(scene, "Staff");
            await scene.PauseAsync(300);
            await AddDataSetAsync(scene, 1);

            foreach (var label in new[] { "Staff member", "What changed", "From", "To" })
            {
                await ToColumnsAsync(scene, label, drag: false);
            }

            await scene.PauseAsync(500);
        });

        await scene.StepAsync("rep-4", async () =>
        {
            await scene.NavigateAsync("/Admin/reports/builder/create");
            await scene.PauseAsync(400);
            await OpenDataSetPickerAsync(scene, "Skills");
            await scene.HighlightAsync(DataSetCard(scene, "Certifications"));
            await scene.PauseAsync(2800);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(DataSetCard(scene, "Certificates"));
            await scene.PauseAsync(2800);
            await scene.ClearHighlightsAsync();
            await AddDataSetAsync(scene, 1);

            var field = ReportField(scene, "Number");
            await scene.MoveToAsync(field);
            await scene.ScrollAsync(0, 260, 24);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("rep-5", async () =>
        {
            await ClickMenuAsync(scene, ["Reports", "Operations"], "Skill holders");
            await scene.PauseAsync(1800);

            var filter = scene.Page.Locator("select[name='ReportFilter.Category']");
            await scene.HighlightAsync(filter, "Category (framework)");
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(filter, "Heating", 800);

            var show = scene.Page.Locator("main button[type=submit]").Filter(new() { HasTextString = "Show" }).First;

            if (!scene.Page.Url.Contains("Heating"))
            {
                await SubmitAsync(scene, show);
            }

            await scene.PauseAsync(900);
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
        await ActivityCard(scene, name).EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(500);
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

    private static async Task StaffEventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Workflows/Types", "/Admin/Workflows/Types/Create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ev-1", async () =>
        {
            await CreateWorkflowAsync(scene, "Welcome a new hire");
            await ShowKindAsync(scene, "Events");
            await ExpandCategoryAsync(scene, "Staff");
            await CenterCardAsync(scene, "Staff Member Left");
            await scene.PauseAsync(300);
        });

        await scene.StepAsync("ev-2", async () =>
        {
            await CenterCardAsync(scene, "Staff Member Hired");
            await scene.HighlightAsync(ActivityCard(scene, "Staff Member Hired"));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await CenterCardAsync(scene, "Staff Member Left");
            await scene.HighlightAsync(ActivityCard(scene, "Staff Member Left"));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await AddActivityAsync(scene, "Staff Member Hired");
            await scene.PauseAsync(1800);
            await ApplyAsync(scene);
            await ClosePanelAsync(scene);
        });

        await scene.StepAsync("ev-3", async () =>
        {
            await ExpandCategoryAsync(scene, "Staff");
            await CenterCardAsync(scene, "Staff Manager Changed");
            await scene.HighlightAsync(ActivityCard(scene, "Staff Manager Changed"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await AddActivityAsync(scene, "Staff Manager Changed", grow: false);
            await scene.PauseAsync(1500);
            await ApplyAsync(scene);
            await ClosePanelAsync(scene);
            // The new event sits below the first one: fit the canvas to show both.
            await scene.ClickAsync(scene.Page.Locator("[role=group][aria-label=Zoom] button").Last, pauseAfter: 900);

            var first = Node(scene, "Staff Member Hired");
            await scene.MoveToAsync(first, 85, 12);
            await scene.HighlightAsync(first);
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task SkillsEventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Workflows/Types", "/Admin/Workflows/Types/Create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sk-1", async () =>
        {
            await CreateWorkflowAsync(scene, "Certificate reminders");
            await ShowKindAsync(scene, "Events");
            await ExpandCategoryAsync(scene, "Skills");
            await CenterCardAsync(scene, "Certificate Expiring");
            await scene.HighlightAsync(ActivityCard(scene, "Certificate Expiring"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await CenterCardAsync(scene, "Certificate Expired");
            await scene.HighlightAsync(ActivityCard(scene, "Certificate Expired"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await CenterCardAsync(scene, "Skills Changed");
            await scene.HighlightAsync(ActivityCard(scene, "Skills Changed"));
            await scene.PauseAsync(1000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("sk-2", async () =>
        {
            await AddActivityAsync(scene, "Certificate Expiring");
            var types = scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "Nothing selected" }).Last;
            await scene.ClickAsync(types, pauseAfter: 600);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = "Gas safety" }).First, pauseAfter: 600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await scene.HighlightAsync(scene.Page.GetByText("Leave empty for every certification").First);
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await ApplyAsync(scene);
            await scene.PauseAsync(600);

            await ExpandCategoryAsync(scene, "Skills");
            await CenterCardAsync(scene, "Certificate Issued");
            await scene.HighlightAsync(ActivityCard(scene, "Certificate Issued"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await CenterCardAsync(scene, "Certificate Renewed");
            await scene.HighlightAsync(ActivityCard(scene, "Certificate Renewed"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await CenterCardAsync(scene, "Certificate Revoked");
            await scene.HighlightAsync(ActivityCard(scene, "Certificate Revoked"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await AddActivityAsync(scene, "Certificate Issued");
            await scene.HighlightAsync(scene.Page.GetByText("Certification types").Last);
            await scene.PauseAsync(1800);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("sk-3", async () =>
        {
            await ApplyAsync(scene);
            await ExpandCategoryAsync(scene, "Skills");
            await CenterCardAsync(scene, "Skills Changed");
            await scene.HighlightAsync(ActivityCard(scene, "Skills Changed"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await AddActivityAsync(scene, "Skills Changed");
            await scene.HighlightAsync(scene.Page.GetByText("The workflow input holds").Last);
            await scene.PauseAsync(2000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("sk-4", async () =>
        {
            await ApplyAsync(scene);
            await ClosePanelAsync(scene);
            await ShowKindAsync(scene, "Tasks");
            await ExpandCategoryAsync(scene, "Skills");
            await CenterCardAsync(scene, "Assign Skill");
            await scene.HighlightAsync(ActivityCard(scene, "Assign Skill"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await AddActivityAsync(scene, "Assign Skill", lift: 345);

            foreach (var label in new[] { "Held by", "User or worker id", "Skill", "Proficiency" })
            {
                var field = ActivityForm(scene).GetByRole(AriaRole.Textbox, new() { Name = label, Exact = true }).First;
                await scene.HighlightAsync(field, label);
                await scene.PauseAsync(1500);
                await scene.ClearHighlightsAsync();
            }

            var skill = ActivityForm(scene).GetByRole(AriaRole.Textbox, new() { Name = "Skill", Exact = true }).First;
            await scene.TypeAsync(skill, "Spanish");
            var level = ActivityForm(scene).GetByRole(AriaRole.Textbox, new() { Name = "Proficiency", Exact = true }).First;
            await scene.TypeAsync(level, "3");
            await scene.PauseAsync(1200);
        });
    }

    // ----- AI profile -----

    private static ILocator ToolGroup(Scene scene, string name) => scene.Page.Locator($"#tab-capabilities .tool-group[data-group-name='{name}'] h5").First;

    private static ILocator Tool(Scene scene, string name) => scene.Page.Locator($".tool-item[data-tool-name='{name}']").First;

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
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Staff assistant")));
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("a[href='#tab-capabilities']").First, pauseAfter: 900);

            foreach (var group in new[] { "Skills", "Staff", "Teams" })
            {
                await ScrollToAsync(scene, ToolGroup(scene, group), 130);
                await scene.HighlightAsync(ToolGroup(scene, group), group);
                await scene.PauseAsync(1300);
                await scene.ClearHighlightsAsync();
            }
        });

        await scene.StepAsync("ai-2", async () =>
        {
            await ScrollToAsync(scene, ToolGroup(scene, "Staff"), 130);
            await scene.HighlightAsync(Tool(scene, "Find staff"));
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Tool(scene, "Reporting line"));
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Tool(scene, "Find staff").Locator("input[type=checkbox]"), pauseAfter: 600);
            await scene.ClickAsync(Tool(scene, "Reporting line").Locator("input[type=checkbox]"), pauseAfter: 600);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("ai-3", async () =>
        {
            foreach (var tool in new[] { "Get Staff Member", "Save Staff Member", "Terminate Staff Member", "Delete Staff Member" })
            {
                await scene.MoveToAsync(Tool(scene, tool));
                await scene.PauseAsync(700);
            }

            await ScrollToAsync(scene, ToolGroup(scene, "Skills"), 130);
            await scene.PauseAsync(1200);
            await SubmitAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex("^\\s*Save\\s*$") }).First);
            await scene.PauseAsync(800);
        });
    }

    // ----- Deployment plan -----

    private static async Task AddStepAsync(Scene scene, string filter, string type)
    {
        await scene.ClickAsync(scene.Page.Locator("main button").Filter(new() { HasTextRegex = new Regex("^\\s*Add Step\\s*$") }).First, pauseAfter: 1000);
        await scene.TypeAsync(Modal(scene).Locator("input[type=search]").First, filter);
        await scene.PauseAsync(600);
        await scene.HighlightAsync(Modal(scene).Locator($"a[href*='type={type}']").First.Locator("xpath=ancestor::*[contains(@class,'card')][1]"));
        await scene.PauseAsync(900);
        await scene.ClearHighlightsAsync();
    }

    private static async Task DeploymentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/DeploymentPlan/Index", "/Admin/DeploymentPlan/Create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await scene.PauseAsync(500);
            await ClickMenuAsync(scene, ["Tools", "Deployments"], "Plans");
            await SubmitAsync(scene, scene.Page.Locator("main a[href*='/Admin/DeploymentPlan/Create']").First);
            await scene.PauseAsync(500);
            await scene.TypeAsync(scene.Page.Locator("input[name=Name]"), "People setup", 30);
            await scene.PauseAsync(300);
            await SubmitAsync(scene, scene.Page.Locator("main form button[type=submit]").Last);
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.Locator("main button").Filter(new() { HasTextRegex = new Regex("^\\s*Add Step\\s*$") }).First, pauseAfter: 1200);
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await scene.TypeAsync(Modal(scene).Locator("input[type=search]").First, "Teams");
            await scene.PauseAsync(900);
            await scene.HighlightAsync(Modal(scene).Locator("a[href*='type=TeamsDeploymentStep']").First.Locator("xpath=ancestor::*[contains(@class,'card')][1]"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await SubmitAsync(scene, Modal(scene).Locator("a[href*='type=TeamsDeploymentStep']").First);
            await scene.PauseAsync(900);
            await scene.HighlightAsync(scene.Page.GetByText("Exports every team, with its parent by name").First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await SubmitAsync(scene, scene.Page.Locator("main form button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
            await scene.PauseAsync(900);

            await AddStepAsync(scene, "Staff", "StaffDeploymentStep");
            await SubmitAsync(scene, Modal(scene).Locator("a[href*='type=StaffDeploymentStep']").First);
            await scene.PauseAsync(900);
            await scene.HighlightAsync(scene.Page.GetByLabel("Include sensitive data").First.Locator("xpath=ancestor::*[contains(@class,'form-check') or contains(@class,'mb-3')][1]"));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await SubmitAsync(scene, scene.Page.Locator("main form button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("dep-3", async () =>
        {
            await AddStepAsync(scene, "Skills", "SkillsDeploymentStep");
            await SubmitAsync(scene, Modal(scene).Locator("a[href*='type=SkillsDeploymentStep']").First);
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.GetByLabel("Include the skills people hold").First, pauseAfter: 700);
            await scene.ClickAsync(scene.Page.GetByLabel("Include the certificates people hold").First, pauseAfter: 900);
            await SubmitAsync(scene, scene.Page.Locator("main form button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
            await scene.PauseAsync(1500);
        });
    }
}

using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Approvals: Reminders and Automation video, one method per "clip" of storyboard.json. They start from
/// the Contoso site described in README.md and run in order: 03-recipe adds the reminder workflow, 04-workflow enables
/// it, 05-events and 06-tasks use a workflow of their own, the rest only look.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-recipe", RecipeAsync),
        ("04-workflow", WorkflowAsync),
        ("05-events", EventsAsync),
        ("06-tasks", TasksAsync),
        ("07-preferences", PreferencesAsync),
        ("08-control", ControlAsync),
        ("09-data", DataAsync),
    ];

    private const string ReminderName = "Remind approvers of pending requests";

    private static string State(string user) => Path.Combine(Root, $"state-{user}.json");

    // Signs priya in and keeps her session in state-priya.json (the recorder's `prepare`).
    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new BrowserNewContextOptions { ViewportSize = new ViewportSize { Width = Scene.Width, Height = Scene.Height } });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(60_000);
        await page.GotoAsync(BaseUrl + "/Login");
        await page.Locator("#LoginForm_UserName").FillAsync("priya");
        await page.Locator("#LoginForm_Password").FillAsync(Password);
        await page.Locator("#LoginForm_Password").PressAsync("Enter");
        await page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await context.StorageStateAsync(new() { Path = State("priya") });
        await context.CloseAsync();
    }

    // Signs the scene's browser in as another user, between two steps (the cut is invisible).
    private static async Task SwitchUserAsync(Scene scene, string statePath)
    {
        using var document = System.Text.Json.JsonDocument.Parse(File.ReadAllText(statePath));
        var cookies = new List<Cookie>();

        foreach (var c in document.RootElement.GetProperty("cookies").EnumerateArray())
        {
            cookies.Add(new Cookie
            {
                Name = c.GetProperty("name").GetString(),
                Value = c.GetProperty("value").GetString(),
                Domain = c.GetProperty("domain").GetString(),
                Path = c.GetProperty("path").GetString(),
                HttpOnly = c.GetProperty("httpOnly").GetBoolean(),
                Secure = c.GetProperty("secure").GetBoolean(),
            });
        }

        await scene.Context.ClearCookiesAsync();
        await scene.Context.AddCookiesAsync(cookies);
    }

    private static async Task MenuPathAsync(Scene scene, string[] groups, string href)
    {
        var nav = scene.Page.Locator("#left-nav");

        foreach (var group in groups)
        {
            var button = nav.Locator("button.nav-group-label, button.item-label").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(group)}\s*$") }).First;

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 400);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(nav.Locator($"a[href$='{href}']").First);
    }

    private static ILocator RowOf(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text, Visible = true }).Last;

    private static ILocator RowButton(Scene scene, string row, string name)
        => RowOf(scene, row).Locator("a, button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First;

    private static ILocator Bell(Scene scene) => scene.Page.Locator(".notification-navbar-container > button[aria-label='Notifications']").First;

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-header, legend").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }) }).Last;

    // Scrolls the page with the mouse wheel until the element is on screen.
    private static async Task ScrollToAsync(Scene scene, ILocator target, double margin = 140)
    {
        await target.WaitForAsync();

        for (var i = 0; i < 12; i++)
        {
            var box = await target.BoundingBoxAsync();
            var height = await scene.Page.EvaluateAsync<double>("() => window.innerHeight");

            if (box is null)
            {
                return;
            }

            if (box.Y >= margin && box.Y + Math.Min(box.Height, 300) <= height - 40)
            {
                return;
            }

            await ScrollAsync(scene, 0, Math.Clamp(box.Y - margin, -900, 900));
        }
    }

    // ----- The workflow designer -----

    private static ILocator Node(Scene scene, string title)
        => scene.Page.Locator(".wfd-node").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}", RegexOptions.Multiline) }).First;

    private static ILocator Panel(Scene scene) => scene.Page.Locator(".wfd-activity-panel").First;

    private static ILocator Category(Scene scene, string title)
        => scene.Page.Locator(".wfd-toolbox-category").Filter(new() { Has = scene.Page.Locator(".wfd-toolbox-category-title").Filter(new() { HasTextString = title }) }).First;

    private static ILocator ToolboxCard(Scene scene, string title)
        => scene.Page.Locator(".wfd-toolbox-card").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\b") }).First;

    private static async Task ShowToolboxAsync(Scene scene, string kind, string category)
    {
        await scene.ClickAsync(scene.Page.Locator(".wfd-toolbox-filters label, .wfd-toolbox-filters button").Filter(new() { HasTextRegex = new Regex($@"^\s*{kind}\s*$") }).First, pauseAfter: 700);
        var title = Category(scene, category).Locator(".wfd-toolbox-category-title");
        await scene.ClickAsync(title, pauseAfter: 900);
    }

    private static async Task ClosePanelAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator(".wfd-activity-panel-actions button").Last, pauseAfter: 700);
    }

    private static async Task OpenWorkflowAsync(Scene scene, string name)
    {
        await scene.ClickAndWaitForNavigationAsync(RowButton(scene, name, "Edit"));
        await scene.Page.Locator(".wfd-node").First.WaitForAsync();
        await scene.PauseAsync(1200);
    }

    // ----- 03-recipe -----

    private static async Task RecipeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rec-1", async () =>
        {
            await MenuPathAsync(scene, ["Tools"], "/Admin/Recipes");
            await scene.PauseAsync(700);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "remind");
            await scene.Page.Locator("#search-box").PressAsync("Enter");
            await scene.PauseAsync(1200);
            await scene.PauseAsync(900);
            var run = scene.Page.Locator("a[href*='approvals-reminder.recipe.json']").First;
            await ShowAsync(scene, run.Locator("xpath=ancestor::*[contains(@class,'list-group-item') or contains(@class,'card')][1]"), null, 2600);
            await scene.ClickAsync(run, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Yes\s*$") }).First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator(".alert, .toast, .message").Filter(new() { HasTextString = "has been run successfully" }).First, null, 1800);
        });

        await scene.StepAsync("rec-2", async () =>
        {
            await MenuPathAsync(scene, ["Design"], "/Admin/Workflows/Types");
            await scene.PauseAsync(900);
            await ShowAsync(scene, RowOf(scene, ReminderName), null, 2600);
        });
    }

    // ----- 04-workflow -----

    // Off camera: the timer runs every minute, a pay run is submitted, the reminder arrives, the timer goes back.
    private static async Task ReminderRoundAsync(IBrowser browser, string cron)
    {
        var context = await browser.NewContextAsync(new BrowserNewContextOptions { StorageStatePath = StatePath, ViewportSize = new ViewportSize { Width = Scene.Width, Height = Scene.Height } });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(60_000);

        async Task SetTimerAsync(string value)
        {
            await page.GotoAsync(BaseUrl + "/Admin/Workflows/Types");
            await page.Locator("li.list-group-item").Filter(new() { HasTextString = ReminderName }).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First.ClickAsync();
            await page.Locator(".wfd-node").First.WaitForAsync();
            await Task.Delay(1500);
            await page.Locator(".wfd-node").Filter(new() { HasTextString = "Timer Event" }).DblClickAsync();
            await page.GetByLabel("CRON Expression").FillAsync(value);
            await page.GetByRole(AriaRole.Button, new() { Name = "Apply" }).First.ClickAsync();
            await Task.Delay(600);
            await page.GetByRole(AriaRole.Button, new() { Name = "Publish" }).ClickAsync();
            await page.GetByText("was published as version").First.WaitForAsync();
        }

        await SetTimerAsync(cron);
        await page.GotoAsync(BaseUrl + "/Admin/payroll/pay-runs");
        await page.Locator("li.list-group-item").Filter(new() { HasTextString = "Regular pay 5" }).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Open\s*$") }).First.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        if (page.Url.Contains("confirm-password", StringComparison.OrdinalIgnoreCase))
        {
            await page.Locator("#Password").FillAsync(Password);
            await page.Locator("#Password").PressAsync("Enter");
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        await page.GetByRole(AriaRole.Button, new() { Name = "Submit for Approval" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var priya = await browser.NewContextAsync(new BrowserNewContextOptions { StorageStatePath = State("priya") });
        var inbox = await priya.NewPageAsync();
        var arrived = false;

        for (var i = 0; i < 24 && !arrived; i++)
        {
            await inbox.GotoAsync(BaseUrl + "/Admin/notifications");
            arrived = (await inbox.ContentAsync()).Contains("Waiting for your approval", StringComparison.Ordinal);

            if (!arrived)
            {
                await Task.Delay(8000);
            }
        }

        Console.WriteLine(arrived ? "  (the reminder arrived)" : "  (NO REMINDER ARRIVED)");
        await priya.CloseAsync();
        await SetTimerAsync("0 9 * * 1-5");
        await context.CloseAsync();
    }

    private static async Task WorkflowAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wf-1", async () =>
        {
            await OpenWorkflowAsync(scene, ReminderName);
            await ShowAsync(scene, Node(scene, "Approval Requested"), null, 1800);
            await ShowAsync(scene, Node(scene, "Timer Event"), null, 1800);
        });

        await scene.StepAsync("wf-2", async () =>
        {
            await ShowAsync(scene, Node(scene, "Get Approval Request"), null, 2600);
            await ShowAsync(scene, Node(scene, "Notify Specific Users Task"), null, 2200);
        });

        await scene.StepAsync("wf-3", async () =>
        {
            await scene.Page.Locator(".wfd-node").Filter(new() { HasTextString = "Timer Event" }).DblClickAsync();
            await scene.PauseAsync(1200);
            var cron = scene.Page.GetByLabel("CRON Expression");
            await cron.WaitForAsync();
            await scene.MoveToAsync(scene.Page.Locator(".wfd-activity-panel-body").First);
            await scene.ScrollAsync(0, 260);
            await scene.PauseAsync(600);
            await ShowAsync(scene, cron, null, 2400);
            await ClosePanelAsync(scene);
        });

        await scene.StepAsync("wf-4", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Tab, new() { Name = "Workflow" }), pauseAfter: 800);
            await scene.ClickAsync(scene.Page.Locator("#IsEnabled"), pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator("#IsEnabled").Locator("xpath=.."), null, 1200);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish" }), pauseAfter: 900);
            await ShowAsync(scene, scene.Page.GetByText("was published as version").First, null, 1200);
        });

        await scene.StepAsync("wf-5", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await ReminderRoundAsync(browser, "* * * * *");
                await SwitchUserAsync(scene, State("priya"));
                await scene.OpenAsync("/Admin");
            });

            await scene.ClickAsync(Bell(scene), pauseAfter: 900);
            var notice = scene.Page.Locator(".notification-navbar-container .dropdown-menu a").Filter(new() { HasTextString = "Waiting for your approval" }).First;
            await ShowAsync(scene, notice, null, 2600);
            await scene.ClickAndWaitForNavigationAsync(notice);
            await scene.PauseAsync(1000);
        });
    }

    // ----- 05-events -----

    private static async Task EventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ev-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Create Workflow\s*$") }).First);
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Tell finance about rejected pay runs");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form button[type=submit]").Last);
            await scene.Page.Locator(".wfd-toolbox-category").First.WaitForAsync();
            await scene.PauseAsync(1500);
            await ShowToolboxAsync(scene, "Events", "Approvals");
            await ShowAsync(scene, Category(scene, "Approvals"), null, 3600);
        });

        await scene.StepAsync("ev-2", async () =>
        {
            await ShowAsync(scene, ToolboxCard(scene, "Approval Partly Approved"), null, 2800);
            await ShowAsync(scene, ToolboxCard(scene, "Approval Stage Approved"), null, 2800);
        });

        await scene.StepAsync("ev-3", async () =>
        {
            await scene.ClickAsync(ToolboxCard(scene, "Approval Rejected"), pauseAfter: 1500);
            var type = Panel(scene).GetByLabel("Approval type");
            await type.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, type.Locator("xpath=.."), null, 2600);
            await scene.TypeAsync(type, "PayRun");
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Apply" }).First, pauseAfter: 1400);
        });
    }

    // ----- 06-tasks -----

    private static async Task TasksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.StartCaptureAsync();

        await scene.StepAsync("task-1", async () =>
        {
            await OpenWorkflowAsync(scene, "Tell finance about rejected pay runs");
            await ShowToolboxAsync(scene, "Tasks", "Approvals");
            await ShowAsync(scene, Category(scene, "Approvals"), null, 3000);
        });

        await scene.StepAsync("task-2", async () =>
        {
            await scene.ClickAsync(ToolboxCard(scene, "Request Approval"), pauseAfter: 1500);

            foreach (var label in new[] { "Approval type", "Policy (id or technical name)", "Subject id", "Access scope", "Subject page", "Amount" })
            {
                var block = Panel(scene).GetByLabel(label, new() { Exact = true }).First.Locator("xpath=..");
                await block.EvaluateAsync("e => { const b = document.querySelector('.wfd-activity-panel-body'); b.scrollTop += e.getBoundingClientRect().top - b.getBoundingClientRect().top - 24; }");
                await scene.PauseAsync(400);
                await ShowAsync(scene, block, null, 1300);
            }

            await scene.Page.Locator(".wfd-activity-panel-body").EvaluateAsync("e => e.scrollTop = 0");
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.Locator(".wfd-activity-panel-actions button").First, pauseAfter: 900);

            var confirm = scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*(Delete|Yes|Ok|Remove)\s*$") }).First;

            if (await confirm.CountAsync() > 0)
            {
                await scene.ClickAsync(confirm, pauseAfter: 900);
            }
        });

        await scene.StepAsync("task-3", async () =>
        {
            foreach (var title in new[] { "Approve Request", "Reject Request", "Get Approval Request" })
            {
                await ShowAsync(scene, ToolboxCard(scene, title), null, 2600);
            }
        });
    }

    // ----- 07-preferences -----

    private static async Task PreferencesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pref-1", async () =>
        {
            await MenuPathAsync(scene, ["Access Control"], "/Admin/Users/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "priya" }).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await scene.PauseAsync(900);
            var card = CardOf(scene, "Notifications");
            await ScrollToAsync(scene, card, 160);
            await ShowAsync(scene, card.Locator("table").First, null, 2200);

            foreach (var kind in new[] { "Approvals to decide", "Approval decisions" })
            {
                await ShowAsync(scene, card.Locator("tr").Filter(new() { HasTextString = kind }).First, null, 3000);
            }
        });
    }

    // ----- 08-control -----

    private static async Task ControlAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ctl-1", async () =>
        {
            await MenuPathAsync(scene, ["Access Control"], "/Admin/Roles/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/Roles/Edit/Payroll%20administrator']").First);
            await scene.PauseAsync(900);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "approval");
            await scene.PauseAsync(1200);
            var group = scene.Page.Locator("table").Filter(new() { HasTextString = "Manage approval policies" }).First;
            await ScrollToAsync(scene, group, 200);

            foreach (var name in new[] { "Manage approval policies", "View approval requests", "Manage approval requests" })
            {
                await ShowAsync(scene, group.Locator("tr").Filter(new() { HasTextString = name }).First, null, 1700);
            }
        });

        await scene.StepAsync("ctl-2", async () =>
        {
            await MenuPathAsync(scene, ["Tools"], "/Admin/AuditTrail");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Approval policy" }).First, null, 3200);
        });
    }

    // ----- 09-data -----

    private static ILocator DesignerField(Scene scene, string label)
        => scene.Page.Locator($".report-designer-field[data-field-key=\"Approvalrequests.{label}\"]");

    private static ILocator Shelf(Scene scene, string kind) => scene.Page.Locator($".report-designer-shelf-zone[data-shelf={kind}]");

    private static async Task DragColumnAsync(Scene scene, string label)
    {
        var pills = Shelf(scene, "columns").Locator(".report-designer-pill");
        var before = await pills.CountAsync();

        for (var attempt = 0; attempt < 3; attempt++)
        {
            await scene.DragToAsync(DesignerField(scene, label), Shelf(scene, "columns"));
            await scene.PauseAsync(1200);

            if (await pills.CountAsync() > before)
            {
                return;
            }

            Console.WriteLine($"  (the drop of {label} did not take, attempt {attempt + 1})");
        }
    }

    private static async Task DataAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("data-1", async () =>
        {
            await MenuPathAsync(scene, ["Reports"], "/Admin/reports/designs");
            await scene.PauseAsync(400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "New Report" }).First);
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add data set" }).First, pauseAfter: 600);
            await scene.ClickAsync(scene.Page.Locator(".modal.show nav .nav-link").Filter(new() { HasTextRegex = new Regex(@"^\s*Approvals") }).First, pauseAfter: 900);
            var card = scene.Page.Locator(".modal.show .card").Filter(new() { Has = scene.Page.Locator(".card-title").Filter(new() { HasTextRegex = new Regex(@"^\s*Approval requests\s*$") }) }).First;
            await ShowAsync(scene, card, null, 2800);
            await scene.ClickAsync(card.Locator(".card-footer button").First, pauseAfter: 600);
            await scene.Page.GetByText("Draft saved").First.WaitForAsync(new() { Timeout = 20_000 });
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".report-designer-data").First, null, 2400);
            await DragColumnAsync(scene, "Title");
            await DragColumnAsync(scene, "Status");
            await DragColumnAsync(scene, "DecidedBy");
            await DragColumnAsync(scene, "HoursToDecide");
            await scene.MoveToAsync(scene.Page.GetByText("result rows").First);
            await scene.ScrollAsync(0, 600);
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("data-2", async () =>
        {
            await MenuPathAsync(scene, ["Tools", "Deployments"], "/Admin/DeploymentPlan/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Approvals to staging" }).First);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Step" }).First, pauseAfter: 900);
            var search = scene.Page.Locator(".modal.show #search-box").First;
            await scene.TypeAsync(search, "approval");
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator(".modal.show a[href*='ApprovalRequestsDeploymentStep']").Locator("xpath=ancestor::div[contains(concat(' ',@class,' '),' card ')][1]"), null, 2600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show a[href*='ApprovalRequestsDeploymentStep']").First);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("Every approval request you may view").First, null, 2400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).Last);
            await scene.PauseAsync(1800);
        });
    }
}

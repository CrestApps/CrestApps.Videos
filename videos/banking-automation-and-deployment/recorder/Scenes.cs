using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Banking Automation and Deployment video, one method per "clip" of storyboard.json. They start from
/// the site the other banking videos left (a workflow that marks stale checks, Audit Trail records); see README.md.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-stale", StaleAsync),
        ("04-settle", SettleAsync),
        ("05-events", EventsAsync),
        ("06-audit", AuditAsync),
        ("07-deploy", DeployAsync),
        ("08-reports", ReportsAsync),
    ];

    private const string Workflows = "/Admin/Workflows/Types";
    private const string AuditTrail = "/Admin/AuditTrail";
    private const string Plans = "/Admin/DeploymentPlan/Index";
    private const string Reports = "/Admin/reports/designs";

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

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

    private static ILocator RowOf(Scene scene, params string[] texts)
    {
        var rows = scene.Page.Locator("li.list-group-item, tr");

        foreach (var text in texts)
        {
            rows = rows.Filter(new() { HasTextString = text });
        }

        return rows.Last;
    }

    private static ILocator RowButton(Scene scene, string row, string name)
        => RowOf(scene, row).Locator("a, button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First;

    private static ILocator Hint(Scene scene, string text) => scene.Page.GetByText(text).First;

    private static ILocator AddButton(Scene scene, string name = "Add Bank Account")
        => scene.Page.Locator("a.btn, button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First;

    private static ILocator SaveBtn(Scene scene) => scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).Last;

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card, fieldset, .ta-card").Filter(new() { Has = scene.Page.Locator("h1,h2,h3,h4,h5,h6,.card-header,legend").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }) }).Last;

    // The picker with a live search (bootstrap-select): open it, type, pick an option.
    private static async Task PickOwnerAsync(Scene scene, string buttonText, string search, string option)
    {
        await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = buttonText }).First, pauseAfter: 700);
        await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show .bs-searchbox input").First, search, delay: 110);
        await scene.PauseAsync(1600);
        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = option }).First, pauseAfter: 800);
    }

    // Off the camera: the list, then a row's Edit.
    private static async Task OpenEditOffCameraAsync(Scene scene, string listPath, string row)
    {
        await scene.Page.GotoAsync(BaseUrl + listPath);
        await RowButton(scene, row, "Edit").ClickAsync();
        await scene.Page.WaitForURLAsync(url => url.Contains("/edit/", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private static string State(string user) => Path.Combine(Root, $"state-{user}.json");

    // Signs a fake user in off the camera, and saves the session as state-<user>.json in the workspace.
    private static async Task SaveSignInAsync(IBrowser browser, string user)
    {
        var context = await browser.NewContextAsync(new BrowserNewContextOptions { ViewportSize = new ViewportSize { Width = Scene.Width, Height = Scene.Height } });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(60_000);
        await page.GotoAsync(BaseUrl + "/Login");
        await page.Locator("#LoginForm_UserName").FillAsync(user);
        await page.Locator("#LoginForm_Password").FillAsync(Password);
        await page.Locator("#LoginForm_Password").PressAsync("Enter");
        await page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await context.StorageStateAsync(new() { Path = State(user) });
        await context.CloseAsync();
    }

    // The confirmation dialog of the admin: its last button confirms.
    private static async Task ConfirmAsync(Scene scene)
        => await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show .modal-footer button").Last);

    private static async Task RowMenuAsync(Scene scene, string row, string item)
    {
        await scene.ClickAsync(RowOf(scene, row).Locator("button.actions, button.dropdown-toggle").First, pauseAfter: 900);
        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(item)}\s*$") }).First, pauseAfter: 1400);
    }

    // A date box takes its digits segment by segment, so the click goes on the month, the left part of the box.
    private static async Task TypeDateAsync(Scene scene, ILocator box, string digits)
    {
        await scene.ClickAsync(box, offsetX: -48, pauseAfter: 400);
        await scene.Page.Keyboard.TypeAsync(digits, new() { Delay = 120 });
        await scene.PauseAsync(500);
    }

    private static ILocator Notice(Scene scene, string text)
        => scene.Page.Locator(".notification, .alert, .toast, .message-error").Filter(new() { HasTextString = text }).First;




    private static ILocator ActionsMenu(Scene scene) => scene.Page.Locator(".actions-menu.show").First;

    private static ILocator CheckRow(Scene scene, params string[] texts) => RowOf(scene, texts);

    // Opens the Actions of a row and clicks one of its items.
    private static async Task CheckActionAsync(Scene scene, ILocator row, string item, bool confirm, bool navigates = false)
    {
        await scene.ClickAsync(row.Locator("button.actions, button.dropdown-toggle").First, pauseAfter: 1000);
        var entry = ActionsMenu(scene).Locator("a, button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(item)}\s*$") }).First;

        if (navigates)
        {
            await scene.ClickAndWaitForNavigationAsync(entry);
            return;
        }

        await scene.ClickAsync(entry, pauseAfter: 1400);

        if (confirm)
        {
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-body").First, item, 3000);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1400);
        }
    }

    private static ILocator StatusFilter(Scene scene) => scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "All statuses" }).First;

    // ----- workflow editor helpers (the same editor as the AI workflows video) -----

    private static ILocator Node(Scene scene, string title) => scene.Page.Locator("main [role=group].wfd-node").Filter(new() { HasTextString = title }).First;

    private static ILocator Outcome(ILocator node, string name) => node.Locator("button[aria-label^='Outcome " + name + ":']").First;

    private static ILocator AddCard(Scene scene, string title) => scene.Page.Locator("button[aria-label='Add " + title + "']").First;

    private static ILocator ToolboxTab(Scene scene, string name) => scene.Page.Locator(".wfd-toolbox label").Filter(new() { HasTextRegex = new Regex("^\\s*" + name + "\\s*$") }).First;

    private static ILocator GroupTitle(Scene scene, string title) => scene.Page.Locator(".wfd-toolbox-category-title").Filter(new() { HasTextString = title }).First;

    private static ILocator ApplyButton(Scene scene) => scene.Page.GetByRole(AriaRole.Button, new() { Name = "Apply", Exact = true }).First;

    private static ILocator FitZoom(Scene scene) => scene.Page.Locator("[role=group][aria-label=Zoom] button").Last;

    private static async Task ClosePanelAsync(Scene scene)
        => await scene.ClickAsync(scene.Page.Locator("button[aria-label='Close the activity panel']").First, pauseAfter: 600);

    // The panel of an activity opens as a short strip below the canvas: pull it up.
    private static async Task GrowPanelAsync(Scene scene, double lift = 250)
    {
        var separator = scene.Page.Locator("[role=separator][aria-label='Resize the activity panel']");
        await separator.WaitForAsync();
        var box = await separator.BoundingBoxAsync();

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

    // The editor remembers an activity list and a side panel that were collapsed: open the list, close the side panel.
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

    private static async Task WaitForEditorAsync(Scene scene)
        => await scene.OffCameraAsync(async () => await scene.Page.Locator("button.wfd-toolbox-toggle").First.WaitForAsync(new() { Timeout = 60000 }), 600);

    private static async Task ClearAsync(Scene scene, string id)
        => await scene.Page.Locator("#" + id).FillAsync(string.Empty);

    // Off the camera: delete a workflow a failed take left behind.
    private static async Task DeleteWorkflowOffCameraAsync(Scene scene, string name)
    {
        await scene.Page.GotoAsync(BaseUrl + Workflows);

        while (await RowOf(scene, name).CountAsync() > 0 && await scene.Page.Locator("li.list-group-item, tr").Filter(new() { HasTextString = name }).CountAsync() > 0)
        {
            await RowButton(scene, name, "Delete").ClickAsync();
            await scene.Page.Locator(".modal.show .modal-footer button").Last.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.Page.GotoAsync(BaseUrl + Workflows);
        }
    }

    // Create Workflow: the name, then "Create and open the editor".
    private static async Task CreateWorkflowAsync(Scene scene, string name)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Create Workflow" }).First);
        await scene.PauseAsync(900);
        await scene.TypeAsync(scene.Page.Locator("#Name"), name, delay: 70);
        await scene.PauseAsync(800);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Create and open" }).First);
        await WaitForEditorAsync(scene);
        await PrepareEditorAsync(scene);
    }

    // ----- 03-stale -----

    private static async Task StaleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("stale-1", async () =>
        {
            await MenuPathAsync(scene, ["Design"], Workflows);
            await scene.PauseAsync(1400);
            await ShowAsync(scene, RowOf(scene, "Mark stale checks daily"), "The workflow that marks stale checks", 2200);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Mark stale checks daily", "Edit"));
            await WaitForEditorAsync(scene);
            await PrepareEditorAsync(scene);
            await scene.PauseAsync(1200);
            await OpenNodeAsync(scene, "Timer Event", 280);
            await ShowAsync(scene, scene.Page.Locator("#TimerEvent_CronExpression"), "CRON Expression: every day at six", 3600);
        });

        await scene.StepAsync("stale-2", async () =>
        {
            await ClosePanelAsync(scene);
            await OpenNodeAsync(scene, "Mark Stale Checks", 280);
            await scene.Page.Locator("#MarkStaleChecksTask_AgeInDays").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.Locator("#MarkStaleChecksTask_AgeInDays"), "Days until a check is stale", 3400);
            await ShowAsync(scene, Hint(scene, "A printed check whose check date"), "When a check becomes stale", 4200);
        });

        await scene.StepAsync("stale-3", async () =>
        {
            await ClosePanelAsync(scene);
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Instances") }).First);
            await scene.PauseAsync(3500);
        });
    }

    // ----- 04-settle -----

    private static async Task SettleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await DeleteWorkflowOffCameraAsync(scene, "Settle bank file batches");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await MenuPathAsync(scene, ["Design"], Workflows);
            await scene.PauseAsync(1000);
            await CreateWorkflowAsync(scene, "Settle bank file batches");
            await scene.ClickAsync(GroupTitle(scene, "Background"), pauseAfter: 900);
            await scene.ClickAsync(AddCard(scene, "Timer Event"), pauseAfter: 900);
            await GrowPanelAsync(scene, 280);
            await ClearAsync(scene, "TimerEvent_CronExpression");
            await scene.TypeAsync(scene.Page.Locator("#TimerEvent_CronExpression"), "0 7 * * *", delay: 90);
            await scene.PauseAsync(1400);
            await scene.ClickAsync(ApplyButton(scene), pauseAfter: 1200);
            await ClosePanelAsync(scene);
        });

        await scene.StepAsync("set-2", async () =>
        {
            await scene.ClickAsync(ToolboxTab(scene, "Tasks"), pauseAfter: 700);
            await scene.ClickAsync(GroupTitle(scene, "Disbursements"), pauseAfter: 1200);
            await scene.ClickAsync(AddCard(scene, "Settle Disbursement Batches"), pauseAfter: 900);
            await GrowPanelAsync(scene, 280);
            await scene.Page.Locator("#SettleDisbursementBatchesTask_AgeInDays").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.Locator("#SettleDisbursementBatchesTask_AgeInDays"), "Days after release", 2600);
        });

        await scene.StepAsync("set-3", async () =>
        {
            await ShowAsync(scene, Hint(scene, "A released batch older than this"), "What the task does each day", 4500);
            await scene.ClickAsync(ApplyButton(scene), pauseAfter: 1200);
            await ClosePanelAsync(scene);
            await scene.ClickAsync(FitZoom(scene), pauseAfter: 900);
            await scene.DragToAsync(Outcome(Node(scene, "Timer Event"), "Done"), Node(scene, "Settle Disbursement Batches"));
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("button.publish, button:has-text('Publish')").First, pauseAfter: 2500);
        });
    }

    // ----- 05-events -----

    private static async Task EventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await DeleteWorkflowOffCameraAsync(scene, "Tell payroll about verified accounts");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("evt-1", async () =>
        {
            await MenuPathAsync(scene, ["Design"], Workflows);
            await scene.PauseAsync(1000);
            await CreateWorkflowAsync(scene, "Tell payroll about verified accounts");
            await scene.ClickAsync(ToolboxTab(scene, "Events"), pauseAfter: 700);
            await scene.ClickAsync(GroupTitle(scene, "Banking"), pauseAfter: 1200);
            await ShowAsync(scene, AddCard(scene, "Bank Account Changed"), "Bank Account Changed", 2600);
            await ShowAsync(scene, AddCard(scene, "Bank Account Status Changed"), "Bank Account Status Changed", 2600);
        });

        await scene.StepAsync("evt-2", async () =>
        {
            await scene.ClickAsync(AddCard(scene, "Bank Account Status Changed"), pauseAfter: 900);
            await GrowPanelAsync(scene, 300);
            await scene.SelectAsync(scene.Page.Locator("#BankAccountStatusChangedEvent_Status"), "Verified", 900);
            await ShowAsync(scene, Hint(scene, "It never holds a number"), "Events never carry a number", 4200);
        });

        await scene.StepAsync("evt-3", async () =>
        {
            await ClosePanelAsync(scene);
            await scene.ClickAsync(GroupTitle(scene, "Checks"), pauseAfter: 1600);
            await scene.ClickAsync(GroupTitle(scene, "Disbursements"), pauseAfter: 1600);
            await GroupTitle(scene, "Disbursements").ScrollIntoViewIfNeededAsync();
            await scene.Page.Mouse.WheelAsync(0, 500);
            await scene.PauseAsync(2500);
        });
    }

    // ----- 06-audit -----

    private static async Task FilterByCategoryAsync(Scene scene, string category)
    {
        var select = scene.Page.Locator("select").Filter(new() { HasText = "All categories" }).First;
        await scene.SelectAsync(select, category, 1400);
    }

    private static async Task AuditAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("aud-1", async () =>
        {
            await MenuPathAsync(scene, ["Tools"], AuditTrail);
            await scene.PauseAsync(1400);
            await FilterByCategoryAsync(scene, "Banking");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, RowOf(scene, "Bank account number shown"), "Bank account number shown", 2400);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Bank account number shown", "Details"));
            await scene.PauseAsync(3500);
        });

        await scene.StepAsync("aud-2", async () =>
        {
            await scene.NavigateAsync(AuditTrail + "?q=category:Banking");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, RowOf(scene, "Bank account added"), "An account added", 2200);
            await ShowAsync(scene, RowOf(scene, "Bank account status changed"), "A status changed", 2200);
            await ShowAsync(scene, RowOf(scene, "Bank account removed"), "An account removed", 2200);
        });

        await scene.StepAsync("aud-3", async () =>
        {
            await FilterByCategoryAsync(scene, "Checks");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, RowOf(scene, "Check edited"), "Check edited", 2600);
            await FilterByCategoryAsync(scene, "Disbursements");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, RowOf(scene, "Bank file sent"), "Bank file sent", 2600);
        });

        await scene.StepAsync("aud-4", async () =>
        {
            await MenuPathAsync(scene, ["Settings"], "/Admin/Settings/AuditTrail");
            await scene.PauseAsync(2200);
            await scene.Page.Mouse.WheelAsync(0, 300);
            await scene.PauseAsync(3000);
        });
    }

    // ----- 07-deploy -----

    private static async Task DeletePlanOffCameraAsync(Scene scene, string name)
    {
        await scene.Page.GotoAsync(BaseUrl + Plans);

        while (await scene.Page.Locator("li.list-group-item, tr").Filter(new() { HasTextString = name }).CountAsync() > 0)
        {
            await RowButton(scene, name, "Delete").ClickAsync();
            await scene.Page.Locator(".modal.show .modal-footer button").Last.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.Page.GotoAsync(BaseUrl + Plans);
        }
    }

    // Add Step, the tab Finance, then the Add button of a step.
    private static async Task AddStepAsync(Scene scene, string type, string title)
    {
        await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Add Step\s*$") }).First, pauseAfter: 1200);
        await scene.ClickAsync(scene.Page.Locator(".modal.show a[href='#finance']").First, pauseAfter: 1200);
        var card = scene.Page.Locator(".modal.show .col.item:visible").Filter(new() { Has = scene.Page.Locator("a[href*='type=" + type + "']") }).First;
        await ShowAsync(scene, card, title, 1800);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show a[href*='type=" + type + "']").First);
    }

    private static async Task DeployAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await DeletePlanOffCameraAsync(scene, "Banking to new site");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await MenuPathAsync(scene, ["Tools", "Deployments"], Plans);
            await scene.PauseAsync(1400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Add Deployment Plan" }).First);
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Banking to new site", delay: 80);
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Create\s*$") }).Last);
            await scene.PauseAsync(1000);
            await AddStepAsync(scene, "BankAccountsDeploymentStep", "Bank accounts");
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("#BankAccountsDeploymentStep_IncludeSensitiveData"), "Left unticked", 3200);
            await ShowAsync(scene, Hint(scene, "The routing and account numbers are written in clear text"), "Every exported number is recorded", 4800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Create\s*$") }).Last);
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("dep-3", async () =>
        {
            await AddStepAsync(scene, "CheckRegisterDeploymentStep", "Check register");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Create\s*$") }).Last);
            await scene.PauseAsync(1200);
            await AddStepAsync(scene, "DisbursementsDeploymentStep", "Disbursements");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Create\s*$") }).Last);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("dep-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Execute\s*$") }).First, pauseAfter: 1600);
            await scene.ClickAsync(scene.Page.Locator(".modal.show .btn-primary, .modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Select\s*$") }).First, pauseAfter: 3500);
            await scene.ClickAsync(scene.Page.Locator(".modal.show .modal-footer button").Filter(new() { HasTextString = "Cancel" }).First, pauseAfter: 1000);
            await MenuPathAsync(scene, ["Tools", "Deployments"], "/Admin/DeploymentPlan/Import/Index");
            await scene.PauseAsync(4000);
        });
    }

    // ----- 08-reports -----

    private static async Task ReportsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await MenuPathAsync(scene, ["Reports"], Reports);
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "New Report" }).First);
            await scene.PauseAsync(1800);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add data set" }).First, pauseAfter: 1400);
            var modal = scene.Page.Locator(".modal.show");
            await scene.ClickAsync(modal.Locator("button, a, label").Filter(new() { HasTextRegex = new Regex(@"^\s*Banking\s*1\s*$") }).First, pauseAfter: 1200);
            await ShowAsync(scene, modal.GetByText("Bank accounts", new() { Exact = true }).First, "Banking: Bank accounts", 2600);
            await scene.ClickAsync(modal.Locator("button, a, label").Filter(new() { HasTextRegex = new Regex(@"^\s*Checks\s*1\s*$") }).First, pauseAfter: 1200);
            await ShowAsync(scene, modal.GetByText("Check register", new() { Exact = true }).First, "Checks: Check register", 2600);
            await scene.ClickAsync(modal.Locator("button, a, label").Filter(new() { HasTextRegex = new Regex(@"^\s*Disbursements\s*1\s*$") }).First, pauseAfter: 1200);
            await ShowAsync(scene, modal.GetByText("Disbursements", new() { Exact = true }).Last, "Disbursements: Disbursements", 2600);
        });
    }
}

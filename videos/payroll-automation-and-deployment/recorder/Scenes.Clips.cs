using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // The id of the pay schedule "Every two weeks" (its Edit address ends with it).
    private const string PayScheduleId = "46vehrw7f1shx55yfm94qd8p1x";

    private static ILocator WfNode(Scene scene, string label) => scene.Page.Locator(".wfd-node[aria-label*='" + label + "']").First;

    private static ILocator WfCard(Scene scene, string name)
        => scene.Page.Locator(".wfd-toolbox-card").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(name) + "\\b"), Visible = true }).First;

    // Scrolls a card to the middle of its list, clear of the sticky header that covers the top.
    private static async Task CenterAsync(ILocator card)
    {
        await card.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await Task.Delay(250);
    }

    private static async Task WfFitAsync(Scene scene)
    {
        await scene.Page.Locator(".wfd-node").First.WaitForAsync();
        await scene.PauseAsync(600);
        await scene.ClickAsync(scene.Page.Locator("button[aria-label='Fit to content']"), pauseAfter: 700);
    }

    // Off camera: folds the toolbox's other categories away so the Payroll one fills it.
    private static Task OnlyPayrollAsync(Scene scene) => scene.OffCameraAsync(async () =>
    {
        await scene.Page.EvaluateAsync(@"() => {
            for (const b of document.querySelectorAll('button[data-cy^=toolbox-category-]')) {
                const payroll = /^\s*Payroll\b/.test(b.innerText);
                if (payroll !== (b.getAttribute('aria-expanded') === 'true')) b.click();
            }
        }");
        await Task.Delay(700);
    });

    private static async Task WfOpenSettingsAsync(Scene scene, string label)
    {
        await scene.ClickAsync(WfNode(scene, label).Locator(".wfd-node-edit"), pauseAfter: 900);
    }

    private static async Task WfClosePanelAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator("button[aria-label='Close the activity panel']"), pauseAfter: 600);
    }

    private static async Task WfApplyAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator("[id^=wfd-activity-] .ocd-form-apply").First, pauseAfter: 900);
    }

    // Highlights the toolbox cards one after the other, scrolling each into view.
    private static async Task WfWalkAsync(Scene scene, int milliseconds, params string[] names)
    {
        foreach (var name in names)
        {
            var card = WfCard(scene, name);
            await CenterAsync(card);
            await scene.HighlightAsync(card, padding: 2);
            await scene.PauseAsync(milliseconds);
            await scene.ClearHighlightsAsync();
        }
    }

    private static async Task ScheduleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sch-1", async () =>
        {
            await GoToAsync(scene, "Recipes", "Tools");
            await SearchListAsync(scene, "pay runs on schedule");
            var row = ListRow(scene, "open and calculate pay runs on schedule");
            await ShowManyAsync(scene, 1800, row);
            await scene.ClickAsync(scene.Page.Locator("#btn-run-PayrollScheduledRun"), pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#modalOkButton"));
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 1800, scene.Page.Locator(".toast.message-success").First);
        });

        await scene.StepAsync("sch-2", async () =>
        {
            await GoToAsync(scene, "Workflows", "Design");
            await scene.ClickAndWaitForNavigationAsync(ListRow(scene, "Open and calculate pay runs on schedule").Locator("a.btn").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.Page.Locator(".wfd-node").First.WaitForAsync();
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator(".wfd-toolbox-toggle").ClickAsync();
                await scene.Page.Locator("button[aria-label='Collapse the panel']").ClickAsync();
                await Task.Delay(800);
            });
            await WfFitAsync(scene);
            await ShowManyAsync(scene, 1800, scene.Page.Locator(".wfd-node.is-start").First);
            await ShowManyAsync(scene, 2400, WfNode(scene, "Open Pay Run"), WfNode(scene, "Calculate Pay Run"), WfNode(scene, "Submit Pay Run for Approval"));
            await ShowManyAsync(scene, 1600, WfNode(scene, "Tell the payroll"));
        });

        await scene.StepAsync("sch-3", async () =>
        {
            await WfOpenSettingsAsync(scene, "Open Pay Run");
            await scene.Page.Locator("#OpenPayRunTask_PayScheduleId").WaitForAsync();
            await ShowManyAsync(scene, 2400, Wrapper(scene, "OpenPayRunTask_EmployerId"));
            await SetAsync(scene, scene.Page.Locator("#OpenPayRunTask_PayScheduleId"), PayScheduleId);
            await ShowManyAsync(
                scene,
                2600,
                Wrapper(scene, "OpenPayRunTask_RunType"),
                Wrapper(scene, "OpenPayRunTask_PeriodStart"),
                Wrapper(scene, "OpenPayRunTask_PeriodEnd"),
                Wrapper(scene, "OpenPayRunTask_PayDate"));
            await WfApplyAsync(scene);
        });

        await scene.StepAsync("sch-4", async () =>
        {
            await ShowManyAsync(scene, 1800, WfNode(scene, "Calculate Pay Run").Locator(".wfd-port[data-outcome='Blocked']"));
            await WfOpenSettingsAsync(scene, "Tell the payroll");
            await scene.Page.Locator("#NotifyUserTask_UserNames").WaitForAsync();
            await ShowManyAsync(scene, 2000, Wrapper(scene, "NotifyUserTask_UserNames"));
            await WfClosePanelAsync(scene);
            await scene.ClickAsync(scene.Page.Locator(".wfd-rail-button[aria-label='Workflow']"), pauseAfter: 900);
            await TickAsync(scene, "IsEnabled");
            await ShowManyAsync(scene, 1400, Field(scene, "IsEnabled"));
            await scene.ClickAsync(scene.Page.Locator(".wfd-panel-body .ocd-form-apply, [id^=wfd-panel-] .ocd-form-apply").First, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextRegex = Exact("Publish") }).First, pauseAfter: 1300);
        });

        // Off camera: the workflow stays off, so it opens no pay run on a later morning.
        await scene.OffCameraAsync(async () =>
        {
            await TickAsyncQuiet(scene, "IsEnabled", false);
            await scene.Page.Locator("[id^=wfd-panel-] .ocd-form-apply").First.ClickAsync();
            await Task.Delay(800);
            await scene.Page.Locator("button").Filter(new() { HasTextRegex = Exact("Publish") }).First.ClickAsync();
            await Task.Delay(2500);
        });

        await scene.StepAsync("sch-5", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator(".wfd-rail-button[aria-label='Show the activities']"), pauseAfter: 800);
            await scene.ClickAsync(scene.Page.Locator("label[for=wfd-kind-tasks]"), pauseAfter: 600);
            await SetAsync(scene, scene.Page.Locator("#wfd-toolbox-search"), "Approve Pay");
            var card = WfCard(scene, "Approve Pay Run");
            await scene.MoveToAsync(card);
            await ShowManyAsync(scene, 4500, card);
        });
    }

    private static async Task TickAsyncQuiet(Scene scene, string id, bool on)
    {
        var box = scene.Page.Locator("#" + id);

        if (await box.IsCheckedAsync() != on)
        {
            await box.ClickAsync();
        }
    }

    private static async Task EventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        // Off camera: the workflow "Tell accounting when payroll is paid" is made and its designer opened.
        await scene.OpenAsync("/Admin/Workflows/Types/Create");
        await scene.Page.Locator("#Name").FillAsync("Tell accounting when payroll is paid");
        await scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Create and open the designer" }).First.ClickAsync();
        await scene.Page.WaitForURLAsync(url => url.Contains("/Edit/", StringComparison.OrdinalIgnoreCase));
        await scene.Page.Locator("#wfd-toolbox-search").WaitForAsync();
        await scene.PauseAsync(1500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("evt-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("label[for=wfd-kind-events]"), pauseAfter: 600);
            await OnlyPayrollAsync(scene);
            await WfWalkAsync(
                scene,
                780,
                "Pay Run Opened",
                "Pay Run Calculated",
                "Pay Run Submitted for Approval",
                "Pay Run Approved",
                "Pay Run Rejected",
                "Pay Run Processed",
                "Pay Run Paid",
                "Pay Run Failed",
                "Pay Run Canceled");
        });

        await scene.StepAsync("evt-2", async () =>
        {
            await WfWalkAsync(
                scene,
                620,
                "Pay Statement Issued",
                "Pay Statement Voided",
                "Pay Profile Changed",
                "Payroll Filing Prepared",
                "Payroll Filing Filed",
                "Payroll Filing Amended",
                "Payroll Year Closed",
                "Payroll Year Reopened",
                "Tax Deposit Recorded",
                "Garnishment Order Created",
                "Garnishment Withheld",
                "Garnishment Remittance Voided",
                "Garnishment Order Completed");
            await scene.ClickAsync(WfCard(scene, "Pay Run Paid"), pauseAfter: 900);
            await scene.Page.Locator("button[aria-label='Close the activity panel']").WaitForAsync();
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.Locator("button[aria-label='Close the activity panel']"), pauseAfter: 400);
            await scene.Page.Locator("button[aria-label='Close the activity panel']").WaitForAsync(new() { State = WaitForSelectorState.Hidden });
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 1800, scene.Page.Locator(".wfd-node").First);
        });

        await scene.StepAsync("evt-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("label[for=wfd-kind-tasks]"), pauseAfter: 600);

            if (!await scene.Page.Locator("#wfd-kind-tasks").IsCheckedAsync())
            {
                await scene.ClickAsync(scene.Page.Locator("label[for=wfd-kind-tasks]"), pauseAfter: 600);
            }

            await OnlyPayrollAsync(scene);
            await WfWalkAsync(scene, 700, "Open Pay Run");
            var add = WfCard(scene, "Add Pay Input");
            await CenterAsync(add);
            await scene.ClickAsync(add, pauseAfter: 1200);
            await scene.Page.Locator("#AddPayInputTask_PayRunId").WaitForAsync(new() { Timeout = 8000 });
            await ShowEachAsync(
                scene,
                650,
                Wrapper(scene, "AddPayInputTask_PayRunId"),
                Wrapper(scene, "AddPayInputTask_EmployeeNumber"),
                Wrapper(scene, "AddPayInputTask_PayCode"),
                Wrapper(scene, "AddPayInputTask_Hours"),
                Wrapper(scene, "AddPayInputTask_Amount"),
                Wrapper(scene, "AddPayInputTask_Note"));
            await scene.ClickAsync(scene.Page.Locator("button[aria-label='Close the activity panel']"), pauseAfter: 700);
            await WfWalkAsync(scene, 700, "Calculate Pay Run", "Submit Pay Run for Approval", "Approve Pay Run", "Reject Pay Run", "Process Pay Run");
        });

        // Off camera: the draft workflow goes away again.
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + "/Admin/Workflows/Types");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            var row = ListRow(scene, "Tell accounting when payroll is paid");
            await row.Locator("a.btn-danger").First.ClickAsync();
            await Task.Delay(800);
            await scene.Page.Locator("#modalOkButton").ClickAsync();
            await Task.Delay(2500);
        });
    }

    private static ILocator DpNode(Scene scene, string text) => scene.Page.Locator(".dpd-node").Filter(new() { HasTextString = text }).First;

    private static async Task DpFitAsync(Scene scene)
    {
        await scene.Page.Locator(".dpd-node").First.WaitForAsync();
        await scene.PauseAsync(600);
        await scene.ClickAsync(scene.Page.Locator("button[aria-label='Fit to the steps']"), pauseAfter: 700);
    }

    private static async Task OpenPipelineAsync(Scene scene, string name)
    {
        await GoToAsync(scene, "Pipelines", "Tools", "Data Pipelines");
        await scene.ClickAndWaitForNavigationAsync(ListRow(scene, name).Locator("a.btn").Filter(new() { HasTextRegex = Exact("Edit") }).First);
    }

    private static async Task PipelinesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pip-1", async () =>
        {
            await GoToAsync(scene, "Recipes", "Tools");
            await SearchListAsync(scene, "payroll journal");
            var row = ListRow(scene, "export the payroll journal");
            await ShowManyAsync(scene, 2600, row);
            await scene.ClickAsync(scene.Page.Locator("#btn-run-PayrollJournalExport"), pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#modalOkButton"));
            await scene.PauseAsync(1000);
            await GoToAsync(scene, "Pipelines", "Tools", "Data Pipelines");
            await ShowManyAsync(scene, 2600, ListRow(scene, "Payroll journal export"));
        });

        await scene.StepAsync("pip-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(ListRow(scene, "Payroll journal export").Locator("a.btn").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.Page.Locator(".dpd-node").First.WaitForAsync();
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("button[aria-label='Collapse the toolbox']").ClickAsync();
                await scene.Page.Locator("button[aria-label='Collapse the panel']").ClickAsync();
                await Task.Delay(800);
            });
            await DpFitAsync(scene);
            await scene.ClickAsync(scene.Page.Locator(".dpd-node.is-source .dpd-node-edit"), pauseAfter: 1200);
            await scene.Page.Locator("#DataPipelineStep_DataSet_Choose").WaitForAsync();
            await ShowManyAsync(scene, 2400, Wrapper(scene, "DataPipelineStep_DataSet_Choose"));
            await scene.ClickAsync(scene.Page.Locator("button[id$='-tab-data']").First, pauseAfter: 800);
            await scene.ClickAsync(scene.Page.Locator("[id$='-tab-data-panel'] button").Filter(new() { HasTextString = "Preview" }).First, pauseAfter: 600);
            await scene.Page.Locator("[id$='-tab-data-panel'] table").First.WaitForAsync();
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 2800, scene.Page.Locator("[id$='-tab-data-panel'] table").First);
        });

        await scene.StepAsync("pip-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator(".dpd-node").Nth(1).Locator(".dpd-node-edit"), pauseAfter: 1500);
            await ShowManyAsync(scene, 1500, DpNode(scene, "A row per pay date"));
            await scene.ClickAsync(scene.Page.Locator(".dpd-node").Nth(2).Locator(".dpd-node-edit"), pauseAfter: 1500);
            await ShowManyAsync(scene, 1500, DpNode(scene, "By pay date and account"));
            await scene.ClickAsync(scene.Page.Locator(".dpd-node").Nth(3).Locator(".dpd-node-edit"), pauseAfter: 1500);
            await ShowManyAsync(scene, 1800, DpNode(scene, "Journal CSV"));
            await ShowManyAsync(scene, 2200, DpNode(scene, "Journal CSV").Locator(".dpd-port.is-output"));
            await scene.ClickAsync(scene.Page.Locator("button[aria-label='Issues']:visible, button[title^='What must be fixed']:visible").First, pauseAfter: 1200);
            await ShowManyAsync(scene, 3000, scene.Page.Locator("[id^=dpd-panel-][id$=-body]").Last);
        });

        await scene.StepAsync("pip-4", async () =>
        {
            await GoToAsync(scene, "Recipes", "Tools");
            await SearchListAsync(scene, "pay inputs");
            await ShowManyAsync(scene, 2800, ListRow(scene, "export pay inputs"));
            await OpenPipelineAsync(scene, "Pay inputs export");
            await scene.Page.Locator(".dpd-node").First.WaitForAsync();
            await scene.OffCameraAsync(async () =>
            {
                var panel = scene.Page.Locator("button[aria-label='Collapse the panel']");

                if (await panel.CountAsync() > 0)
                {
                    await panel.First.ClickAsync();
                }

                var steps = scene.Page.GetByRole(AriaRole.Button, new() { NameRegex = new Regex("(show|expand).*(toolbox|steps)", RegexOptions.IgnoreCase) });

                if (await steps.CountAsync() > 0)
                {
                    await steps.First.ClickAsync();
                }

                await Task.Delay(800);
            });
            await DpFitAsync(scene);
            await ShowManyAsync(scene, 1600, DpNode(scene, "Mark exported"));
            await SetAsync(scene, scene.Page.Locator("input[placeholder='Search the steps']"), "Mark pay");
            await ShowManyAsync(scene, 2200, scene.Page.Locator(".dpd-toolbox-card").Filter(new() { HasTextString = "Mark pay inputs exported", Visible = true }).First);
        });

        await scene.StepAsync("pip-5", async () =>
        {
            var box = scene.Page.Locator("input[placeholder='Search the steps']");
            await SetAsync(scene, box, "Save pay");
            var card = scene.Page.Locator(".dpd-toolbox-card").Filter(new() { HasTextString = "Save pay inputs", Visible = true }).First;
            await scene.MoveToAsync(card);
            await ShowManyAsync(scene, 4200, card);
        });
    }

    private static async Task WebhooksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/webhooks");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("hook-1", async () =>
        {
            await GoToAsync(scene, "Webhooks", "Settings");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextRegex = Exact("Add Webhook") }).First);
            await SetAsync(scene, scene.Page.Locator("#Name"), "Accounting");
            await SetAsync(scene, scene.Page.Locator("#Url"), "https://accounting.example.com/hooks");
            await TickAsync(scene, "AllEvents", false);
            await scene.Page.Locator("#event-payroll-payrun-approved").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await TickAsync(scene, "event-payroll-payrun-approved");
            await TickAsync(scene, "event-payroll-payrun-processed");
            await ShowManyAsync(scene, 1700, Field(scene, "event-payroll-payrun-approved"), Field(scene, "event-payroll-payrun-processed"));
            await ShowManyAsync(scene, 1900, Field(scene, "event-payroll-statement-issued"), Field(scene, "event-payroll-statement-voided"));
            await SaveAsync(scene);
            await ShowManyAsync(scene, 1600, scene.Page.Locator("main li.list-group-item").Filter(new() { HasTextString = "Accounting" }).First);
        });
    }

    private static ILocator StepCard(Scene scene, string title)
        => scene.Page.Locator("#modalSteps .deployment-step-item").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\b"), Visible = true }).First;

    private static async Task OpenStepsAsync(Scene scene, string category)
    {
        await scene.ClickAsync(scene.Page.Locator("main button").Filter(new() { HasTextRegex = Exact("Add Step") }).First, pauseAfter: 1000);
        await scene.ClickAsync(scene.Page.Locator("#modalSteps a.nav-link").Filter(new() { HasTextRegex = Exact(category) }).First, pauseAfter: 800);
    }

    private const string PlanId = "24";

    private static async Task WalkStepCardsAsync(Scene scene, int milliseconds, params string[] titles)
    {
        foreach (var title in titles)
        {
            await ShowManyAsync(scene, milliseconds, StepCard(scene, title));
        }
    }

    private static async Task AddStepAsync(Scene scene, string title)
    {
        var card = StepCard(scene, title);
        await ShowManyAsync(scene, 700, card);
        await scene.ClickAndWaitForNavigationAsync(card.Locator("a.btn").First);
        await scene.PauseAsync(700);
    }

    private static async Task CreateStepAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Create") }).First);
        await scene.PauseAsync(800);
    }

    private static async Task DeployAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/DeploymentPlan/Index");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await GoToAsync(scene, "Plans", "Tools", "Deployments");
            await scene.ClickAndWaitForNavigationAsync(ListRow(scene, "Contoso payroll setup").Locator("a").Filter(new() { HasTextString = "Manage Steps" }).First);
            await OpenStepsAsync(scene, "Payroll");
            await WalkStepCardsAsync(
                scene,
                1200,
                "Employers",
                "Pay schedules",
                "Pay codes",
                "Pay profiles and pay items",
                "Garnishment orders",
                "Tax deposits and filings",
                "Pay history");
            await scene.ClickAsync(scene.Page.Locator("#modalSteps a.nav-link").Filter(new() { HasTextRegex = Exact("Taxation") }).First, pauseAfter: 800);
            await ShowManyAsync(scene, 2400, StepCard(scene, "Income tax rules"));
            await scene.ClickAsync(scene.Page.Locator("#modalSteps .btn-close"), pauseAfter: 700);
        });

        // Off camera: the plan gets its first three steps.
        await scene.OffCameraAsync(async () =>
        {
            foreach (var type in new[] { "EmployersDeploymentStep", "PaySchedulesDeploymentStep", "PayCodesDeploymentStep" })
            {
                await scene.Page.GotoAsync(BaseUrl + "/Admin/DeploymentPlan/" + PlanId + "/Step/Create?type=" + type);
                await scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Create") }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }

            await scene.Page.GotoAsync(BaseUrl + "/Admin/DeploymentPlan/Display/" + PlanId);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await OpenStepsAsync(scene, "Payroll");
            await AddStepAsync(scene, "Pay profiles and pay items");
            var tax = scene.Page.Locator("label").Filter(new() { HasTextString = "Include the tax ids" }).First;
            await ShowManyAsync(scene, 3600, tax.Locator("xpath=ancestor::div[contains(@class,'mb-')][1]"));
            await CreateStepAsync(scene);
            await ShowManyAsync(scene, 3000, scene.Page.GetByText("Without tax ids").First);
        });
    }

    private static async Task AiAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        // Off camera: the Features page is open with the feature found.
        await scene.OpenAsync("/Admin/Features");
        await scene.Page.Locator("#search-box").FillAsync("Payroll AI");
        await scene.PauseAsync(1500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ai-1", async () =>
        {
            var row = ListRow(scene, "Payroll AI Tools");
            await ShowManyAsync(scene, 1700, row);

            // Off camera: the feature is turned on (the site signs the person out while it restarts).
            await scene.OffCameraAsync(async () =>
            {
                await row.Locator("a.btn-primary").First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await Task.Delay(6000);
                await scene.Page.GotoAsync(BaseUrl + "/Admin");
                await EnsureSignedInAsync(scene);
            });

            await GoToAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.ClickAndWaitForNavigationAsync(ListRow(scene, "Payroll assistant").Locator("a.btn").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.ClickAsync(scene.Page.Locator("a[href='#tab-capabilities']"), pauseAfter: 900);
            var heading = scene.Page.Locator("#tab-capabilities h5").Filter(new() { HasTextRegex = Exact("Payroll") }).First;
            await heading.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await TickAsync(scene, "AIProfile_SelectedToolNames_Payroll_0");
            await TickAsync(scene, "AIProfile_SelectedToolNames_Payroll_1");
            await ShowManyAsync(scene, 2400, heading);
            await SaveAsync(scene);
        });

        await scene.OffCameraAsync(() => ConfirmPasswordAsync(scene));

        await scene.StepAsync("ai-2", async () =>
        {
            await GoToAsync(scene, "Pay Runs", "Payroll");
            await scene.ClickAndWaitForNavigationAsync(ListRow(scene, "#5").Locator("a").First);
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_Toggle"), pauseAfter: 1200);
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_NewChat"), pauseAfter: 900);
            var prompt = scene.Page.Locator("#AiAdminWidget_Prompt");
            await scene.ClickAsync(prompt, pauseAfter: 300);
            await scene.TypeAsync(prompt, "What changed in pay run 5 since the last pay run?", 30);
            await prompt.PressAsync("Enter");
            await scene.Page.Locator(".ai-chat-agui-tool-completed").First.WaitForAsync(new() { Timeout = 90_000 });
            await scene.PauseAsync(4000);
            await scene.ClickAsync(scene.Page.Locator(".ai-chat-agui-tool summary").First, pauseAfter: 2500);
        });

        await scene.StepAsync("ai-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator(".ai-chat-agui-tool summary").First, pauseAfter: 600);
            await ShowManyAsync(scene, 5000, scene.Page.Locator(".ai-chat-message-item").Last);
        });
    }
}

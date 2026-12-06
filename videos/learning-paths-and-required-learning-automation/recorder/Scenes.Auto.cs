using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string WorkflowName = "Welcome to required learning";

    // ----- The workflow designer -----

    private static ILocator Node(Scene scene, string title)
        => scene.Page.Locator(".wfd-node").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title), RegexOptions.Multiline) }).First;

    private static ILocator Panel(Scene scene) => scene.Page.Locator(".wfd-activity-panel").First;

    private static ILocator Category(Scene scene, string title)
        => scene.Page.Locator(".wfd-toolbox-category").Filter(new() { Has = scene.Page.Locator(".wfd-toolbox-category-title").Filter(new() { HasTextString = title }) }).First;

    private static ILocator ToolboxCard(Scene scene, string title)
        => scene.Page.Locator(".wfd-toolbox-card").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\b") }).First;

    private static async Task ShowToolboxAsync(Scene scene, string kind, string category)
    {
        await scene.ClickAsync(scene.Page.Locator(".wfd-toolbox-filters label, .wfd-toolbox-filters button").Filter(new() { HasTextRegex = new Regex("^\\s*" + kind + "\\s*$") }).First, pauseAfter: 700);
        await scene.ClickAsync(Category(scene, category).Locator(".wfd-toolbox-category-title"), pauseAfter: 900);
    }

    private static async Task OpenWorkflowAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(RowOf(scene, WorkflowName).Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Edit\\s*$") }).First);
        await scene.Page.Locator(".wfd-toolbox-category").First.WaitForAsync();
        await scene.PauseAsync(1200);
    }

    // The designer saves a draft by itself; waits until it says so.
    private static async Task SavedAsync(Scene scene)
    {
        await scene.Page.GetByText("Saved", new() { Exact = true }).First.WaitForAsync(new() { Timeout = 20000 });
    }

    // ----- 03-notify -----

    private static async Task NotifyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SignInAsAsync(scene, "jamie.chen");
        await scene.Page.GotoAsync(BaseUrl + "/learning", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("note-1", async () =>
        {
            await scene.NavigateAsync("/notifications");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("a.notification-link:visible").Filter(new() { HasTextRegex = new Regex("^\\s*Learning required: Workplace Safety Basics\\s*$") }).First, 2200);
            await ShowAsync(scene, scene.Page.Locator("a.notification-link:visible").Filter(new() { HasTextRegex = new Regex("^\\s*Data Privacy Essentials is overdue\\s*$") }).First, 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.notification-link:visible").Filter(new() { HasTextRegex = new Regex("^\\s*Learning required: Workplace Safety Basics\\s*$") }).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("note-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsAsync(scene, "elena.novak");
                await scene.Page.GotoAsync(BaseUrl + "/notifications", new() { WaitUntil = WaitUntilState.NetworkIdle });
            });
            await ShowAsync(scene, scene.Page.Locator("a.notification-link:visible").Filter(new() { HasTextRegex = new Regex("^\\s*Required learning of marcus.hill is overdue\\s*$") }).First, 2600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.notification-link:visible").Filter(new() { HasTextRegex = new Regex("^\\s*Required learning of marcus.hill is overdue\\s*$") }).First);
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("note-3", async () =>
        {
            await scene.NavigateAsync("/notifications/preferences");
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("table").First, 2000);

            foreach (var kind in new[] { "Learning required", "Required learning due soon", "Required learning overdue", "Learning path completed" })
            {
                var row = scene.Page.Locator("tr").Filter(new() { HasTextRegex = new Regex("^\\s*" + kind + "\\b") }).First;
                await ToLocatorAsync(scene, row);
                await ShowAsync(scene, row, 1400);
            }
        });
    }

    // ----- 04-events -----

    private static async Task EventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ev-1", async () =>
        {
            await OpenWorkflowAsync(scene);
            await ShowToolboxAsync(scene, "Events", "Learning");
            await ShowAsync(scene, Category(scene, "Learning"), 3000);
            await ShowAsync(scene, ToolboxCard(scene, "Learning Required"), 1500);
            await ShowAsync(scene, ToolboxCard(scene, "Required Learning Due Soon"), 1500);
            await ShowAsync(scene, ToolboxCard(scene, "Required Learning Overdue"), 1500);
            await ShowAsync(scene, ToolboxCard(scene, "Required Learning Exemption Granted"), 1500);
        });

        await scene.StepAsync("ev-2", async () =>
        {
            await scene.ClickAsync(ToolboxCard(scene, "Learning Required"), pauseAfter: 1500);
            var picker = Panel(scene).Locator(".bootstrap-select").First;
            await picker.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, picker.Locator("xpath=ancestor::*[self::div][1]"), 1800);
            await scene.ClickAsync(picker.Locator("button.dropdown-toggle").First, pauseAfter: 900);
            await scene.ClickAsync(picker.Locator(".dropdown-menu li a").Filter(new() { HasTextString = "Safety Basics for Warehouse Staff" }).First, pauseAfter: 900);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(700);
        });

        await scene.StepAsync("ev-3", async () =>
        {
            await ShowAsync(scene, Panel(scene).Locator(".bootstrap-select").First, 2200);
            await scene.ClickAsync(Panel(scene).GetByRole(AriaRole.Button, new() { Name = "Apply" }).First, pauseAfter: 1400);
            await SavedAsync(scene);
            await scene.ClickAsync(Panel(scene).Locator(".wfd-activity-panel-actions button").Last, pauseAfter: 700);
            await ShowAsync(scene, Node(scene, "Learning Required"), 2600);
        });

        await scene.StepAsync("ev-4", async () =>
        {
            // The second panel of a page shows its list of paths as a plain list until the page is loaded again.
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
                await scene.Page.Locator(".wfd-toolbox-category").First.WaitForAsync();
            }, 400);
            await scene.ClickAsync(scene.Page.Locator(".wfd-toolbox-filters label, .wfd-toolbox-filters button").Filter(new() { HasTextRegex = new Regex("^\\s*Events\\s*$") }).First, pauseAfter: 500);
            await scene.ClickAsync(ToolboxCard(scene, "Learning Path Completed"), pauseAfter: 1500);
            var picker = Picker(scene.Page, "LearningPathCompletedEvent_PathIds");
            await picker.WaitForAsync(new() { Timeout = 15000 });
            await picker.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(picker.Locator("button.dropdown-toggle").First, pauseAfter: 1000);
            await ShowAsync(scene, picker.Locator(".dropdown-menu").First, 2600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(600);
            await scene.ClickAsync(Panel(scene).Locator(".wfd-activity-panel-actions button").First, pauseAfter: 900);

            var confirm = scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex("^\\s*(Delete|Yes|Ok|Remove)\\s*$") }).First;

            if (await confirm.CountAsync() > 0)
            {
                await scene.ClickAsync(confirm, pauseAfter: 900);
            }

            await SavedAsync(scene);
            await scene.PauseAsync(800);
        });
    }

    // ----- 05-tasks -----

    private static async Task AddNextAsync(Scene scene, string fromNode, string outcome, string title)
    {
        var button = Node(scene, fromNode).Locator("button").Filter(new() { HasTextString = outcome }).First;
        await scene.ClickAsync(button, pauseAfter: 900);
        var search = scene.Page.Locator("input[placeholder*='Search activities']").Last;
        await scene.TypeAsync(search, title, delay: 35);
        await scene.PauseAsync(600);
        var option = scene.Page.Locator("[role=option]").Filter(new() { HasTextString = title }).First;

        try { await option.WaitForAsync(new() { Timeout = 6000 }); }
        catch (TimeoutException)
        {
            File.WriteAllText(Path.Combine(Root, "dbg-menu.txt"), string.Join("\n", await scene.Page.Locator("[role=option]").AllInnerTextsAsync()));
            await scene.Page.ScreenshotAsync(new() { Path = Path.Combine(Root, "dbg-menu.png") });
            throw;
        }

        await scene.ClickAsync(option, pauseAfter: 1500);
    }

    private static async Task TasksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.StartCaptureAsync();

        await scene.StepAsync("task-1", async () =>
        {
            await OpenWorkflowAsync(scene);
            await AddNextAsync(scene, "Learning Required", "Done", "Require Learning");
            var rule = Panel(scene).GetByLabel("Required learning", new() { Exact = true }).First;
            await ShowAsync(scene, rule.Locator("xpath=.."), 1500);
            await rule.SelectOptionAsync(new SelectOptionValue { Label = "Warehouse Onboarding Path" });
            await scene.PauseAsync(900);
            var user = Panel(scene).GetByLabel("User id", new() { Exact = true }).First;
            await user.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, user.Locator("xpath=.."), 2200);
            await scene.ClickAsync(Panel(scene).GetByRole(AriaRole.Button, new() { Name = "Apply" }).First, pauseAfter: 1400);
            await SavedAsync(scene);
            await ShowAsync(scene, Node(scene, "Require Learning"), 2200);
        });

        await scene.StepAsync("task-2", async () =>
        {
            await AddNextAsync(scene, "Require Learning", "Done", "Grant Required Learning Exemption");
            var rule = Panel(scene).GetByLabel("Required learning", new() { Exact = true }).First;
            await rule.SelectOptionAsync(new SelectOptionValue { Label = "Safety Basics for Warehouse Staff" });
            await scene.PauseAsync(700);
            var reason = Panel(scene).GetByLabel("Reason", new() { Exact = true }).First;
            await reason.ScrollIntoViewIfNeededAsync();
            await scene.TypeAsync(reason, "Holds the certificate already.", delay: 25);
            await scene.ClickAsync(Panel(scene).GetByRole(AriaRole.Button, new() { Name = "Apply" }).First, pauseAfter: 1400);
            await SavedAsync(scene);
            await ShowAsync(scene, Node(scene, "Grant Required Learning Exemption"), 3000);
        });
    }

    // ----- 06-deploy -----

    private static async Task DeployAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await scene.NavigateAsync("/Admin/DeploymentPlan/Index");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Learning rules" }).First);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Step" }).First, pauseAfter: 900);
            var search = scene.Page.Locator("#search-box").Last;
            await scene.TypeAsync(search, "required learning", delay: 60);
            await scene.PauseAsync(800);
            var link = scene.Page.Locator("a[href*='LearningRequirementsDeploymentStep']").First;
            await ShowAsync(scene, link.Locator("xpath=ancestor::div[contains(concat(' ',@class,' '),' card ')][1]"), 2400);
            await scene.ClickAndWaitForNavigationAsync(link);
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).Last);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.GetByText("Exports every required learning rule").First, 2400);
        });

        await scene.StepAsync("rep-1", async () =>
        {
            await scene.NavigateAsync("/Admin/reports/designs");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "New Report" }).First);
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add data set" }).First, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator(".modal.show nav .nav-link").Filter(new() { HasTextRegex = new Regex("^\\s*Learning programs") }).First, pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-body").First, 3000);
            var card = scene.Page.Locator(".modal.show .card").Filter(new() { Has = scene.Page.Locator(".card-title").Filter(new() { HasTextRegex = new Regex("^\\s*Path progress\\s*$") }) }).First;
            await ShowAsync(scene, card, 1800);
            await scene.ClickAsync(card.Locator(".card-footer button").First, pauseAfter: 600);
            await scene.Page.GetByText("Draft saved").First.WaitForAsync(new() { Timeout = 20000 });
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".report-designer-data").First, 3200);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await scene.NavigateAsync("/Admin/reports/builder/create");
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add data set" }).First, pauseAfter: 600);
            await scene.ClickAsync(scene.Page.Locator(".modal.show nav .nav-link").Filter(new() { HasTextRegex = new Regex("^\\s*Learning programs") }).First, pauseAfter: 500);
            var card = scene.Page.Locator(".modal.show .card").Filter(new() { Has = scene.Page.Locator(".card-title").Filter(new() { HasTextRegex = new Regex("^\\s*State per person\\s*$") }) }).First;
            await ShowAsync(scene, card, 900);
            await scene.ClickAsync(card.Locator(".card-footer button").First, pauseAfter: 600);
            await scene.Page.GetByText("Draft saved").First.WaitForAsync(new() { Timeout = 20000 });
            await scene.PauseAsync(700);
            await ShowAsync(scene, scene.Page.Locator(".report-designer-data").First, 1500);

            foreach (var label in new[] { "State", "Due" })
            {
                var pills = scene.Page.Locator(".report-designer-shelf-zone[data-shelf=columns] .report-designer-pill");
                var before = await pills.CountAsync();
                var field = label == "State"
                    ? scene.Page.Locator(".report-designer-field[data-field-key$='.State']").First
                    : scene.Page.Locator(".report-designer-field").Filter(new() { HasTextString = label }).First;

                for (var attempt = 0; attempt < 3; attempt++)
                {
                    await scene.DragToAsync(field, scene.Page.Locator(".report-designer-shelf-zone[data-shelf=columns]"));
                    await scene.PauseAsync(700);

                    if (await pills.CountAsync() > before)
                    {
                        break;
                    }
                }
            }

            await scene.MoveToAsync(scene.Page.GetByText("result rows").First);
            await scene.Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
            await scene.PauseAsync(2600);
        });
    }

    // ----- 07-roles -----

    private static async Task RolesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await MenuAsync(scene, "Access Control", "Roles");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/Roles/Edit/Training']").First);
            await scene.PauseAsync(900);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "required learning", delay: 50);
            await scene.PauseAsync(1200);

            foreach (var name in new[] { "Manage required learning", "Exempt people from required learning" })
            {
                var row = scene.Page.Locator("tr, li, .form-check").Filter(new() { HasTextString = name }).First;
                await ToLocatorAsync(scene, row);
                await ShowAsync(scene, row, 2200);
            }
        });

        await scene.StepAsync("perm-2", async () =>
        {
            var row = scene.Page.Locator("tr, li, .form-check").Filter(new() { HasTextString = "See the required learning of the people who report to you" }).First;
            await ToLocatorAsync(scene, row);
            await ShowAsync(scene, row, 3600);
        });
    }
}

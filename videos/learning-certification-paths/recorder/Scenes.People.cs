using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator PersonRow(Scene scene, string user)
        => scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = user }).First;

    private static ILocator ButtonIn(ILocator scope, string text)
        => scope.Locator("a, button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    // ----- 06-people -----

    private static async Task PeopleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ppl-1", async () =>
        {
            await OpenCertificationAsync(scene);
            var link = scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*People on This Path\\s*$") }).First;
            await ToLocatorAsync(scene, CardOf(scene, "earned-through-learning"));
            await ShowAsync(scene, link, 1400);
            await scene.ClickAndWaitForNavigationAsync(link);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.Locator(".list-group").First, 3000);
        });

        await scene.StepAsync("ppl-2", async () =>
        {
            await ShowAsync(scene, PersonRow(scene, "marcus.hill"), 4200);
        });

        await scene.StepAsync("ppl-3", async () =>
        {
            var user = scene.Page.Locator("input[name='userName']");
            await scene.TypeAsync(user, "jamie.chen", delay: 70);
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button, input[type=submit]").Filter(new() { HasTextRegex = new Regex("Start on the Path") }).First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.GetByText("is on the path").First, 2400);
            await ShowAsync(scene, PersonRow(scene, "jamie.chen"), 2200);
        });

        await scene.StepAsync("ppl-4", async () =>
        {
            var row = PersonRow(scene, "jamie.chen");
            await ShowAsync(scene, row, 3200);
            await scene.MoveToAsync(ButtonIn(row, "Certificate"));
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("ppl-5", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(ButtonIn(PersonRow(scene, "marcus.hill"), "Check Now"));
            await scene.PauseAsync(2600);
            var state = scene.Page.Locator("select[name='state']");
            await scene.ClickAsync(state, pauseAfter: 1200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.WaitForNavigationAsync(async () => await state.SelectOptionAsync(new SelectOptionValue { Label = "Certified" }));
            await scene.PauseAsync(2600);
        });
    }

    // ----- 07-automation -----

    private static async Task AutomationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.PauseAsync(800);

        // Off camera: the first event of the workflow (the task of auto-1 follows it).
        await OpenWorkflowAsync(scene);
        await ShowToolboxAsync(scene, "Events", "Learning");
        await scene.ClickAsync(ToolboxCard(scene, "Certification Renewal Opened"), pauseAfter: 1200);
        await scene.ClickAsync(Panel(scene).GetByRole(AriaRole.Button, new() { Name = "Apply" }).First, pauseAfter: 1400);
        await SavedAsync(scene);
        await scene.ClickAsync(Panel(scene).Locator(".wfd-activity-panel-actions button").Last, pauseAfter: 700);
        await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator(".wfd-toolbox-category").First.WaitForAsync();
        await scene.StartCaptureAsync();

        await scene.StepAsync("auto-1", async () =>
        {
            await AddNextAsync(scene, "Certification Renewal Opened", "Done", "Start Certification Path");
            var certification = Panel(scene).GetByLabel("Certification", new() { Exact = true }).First;
            await ShowAsync(scene, certification.Locator("xpath=.."), 1500);

            if (await certification.EvaluateAsync<string>("e => e.tagName") == "SELECT")
            {
                await certification.SelectOptionAsync(new SelectOptionValue { Label = CertName });
            }
            else
            {
                await scene.TypeAsync(certification, CertName, delay: 45);
            }

            var user = Panel(scene).GetByLabel("User id", new() { Exact = true }).First;
            await user.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, user.Locator("xpath=.."), 3200);
            await scene.ClickAsync(Panel(scene).GetByRole(AriaRole.Button, new() { Name = "Apply" }).First, pauseAfter: 1400);
            await SavedAsync(scene);
            await ShowAsync(scene, Node(scene, "Start Certification Path"), 1500);
        });

        await scene.StepAsync("auto-2", async () =>
        {
            // The second panel of a page shows its list of certifications as a plain list until the page is loaded again.
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
                await scene.Page.Locator(".wfd-toolbox-category").First.WaitForAsync();
            }, 400);
            await ShowToolboxAsync(scene, "Events", "Learning");
            await ShowAsync(scene, ToolboxCard(scene, "Certification Renewal Opened"), 1800);
            await ShowAsync(scene, ToolboxCard(scene, "Certification Lapsed"), 1800);
            await scene.ClickAsync(ToolboxCard(scene, "Certification Lapsed"), pauseAfter: 1500);
            var picker = Panel(scene).Locator(".bootstrap-select").First;
            await picker.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, picker.Locator("xpath=ancestor::*[self::div][1]"), 1500);
            await scene.ClickAsync(picker.Locator("button.dropdown-toggle").First, pauseAfter: 900);
            await scene.ClickAsync(picker.Locator(".dropdown-menu li a").Filter(new() { HasTextString = CertName }).First, pauseAfter: 900);
            await scene.Page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene, picker, 1800);
        });

        await scene.StepAsync("auto-3", async () =>
        {
            await scene.ClickAsync(Panel(scene).GetByRole(AriaRole.Button, new() { Name = "Apply" }).First, pauseAfter: 1400);
            await SavedAsync(scene);
            await MenuAsync(scene, "Reports", "Operations", "Certification compliance");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".card.h-100").First, 800);
            var metrics = scene.Page.Locator(".card.h-100");
            var count = await metrics.CountAsync();
            for (var i = 0; i < count; i++)
            {
                await ShowAsync(scene, metrics.Nth(i), 1100);
            }

            var table = scene.Page.Locator("table").First;
            await ToLocatorAsync(scene, table);
            await ShowAsync(scene, table, 2600);
        });

        await scene.StepAsync("auto-4", async () =>
        {
            // The plan is opened off camera: the step is what the video is about.
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GotoAsync(BaseUrl + "/Admin/DeploymentPlan/Index", new() { WaitUntil = WaitUntilState.NetworkIdle });
                await scene.Page.Locator("a").Filter(new() { HasTextString = "Learning setup" }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 400);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Step" }).First, pauseAfter: 900);
            var search = scene.Page.Locator("#search-box").Last;
            await scene.TypeAsync(search, "certification", delay: 60);
            await scene.PauseAsync(800);
            var link = scene.Page.Locator("a[href*='LearningCertificationPathsDeploymentStep']").First;
            await ShowAsync(scene, link.Locator("xpath=ancestor::div[contains(concat(' ',@class,' '),' card ')][1]"), 2400);
            await scene.ClickAndWaitForNavigationAsync(link);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("Exports every certification path").First, 3200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).Last);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("auto-5", async () =>
        {
            await scene.NavigateAsync("/Admin/reports/builder/create");
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add data set" }).First, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator(".modal.show nav .nav-link").Filter(new() { HasTextRegex = new Regex("^\\s*Learning certifications") }).First, pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-body").First, 3200);
            var cards = scene.Page.Locator(".modal.show .card");
            var count = await cards.CountAsync();
            for (var i = 0; i < Math.Min(count, 3); i++)
            {
                await ShowAsync(scene, cards.Nth(i), 1400);
            }
        });
    }
}

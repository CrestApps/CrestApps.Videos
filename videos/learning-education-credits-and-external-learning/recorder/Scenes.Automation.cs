using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator PipelineNode(Scene scene, string title)
        => scene.Page.Locator(".dpd-node").Filter(new() { HasTextString = title }).First;

    private static async Task FillFieldAsync(Scene scene, ILocator field, string value)
    {
        if (await field.EvaluateAsync<string>("e => e.tagName") == "SELECT")
        {
            await ChooseAsync(scene, field, value, 900);
        }
        else
        {
            await scene.TypeAsync(field, value, delay: 45);
        }
    }

    // ----- 08-automation -----

    private static async Task AutomationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.PauseAsync(800);
        await OpenWorkflowAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("auto-1", async () =>
        {
            await ShowToolboxAsync(scene, "Events", "Learning");
            await ShowAsync(scene, ToolboxCard(scene, "Education Credits Awarded"), 1300);
            await ShowAsync(scene, ToolboxCard(scene, "External Learning Submitted"), 1300);

            // The first event is added off camera: the video is about the task that follows it.
            await scene.OffCameraAsync(async () =>
            {
                await ToolboxCard(scene, "Education Credits Awarded").ClickAsync();
                await Panel(scene).GetByRole(AriaRole.Button, new() { Name = "Apply" }).First.ClickAsync();
                await SavedAsync(scene);
                await Panel(scene).Locator(".wfd-activity-panel-actions button").Last.ClickAsync();
            }, 400);

            await AddNextAsync(scene, "Education Credits Awarded", "Done", "Award Education Credits");
            var creditType = Panel(scene).GetByLabel("Credit type", new() { Exact = true }).First;
            await FillFieldAsync(scene, creditType, Cpd);
            var credits = Panel(scene).GetByLabel("Credits", new() { Exact = true }).First;
            await credits.ScrollIntoViewIfNeededAsync();
            await scene.TypeAsync(credits, "1", delay: 140);
            await ShowAsync(scene, Panel(scene), 1400);
            await scene.ClickAsync(Panel(scene).GetByRole(AriaRole.Button, new() { Name = "Apply" }).First, pauseAfter: 900);
            await SavedAsync(scene);
            await ShowAsync(scene, Node(scene, "Award Education Credits"), 1000);
        });

        await scene.StepAsync("auto-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GotoAsync(BaseUrl + "/Admin/DataPipelines", new() { WaitUntil = WaitUntilState.NetworkIdle });
                await scene.Page.Locator("a").Filter(new() { HasTextString = "Import external learning" }).First.ClickAsync();
                await scene.Page.Locator(".dpd-node").First.WaitForAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await scene.Page.Locator(".dpd-panel-toggle").First.ClickAsync();
            }, 400);

            var search = scene.Page.GetByPlaceholder("Search the steps");
            await scene.TypeAsync(search, "Record external", delay: 40);
            var card = scene.Page.Locator(".dpd-toolbox-card").Filter(new() { HasTextString = "Record external learning" }).First;
            await ShowAsync(scene, card, 1500);
            await scene.ClickAsync(card, pauseAfter: 800);

            // The new step lands on the source step: it is moved aside and joined to it off camera.
            var source = scene.Page.Locator(".dpd-node.is-source").First;
            var step = PipelineNode(scene, "Record external learning");
            await scene.OffCameraAsync(async () =>
            {
                var header = await step.Locator(".dpd-node-header").BoundingBoxAsync();
                await scene.Page.Mouse.MoveAsync((float)header.X + 30, (float)header.Y + (float)header.Height / 2);
                await scene.Page.Mouse.DownAsync();
                await scene.Page.Mouse.MoveAsync((float)header.X + 360, (float)header.Y + (float)header.Height / 2, new() { Steps = 12 });
                await scene.Page.Mouse.UpAsync();
                await Task.Delay(500);
                var from = await source.Locator(".dpd-port.is-output .dpd-port-dot").First.BoundingBoxAsync();
                var to = await step.Locator(".dpd-port.is-input .dpd-port-dot").First.BoundingBoxAsync();
                await scene.Page.Mouse.MoveAsync((float)(from.X + from.Width / 2), (float)(from.Y + from.Height / 2));
                await scene.Page.Mouse.DownAsync();
                await scene.Page.Mouse.MoveAsync((float)(to.X + to.Width / 2), (float)(to.Y + to.Height / 2), new() { Steps = 15 });
                await scene.Page.Mouse.UpAsync();
                await Task.Delay(500);
            }, 400);

            await scene.ClickAsync(step.Locator(".dpd-node-edit"), pauseAfter: 1200);
            await scene.Page.Locator("#DataPipelineStep_UserIdField").ScrollIntoViewIfNeededAsync();
            await scene.TypeAsync(Id(scene, "DataPipelineStep_UserIdField"), "UserId", delay: 30);
            await scene.TypeAsync(Id(scene, "DataPipelineStep_TitleField"), "Title", delay: 30);
            await scene.TypeAsync(Id(scene, "DataPipelineStep_ProviderField"), "Provider", delay: 30);
            await scene.TypeAsync(Id(scene, "DataPipelineStep_AmountField"), "Credits", delay: 30);
            await scene.TypeAsync(Id(scene, "DataPipelineStep_CompletedOnField"), "CompletedOn", delay: 30);
            await Id(scene, "DataPipelineStep_CreditTypeId").ScrollIntoViewIfNeededAsync();
            await ChooseAsync(scene, Id(scene, "DataPipelineStep_CreditTypeId"), Cpd, 900);
            await scene.PauseAsync(1700);
        });

        await scene.StepAsync("auto-3", async () =>
        {
            var message = scene.Page.GetByText("Each row is recorded as accepted external learning").First;
            await ToLocatorAsync(scene, message);
            await ShowAsync(scene, message, 2400);
            await ShowAsync(scene, PipelineNode(scene, "Record external learning").Locator(".dpd-port.is-output").Last, 1800);

            // The plan is opened off camera: the step is what the video is about.
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GotoAsync(BaseUrl + "/Admin/DeploymentPlan/Index", new() { WaitUntil = WaitUntilState.NetworkIdle });
                await scene.Page.Locator("a").Filter(new() { HasTextString = "Learning setup" }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 400);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Step" }).First, pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator("#search-box").Last, "education credit", delay: 60);
            await scene.PauseAsync(800);
            var link = scene.Page.Locator("a[href*='LearningCreditTypesDeploymentStep']").First;
            await ShowAsync(scene, link.Locator("xpath=ancestor::div[contains(concat(' ',@class,' '),' card ')][1]"), 2400);
            await scene.ClickAndWaitForNavigationAsync(link);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("Exports every education credit type").First, 3200);
        });

        await scene.StepAsync("auto-4", async () =>
        {
            await scene.NavigateAsync("/Admin/Roles/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Training Manager\\s*$") }).First);
            await scene.PauseAsync(800);
            var box = scene.Page.Locator("#search-box");
            await ToLocatorAsync(scene, box);
            await scene.TypeAsync(box, "credit", delay: 80);
            await scene.PauseAsync(1000);
            var manage = scene.Page.Locator("tr").Filter(new() { HasTextString = "Manage education credit types and award credits" }).First;
            await ShowAsync(scene, manage, 2600);
            await box.FillAsync("");
            await scene.TypeAsync(box, "external", delay: 80);
            await scene.PauseAsync(1500);
            var accept = scene.Page.Locator("tr").Filter(new() { HasTextString = "Accept or reject external learning" }).First;
            await ShowAsync(scene, accept, 2600);
        });
    }
}

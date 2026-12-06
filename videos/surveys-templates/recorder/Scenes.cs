using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Surveys: templates" video, one method per "clip" of storyboard.json. The site is the Surveys site of
/// batch 2-17 plus the seed of README.md. Everything is recorded as admin.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-list", ListAsync),
        ("04-save", SaveAsync),
        ("05-use", UseAsync),
        ("06-edit", EditAsync),
        ("07-deploy", DeployAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    // A row of the Templates or Surveys list.
    private static ILocator Row(Scene scene, string title) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = title, Visible = true }).Filter(new() { Has = scene.Page.Locator("a.btn, button") }).First;

    // Opens the Actions menu of a row and returns the menu.
    private static async Task<ILocator> OpenActionsAsync(Scene scene, ILocator row)
    {
        await scene.ClickAsync(row.Locator("button").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 500);
        return row.Locator(".actions-menu.show, .dropdown-menu.show").First;
    }

    // The definition box holds the questions as text: the video shows no code, so it is made invisible.
    private static async Task HideDefinitionAsync(Scene scene)
        => await scene.Page.AddStyleTagAsync(new() { Content = "#DefinitionJson { visibility: hidden !important; }" });

    private static async Task OpenTemplatesAsync(Scene scene)
    {
        await OpenAsync(scene, "Surveys");
        await SubmitAsync(scene, Link(scene, "/Admin/surveys/templates"));
        await scene.PauseAsync(800);
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("list-1", async () =>
        {
            await scene.PauseAsync(1000);
            await OpenTemplatesAsync(scene);
            var row = Row(scene, "Customer satisfaction");
            await HoldAsync(scene, row.Locator("a").First, 1500);
            await HoldAsync(scene, row.GetByText("Measure how satisfied").First, 2500);
        });

        await scene.StepAsync("list-2", async () =>
        {
            var row = Row(scene, "Customer satisfaction");
            var badges = row.Locator(".badge");
            await scene.MoveToAsync(badges.Nth(0));
            await HoldAsync(scene, badges.Nth(0), 1600);
            await HoldAsync(scene, badges.Nth(1), 1600);
            await HoldAsync(scene, badges.Nth(2), 1600);
            await HoldAsync(scene, badges.Nth(3), 1800);
        });

        await scene.StepAsync("list-3", async () =>
        {
            var search = page.Locator("input[name='Search']");
            await FillTypeAsync(scene, search, "poll");
            await SubmitSameAsync(scene, page.Locator("button[name='submit.Filter']").First);
            await scene.PauseAsync(1800);
            await FillTypeAsync(scene, search, string.Empty);
            await SubmitSameAsync(scene, page.Locator("button[name='submit.Filter']").First);
            await scene.PauseAsync(800);

            foreach (var title in new[] { "Customer satisfaction", "Net Promoter Score", "Employee engagement", "Event feedback", "Quiz", "Poll" })
            {
                await scene.MoveToAsync(Row(scene, title).Locator("a").First);
                await scene.PauseAsync(750);
            }
        });
    }

    private static async Task SaveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("save-1", async () =>
        {
            await scene.PauseAsync(1000);
            await OpenAsync(scene, "Surveys");
            await SubmitAsync(scene, Link(scene, "/Admin/surveys"));
            await scene.PauseAsync(800);
            var menu = await OpenActionsAsync(scene, Row(scene, "Store visit feedback"));
            var item = menu.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Save as a Template\s*$") }).First;
            await HoldAsync(scene, item, 1800);
            await SubmitAsync(scene, item);
        });

        await scene.StepAsync("save-2", async () =>
        {
            await HideDefinitionAsync(scene);
            await scene.PauseAsync(1000);
            await HoldAsync(scene, page.Locator("#Kind"), 1500);
            await FillTypeAsync(scene, page.Locator("#Title"), "Store visit");
            await HoldAsync(scene, page.GetByText("Shown under Start from on the new survey page").First, 2500);
        });

        await scene.StepAsync("save-3", async () =>
        {
            await HoldAsync(scene, GroupOf(page.Locator("#Name")), 2200);
            await FillTypeAsync(scene, page.Locator("#Description"), "Asked at the till after each visit.");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("save-4", async () =>
        {
            await FillTypeAsync(scene, page.Locator("#Icon"), "fa-solid fa-store");
            await scene.PauseAsync(600);
            await FillTypeAsync(scene, page.Locator("#Position"), "5");
            await HoldAsync(scene, page.GetByText("Templates with a lower position come first").First, 2500);
        });

        await scene.StepAsync("save-5", async () =>
        {
            var from = page.Locator("#FromSurveyId");
            await HoldAsync(scene, GroupOf(from), 4000);
            await SubmitAsync(scene, SaveButton(scene));
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.GetByText("The template was added").First, 2200);
            await HoldAsync(scene, Row(scene, "Store visit").Locator("a").First, 2000);
        });
    }

    private static async Task UseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/surveys");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("use-1", async () =>
        {
            await scene.PauseAsync(1000);
            await SubmitAsync(scene, Btn(scene, "Add Survey"));
            await scene.PauseAsync(800);
            var tile = page.Locator("label[for^='template-']").Filter(new() { HasTextString = "Store visit" }).First;
            await HoldAsync(scene, tile, 4500);
        });

        await scene.StepAsync("use-2", async () =>
        {
            await FillTypeAsync(scene, page.Locator("#Title"), "Store visit, Main Street");
            var tile = page.Locator("label[for^='template-']").Filter(new() { HasTextString = "Store visit" }).First;
            await scene.ClickAsync(tile, pauseAfter: 900);
            await SubmitAsync(scene, Btn(scene, "Create"));
            await scene.PauseAsync(3500);
        });
    }

    private static async Task EditAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/surveys/templates");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("edit-1", async () =>
        {
            await scene.PauseAsync(1000);
            await SubmitAsync(scene, Btn(scene, "Add Template"));
            await scene.PauseAsync(600);
            await HideDefinitionAsync(scene);
            var from = page.Locator("#FromSurveyId");
            await HoldAsync(scene, GroupOf(from), 2500);
            await scene.SelectAsync(from, "No survey: start empty", 1500);
            await SubmitAsync(scene, Btn(scene, "Cancel"));
        });

        await scene.StepAsync("edit-2", async () =>
        {
            await scene.PauseAsync(700);
            await SubmitAsync(scene, Row(scene, "Store visit").Locator("a.btn").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await HideDefinitionAsync(scene);
            await FillTypeAsync(scene, page.Locator("#Description"), "Asked after each store visit.");
            await HoldAsync(scene, page.GetByText("The template has 3 questions").First, 3500);
        });

        await scene.StepAsync("edit-3", async () =>
        {
            await HoldAsync(scene, page.GetByText("To change the questions, create a survey from the template").First, 5000);
        });

        await scene.StepAsync("edit-4", async () =>
        {
            await HoldAsync(scene, page.Locator("label[for='DefinitionJson']").First, 3000);
            await SubmitAsync(scene, SaveButton(scene));
            await scene.PauseAsync(1000);
            await HoldAsync(scene, page.GetByText("The template was saved").First, 1800);
        });

        await scene.StepAsync("edit-5", async () =>
        {
            var menu = await OpenActionsAsync(scene, Row(scene, "Old lunch poll"));
            var delete = menu.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Delete\s*$") }).First;
            await scene.ClickAsync(delete, pauseAfter: 1200);
            var modal = page.Locator(".modal.show");
            await HoldAsync(scene, modal, 3500);
            var before = page.Url;
            await scene.ClickAsync(modal.Locator("#modalOkButton"), pauseAfter: 200);
            await scene.OffCameraAsync(async () => await page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
            await scene.PauseAsync(1500);
            await HoldAsync(scene, page.GetByText("The template was removed").First, 2500);
        });
    }

    private static async Task DeployAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("dep-1", async () =>
        {
            await scene.PauseAsync(1000);
            await OpenAsync(scene, "Tools", "Deployments");
            await SubmitAsync(scene, Link(scene, "/Admin/DeploymentPlan/Index"));
            await SubmitAsync(scene, page.Locator("a").Filter(new() { HasTextString = "Surveys to production" }).First);
            await scene.ClickAsync(Exactly(page.Locator("body"), "a, button", "Add Step"), pauseAfter: 600);
            await FillTypeAsync(scene, page.GetByPlaceholder("Filter"), "survey");
            var step = page.Locator(".card").Filter(new() { HasTextString = "Survey Templates" }).Last;
            await HoldAsync(scene, step, 2500);
            await SubmitAsync(scene, step.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Add\s*$") }).First);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("dep-2", async () =>
        {
            var all = page.Locator("#SurveyTemplatesDeploymentStep_IncludeAll");
            await HoldAsync(scene, GroupOf(all), 2000);
            await scene.ClickAsync(all, pauseAfter: 800);
            await PickManyAsync(scene, "SurveyTemplatesDeploymentStep_Names", "Store visit", "Quiz");
            await scene.PauseAsync(800);
            await SubmitAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Create\s*$"), Visible = true }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("dep-3", async () =>
        {
            await scene.ClickAsync(Exactly(page.Locator("body"), "a, button", "Add Step"), pauseAfter: 600);
            await FillTypeAsync(scene, page.GetByPlaceholder("Filter"), "survey");
            var step = page.Locator(".card").Filter(new() { HasTextString = "Export surveys with their draft" }).Last;
            await HoldAsync(scene, step, 3000);
            await SubmitAsync(scene, step.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Add\s*$") }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("dep-4", async () =>
        {
            var tokens = page.GetByText("Include link tokens and passwords").First;
            await HoldAsync(scene, tokens, 4500);
            await SubmitAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Create\s*$"), Visible = true }).First);
            await scene.PauseAsync(2500);
        });
    }
}

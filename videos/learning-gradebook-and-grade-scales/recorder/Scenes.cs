using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Learning Gradebook and Grade Scales" video, one method per "clip" of storyboard.json. The site is the
/// Learning site of batch 2-13 after learning-grading, plus the seed of README.md. Everything is recorded as admin.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-scales", ScalesAsync),
        ("04-gradebook", GradebookAsync),
        ("05-counts", CountsAsync),
        ("06-reports", ReportsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private const string CourseTitle = "Workplace Safety Basics";

    private static ILocator Cell(Scene scene, string learner, int column) => scene.Page.Locator("main table tbody tr").Filter(new() { HasTextString = learner }).First.Locator("td, th").Nth(column);

    private static ILocator LearnerRow(Scene scene, string learner) => scene.Page.Locator("main table tbody tr").Filter(new() { HasTextString = learner }).First;

    private static ILocator Scale(Scene scene, string name) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = name, Visible = true }).First;

    // Chooses an option of a select that reloads the page, and waits for the new page off camera.
    private static async Task ChooseAsync(Scene scene, ILocator select, string label, string urlPart)
    {
        await scene.SelectAsync(select, label, 300);
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.WaitForURLAsync(url => url.Contains(urlPart, StringComparison.OrdinalIgnoreCase), new() { Timeout = 30000 });
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }, 200);
        await scene.PauseAsync(800);
    }

    private static async Task ScalesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("gs-1", async () =>
        {
            await scene.PauseAsync(1000);
            await OpenAsync(scene, "Learning");
            await SubmitAsync(scene, Link(scene, "/Admin/learning/grade-scales"));
            await scene.PauseAsync(800);
            await HoldAsync(scene, Scale(scene, "Pass or Fail"), 1800);
            await SubmitAsync(scene, Btn(scene, "Add a Grade Scale"));
            await scene.PauseAsync(800);
            await FillTypeAsync(scene, page.Locator("#Name"), "Letter Grades");
        });

        await scene.StepAsync("gs-2", async () =>
        {
            var bands = CardOf(scene, "Bands");
            await GoToAsync(scene, page.Locator("#Bands_0__MinPercent"));
            await HoldAsync(scene, bands, 4500);
            await GoToAsync(scene, page.Locator("#Bands_3__Passing"));
            await scene.ClickAsync(page.Locator("#Bands_3__Passing"), pauseAfter: 800);
            await ShowManyAsync(scene, 2500, page.Locator("#Bands_3__MinPercent"), page.Locator("#Bands_3__Label"), page.Locator("#Bands_3__Passing"));
        });

        await scene.StepAsync("gs-3", async () =>
        {
            var hint = page.GetByText("Each band runs from its percentage up to the next band").First;
            await GoToAsync(scene, hint);
            await HoldAsync(scene, hint, 3500);
            await SubmitAsync(scene, SaveButton(scene));
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.GetByText("The grade scale is saved").First, 2000);
        });

        await scene.StepAsync("gs-4", async () =>
        {
            await ShowManyAsync(scene, 3500, Scale(scene, "Letter Grades"), Scale(scene, "Pass or Fail"));
            var row = Scale(scene, "Letter Grades");
            var edit = row.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First;
            var delete = row.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Delete\s*$") }).First;
            await ShowManyAsync(scene, 2000, edit, delete);
            await scene.ClickAsync(delete, pauseAfter: 1500);
            await HoldAsync(scene, page.Locator(".modal.show"), 3000);
            await scene.ClickAsync(page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Cancel\s*$") }).First, pauseAfter: 1200);
        });
    }

    private static async Task GradebookAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;
        var courseSelect = page.Locator("select[name='courseId']");
        var scaleSelect = page.Locator("select[name='scaleId']");

        await scene.StepAsync("gb-1", async () =>
        {
            await scene.PauseAsync(1000);
            await OpenAsync(scene, "Learning");
            await SubmitAsync(scene, Link(scene, "/Admin/learning/gradebook"));
            await scene.PauseAsync(1000);
            await HoldAsync(scene, courseSelect, 1800);
            await ChooseAsync(scene, courseSelect, CourseTitle, "courseId=");
            await HoldAsync(scene, page.Locator("main table").First, 3500);
            await ShowManyAsync(scene, 3000, page.Locator("main table thead th").Filter(new() { HasTextString = "Hazard Walk Report" }).First, page.Locator("main table thead th").Filter(new() { HasTextString = "Safety Basics Quiz" }).First, page.Locator("main table thead th").Filter(new() { HasTextString = "Incident Response Quiz" }).First);
        });

        await scene.StepAsync("gb-2", async () =>
        {
            await ShowManyAsync(scene, 4000, LearnerRow(scene, "Marcus Hill").Locator(".text-danger").First, Cell(scene, "Daniel Okafor", 1));
        });

        await scene.StepAsync("gb-3", async () =>
        {
            var head = page.Locator("main table thead th");
            await ShowManyAsync(scene, 3500, head.Filter(new() { HasTextString = "weight 60" }).First, head.Filter(new() { HasTextString = "weight 40" }).First);
            await HoldAsync(scene, head.Filter(new() { HasTextString = "Course grade" }).First, 2500);
        });

        await scene.StepAsync("gb-4", async () =>
        {
            var dropped = LearnerRow(scene, "Sofia Reyes").Locator(".text-decoration-line-through").First;
            await GoToAsync(scene, dropped);
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 4000, dropped, LearnerRow(scene, "Sofia Reyes").Locator(".badge, .text-secondary").Filter(new() { HasTextString = "dropped" }).First);
        });

        await scene.StepAsync("gb-5", async () =>
        {
            await ChooseAsync(scene, scaleSelect, "Letter Grades", "scaleId=4");
            await HoldAsync(scene, page.Locator("main table").First, 2800);
            await ChooseAsync(scene, scaleSelect, "Pass or Fail", "scaleId=4");
            await HoldAsync(scene, page.Locator("main table").First, 2500);
            await ChooseAsync(scene, scaleSelect, "Letter Grades", "scaleId=4");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("gb-6", async () =>
        {
            await HoldAsync(scene, page.Locator("main table").First, 5000);
        });
    }

    private static async Task CountsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("ct-1", async () =>
        {
            await scene.PauseAsync(1000);
            await OpenAsync(scene, "Learning");
            await SubmitAsync(scene, Link(scene, "/Admin/Contents/ContentItems/Course"));
            await SubmitAsync(scene, page.Locator("li.list-group-item a").Filter(new() { HasTextString = CourseTitle }).First);
            await SubmitAsync(scene, RowOf(scene, "Safety Basics Quiz").Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await GoToAsync(scene, page.Locator("#CourseItemPart_Gradable"));
            await ShowManyAsync(scene, 5500, GroupOf(page.Locator("#CourseItemPart_Gradable")), GroupOf(page.Locator("#CourseItemPart_Weight")), GroupOf(page.Locator("#CourseItemPart_GradeCategoryId")));
        });

        await scene.StepAsync("ct-2", async () =>
        {
            await SubmitAsync(scene, page.Locator("a").Filter(new() { HasTextString = CourseTitle, Visible = true }).First);
            await SubmitAsync(scene, Btn(scene, "Edit Course"));
            await scene.PauseAsync(1000);
            var categories = page.Locator("#CoursePart_GradeCategories-editor");
            await GoToAsync(scene, categories);
            await HoldAsync(scene, CardOf(scene, "Grade categories"), 5500);
        });
    }

    // Reports, then its Surveys group (the second button of that name: the first is the Surveys menu).
    private static async Task OpenSurveyReportsAsync(Scene scene)
    {
        await OpenAsync(scene, "Reports");
        var group = Nav(scene).Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Surveys\s*$") }).Nth(1);

        if (await group.GetAttributeAsync("aria-expanded") != "true")
        {
            await scene.ClickAsync(group, pauseAfter: 400);
        }
    }

    private static async Task ReportsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("rp-1", async () =>
        {
            await scene.PauseAsync(1000);
            await OpenSurveyReportsAsync(scene);
            await SubmitAsync(scene, Link(scene, "/Admin/Reports/view/survey-scores"));
            await scene.PauseAsync(1000);
            await scene.SelectAsync(page.Locator("#ReportFilter_SurveyId"), "Safety Basics Quiz");
            await scene.OffCameraAsync(async () => await page.WaitForLoadStateAsync(LoadState.NetworkIdle), 200);
            await SubmitSameAsync(scene, Btn(scene, "Show"));
            await scene.PauseAsync(1500);
            await scene.OffCameraAsync(async () => await page.WaitForLoadStateAsync(LoadState.NetworkIdle), 200);
            await HoldAsync(scene, page.Locator("main table, main .card, main canvas").Last, 4500);
            await scene.ScrollAsync(0, 400);
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("rp-2", async () =>
        {
            await OpenSurveyReportsAsync(scene);
            await SubmitAsync(scene, Link(scene, "/Admin/Reports/view/survey-item-analysis"));
            await scene.PauseAsync(1000);
            await scene.SelectAsync(page.Locator("#ReportFilter_SurveyId"), "Safety Basics Quiz");
            await scene.OffCameraAsync(async () => await page.WaitForLoadStateAsync(LoadState.NetworkIdle), 200);
            await SubmitSameAsync(scene, Btn(scene, "Show"));
            await scene.PauseAsync(1500);
            await scene.OffCameraAsync(async () => await page.WaitForLoadStateAsync(LoadState.NetworkIdle), 200);
            await HoldAsync(scene, page.Locator("main table, main .card").Last, 5000);
        });

        await scene.StepAsync("rp-3", async () =>
        {
            await scene.OffCameraAsync(async () => await page.GotoAsync(BaseUrl + "/Admin", new() { WaitUntil = WaitUntilState.NetworkIdle }), 300);
            await OpenAsync(scene, "Tools", "Deployments");
            await SubmitAsync(scene, Link(scene, "/Admin/DeploymentPlan/Index"));
            await SubmitAsync(scene, page.Locator("a").Filter(new() { HasTextString = "Learner Records" }).First);
            await scene.ClickAsync(Exactly(page.Locator("body"), "a, button", "Add Step"), pauseAfter: 600);
            await FillTypeAsync(scene, page.GetByPlaceholder("Filter"), "grade scale");
            var step = page.Locator(".card").Filter(new() { HasTextString = "Learning grade scales" }).Last;
            await HoldAsync(scene, step, 3000);
            await SubmitAsync(scene, step.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Add\s*$") }).First);
            await scene.PauseAsync(1000);
            await HoldAsync(scene, page.GetByText("Exports every grade scale with its bands").First, 3500);
            await SubmitAsync(scene, page.Locator("button[type=submit]").Filter(new() { Visible = true }).First);
            await scene.PauseAsync(1500);
            await HoldAsync(scene, page.GetByText("Every grade scale with its bands").First, 3000);
        });
    }
}

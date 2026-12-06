using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string CourseTitle = "Workplace Safety Basics";

    private static ILocator Hint(Scene scene, string text) => scene.Page.GetByText(text, new() { Exact = false }).First;

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator(".card-header").Filter(new() { HasTextRegex = Exact(title) }) }).First;

    private static ILocator ItemBox(Scene scene, string title)
        => scene.Page.Locator("fieldset").Filter(new() { Has = scene.Page.Locator("legend").Filter(new() { HasTextString = title }) }).First;

    private static Task<ILocator> PublishButtonAsync(Scene scene)
        => Task.FromResult(scene.Page.Locator("button:visible").Filter(new() { HasTextRegex = Exact("Publish") }).First);

    private static async Task PublishAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(await PublishButtonAsync(scene));
        await scene.PauseAsync(1500);
    }

    // Learning, Courses, then Edit on the course's row.
    private static async Task OpenCourseEditorAsync(Scene scene)
    {
        await GoToAsync(scene, "Courses", "Learning");
        var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = CourseTitle, Visible = true }).First;
        await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
        await scene.PauseAsync(500);
    }

    // Learning, Courses, the course's title (its list of items), then Edit on one item.
    private static async Task OpenItemEditorAsync(Scene scene, string item)
    {
        await GoToAsync(scene, "Courses", "Learning");
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact(CourseTitle) }).First);
        await scene.PauseAsync(500);
        var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = item, Visible = true }).First;
        await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
        await scene.PauseAsync(500);
    }

    private static async Task ChooseAsync(Scene scene, string id, string label, int size = 4, int milliseconds = 1800)
    {
        var select = scene.Page.Locator("#" + id);
        await select.ScrollIntoViewIfNeededAsync();
        await select.EvaluateAsync("(e, n) => { e.size = n; }", size);
        await ShowAsync(scene, Field(scene, id), milliseconds);
        await select.SelectOptionAsync(new SelectOptionValue { Label = label });
        await select.EvaluateAsync("e => { e.removeAttribute('size'); }");
        await scene.PauseAsync(400);
    }

    private static async Task SetDateAsync(Scene scene, string id, string value)
    {
        var field = scene.Page.Locator("#" + id);
        await field.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(field, pauseAfter: 400);
        await field.FillAsync(value);
        await scene.PauseAsync(500);
    }

    private static async Task SignInAsAsync(Scene scene, string user, string path)
    {
        await scene.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(BaseUrl + "/Login");
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
        await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.Page.GotoAsync(BaseUrl + path);
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    // A course's row on the Courses list, then Edit.
    private static async Task OpenOtherCourseEditorAsync(Scene scene, string title)
    {
        await GoToAsync(scene, "Courses", "Learning");
        var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = title, Visible = true }).First;
        await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
        await scene.PauseAsync(500);
    }

    // Off camera: counts an item toward the grade, with a weight, and publishes it.
    private static async Task CountItemAsync(Scene scene, string item, string weight)
    {
        await OpenItemEditorAsync(scene, item);
        var box = scene.Page.Locator("#CourseItemPart_Gradable");
        await box.ScrollIntoViewIfNeededAsync();

        if (!await box.IsCheckedAsync())
        {
            await box.CheckAsync();
        }

        await scene.Page.Locator("#CourseItemPart_Weight").FillAsync(weight);
        await PublishAsync(scene);
    }

    // Off camera: puts an item in a grade category and publishes it.
    private static async Task CategoriseItemAsync(Scene scene, string item, string category)
    {
        await OpenItemEditorAsync(scene, item);
        var select = scene.Page.GetByLabel("Grade category", new() { Exact = true });
        await select.ScrollIntoViewIfNeededAsync();
        await select.SelectOptionAsync(new SelectOptionValue { Label = category });
        await PublishAsync(scene);
    }

    private static async Task ItemsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("grd-1", async () =>
        {
            await OpenItemEditorAsync(scene, "Hazard Walk Report");
            await Card(scene, "Grade").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Card(scene, "Grade"), 3000);
        });

        await scene.StepAsync("grd-2", async () =>
        {
            await TickAsync(scene, "CourseItemPart_Gradable");
            await SetAsync(scene, scene.Page.Locator("#CourseItemPart_Weight"), "2");
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("grd-3", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#CourseItemPart_PassMark"), "60");
            await ShowAsync(scene, Card(scene, "Grade"), 1500);
        });

        await scene.StepAsync("grd-4", async () =>
        {
            await Card(scene, "Course item: Coursework").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            var mode = scene.Page.Locator("#CourseItemPart_CompletionMode");
            await mode.EvaluateAsync("e => { e.size = 3; }");
            await ShowAsync(scene, mode.Locator("option").Filter(new() { HasTextString = "When the work is graded" }).First, 2800);
            await mode.EvaluateAsync("e => { e.removeAttribute('size'); }");
        });

        await scene.StepAsync("grd-5", async () =>
        {
            await Card(scene, "Grade").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, Field(scene, "CourseItemPart_AllowSelfReported"), 3000);
            await PublishAsync(scene);
            await scene.OffCameraAsync(async () =>
            {
                await CountItemAsync(scene, "Lifting Technique Check", "1");
                await CountItemAsync(scene, "Extinguisher Practical", "1");
                await GoToAsync(scene, "Courses", "Learning");
                await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact(CourseTitle) }).First);
            });
        });
    }

    private static async Task AddCategoryAsync(Scene scene, int index, string name, string weight)
    {
        await scene.ClickAsync(scene.Page.Locator("button[data-grade-category-add]"), pauseAfter: 600);
        var row = scene.Page.Locator("[data-grade-categories] [data-grade-category]").Nth(index);
        await SetAsync(scene, row.Locator("input[name$='.Name']"), name);

        if (weight != null)
        {
            await SetAsync(scene, row.Locator("input[name$='.Weight']"), weight);
        }
    }

    private static async Task CategoriesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cat-1", async () =>
        {
            await OpenCourseEditorAsync(scene);
            await Card(scene, "Grade categories").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Hint(scene, "Optional. A category's score is the weighted mean"), 2400);
            await scene.ClickAsync(scene.Page.Locator("button[data-grade-category-add]"), pauseAfter: 600);
            var row = scene.Page.Locator("[data-grade-categories] [data-grade-category]").Nth(0);
            await SetAsync(scene, row.Locator("input[name$='.Name']"), "Homework");
        });

        await scene.StepAsync("cat-2", async () =>
        {
            var first = scene.Page.Locator("[data-grade-categories] [data-grade-category]").Nth(0);
            await SetAsync(scene, first.Locator("input[name$='.Weight']"), "40");
            await AddCategoryAsync(scene, 1, "Practical", "60");
        });

        await scene.StepAsync("cat-3", async () =>
        {
            var first = scene.Page.Locator("[data-grade-categories] [data-grade-category]").Nth(0);
            await SetAsync(scene, first.Locator("input[name$='.DropLowest']"), "1");
            await scene.MoveToAsync(first.Locator("button[data-grade-category-remove]"));
            await scene.PauseAsync(1800);
            await PublishAsync(scene);
        });

        await scene.StepAsync("cat-4", async () =>
        {
            await OpenItemEditorAsync(scene, "Hazard Walk Report");
            await Card(scene, "Grade").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            var select = scene.Page.GetByLabel("Grade category", new() { Exact = true });
            await select.EvaluateAsync("e => { e.size = 3; }");
            await ShowAsync(scene, select, 1800);
            await select.SelectOptionAsync(new SelectOptionValue { Label = "Homework" });
            await select.EvaluateAsync("e => { e.removeAttribute('size'); }");
            await ShowAsync(scene, Card(scene, "Grade"), 2200);
            await PublishAsync(scene);
            await scene.OffCameraAsync(async () =>
            {
                await CategoriseItemAsync(scene, "Lifting Technique Check", "Homework");
                await CategoriseItemAsync(scene, "Extinguisher Practical", "Practical");
            });
        });

        await scene.StepAsync("cat-5", async () =>
        {
            await OpenCourseEditorAsync(scene);
            await Card(scene, "Grade categories").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, Card(scene, "Grade categories").Locator("[data-grade-categories]"), 1800);
            await ShowAsync(scene, Hint(scene, "A gradable item without a category counts as a category of its own"), 3500);
        });
    }

    private static async Task PassAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pass-1", async () =>
        {
            await OpenCourseEditorAsync(scene);
            await Card(scene, "Completion and grade").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, Field(scene, "CoursePart_PassMark"), 3500);
        });

        await scene.StepAsync("pass-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "CoursePart_MinimumGrade"), 1800);
            var select = scene.Page.Locator("#CoursePart_FinalItemId");
            await select.ScrollIntoViewIfNeededAsync();
            await select.EvaluateAsync("(e, n) => { e.size = n; }", 12);
            await ShowAsync(scene, Field(scene, "CoursePart_FinalItemId"), 2200);
            await select.SelectOptionAsync(new SelectOptionValue { Label = "Extinguisher Practical" });
            await ShowAsync(scene, Field(scene, "CoursePart_FinalItemId"), 1800);
            await select.EvaluateAsync("e => { e.removeAttribute('size'); }");
            await ShowAsync(scene, Hint(scene, "A graded item the learner must pass"), 1800);
            await PublishAsync(scene);
        });

        await scene.StepAsync("pass-3", async () =>
        {
            await OpenOtherCourseEditorAsync(scene, "Data Privacy Essentials");
            await Card(scene, "Completion and grade").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, scene.Page.Locator(".alert-warning").First, 4500);
        });

        await scene.StepAsync("pass-4", async () =>
        {
            await ShowAsync(scene, Hint(scene, "Mark an item"), 2800);
            var gradebook = scene.Page.Locator("#left-nav a").Filter(new() { HasTextRegex = Exact("Gradebook") }).First;
            await ShowAsync(scene, gradebook, 2800);
        });
    }
}

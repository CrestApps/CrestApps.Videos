using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string MoodleFeature = "CrestApps.OrchardCore.Learning.Assessments.MoodleImport";

    // The backup file the import takes (made by recorder/make-assets.py, never downloaded).
    private static string Asset(string name)
        => Path.Combine(Environment.GetEnvironmentVariable("LEARNING_ASSETS") ?? "C:/cavideo/r4/L4/learning-assets", name);

    private static ILocator FeatureRow(Scene scene, string id)
        => scene.Page.Locator("li.list-group-item").Filter(new() { Has = scene.Page.Locator($"input[id='{id}']") }).First;

    private static ILocator Hint(Scene scene, string text) => scene.Page.GetByText(text, new() { Exact = false }).First;

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator(".card-header").Filter(new() { HasTextRegex = Exact(title) }) }).First;

    // Replaces what the search box holds, which filters the list as it is typed.
    private static async Task ReplaceSearchAsync(Scene scene, string text)
    {
        var box = scene.Page.Locator("#search-box");
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync("");
        await scene.TypeAsync(box, text, 55);
        await scene.PauseAsync(600);
    }

    private static async Task PublishAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:visible").Filter(new() { HasTextRegex = Exact("Publish") }).First);
        await scene.PauseAsync(1500);
    }

    // Content, Import: the Bulk Import list.
    private static async Task OpenBulkImportAsync(Scene scene)
    {
        await GoToAsync(scene, "Import", "Content");
        await scene.PauseAsync(600);
    }

    // The Import button of the list, then Course.
    private static async Task StartCourseImportAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator("#new-dropdown"), pauseAfter: 900);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = Exact("Course") }).First);
        await scene.PauseAsync(600);
    }

    private static async Task ChooseBackupAsync(Scene scene)
    {
        var input = scene.Page.Locator("input[type=file]").First;

        if (await input.IsVisibleAsync())
        {
            var chooser = await scene.Page.RunAndWaitForFileChooserAsync(async () => await scene.ClickAsync(input, pauseAfter: 200));
            await chooser.SetFilesAsync(Asset("warehouse-housekeeping.mbz"));
        }
        else
        {
            await scene.ClickAsync(scene.Page.Locator("label[for='" + (await input.GetAttributeAsync("id")) + "']").First, pauseAfter: 200).ContinueWith(_ => Task.CompletedTask);
            await input.SetInputFilesAsync(Asset("warehouse-housekeeping.mbz"));
        }

        await scene.PauseAsync(900);
    }

    // Reloads Bulk Import until the newest row has a status that is not waiting or processing.
    private static async Task WaitForImportAsync(Scene scene, int rows)
    {
        for (var i = 0; i < 60; i++)
        {
            await scene.Page.ReloadAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            var done = await scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextRegex = new Regex("Completed") }).CountAsync();

            if (done >= rows)
            {
                return;
            }

            await Task.Delay(3000);
        }
    }

    private static async Task FeatureAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("feat-1", async () =>
        {
            await GoToAsync(scene, "Features", "Tools");
            await ReplaceSearchAsync(scene, "Moodle");
            var row = FeatureRow(scene, MoodleFeature);
            await ShowManyAsync(scene, 2200, row);
            await scene.ClickAsync(scene.Page.Locator("#btn-enable-" + MoodleFeature.Replace('.', '_')), pauseAfter: 900);

            if (await scene.Page.Locator("#modalOkButton").IsVisibleAsync())
            {
                await scene.ClickAsync(scene.Page.Locator("#modalOkButton"), pauseAfter: 100);
            }

            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("#btn-disable-" + MoodleFeature.Replace('.', '_') + ", #LoginForm_UserName").First.WaitForAsync(new() { State = WaitForSelectorState.Attached, Timeout = 300_000 });
                await EnsureSignedInAsync(scene);
                await scene.OpenAsync("/Admin/Features");
                await scene.Page.Locator("#left-nav a:visible").First.WaitForAsync();
            });
            await ReplaceSearchAsync(scene, "Learning");
            await ShowEachAsync(scene, 1300,
                FeatureRow(scene, "CrestApps.OrchardCore.Learning.Assessments"),
                FeatureRow(scene, "CrestApps.OrchardCore.Learning.Packages.Scorm"),
                FeatureRow(scene, "CrestApps.OrchardCore.Learning.CourseCategories"),
                FeatureRow(scene, MoodleFeature));
        });

        await scene.StepAsync("feat-2", async () =>
        {
            await ShowEachAsync(scene, 1800,
                FeatureRow(scene, "CrestApps.OrchardCore.Learning.Coursework"),
                FeatureRow(scene, "CrestApps.OrchardCore.Learning.Surveys"));
        });
    }

    private static async Task ImportAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("imp-1", async () =>
        {
            await OpenBulkImportAsync(scene);
            await ShowAsync(scene, scene.Page.Locator("#new-dropdown"), 1500);
            await StartCourseImportAsync(scene);
        });

        await scene.StepAsync("imp-2", async () =>
        {
            await Card(scene, "File Requirements").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, Hint(scene, "A Moodle course backup (.mbz"), 4500);
        });

        await scene.StepAsync("imp-3", async () =>
        {
            await scene.Page.EvaluateAsync("window.scrollTo(0, 0)");
            await scene.PauseAsync(700);
            await ChooseBackupAsync(scene);
            await ShowAsync(scene, Field(scene, "ImportContent_PublishImportedContent"), 2400);
            await TickAsync(scene, "ImportContent_PublishImportedContent", false);
            await ShowAsync(scene, Field(scene, "ImportContent_PublishImportedContent"), 1600);
        });

        await scene.StepAsync("imp-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:visible, input[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Upload") }).First);
            await scene.PauseAsync(2500);
        });
    }

    private static async Task ResultAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/content-transfer-entries");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("res-1", async () =>
        {
            await OpenBulkImportAsync(scene);
            await scene.OffCameraAsync(async () => await WaitForImportAsync(scene, 1));
            var row = scene.Page.Locator("li.list-group-item.item").First;
            await ShowAsync(scene, row, 3000);
        });

        await scene.StepAsync("res-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Not imported from Moodle").First, 3000);
        });

        await scene.StepAsync("res-3", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Needs attention after the Moodle import").First, 3000);
        });

        await scene.StepAsync("res-4", async () =>
        {
            var row = scene.Page.Locator("li.list-group-item.item").First;
            await scene.ClickAsync(row.Locator("button").Filter(new() { HasTextRegex = new Regex("Actions") }).First, pauseAfter: 900);
            var item = scene.Page.Locator(".dropdown-menu.show").GetByText(new Regex("Download Errors")).First;
            await ShowAsync(scene, item, 2200);
            var download = await scene.Page.RunAndWaitForDownloadAsync(async () => await scene.ClickAsync(item, pauseAfter: 1200));
            await scene.PauseAsync(1500);
        });
    }

    private static async Task CourseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();
        const string title = "Warehouse Housekeeping";

        await scene.StepAsync("crs-1", async () =>
        {
            await GoToAsync(scene, "Courses", "Learning");
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = title, Visible = true }).First;
            await ShowAsync(scene, row, 2200);
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            await ShowAsync(scene, Field(scene, "CoursePart_Code"), 2000);
            var category = scene.Page.Locator("input[name='Course.Category.UniqueValue']:checked").First;
            await ShowAsync(scene, category.Locator("xpath=ancestor::*[contains(@class,'ocat-wrapper')][1]"), 2400);
        });

        await scene.StepAsync("crs-2", async () =>
        {
            await Card(scene, "Outline").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, Card(scene, "Outline"), 2600);
            await Card(scene, "Items in the outline").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, Card(scene, "Items in the outline"), 3200);
        });

        await scene.StepAsync("crs-3", async () =>
        {
            var mode = scene.Page.Locator("#CoursePart_EnrollmentMode");
            await mode.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, Field(scene, "CoursePart_EnrollmentMode"), 2200);
            await SetAsync(scene, scene.Page.Locator("#CoursePart_NewEnrollmentKey"), "clean-floors");
            await PublishAsync(scene);
        });

        await scene.StepAsync("crs-4", async () =>
        {
            await GoToAsync(scene, "Courses", "Learning");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact(title) }).First);
            await scene.PauseAsync(600);
            var page = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Why Housekeeping Matters", Visible = true }).First;
            await scene.ClickAndWaitForNavigationAsync(page.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator(".trumbowyg-box, #HtmlBodyPart_Html").First, 2200);
            await Card(scene, "Course item: Page").ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, Field(scene, "CourseItemPart_CompletionMode"), 2200);
            await GoToAsync(scene, "Courses", "Learning");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact(title) }).First);
            var link = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Housekeeping Checklist", Visible = true }).First;
            await scene.ClickAndWaitForNavigationAsync(link.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            await ShowAsync(scene, Field(scene, "LinkLesson_Url_Url"), 2200);
            await Card(scene, "Course item: Link").ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, Field(scene, "CourseItemPart_CompletionMode"), 2800);
        });
    }

    private static async Task AgainAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("agn-1", async () =>
        {
            await OpenBulkImportAsync(scene);
            await StartCourseImportAsync(scene);
            await ChooseBackupAsync(scene);
            await TickAsync(scene, "ImportContent_PublishImportedContent", false);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:visible, input[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Upload") }).First);
            await scene.OffCameraAsync(async () => await WaitForImportAsync(scene, 2));
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item.item").First, 1800);
            await GoToAsync(scene, "Courses", "Learning");
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Warehouse Housekeeping", Visible = true }).First, 2400);
        });

        await scene.StepAsync("agn-2", async () =>
        {
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Warehouse Housekeeping", Visible = true }).First;
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await Card(scene, "Outline").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, Card(scene, "Outline"), 3600);
        });
    }
}

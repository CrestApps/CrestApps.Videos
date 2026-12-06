using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // The files the clips upload (made by recorder/make-assets.py, never downloaded).
    private static string Asset(string name)
        => Path.Combine(Environment.GetEnvironmentVariable("LEARNING_ASSETS") ?? "C:/cavideo/r4/L4/learning-assets", name);

    // Draws the options of a closed native list (a headless browser draws none): shows it as a list, then back.
    private static async Task OpenListAsync(ILocator select, int size)
        => await select.EvaluateAsync("(e, n) => { e.size = n; }", size);

    private static Task CloseListAsync(ILocator select) => select.EvaluateAsync("e => { e.removeAttribute('size'); }");

    private static ILocator Hint(Scene scene, string text) => scene.Page.GetByText(text, new() { Exact = false }).First;

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator(".card-header").Filter(new() { HasTextRegex = Exact(title) }) }).First;

    private static async Task TypeBodyAsync(Scene scene, string text)
    {
        var editor = scene.Page.Locator(".trumbowyg-editor").First;
        await editor.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(editor, pauseAfter: 150);
        await scene.TypeAsync(editor, text, 14);
        await scene.PauseAsync(300);
    }

    // An attached-file field: Add media opens the file chooser at once, the file uploads and shows in the list.
    private static async Task UploadAsync(Scene scene, string fieldId, string file)
    {
        var field = scene.Page.Locator("#" + fieldId);
        await field.ScrollIntoViewIfNeededAsync();
        var add = field.Locator("label.mf-btn-primary").First;
        var chooser = await scene.Page.RunAndWaitForFileChooserAsync(async () => await scene.ClickAsync(add, pauseAfter: 100));
        await chooser.SetFilesAsync(Asset(file));
        await field.GetByText(file).First.WaitForAsync(new() { Timeout = 60_000 });
        await scene.PauseAsync(900);
    }

    // The courses list, then the course's own page with its items.
    private static async Task OpenCourseAsync(Scene scene)
    {
        await GoToAsync(scene, "Courses", "Learning");
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("Workplace Safety Basics") }).First);
        await scene.PauseAsync(500);
    }

    // The New menu of the course's page: choose the kind of item.
    private static async Task NewItemAsync(Scene scene, string kind)
    {
        await scene.ClickAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("New") }).First, pauseAfter: 900);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact(kind) }).First);
        await scene.PauseAsync(500);
    }

    private static async Task PublishAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:visible").Filter(new() { HasTextRegex = Exact("Publish") }).First);
        await scene.PauseAsync(1200);
    }

    private static async Task ChooseAsync(Scene scene, string id, string label, int size = 4, int milliseconds = 1800)
    {
        var select = scene.Page.Locator("#" + id);
        await select.ScrollIntoViewIfNeededAsync();
        await OpenListAsync(select, size);
        await ShowAsync(scene, Field(scene, id), milliseconds);
        await select.SelectOptionAsync(new SelectOptionValue { Label = label });
        await CloseListAsync(select);
        await scene.PauseAsync(400);
    }

    private static async Task OpenCreateAsync(Scene scene, string type)
    {
        await scene.OpenAsync("/Admin/Contents/ContentTypes/" + type + "/Create");
    }

    private static async Task PageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("page-1", async () =>
        {
            await OpenCourseAsync(scene);
            await scene.ClickAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("New") }).First, pauseAfter: 1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("Page lesson") }).First);
        });

        await scene.StepAsync("page-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#TitlePart_Title"), "Welcome to the Course");
            await TypeBodyAsync(scene, "Welcome to Workplace Safety Basics. This course takes about ninety minutes.");
            await UploadAsync(scene, "PageLesson_Attachments", "floor-plan.pdf");
            await ShowAsync(scene, Field(scene, "PageLesson_Attachments"), 1500);
        });

        await scene.StepAsync("page-3", async () =>
        {
            await Card(scene, "Course item: Page").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ChooseAsync(scene, "CourseItemPart_CompletionMode", "When the learner opens it", 4, 3000);
        });

        await scene.StepAsync("page-4", async () =>
        {
            await ChooseAsync(scene, "CourseItemPart_CompletionMode", "After a minimum time on it", 4, 800);
            await ShowAsync(scene, Field(scene, "CourseItemPart_MinimumMinutes"), 1500);
            await scene.Page.Locator("#CourseItemPart_CompletionMode").SelectOptionAsync(new SelectOptionValue { Label = "When the learner opens it" });
            await SetAsync(scene, scene.Page.Locator("#CourseItemPart_EstimatedMinutes"), "5");
            await ShowAsync(scene, Field(scene, "CourseItemPart_EstimatedMinutes"), 1200);
        });

        await scene.StepAsync("page-5", async () =>
        {
            await TickAsync(scene, "CourseItemPart_FreePreview");
            await ShowAsync(scene, Field(scene, "CourseItemPart_FreePreview").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"), 2500);
            await PublishAsync(scene);
        });
    }

    private static async Task VideoAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("vid-1", async () =>
        {
            await OpenCourseAsync(scene);
            await NewItemAsync(scene, "Video lesson");
            await SetAsync(scene, scene.Page.Locator("#TitlePart_Title"), "Lifting Safely");
            await UploadAsync(scene, "VideoLesson_Video", "lifting-safely.mp4");
            await ShowAsync(scene, Field(scene, "VideoLesson_Video"), 900);
            await UploadAsync(scene, "VideoLesson_Captions", "lifting-safely.vtt");
            await ShowAsync(scene, Field(scene, "VideoLesson_Captions"), 900);
        });

        await scene.StepAsync("vid-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "VideoLesson_YouTube_RawAddress"), 3500);
        });

        await scene.StepAsync("vid-3", async () =>
        {
            await Card(scene, "Video").ScrollIntoViewIfNeededAsync();
            await SetAsync(scene, scene.Page.Locator("#VideoLessonPart_RequiredPercent"), "90");
            await ShowAsync(scene, Field(scene, "VideoLessonPart_RequiredPercent"), 3000);
        });

        await scene.StepAsync("vid-4", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#VideoLessonPart_DurationMinutes"), "0.3");
            await ShowAsync(scene, Field(scene, "VideoLessonPart_DurationMinutes"), 3500);
        });

        await scene.StepAsync("vid-5", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#VideoLessonPart_Transcript"), "Bend your knees. Keep the load close. Ask for help.");
            await ShowAsync(scene, Field(scene, "VideoLessonPart_Transcript"), 1800);
            await Card(scene, "Course item: Video").ScrollIntoViewIfNeededAsync();
            await ChooseAsync(scene, "CourseItemPart_CompletionMode", "When the learner has watched enough of the video", 4, 2600);
            await PublishAsync(scene);
        });
    }

    private static async Task FileLinkAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("file-1", async () =>
        {
            await OpenCourseAsync(scene);
            await NewItemAsync(scene, "File lesson");
            await SetAsync(scene, scene.Page.Locator("#TitlePart_Title"), "Safety Handbook");
            await UploadAsync(scene, "FileLesson_Files", "safety-handbook.pdf");
            await ShowAsync(scene, Field(scene, "FileLesson_Files"), 1500);
            await ChooseAsync(scene, "CourseItemPart_CompletionMode", "When the learner marks it done", 3, 1800);
            await PublishAsync(scene);
        });

        await scene.StepAsync("file-2", async () =>
        {
            await NewItemAsync(scene, "Link lesson");
            await SetAsync(scene, scene.Page.Locator("#TitlePart_Title"), "Report a Hazard");
            await SetAsync(scene, scene.Page.Locator("#LinkLesson_Url_Url"), "https://www.example.com/report-a-hazard");
            await SetAsync(scene, scene.Page.Locator("#LinkLesson_Url_Text"), "Hazard report form");
            await ShowAsync(scene, Field(scene, "LinkLesson_Url_Url"), 1800);
            await Card(scene, "Course item: Link").ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, Field(scene, "CourseItemPart_CompletionMode"), 1500);
            await PublishAsync(scene);
        });
    }

    private static async Task AckAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ack-1", async () =>
        {
            await OpenCourseAsync(scene);
            await NewItemAsync(scene, "Acknowledgement");
            await SetAsync(scene, scene.Page.Locator("#TitlePart_Title"), "Safety Policy");
            await TypeBodyAsync(scene, "Every person on the floor follows this policy. Report hazards at once. Ask before you lift.");
            await SetAsync(scene, scene.Page.Locator("#AcknowledgementPart_Statement"), "I have read and understood the Contoso safety policy.");
            await ShowAsync(scene, Field(scene, "AcknowledgementPart_Statement"), 1500);
        });

        await scene.StepAsync("ack-2", async () =>
        {
            await ShowAsync(scene, Hint(scene, "The learner ticks this statement to complete the item"), 3000);
            await Card(scene, "Course item: Acknowledgement").ScrollIntoViewIfNeededAsync();
            await ChooseAsync(scene, "CourseItemPart_CompletionMode", "When the learner confirms the statement", 2, 2200);
            await PublishAsync(scene);
        });
    }

    private static async Task TextAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("text-1", async () =>
        {
            await OpenCourseAsync(scene);
            await NewItemAsync(scene, "Text");
            await SetAsync(scene, scene.Page.Locator("#TitlePart_Title"), "Before You Start");
            await TypeBodyAsync(scene, "The next lessons take place on the warehouse floor. Wear your safety shoes.");
        });

        await scene.StepAsync("text-2", async () =>
        {
            await Card(scene, "Course item: Text").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Card(scene, "Course item: Text"), 3500);
            await PublishAsync(scene);
        });
    }

    private static async Task ItemsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("itm-1", async () =>
        {
            await OpenCourseAsync(scene);
            var rows = scene.Page.Locator("li.list-group-item:visible");
            var count = await rows.CountAsync();

            for (var i = 0; i < Math.Min(count, 6); i++)
            {
                await ShowAsync(scene, rows.Nth(i), 500);
            }

            var handbook = rows.Filter(new() { HasTextString = "Safety Handbook" }).First;
            await scene.ClickAndWaitForNavigationAsync(handbook.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:visible").Filter(new() { HasTextRegex = Exact("Save Draft") }).First);
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item:visible").Filter(new() { HasTextString = "Safety Handbook" }).First, 2200);
        });

        await scene.StepAsync("itm-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("Edit Course") }).First);
            await Card(scene, "Items in the outline").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Card(scene, "Items in the outline"), 4500);
        });
    }
}

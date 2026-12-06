using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string CreatePath = "/Admin/Contents/ContentTypes/Course/Create";

    // Draws the options of a closed native list (a headless browser draws none): shows it as a list, then back.
    private static async Task OpenListAsync(ILocator select, int size)
        => await select.EvaluateAsync("(e, n) => { e.size = n; }", size);

    private static Task CloseListAsync(ILocator select) => select.EvaluateAsync("e => { e.removeAttribute('size'); }");

    // The text of a hint (the small line under a field) or a label, found by the start of its text.
    private static ILocator Hint(Scene scene, string text) => scene.Page.GetByText(text, new() { Exact = false }).First;

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator(".card-header").Filter(new() { HasTextRegex = Exact(title) }) }).First;

    // Types into the rich text editor of the body.
    private static async Task TypeBodyAsync(Scene scene, string text)
    {
        var editor = scene.Page.Locator(".trumbowyg-editor").First;
        await editor.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(editor, pauseAfter: 150);
        await scene.TypeAsync(editor, text, 18);
        await scene.PauseAsync(300);
    }

    // The Cover image field: Add media, choose the picture, OK.
    private static async Task PickCoverAsync(Scene scene, bool fast = false)
    {
        var field = scene.Page.Locator("#Course_Cover");
        await field.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(field.Locator("button").Filter(new() { HasTextString = "Add media" }).First, pauseAfter: fast ? 300 : 900);
        var file = scene.Page.Locator(".file-item").Filter(new() { HasTextString = "safety-cover.jpg" }).Locator("input[type=checkbox]").First;
        await file.WaitForAsync();
        await scene.ClickAsync(file, pauseAfter: fast ? 200 : 700);
        await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "OK", Exact = true }).Filter(new() { Visible = true }).First, pauseAfter: fast ? 300 : 900);
    }

    private static async Task ClickLabelAsync(Scene scene, string text)
        => await scene.ClickAsync(scene.Page.Locator("label.form-check-label").Filter(new() { HasTextRegex = Exact(text) }).First, pauseAfter: 600);

    // A picker of people (bootstrap-select with a live search): open it, type, choose the person.
    private static async Task PickUserAsync(Scene scene, string id, string search, string name)
    {
        await scene.ClickAsync(scene.Page.Locator($"button[data-id='user-picker-CoursePart-{id}']"), pauseAfter: 700);
        await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show .bs-searchbox input").First, search, delay: 90);
        var option = scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = name }).First;
        await option.WaitForAsync();
        await scene.PauseAsync(500);
        await scene.ClickAsync(option, pauseAfter: 700);
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(400);
    }

    // Off camera: signs out and signs in again as another person (the second browser session of the shot list).
    private static async Task SignInAsAsync(Scene scene, string user)
    {
        await scene.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(BaseUrl + "/Login");
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
        await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.Page.GotoAsync(BaseUrl + "/Admin");
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private static async Task FillQuickAsync(Scene scene, string selector, string value)
    {
        var field = scene.Page.Locator(selector);
        await field.ScrollIntoViewIfNeededAsync();
        await field.FillAsync(value);
    }

    // A date and time field: the value is set at once (typing into it would garble it).
    private static async Task SetDateAsync(Scene scene, string id, string value)
    {
        var field = scene.Page.Locator("#" + id);
        await field.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(field, pauseAfter: 400);
        await field.FillAsync(value);
        await scene.PauseAsync(500);
    }

    private static async Task CreateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("crs-1", async () =>
        {
            await GoToAsync(scene, "Courses", "Learning");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("New Course") }).First);
            await SetAsync(scene, scene.Page.Locator("#TitlePart_Title"), "Workplace Safety Basics");
            await TypeBodyAsync(scene, "Everything a new member of the warehouse team needs to work safely from the first day.");
            await PickCoverAsync(scene);
            await ShowAsync(scene, Field(scene, "Course_Cover"), 1500);
        });

        await scene.StepAsync("crs-2", async () =>
        {
            var category = scene.Page.Locator("#Course_Category_TermEntries_FieldWrapper");
            await category.ScrollIntoViewIfNeededAsync();
            await ClickLabelAsync(scene, "Safety");
            await ShowAsync(scene, category, 2000);
        });

        await scene.StepAsync("crs-3", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#CoursePart_Code"), "SAFE-101");
            await ShowAsync(scene, Field(scene, "CoursePart_Code"), 900);
            await SetAsync(scene, scene.Page.Locator("#CoursePart_Summary"), "Hazards, lifting, reporting and the safety policy, in about ninety minutes.");
            await ShowAsync(scene, Field(scene, "CoursePart_Summary"), 900);
        });

        await scene.StepAsync("crs-4", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#CoursePart_Level"), "Beginner");
            await ShowAsync(scene, Field(scene, "CoursePart_Level"), 900);
            await SetAsync(scene, scene.Page.Locator("#CoursePart_EstimatedMinutes"), "90");
            await ShowAsync(scene, Card(scene, "Course"), 1500);
        });
    }

    private static async Task DatesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(CreatePath);
        await scene.StartCaptureAsync();

        await scene.StepAsync("date-1", async () =>
        {
            await Card(scene, "Dates").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await SetDateAsync(scene, "CoursePart_Starts", "2027-01-01T09:00");
            await ShowAsync(scene, Field(scene, "CoursePart_Starts"), 3500);
        });

        await scene.StepAsync("date-2", async () =>
        {
            await SetDateAsync(scene, "CoursePart_Ends", "2027-01-31T17:00");
            await ShowAsync(scene, Field(scene, "CoursePart_Ends"), 3500);
            await scene.Page.Locator("#CoursePart_Starts").FillAsync("");
            await scene.Page.Locator("#CoursePart_Ends").FillAsync("");
            await ShowAsync(scene, Card(scene, "Dates"), 1500);
        });
    }

    private static async Task EnrollmentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(CreatePath);
        await scene.StartCaptureAsync();
        var mode = scene.Page.Locator("#CoursePart_EnrollmentMode");

        await scene.StepAsync("enr-1", async () =>
        {
            await Card(scene, "Enrollment").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await OpenListAsync(mode, 4);
            await ShowAsync(scene, mode.Locator("option").Nth(0), 2200);
            await ShowAsync(scene, mode.Locator("option").Nth(1), 2200);
        });

        await scene.StepAsync("enr-2", async () =>
        {
            await mode.SelectOptionAsync("Key");
            await CloseListAsync(mode);
            await scene.PauseAsync(500);
            var key = scene.Page.Locator("#CoursePart_NewEnrollmentKey");
            await SetAsync(scene, key, "safety-2026");
            await ShowAsync(scene, Field(scene, "CoursePart_NewEnrollmentKey"), 4500);
        });

        await scene.StepAsync("enr-3", async () =>
        {
            await OpenListAsync(mode, 4);
            await ShowAsync(scene, mode.Locator("option").Nth(3), 2500);
            await mode.SelectOptionAsync("Open");
            await CloseListAsync(mode);
            await scene.Page.Locator("#CoursePart_NewEnrollmentKey").FillAsync("");
            await scene.PauseAsync(500);
            await ShowAsync(scene, Field(scene, "CoursePart_EnrollmentMode"), 2500);
        });

        await scene.StepAsync("enr-4", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#CoursePart_AccessDays"), "365");
            await ShowAsync(scene, Field(scene, "CoursePart_AccessDays"), 1500);
            await scene.Page.Locator("#CoursePart_AccessDays").FillAsync("");
            var picker = scene.Page.Locator("button[data-id='CoursePart_PrerequisiteCourseIds']");
            await picker.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(picker, pauseAfter: 700);
            await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show .bs-searchbox input").First, "Data", delay: 90);
            var option = scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "Data Privacy Essentials" }).First;
            await option.WaitForAsync();
            await scene.PauseAsync(600);
            await scene.ClickAsync(option, pauseAfter: 900);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(700);
            await ShowAsync(scene, Field(scene, "CoursePart_PrerequisiteCourseIds"), 1500);
            await scene.ClickAsync(scene.Page.Locator("button.bs-selected-item").First, pauseAfter: 900);
        });
    }

    private static async Task CompletionAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(CreatePath);
        await scene.StartCaptureAsync();

        await scene.StepAsync("comp-1", async () =>
        {
            await Card(scene, "Completion and grade").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, Hint(scene, "A learner completes the course when every required item"), 4500);
        });

        await scene.StepAsync("comp-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#CoursePart_PassMark"), "70");
            await ShowAsync(scene, Field(scene, "CoursePart_PassMark"), 3200);
            await ShowAsync(scene, Field(scene, "CoursePart_MinimumGrade"), 3200);
        });

        await scene.StepAsync("comp-3", async () =>
        {
            await ShowAsync(scene, Field(scene, "CoursePart_MinimumMinutes"), 3000);
            var final = scene.Page.Locator("#CoursePart_FinalItemId");
            await OpenListAsync(final, 2);
            await ShowAsync(scene, Field(scene, "CoursePart_FinalItemId"), 3200);
            await CloseListAsync(final);
        });

        await scene.StepAsync("comp-4", async () =>
        {
            await TickAsync(scene, "CoursePart_RequireStaffApproval");
            var role = scene.Page.Locator("#CoursePart_ApprovalRole");
            await OpenListAsync(role, 5);
            await ShowAsync(scene, Field(scene, "CoursePart_ApprovalRole"), 3200);
            await CloseListAsync(role);
            await TickAsync(scene, "CoursePart_RequireStaffApproval", false);
        });

        await scene.StepAsync("comp-5", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#CoursePart_NeverCompletes").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"), 3800);
        });
    }

    // Everything the other clips filled in, quickly and off camera, so that the saved course is the one the video builds.
    private static async Task PrefillCourseAsync(Scene scene)
    {
        await FillQuickAsync(scene, "#TitlePart_Title", "Workplace Safety Basics");
        await scene.Page.Locator(".trumbowyg-editor").First.FillAsync("Everything a new member of the warehouse team needs to work safely from the first day.");
        await PickCoverAsync(scene, fast: true);
        await scene.Page.Locator("#Course_Category_TermEntries_0__Selected").CheckAsync();
        await FillQuickAsync(scene, "#CoursePart_Code", "SAFE-101");
        await FillQuickAsync(scene, "#CoursePart_Summary", "Hazards, lifting, reporting and the safety policy, in about ninety minutes.");
        await FillQuickAsync(scene, "#CoursePart_Level", "Beginner");
        await FillQuickAsync(scene, "#CoursePart_EstimatedMinutes", "90");
        await scene.Page.Locator("#CoursePart_EnrollmentMode").SelectOptionAsync("Open");
        await FillQuickAsync(scene, "#CoursePart_PassMark", "70");
    }

    private static async Task StaffAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(CreatePath);
        await PrefillCourseAsync(scene);
        await Card(scene, "Course staff").ScrollIntoViewIfNeededAsync();
        await scene.StartCaptureAsync();

        await scene.StepAsync("staff-1", async () =>
        {
            await PickUserAsync(scene, "InstructorIds", "Priya", "priya.patel");
            await ShowAsync(scene, Field(scene, "user-picker-CoursePart-AssistantIds"), 1200);
            await ShowAsync(scene, Hint(scene, "Instructors and assistants edit the course"), 2200);
        });

        await scene.StepAsync("staff-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "user-picker-CoursePart-GraderIds"), 1800);
            await ShowAsync(scene, Field(scene, "user-picker-CoursePart-ObserverIds"), 1800);
            await ShowAsync(scene, Hint(scene, "Observers see the course and its learners"), 2200);
        });

        await scene.StepAsync("staff-3", async () =>
        {
            var save = scene.Page.Locator("button:visible").Filter(new() { HasTextRegex = Exact("Save Draft") }).First;
            await ShowAsync(scene, save, 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:visible").Filter(new() { HasTextRegex = Exact("Publish") }).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("staff-4", async () =>
        {
            await scene.OffCameraAsync(async () => await SignInAsAsync(scene, "aisha.khan"));
            await GoToAsync(scene, "Courses", "Learning");
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Data Privacy Essentials", Visible = true }).First;
            await ShowAsync(scene, row, 700);
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await Card(scene, "Enrollment").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Card(scene, "Enrollment"), 2400);
            await Card(scene, "Course staff").ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, Card(scene, "Course staff"), 3000);
        });
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await GoToAsync(scene, "Courses", "Learning");
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").First, 800);
            var search = scene.Page.Locator("#Options_SearchText");
            await scene.ClickAsync(search, pauseAfter: 150);
            await scene.TypeAsync(search, "Safety", 70);
            await search.PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(900);
            await scene.Page.Locator("#Options_SearchText").FillAsync("");
            await scene.Page.Locator("#Options_SearchText").PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.ClickAsync(scene.Page.Locator("button[data-id='Options_ContentsStatus']"), pauseAfter: 900);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(scene.Page.Locator("button[data-id^='Taxonomy']").First, pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "Compliance" }).First);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("button[data-id^='Taxonomy']").First, pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "Show all" }).First);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("list-2", async () =>
        {
            await scene.OffCameraAsync(async () => await SignInAsAsync(scene, "aisha.khan"));
            await GoToAsync(scene, "Courses", "Learning");
            await scene.PauseAsync(2500);
        });
    }
}

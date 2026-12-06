using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Course surveys: feedback surveys and choices" video. The site is the Learning batch site with Learning
/// Surveys and Reports on, the course Workplace Safety Basics with its learners, and no survey yet (see README.md).
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    // A throwaway local site: see references/recording.md.
    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private const string CourseTitle = "Workplace Safety Basics";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-feedback", FeedbackAsync),
        ("04-design", DesignAsync),
        ("05-access", AccessAsync),
        ("06-choice", ChoiceAsync),
        ("07-learner", LearnerAsync),
        ("08-totals", TotalsAsync),
    ];

    public static async Task RecordAsync(IBrowser browser, string outputRoot, IReadOnlyDictionary<string, double> durations, string[] names)
    {
        var selected = names is ["all"] ? s_clips : s_clips.Where(clip => names.Contains(clip.Name)).ToArray();

        foreach (var (name, record) in selected)
        {
            Console.WriteLine($"Recording {name}");
            await record(browser, Path.Combine(outputRoot, name), durations);
        }
    }

    private static Task<Scene> NewSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath, Path.GetDirectoryName(directory), durations);

    // ----- Helpers -----

    // Clicks a link or button that loads another page; the wait is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button, int settle = 500)
    {
        var before = scene.Page.Url;
        Console.WriteLine("    click: " + (await button.InnerTextAsync()).Trim().ReplaceLineEndings(" ") + " (" + await button.GetAttributeAsync("href") + ")");
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(settle);
    }

    // A click that reloads the same address (a save): waits for the page to settle, off camera.
    private static async Task SaveAsync(Scene scene, ILocator button)
    {
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Task.Delay(600);
        }, 200);
        await scene.PauseAsync(400);
    }

    private static ILocator Nav(Scene scene) => scene.Page.Locator("#left-nav");

    private static ILocator Exactly(ILocator scope, string selector, string text) => scope.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static async Task ClickMenuAsync(Scene scene, string[] groups, string linkText)
    {
        var nav = Nav(scene);

        foreach (var group in groups)
        {
            var button = groups.Length > 1 && group == "Surveys" ? nav.Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Surveys\\s*$") }).Last : Exactly(nav, "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await button.ScrollIntoViewIfNeededAsync();
                await scene.ClickAsync(button, pauseAfter: 250);
            }
        }

        var link = Exactly(nav, "a", linkText);
        await link.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(300);
        await SubmitAsync(scene, link);
    }

    private static async Task ShowAsync(Scene scene, ILocator target, int hold = 1500, string caption = null)
    {
        await scene.HighlightAsync(target, caption);
        await scene.PauseAsync(hold);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator Card(Scene scene, string text) => scene.Page.Locator(".card").Filter(new() { HasTextString = text }).Last;

    private static async Task CenterAsync(Scene scene, ILocator locator)
    {
        await locator.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(250);
        await scene.NudgeAsync();
    }

    // Replaces the text of a field, typed.
    private static async Task ReplaceAsync(Scene scene, ILocator field, string text, int delay = 30)
    {
        await scene.ClickAsync(field, pauseAfter: 100);
        await scene.Page.Keyboard.PressAsync("Control+A");
        await field.PressSequentiallyAsync(text, new() { Delay = delay });
        await scene.PauseAsync(150);
    }

    private static ILocator ButtonOrLink(Scene scene, string name)
        => scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(name) + "\\s*$") }).Filter(new() { Visible = true }).First;

    // The id of a content item listed on the admin page of its type, found by its title.
    private static async Task<string> ItemIdAsync(IBrowser browser, string type, string title)
    {
        await using var context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = 1536, Height = 864 }, StorageStatePath = StatePath });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{BaseUrl}/Admin/Contents/ContentItems/{type}", new() { WaitUntil = WaitUntilState.NetworkIdle });
        var href = await page.Locator("li.list-group-item").Filter(new() { HasTextString = title }).First.Locator("a[href*='/Edit']").First.GetAttributeAsync("href");
        return Regex.Match(href, "ContentItems/([^/?]+)/Edit").Groups[1].Value;
    }

    private static async Task<Scene> StartAtAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations, string path)
    {
        var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(path);
        return scene;
    }

    // Signs the page of the scene in as another person and opens a path; it is a cut, so do it before the capture.
    private static async Task SwitchUserAsync(Scene scene, string user, string path)
    {
        await scene.Page.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(BaseUrl + "/Login", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
        await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await scene.OpenAsync(path);
    }

    // Opens the item of a course with the Course page's "New" menu.
    private static async Task NewItemAsync(Scene scene, string type)
    {
        await scene.ClickAsync(scene.Page.Locator("a:has-text('New')").First, pauseAfter: 250);
        await SubmitAsync(scene, scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = type }).First);
    }

    private static async Task PublishAsync(Scene scene)
        => await SubmitAsync(scene, scene.Page.Locator("button[name='submit.Publish']:visible").First);

    // The row of an item in the course's outline: its fields are named CourseOutlinePart.Items[i].*
    private static async Task<int> OutlineIndexAsync(Scene scene, string title)
    {
        var inputs = scene.Page.Locator("[name^='CourseOutlinePart.Items'][name$='.ContentItemId']");

        for (var i = 0; i < await inputs.CountAsync(); i++)
        {
            var text = await inputs.Nth(i).EvaluateAsync<string>("x => { const r = x.closest('fieldset'); return r ? r.innerText : ''; }");

            if (text.Contains(title))
            {
                return i;
            }
        }

        throw new InvalidOperationException("Not in the outline: " + title);
    }

    private static ILocator OutlineRow(Scene scene, int index)
        => scene.Page.Locator($"[name='CourseOutlinePart.Items[{index}].ContentItemId']").Locator("xpath=ancestor::fieldset[1]");

    // Places an item in the section On the Floor, in the editor of the course, and publishes the course (off camera).
    private static async Task PlaceInOutlineOffCameraAsync(Scene scene, string courseId, string title, string order)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.GotoAsync($"{BaseUrl}/Admin/Contents/ContentItems/{courseId}/Edit", new() { WaitUntil = WaitUntilState.NetworkIdle });
            var i = await OutlineIndexAsync(scene, title);
            await scene.Page.Locator($"[name='CourseOutlinePart.Items[{i}].SectionId']").SelectOptionAsync(new SelectOptionValue { Label = "On the Floor" });
            await scene.Page.Locator($"[name='CourseOutlinePart.Items[{i}].Order']").FillAsync(order);
            await scene.Page.Locator("button[name='submit.Publish']:visible").First.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }, 300);
    }

    private static async Task OpenItemFromCourseAsync(Scene scene, string title)
        => await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = title, Exact = true }).First);

    // ----- 03-feedback -----

    private static async Task FeedbackAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var courseId = await ItemIdAsync(browser, "Course", CourseTitle);
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("fb-1", async () =>
        {
            await ClickMenuAsync(scene, ["Learning"], "Courses");
            await SubmitAsync(scene, page.GetByRole(AriaRole.Link, new() { Name = CourseTitle, Exact = true }).First);
            await NewItemAsync(scene, "Feedback survey");
            await scene.TypeAsync(page.Locator("#TitlePart_Title"), "Course Feedback", 30);
            await scene.TypeAsync(page.Locator(".trumbowyg-editor").First, "Tell us how the course went. It takes two minutes.", 25);
        });

        await scene.StepAsync("fb-2", async () =>
        {
            var survey = Card(scene, "Save the item first");
            await CenterAsync(scene, survey);
            await ShowAsync(scene, page.GetByText("Save the item first").First, 2200);
            var mode = page.Locator("#CourseItemPart_CompletionMode");
            await CenterAsync(scene, mode);
            await scene.MoveToAsync(mode);
            await ShowAsync(scene, mode, 3500, "When the learner hands in work");
        });

        await scene.StepAsync("fb-3", async () =>
        {
            await PublishAsync(scene);
            await OpenItemFromCourseAsync(scene, "Course Feedback");
            var survey = Card(scene, "Edit Questions");
            await CenterAsync(scene, survey);
            await ShowAsync(scene, survey.Locator(".badge").First, 1400);
            await ShowAsync(scene, survey.Locator(".badge").Nth(1), 1400);
            await ShowAsync(scene, survey.Locator(".alert").First, 2800);
        });

        await scene.StepAsync("fb-4", async () =>
        {
            await ShowAsync(scene, ButtonOrLink(scene, "Edit Questions"), 800);
            await ShowAsync(scene, ButtonOrLink(scene, "Access and Settings"), 800);
            await ShowAsync(scene, ButtonOrLink(scene, "Totals"), 800);
            await ShowAsync(scene, page.GetByText("The close date, anonymity and when learners see the totals").First, 1600);
            await scene.PauseAsync(200);
            await SubmitAsync(scene, page.GetByRole(AriaRole.Link, new() { Name = CourseTitle, Exact = true }).First);
            await SubmitAsync(scene, ButtonOrLink(scene, "Edit Course"));
            var i = await OutlineIndexAsync(scene, "Course Feedback");
            var row = OutlineRow(scene, i);
            await CenterAsync(scene, row);
            await scene.SelectAsync(page.Locator($"[name='CourseOutlinePart.Items[{i}].SectionId']"), "On the Floor", 300);
            await ReplaceAsync(scene, page.Locator($"[name='CourseOutlinePart.Items[{i}].Order']"), "4");
            await ShowAsync(scene, row, 800);
        });

        await scene.OffCameraAsync(async () =>
        {
            await page.Locator("button[name='submit.Publish']:visible").First.ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }, 200);
    }

    // ----- 04-design -----

    private static async Task DesignAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var itemId = await ItemIdAsync(browser, "FeedbackSurvey", "Course Feedback");
        await using var scene = await StartAtAsync(browser, directory, durations, $"/Admin/Contents/ContentItems/{itemId}/Edit");
        await scene.StartCaptureAsync();
        var page = scene.Page;
        var questions = page.Locator("button[data-survey-edit-question]");

        await scene.StepAsync("q-1", async () =>
        {
            await CenterAsync(scene, Card(scene, "Edit Questions"));
            await SubmitAsync(scene, ButtonOrLink(scene, "Edit Questions"));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, page.Locator("button[data-survey-edit-question]").First.Locator("xpath=ancestor::ul[1] | ancestor::div[contains(@class,'card')][1]").First, 1800);
            await scene.ClickAsync(questions.First, pauseAfter: 400);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("q-2", async () =>
        {
            await scene.ClickAsync(questions.Nth(3), pauseAfter: 500);
            await ReplaceAsync(scene, page.Locator("#SurveyQuestion_Title"), "What would you change about this course?");
            await scene.ClickAsync(page.GetByRole(AriaRole.Button, new() { Name = "Save Question" }), pauseAfter: 600);
            await ShowAsync(scene, page.Locator("button[title='Add a question to this page']").First, 1800, "Add a question");
            await SaveAsync(scene, page.GetByRole(AriaRole.Button, new() { Name = "Save Draft" }));
        });

        await scene.StepAsync("q-3", async () =>
        {
            await SubmitAsync(scene, page.GetByRole(AriaRole.Button, new() { Name = "Save and Publish" }));
            await scene.PauseAsync(1800);
            await SubmitAsync(scene, page.GetByRole(AriaRole.Button, new() { Name = "Publish Version 1" }));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("q-4", async () =>
        {
            await SubmitAsync(scene, page.GetByRole(AriaRole.Link, new() { Name = "Back to Course Feedback" }).First);
            var survey = Card(scene, "Edit Questions");
            await CenterAsync(scene, survey);
            await ShowAsync(scene, survey.Locator(".badge").First, 1300);
            await ShowAsync(scene, survey.Locator(".badge").Nth(1), 1300);
            await ShowAsync(scene, survey.Locator(".badge").Nth(2), 1300);
            await ShowAsync(scene, survey, 2000);
        });
    }

    // ----- 05-access -----

    private static async Task AccessAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var itemId = await ItemIdAsync(browser, "FeedbackSurvey", "Course Feedback");
        await using var scene = await StartAtAsync(browser, directory, durations, $"/Admin/Contents/ContentItems/{itemId}/Edit");
        await scene.StartCaptureAsync();
        var page = scene.Page;
        var closes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(2).AddDays(-1).AddHours(17);

        await scene.StepAsync("acc-1", async () =>
        {
            await CenterAsync(scene, Card(scene, "Edit Questions"));
            await SubmitAsync(scene, ButtonOrLink(scene, "Access and Settings"));
            var anonymity = page.Locator("#Survey_Anonymity");
            await CenterAsync(scene, anonymity);
            await scene.SelectAsync(anonymity, "Anonymous: record nobody", 500);
            await ShowAsync(scene, page.GetByText("Choose before the first response").First, 3200);
        });

        await scene.StepAsync("acc-2", async () =>
        {
            await ShowAsync(scene, page.Locator("#Survey_MinimumGroupSize"), 1700);
            await scene.ClickAsync(page.Locator("#Survey_Closes"), pauseAfter: 200);
            await page.Locator("#Survey_Closes").FillAsync(closes.ToString("yyyy-MM-ddTHH:mm"));
            await ShowAsync(scene, page.Locator("#Survey_Closes"), 1800);
            await ShowAsync(scene, page.Locator("#Survey_Statement"), 1800);
        });

        await scene.StepAsync("acc-3", async () =>
        {
            await scene.HighlightAsync(page.Locator("#Survey_Anonymity"));
            await scene.PauseAsync(6000);
            await scene.ClearHighlightsAsync();
            await SaveAsync(scene, page.Locator("button:has-text('Save')").Last);
        });
    }

    // ----- 06-choice -----

    private static async Task ChoiceAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var courseId = await ItemIdAsync(browser, "Course", CourseTitle);
        await using var scene = await StartAtAsync(browser, directory, durations, $"/Admin/Contents/ContentItems/{courseId}/Display");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("ch-1", async () =>
        {
            await NewItemAsync(scene, "Choice");
            await scene.TypeAsync(page.Locator("#TitlePart_Title"), "Which Shift Do You Work?", 25);
            await PublishAsync(scene);
            await OpenItemFromCourseAsync(scene, "Which Shift Do You Work?");
            var survey = Card(scene, "Edit Questions");
            await CenterAsync(scene, survey);
            await ShowAsync(scene, survey, 1600);
        });

        await scene.StepAsync("ch-2", async () =>
        {
            await SubmitAsync(scene, ButtonOrLink(scene, "Edit Questions"), 150);
            await scene.ClickAsync(page.Locator("button[data-survey-edit-question]").First, pauseAfter: 100);
            await ReplaceAsync(scene, page.Locator("#SurveyQuestion_Title"), "Which shift do you work?", 12);

            var texts = new[] { "Day", "Evening", "Night" };

            for (var i = 0; i < texts.Length; i++)
            {
                await ReplaceAsync(scene, page.Locator($"input[name='SurveyQuestion.Choices[{i}].Text']"), texts[i], 12);
            }

            await scene.ClickAsync(page.GetByRole(AriaRole.Button, new() { Name = "Save Question" }), pauseAfter: 100);
            await scene.ClickAsync(page.Locator("a:visible").Filter(new() { HasTextRegex = new Regex("^\\s*Scoring\\s*$") }).First, pauseAfter: 100);
            await scene.SelectAsync(page.Locator("#SurveyDefinition_ResultsVisibility"), "After they answer", 200);
            await SubmitAsync(scene, page.GetByRole(AriaRole.Button, new() { Name = "Save and Publish" }), 150);
            await SubmitAsync(scene, page.GetByRole(AriaRole.Button, new() { Name = "Publish Version 1" }), 300);
        });

        await PlaceInOutlineOffCameraAsync(scene, courseId, "Which Shift Do You Work?", "5");
    }

    // ----- 07-learner -----

    private static async Task LearnerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "jamie.chen", "/learning");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("lr-1", async () =>
        {
            await SubmitAsync(scene, page.GetByRole(AriaRole.Link, new() { Name = CourseTitle, Exact = true }).First);
            await SubmitAsync(scene, page.GetByRole(AriaRole.Link, new() { Name = "Course Feedback", Exact = true }).First);
            await ShowAsync(scene, page.GetByText("Your answers are anonymous").First, 2200);
            await ShowAsync(scene, ButtonOrLink(scene, "Answer the Survey"), 1200);
        });

        await scene.StepAsync("lr-2", async () =>
        {
            await SubmitAsync(scene, ButtonOrLink(scene, "Answer the Survey"));
            var names = await page.EvaluateAsync<string[]>("() => [...new Set([...document.querySelectorAll('input[type=radio]')].map(e => e.name))]");
            var stars = new[] { "5", "4", "5" };

            for (var i = 0; i < stars.Length; i++)
            {
                await scene.ClickAsync(page.Locator($"label[for='q-{names[i][2..]}-{stars[i]}']"), pauseAfter: 150);
            }

            await scene.TypeAsync(page.Locator("textarea").First, "Shorter videos, please.", 30);
            await SubmitAsync(scene, page.GetByRole(AriaRole.Button, new() { Name = "Submit" }));
            await ShowAsync(scene, page.Locator("a, button").Filter(new() { HasTextString = "Course Feedback" }).First, 1500);
        });

        await scene.StepAsync("lr-3", async () =>
        {
            await SubmitAsync(scene, page.Locator("a.btn").Filter(new() { HasTextString = "Course Feedback" }).First);
            await ShowAsync(scene, page.GetByText("You completed this item").First, 2400);
            await ShowAsync(scene, page.Locator("a, li").Filter(new() { HasTextString = "Course Feedback" }).Filter(new() { HasTextString = "Completed" }).First, 2200);
            await ShowAsync(scene, page.GetByText("complete").First, 2000);
        });

        await scene.StepAsync("lr-4", async () =>
        {
            await SubmitAsync(scene, page.GetByRole(AriaRole.Link, new() { Name = "Which Shift Do You Work?" }).First);
            await SubmitAsync(scene, ButtonOrLink(scene, "Answer the Survey"));
            await scene.ClickAsync(page.Locator("label").Filter(new() { HasTextString = "Evening" }).First, pauseAfter: 300);
            await SubmitAsync(scene, page.GetByRole(AriaRole.Button, new() { Name = "Submit" }));
            await SubmitAsync(scene, page.GetByRole(AriaRole.Link, new() { Name = "See the Results" }));
            await scene.PauseAsync(800);
        });
    }

    // ----- 08-totals -----

    private static async Task TotalsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var itemId = await ItemIdAsync(browser, "FeedbackSurvey", "Course Feedback");
        await using var scene = await StartAtAsync(browser, directory, durations, $"/Admin/Contents/ContentItems/{itemId}/Edit");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("tot-1", async () =>
        {
            await CenterAsync(scene, Card(scene, "Edit Questions"));
            await SubmitAsync(scene, ButtonOrLink(scene, "Totals"));
            await scene.PauseAsync(1500);
            await scene.ScrollAsync(0, 380);
            await scene.PauseAsync(1500);
            await scene.ScrollAsync(0, 500);
        });

        await scene.StepAsync("tot-2", async () =>
        {
            await ClickMenuAsync(scene, ["Reports", "Surveys"], "Survey Responses");
            await scene.SelectAsync(page.Locator("#ReportFilter_SurveyId"), "Course Feedback", 400);
            await SubmitAsync(scene, page.GetByRole(AriaRole.Button, new() { Name = "Show", Exact = true }));
            await scene.PauseAsync(1200);
            await scene.ScrollAsync(0, 300);
        });
    }
}

using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Learning Quizzes: Add a Quiz to a Course" video, one method per "clip" of storyboard.json.
/// The site is the Learning site of batch 2-13 in the state README.md describes. Everything is recorded as admin. The quiz
/// is made on camera; between 04-questions and 05-scoring the second and third question are finished off camera (README.md).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-add", AddAsync),
        ("04-questions", QuestionsAsync),
        ("05-scoring", ScoringAsync),
        ("06-quiz", QuizAsync),
        ("07-attempts", AttemptsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private const string QuizTitle = "Safety Basics Quiz";

    private static ILocator BodyEditor(Scene scene) => scene.Page.Locator(".trumbowyg-editor, .ProseMirror, div[contenteditable='true']").First;

    // From the admin home to the course's list of items.
    private static async Task OpenCourseAsync(Scene scene)
    {
        var page = scene.Page;
        await OpenAsync(scene, "Learning");
        await SubmitAsync(scene, Link(scene, "/Admin/Contents/ContentItems/Course"));
        await SubmitAsync(scene, page.Locator("li.list-group-item a").Filter(new() { HasTextString = "Workplace Safety Basics" }).First);
    }

    // The same, and the edit page of the quiz.
    private static async Task OpenQuizAsync(Scene scene)
    {
        await OpenCourseAsync(scene);
        await SubmitAsync(scene, RowOf(scene, QuizTitle).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
    }

    private static async Task<string> QuizIdAsync(IBrowser browser)
    {
        var page = await AdminPageAsync(browser);
        try
        {
            return await ItemIdAsync(page, "QuizLesson", QuizTitle);
        }
        finally
        {
            await page.Context.CloseAsync();
        }
    }

    // The address of the survey designer of the quiz.
    private static async Task<string> DesignerPathAsync(IBrowser browser)
    {
        var page = await AdminPageAsync(browser);
        try
        {
            await GoAsync(page, $"/Admin/Contents/ContentItems/{await ItemIdAsync(page, "QuizLesson", QuizTitle)}/Edit");
            return await page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit Questions\s*$") }).First.GetAttributeAsync("href");
        }
        finally
        {
            await page.Context.CloseAsync();
        }
    }

    private static ILocator Question(Scene scene, int index) => scene.Page.Locator("[data-survey-edit-question]").Nth(index);

    private static ILocator SaveQuestion(Scene scene) => scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Save Question\s*$"), Visible = true }).First;

    private static ILocator SurveyTab(Scene scene, string name) => scene.Page.Locator("a.nav-link").Filter(new() { HasTextRegex = new Regex("^\\s*" + name + "\\s*$"), Visible = true }).First;

    private static ILocator LabelInput(Scene scene, string label)
        => scene.Page.Locator("label").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$"), Visible = true }).First.Locator("xpath=following::input[1]");

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("add-1", async () =>
        {
            await OpenCourseAsync(scene);
            await scene.ClickAsync(page.Locator("button, a").Filter(new() { HasTextRegex = new Regex(@"^\s*New\s*$"), Visible = true }).First, pauseAfter: 500);
            await SubmitAsync(scene, page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = new Regex(@"^\s*Quiz\s*$") }).First);
            await FillTypeAsync(scene, page.Locator("#TitlePart_Title"), QuizTitle);
            await scene.ClickAsync(BodyEditor(scene), pauseAfter: 300);
            await page.Keyboard.TypeAsync("Three questions on what you learned in this course. You need 70% to pass.", new() { Delay = 25 });
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("add-2", async () =>
        {
            await GoToAsync(scene, page.Locator("#QuizPart_GradingMethod"));
            await HoldAsync(scene, GroupOf(page.Locator("#QuizPart_GradingMethod")), 2800);
            await SubmitSameAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save Draft\s*$"), Visible = true }).First);
            await scene.PauseAsync(800);

            if (!page.Url.Contains("/Edit", StringComparison.OrdinalIgnoreCase))
            {
                await SubmitAsync(scene, RowOf(scene, QuizTitle).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            }
        });

        await scene.StepAsync("add-3", async () =>
        {
            var buttons = page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit Questions\s*$") }).First;
            await GoToAsync(scene, buttons);
            await ShowManyAsync(scene, 4500, page.GetByText("questions", new() { Exact = false }).First, page.GetByText("Learners can attempt the quiz once").First);
            await ShowManyAsync(scene, 4500, buttons, page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Attempts and Window\s*$") }).First, page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Accommodations\s*$") }).First, page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Attempts\s*$") }).First);
        });
    }

    private static async Task QuestionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await QuizIdAsync(browser);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/Contents/ContentItems/{id}/Edit");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("q-1", async () =>
        {
            await scene.PauseAsync(800);
            await SubmitAsync(scene, page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit Questions\s*$") }).First);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.Locator(".card").Filter(new() { HasTextString = "Pages and Questions" }).Last, 1800);
            await scene.ClickAsync(Question(scene, 0), pauseAfter: 900);
            await FillTypeAsync(scene, page.Locator("#SurveyQuestion_Title"), "What do you do first when you find a spill on the floor?");
            var choices = new[] { "Walk around it", "Mark it and report it", "Wait for the cleaning crew", "Cover it with a box" };

            for (var i = 0; i < choices.Length; i++)
            {
                await FillTypeAsync(scene, page.Locator($"[name='SurveyQuestion.Choices[{i}].Text']"), choices[i]);
            }
        });

        await scene.StepAsync("q-2", async () =>
        {
            // The list of right answers shows the new choices after the first save.
            await scene.ClickAsync(SaveQuestion(scene), pauseAfter: 1800);
            var right = page.Locator("#SurveyQuestion_KeyChoices_1__Correct");
            await GoToAsync(scene, right);
            await scene.ClickAsync(right, pauseAfter: 600);

            if (!await right.IsCheckedAsync())
            {
                await right.CheckAsync();
            }

            await HoldAsync(scene, GroupOf(page.Locator("#SurveyQuestion_KeyChoices_1__Correct")), 1500);
            await scene.ClickAsync(SaveQuestion(scene), pauseAfter: 1800);
            await HoldAsync(scene, Question(scene, 1), 1500);
            await HoldAsync(scene, page.Locator("[data-survey-command='delete']").Nth(1), 2000);
        });

        await scene.StepAsync("q-3", async () =>
        {
            await scene.ClickAsync(page.Locator("[data-survey-open-picker]").First, pauseAfter: 1500);
            var modal = page.Locator(".modal.show");
            await HoldAsync(scene, modal.Locator("[data-control-type='SingleChoice']").First, 1800);
            await HoldAsync(scene, modal.Locator("[data-control-type='LongText']").First, 1800);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(modal.Locator("button[aria-label='Close']").First, pauseAfter: 900);
        });

        await scene.StepAsync("q-4", async () =>
        {
            await scene.ClickAsync(page.Locator("[data-survey-edit-page]").First, pauseAfter: 900);
            var addPool = page.Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Add Pool\s*$"), Visible = true }).First;
            await GoToAsync(scene, addPool);
            await HoldAsync(scene, addPool, 3500);
        });
    }

    private static async Task ScoringAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var designer = await DesignerPathAsync(browser);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(designer);
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("sc-1", async () =>
        {
            await GoToAsync(scene, page.Locator("h2, h3, h4, h5").Filter(new() { HasTextString = "Survey Settings" }).First);
            await scene.ClickAsync(SurveyTab(scene, "Scoring"), pauseAfter: 800);
            await ShowManyAsync(scene, 3500, GroupOf(page.Locator("#SurveyDefinition_Scoring_Enabled")), GroupOf(page.Locator("#SurveyDefinition_Scoring_PassMarkPercent")));
        });

        await scene.StepAsync("sc-2", async () =>
        {
            var card = page.Locator("fieldset.ocat-card-what-respondents-see");
            await GoToAsync(scene, card);
            await HoldAsync(scene, card, 6000);
        });

        await scene.StepAsync("sc-3", async () =>
        {
            var time = page.Locator("#SurveyDefinition_Timing_TimeLimitMinutes");
            await GoToAsync(scene, time);
            await FillTypeAsync(scene, time, "15");
            await HoldAsync(scene, page.Locator("label").Filter(new() { HasTextString = "Submit unfinished responses" }).First, 2500);
        });

        await scene.StepAsync("sc-4", async () =>
        {
            await SubmitAsync(scene, page.Locator("button[name='submit.Publish']").First);
            await scene.PauseAsync(800);
            await HoldAsync(scene, page.GetByText("Publishing makes the first version").First, 3000);
            await SubmitAsync(scene, page.Locator("button").Filter(new() { HasTextString = "Publish Version 1" }).First);
            await scene.PauseAsync(1500);
        });

        // Off camera: the quiz is in the course outline, so the learners see it.
        await PlaceInOutlineAsync(browser, QuizTitle, "On the Floor");
    }

    private static async Task QuizAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("set-1", async () =>
        {
            await OpenQuizAsync(scene);
            await HoldAsync(scene, page.GetByText("3 questions").First, 2000);
            var code = page.Locator("#QuizPart_AccessCode");
            await GoToAsync(scene, code);
            await HoldAsync(scene, GroupOf(code), 3500);
        });

        await scene.StepAsync("set-2", async () =>
        {
            var statement = page.Locator("#QuizPart_HonorStatement");
            await GoToAsync(scene, statement);
            await FillTypeAsync(scene, statement, "I will take this quiz on my own.");
            await HoldAsync(scene, page.GetByText("The access code and honor statement apply as soon as you save").First, 2500);
        });

        await scene.StepAsync("set-3", async () =>
        {
            var grade = page.Locator("#QuizPart_GradingMethod");
            await GoToAsync(scene, grade);
            await scene.SelectAsync(grade, "The highest score");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("set-4", async () =>
        {
            var completed = page.Locator("#CourseItemPart_CompletionMode");
            await GoToAsync(scene, completed);
            await HoldAsync(scene, GroupOf(completed), 2200);
            var gradable = page.Locator("#CourseItemPart_Gradable");
            await GoToAsync(scene, gradable);

            if (!await gradable.IsCheckedAsync())
            {
                await scene.ClickAsync(gradable, pauseAfter: 500);
            }

            await FillTypeAsync(scene, page.Locator("#CourseItemPart_Weight"), "1");
            await ShowManyAsync(scene, 2500, GroupOf(gradable), GroupOf(page.Locator("#CourseItemPart_Weight")));
        });

        await scene.StepAsync("set-5", async () =>
        {
            await page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(1500);
            await SubmitSameAsync(scene, PublishButton(scene));
            await scene.PauseAsync(1500);
        });
    }

    private static async Task AttemptsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("att-1", async () =>
        {
            await OpenQuizAsync(scene);
            await SubmitAsync(scene, page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Attempts and Window\s*$") }).First);
            await scene.PauseAsync(800);
            var total = LabelInput(scene, "In total");
            await GoToAsync(scene, total);
            await FillTypeAsync(scene, total, "2");
            await HoldAsync(scene, page.GetByText("For quizzes, the number of attempts").First, 2000);
        });

        await scene.StepAsync("att-2", async () =>
        {
            await HoldAsync(scene, page.Locator("label").Filter(new() { HasTextString = "Wait between responses" }).First, 2500);
            await GoToAsync(scene, page.Locator("#Survey_Opens"));
            await ShowManyAsync(scene, 3500, GroupOf(page.Locator("#Survey_Opens")), GroupOf(page.Locator("#Survey_Closes")));
        });

        await scene.StepAsync("att-3", async () =>
        {
            var notice = page.GetByText("counts toward the course grade").First;
            await GoToAsync(scene, notice);
            await HoldAsync(scene, notice, 4000);
            await SubmitSameAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$"), Visible = true }).First);
            await scene.PauseAsync(1500);
        });
    }
}

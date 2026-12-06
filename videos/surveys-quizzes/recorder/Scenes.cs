using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. The draft quiz "Safety quiz" (six questions, no scoring) is made
/// before the clips; 03 turns scoring on, 04 and 05 set the keys, 06 sets the attempts and 07 answers the quiz in preview and publishes it.
/// Record them in order on one site.
/// </summary>
public static partial class Scenes
{
    private const string Quiz = "Safety quiz";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-scoring", ScoringAsync),
        ("04-choices", ChoicesAsync),
        ("05-text", TextAsync),
        ("06-attempts", AttemptsAsync),
        ("07-take", TakeAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Item(Scene scene, string name)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = name }).First;

    private static async Task TypeInAsync(Scene scene, ILocator box, string value, int delay = 45)
    {
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: delay);
        await scene.PauseAsync(300);
    }

    // The label and hint of a field of the designer, found by its input's id.
    private static ILocator Block(Scene scene, string id)
        => scene.Page.Locator($"#{id}").Locator("xpath=ancestor::*[contains(@class,'ocat-wrapper') or contains(@class,'ocat-limited-wrapper') or contains(@class,'mb-3') or contains(@class,'form-check') or contains(@class,'form-group')][1]");

    private static ILocator Card(Scene scene, string heading)
        => scene.Page.Locator("h5, h6, legend, .card-header, .card-title").Filter(new() { HasTextString = heading }).Last
            .Locator("xpath=ancestor::*[contains(@class,'card') or self::fieldset][1]");

    private static ILocator SaveDraft(Scene scene) => scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Draft" }).First;

    private static async Task OpenDesignerAsync(Scene scene)
    {
        await scene.NavigateAsync("/Admin/surveys");
        await scene.PauseAsync(900);
        await scene.ClickAndWaitForNavigationAsync(Item(scene, Quiz).GetByRole(AriaRole.Link, new() { Name = "Design", Exact = true }).First);
        await scene.PauseAsync(1200);
    }

    private static async Task OpenScoringTabAsync(Scene scene)
    {
        var settings = scene.Page.Locator("text=Survey Settings").First;
        await ScrollToAsync(settings, "start");
        await scene.PauseAsync(800);
        await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Tab, new() { Name = "Scoring", Exact = true }).First, pauseAfter: 800);
    }

    private static async Task OpenQuestionAsync(Scene scene, int index)
    {
        await ScrollToAsync(scene.Page.Locator("text=Pages and Questions").First, "start");
        await scene.PauseAsync(500);
        await scene.ClickAsync(scene.Page.Locator("button[data-survey-edit-question]").Nth(index), pauseAfter: 1200);
    }

    private static async Task SaveQuestionAsync(Scene scene)
    {
        var button = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Question" }).First;
        await ScrollToAsync(button, "center");
        await scene.PauseAsync(500);
        await scene.ClickAsync(button, pauseAfter: 900);
        await ScrollToAsync(scene.Page.Locator("text=Pages and Questions").First, "start");
        await scene.PauseAsync(1500);
    }

    private static ILocator Q(Scene scene, string field) => scene.Page.Locator($"#SurveyQuestion_{field}");

    private static async Task ScoringAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("on-1", async () =>
        {
            await OpenDesignerAsync(scene);
            await OpenScoringTabAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("on-2", async () =>
        {
            var enabled = scene.Page.Locator("#SurveyDefinition_Scoring_Enabled");
            await scene.ClickAsync(enabled, pauseAfter: 600);
            await ShowAsync(scene, Block(scene, "SurveyDefinition_Scoring_Enabled"), "Score responses", 3200);
            await scene.ClickAsync(SaveDraft(scene), pauseAfter: 1800);
            await OpenScoringTabAsync(scene);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("on-3", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("#SurveyDefinition_Scoring_PassMarkPercent"), "70");
            await TypeInAsync(scene, scene.Page.Locator("#SurveyDefinition_Scoring_DefaultPoints"), "1");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("on-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#SurveyDefinition_Scoring_NegativeMarking"), pauseAfter: 600);
            await ShowAsync(scene, Block(scene, "SurveyDefinition_Scoring_NegativeMarking"), "Take points away for wrong choices", 2400);
            await ShowAsync(scene, Block(scene, "SurveyDefinition_Scoring_ShowScoreToRespondent"), "Show the score when the review allows", 2800);
        });

        await scene.StepAsync("on-5", async () =>
        {
            await ShowAsync(scene, Block(scene, "SurveyDefinition_Scoring_FeedbackMode"), "Answers are checked", 2400);
            await ShowAsync(scene, Block(scene, "SurveyDefinition_Scoring_RoundingDecimals"), "Decimals", 2200);
            var formula = Block(scene, "SurveyDefinition_Scoring_ScoreFormula");
            await ScrollToAsync(formula, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, formula, "Total score formula", 3200);
            await scene.ClickAsync(SaveDraft(scene), pauseAfter: 2000);
        });
    }

    private static async Task ChoicesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ch-1", async () =>
        {
            await OpenDesignerAsync(scene);
            await OpenQuestionAsync(scene, 0);
            var points = Block(scene, "SurveyQuestion_Points");
            await ScrollToAsync(points, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, points, "Points", 3400);
        });

        await scene.StepAsync("ch-2", async () =>
        {
            var rows = Q(scene, "KeyChoices_0__Correct").Locator("xpath=ancestor::*[contains(@class,'mb-3') or contains(@class,'form-group')][1]");
            await ScrollToAsync(Q(scene, "KeyChoices_0__Correct"), "center");
            await scene.PauseAsync(800);
            await scene.ClickAsync(Q(scene, "KeyChoices_0__Correct"), pauseAfter: 700);
            await ShowAsync(scene, Q(scene, "KeyChoices_0__Points"), "Points of this choice", 2200);
            await ShowAsync(scene, Q(scene, "KeyChoices_0__Feedback"), "Feedback of this choice", 2200);
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("ch-3", async () =>
        {
            await OpenQuestionAsync(scene, 1);
            await ScrollToAsync(Q(scene, "KeyChoices_0__Correct"), "center");
            await scene.PauseAsync(800);

            foreach (var i in new[] { 0, 1, 2 })
            {
                await scene.ClickAsync(Q(scene, $"KeyChoices_{i}__Correct"), pauseAfter: 500);
            }

            await scene.ClickAsync(scene.Page.GetByLabel("Give part of the points for partly right answers"), pauseAfter: 800);
        });

        await scene.StepAsync("ch-4", async () =>
        {
            var penalty = Q(scene, "PenaltyPerWrong");
            await TypeInAsync(scene, penalty, "0.5");
            await ShowAsync(scene, Block(scene, "SurveyQuestion_PenaltyPerWrong"), "Penalty for each wrong choice", 3000);
            await SaveQuestionAsync(scene);
            await scene.PauseAsync(1200);
        });
    }

    private static async Task TextAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tx-1", async () =>
        {
            await OpenDesignerAsync(scene);
            await OpenQuestionAsync(scene, 2);
            var accepted = Q(scene, "AcceptedAnswers");
            await ScrollToAsync(accepted, "center");
            await scene.PauseAsync(900);
            await scene.ClickAsync(accepted, pauseAfter: 200);
            await accepted.FillAsync(string.Empty);
            await scene.TypeAsync(accepted, "green", delay: 70);
            await accepted.PressAsync("Enter");
            await scene.TypeAsync(accepted, "Green", delay: 70);
            await scene.PauseAsync(600);
            await ShowAsync(scene, Block(scene, "SurveyQuestion_CaseSensitive"), "Compare with case", 2600);
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("tx-2", async () =>
        {
            await OpenQuestionAsync(scene, 3);
            await ScrollToAsync(Q(scene, "NumberAnswer"), "center");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, Q(scene, "NumberAnswer"), "1");
            await TypeInAsync(scene, Q(scene, "Tolerance"), "0");
            await scene.PauseAsync(1200);
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("tx-3", async () =>
        {
            await OpenQuestionAsync(scene, 4);
            await ScrollToAsync(Q(scene, "Pairs_0__ChoiceId"), "center");
            await scene.PauseAsync(900);
            await PickAsync(scene, Q(scene, "Pairs_0__ChoiceId"), "Prohibited");
            await PickAsync(scene, Q(scene, "Pairs_1__ChoiceId"), "Warning");
            await PickAsync(scene, Q(scene, "Pairs_2__ChoiceId"), "Mandatory");
            await scene.PauseAsync(800);
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("tx-4", async () =>
        {
            await OpenQuestionAsync(scene, 5);
            var guidance = Q(scene, "GraderGuidance");
            await ScrollToAsync(guidance, "center");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, guidance, "Full points when the answer blocks off the area and reports the spill.", 30);
            await ShowAsync(scene, Block(scene, "SurveyQuestion_GraderGuidance"), "Guidance for graders", 3000);

            // The take of the last clip must be fully graded to show a score: this question is left unscored, off camera.
            await scene.OffCameraAsync(async () => await Q(scene, "Points").FillAsync("0"));
            await SaveQuestionAsync(scene);
            await scene.ClickAsync(SaveDraft(scene), pauseAfter: 2000);
        });
    }

    private static async Task AttemptsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("att-1", async () =>
        {
            await OpenDesignerAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Access and Settings" }).First);
            await scene.PauseAsync(1000);
            var total = scene.Page.Locator("[name$='LimitTotal']").First;
            await ScrollToAsync(total, "center");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, scene.Page.Locator("[name$='LimitTotal']").First, "2");
            await TypeInAsync(scene, scene.Page.Locator("[name$='CooldownMinutes']").First, "10");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("att-2", async () =>
        {
            var recognize = scene.Page.Locator("select[name$='Uniqueness']").First;
            await ScrollToAsync(recognize, "center");
            await scene.PauseAsync(800);
            await OpenListAsync(scene, recognize, 5, 1800);
            await CloseListAsync(scene, recognize);
            await PickAsync(scene, recognize, "Their user account");
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).Last, pauseAfter: 1800);
        });
    }

    private static async Task TakeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tk-1", async () =>
        {
            await OpenDesignerAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Preview" }).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("tk-2", async () =>
        {
            async Task Tick(string text) => await scene.ClickAsync(scene.Page.Locator("label").Filter(new() { HasTextString = text }).First, pauseAfter: 400);

            await Tick("Leave by the nearest exit");
            await Tick("Bandages");
            await Tick("Gloves");
            await Tick("Scissors");
            await TypeInAsync(scene, scene.Page.Locator("input[type=text][name^='q.']").First, "green");
            await TypeInAsync(scene, scene.Page.Locator("input[type=number][name^='q.']").First, "1");
            var selects = scene.Page.Locator("select[name^='q.']");
            await PickAsync(scene, selects.Nth(0), "Prohibited", 400);
            await PickAsync(scene, selects.Nth(1), "Warning", 400);
            await PickAsync(scene, selects.Nth(2), "Mandatory", 400);
            await TypeInAsync(scene, scene.Page.Locator("textarea[name^='q.']").First, "I block off the area and report the spill.", 25);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Submit" }).First);
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("tk-3", async () =>
        {
            var badge = scene.Page.Locator("text=Passed").First;
            await ShowAsync(scene, badge, "Passed", 3200);
        });

        await scene.StepAsync("tk-4", async () =>
        {
            await OpenDesignerAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save and Publish" }).First);
            await scene.PauseAsync(1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish Version 1" }).First);
            await scene.PauseAsync(2500);
        });
    }
}

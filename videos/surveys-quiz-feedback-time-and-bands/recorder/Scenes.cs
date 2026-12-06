using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. The published quiz "Safety quiz" is left by the video
/// "Surveys: quizzes" (scoring on, keys set, Version 1). 03 adds feedback, 04 and 05 set what respondents see and the one-at-a-time
/// mode, 06 the time limits, 07 the categories and bands (and publishes), 08 shows the review pages of a response made off camera.
/// Record them in order on one site.
/// </summary>
public static partial class Scenes
{
    private const string Quiz = "Safety quiz";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-feedback", FeedbackAsync),
        ("04-review", ReviewAsync),
        ("05-immediate", ImmediateAsync),
        ("06-time", TimeAsync),
        ("07-bands", BandsAsync),
        ("08-reviewpage", ReviewPageAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Item(Scene scene, string name)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = name }).First;

    private static async Task TypeInAsync(Scene scene, ILocator box, string value, int delay = 22)
    {
        await scene.ClickAsync(box, pauseAfter: 100);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: delay);
        await scene.PauseAsync(150);
    }

    // The label and hint of a field of the designer, found by its input's id.
    private static ILocator Block(Scene scene, string id) => Wrap(scene.Page.Locator($"#{id}"));

    private static ILocator Row(ILocator input) => input.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]");

    private static ILocator Wrap(ILocator input)
        => input.Locator("xpath=ancestor::*[contains(@class,'ocat-wrapper') or contains(@class,'ocat-limited-wrapper') or contains(@class,'mb-3') or contains(@class,'form-check') or contains(@class,'form-group')][1]");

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

    private static ILocator Named(Scene scene, string suffix) => scene.Page.Locator($"[name$='{suffix}']:not([type=hidden])").First;

    // One box of the table "What Respondents See": the row (moment) and the column (what it shows).
    private static ILocator Review(Scene scene, string moment, string shows)
        => scene.Page.Locator($"input[type=checkbox][name$='{moment}'][value='{shows}']").First;

    private static async Task TickAsync(Scene scene, ILocator box, bool wanted = true, int pauseAfter = 450)
    {
        if (await box.IsCheckedAsync() != wanted)
        {
            await scene.ClickAsync(box, pauseAfter: pauseAfter);
        }
    }

    private static async Task FeedbackAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("fb-1", async () =>
        {
            await OpenDesignerAsync(scene);
            await OpenQuestionAsync(scene, 0);
            var right = Named(scene, "CorrectFeedback");
            await ScrollToAsync(right, "center");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("fb-2", async () =>
        {
            await TypeInAsync(scene, Named(scene, "CorrectFeedback"), "Right: leave first, then report at the assembly point.", 25);
            await TypeInAsync(scene, Named(scene, "IncorrectFeedback"), "Leave the building first. Nothing on your desk is worth the delay.", 25);
            await TypeInAsync(scene, Named(scene, "GeneralFeedback"), "See section 2 of the safety handbook.", 25);
            await ShowAsync(scene, Wrap(Named(scene, "GeneralFeedback")), "Shown only when the review allows", 3000);
        });

        await scene.StepAsync("fb-3", async () =>
        {
            var choice = Q(scene, "KeyChoices_2__Feedback");
            await ScrollToAsync(choice, "center");
            await scene.PauseAsync(1000);
            await TypeInAsync(scene, choice, "Belongings stay behind.", 30);
            await ShowAsync(scene, choice, "Feedback of this choice", 1800);
            await SaveQuestionAsync(scene);
        });
    }

    private static async Task ReviewAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rv-1", async () =>
        {
            await OpenDesignerAsync(scene);
            await OpenScoringTabAsync(scene);
            var during = Review(scene, "ReviewDuring", "Score");
            await ScrollToAsync(during, "center");
            await scene.PauseAsync(1000);

            foreach (var (moment, caption) in new[] { ("ReviewDuring", "While answering"), ("ReviewImmediatelyAfter", "Right after"), ("ReviewLaterWhileOpen", "Later, while open"), ("ReviewAfterClose", "After the survey closes") })
            {
                await ShowAsync(scene, Row(Review(scene, moment, "Score")), caption, 1500);
            }
        });

        await scene.StepAsync("rv-2", async () =>
        {
            await ShowAsync(scene, Wrap(Review(scene, "ReviewImmediatelyAfter", "Score")), "Score", 2000);
            await ShowAsync(scene, Wrap(Review(scene, "ReviewImmediatelyAfter", "Responses")), "Their answers", 2000);
        });

        await scene.StepAsync("rv-3", async () =>
        {
            await ShowAsync(scene, Wrap(Review(scene, "ReviewImmediatelyAfter", "RightAnswers")), "Right answers", 1800);
            await TickAsync(scene, Review(scene, "ReviewImmediatelyAfter", "Feedback"), true, 700);
            await TickAsync(scene, Review(scene, "ReviewImmediatelyAfter", "GeneralFeedback"), true, 700);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("rv-4", async () =>
        {
            foreach (var shows in new[] { "Score", "Responses", "RightAnswers", "Feedback", "GeneralFeedback" })
            {
                await TickAsync(scene, Review(scene, "ReviewAfterClose", shows), true, 500);
            }

            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("rv-5", async () =>
        {
            var totals = Named(scene, "ResultsVisibility");
            await ScrollToAsync(totals, "center");
            await scene.PauseAsync(800);
            await OpenListAsync(scene, totals, 4, 2000);
            await CloseListAsync(scene, totals);
            await ShowAsync(scene, Wrap(totals), "Totals of all responses", 2800);
            await scene.ClickAsync(SaveDraft(scene), pauseAfter: 2000);
            await OpenScoringTabAsync(scene);
            await scene.PauseAsync(1200);
        });
    }

    private static async Task ImmediateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("im-1", async () =>
        {
            await OpenDesignerAsync(scene);
            await OpenScoringTabAsync(scene);
            var mode = scene.Page.Locator("#SurveyDefinition_Scoring_FeedbackMode");
            await ScrollToAsync(mode, "center");
            await scene.PauseAsync(900);
            await OpenListAsync(scene, mode, 2, 1200);
            await CloseListAsync(scene, mode);
            await PickAsync(scene, mode, "One at a time, then locked", 900);
            var during = Review(scene, "ReviewDuring", "RightAnswers");
            await ScrollToAsync(during, "center");
            await scene.PauseAsync(700);
            await TickAsync(scene, Review(scene, "ReviewDuring", "RightAnswers"), true, 600);
            await TickAsync(scene, Review(scene, "ReviewDuring", "Feedback"), true, 600);
            await scene.ClickAsync(SaveDraft(scene), pauseAfter: 2000);
            await OpenScoringTabAsync(scene);
            await ScrollToAsync(scene.Page.Locator("#SurveyDefinition_Scoring_FeedbackMode"), "center");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("im-2", async () =>
        {
            await ScrollToAsync(scene.Page.Locator("body"), "start");
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Preview" }).First);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator("label").Filter(new() { HasTextString = "Collect your belongings" }).First, pauseAfter: 700);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Check Answer" }).First, pauseAfter: 3500);
        });

        await scene.StepAsync("im-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("label").Filter(new() { HasTextString = "Finish your task" }).First, pauseAfter: 2200);
            await scene.OffCameraAsync(async () =>
            {
                await OpenDesignerAsync(scene);
                await OpenScoringTabAsync(scene);
                var mode = scene.Page.Locator("#SurveyDefinition_Scoring_FeedbackMode");
                await PickAsync(scene, mode, "At the end", 300);
                await TickAsync(scene, Review(scene, "ReviewDuring", "RightAnswers"), false, 300);
                await TickAsync(scene, Review(scene, "ReviewDuring", "Feedback"), false, 300);
                await scene.ClickAsync(SaveDraft(scene), pauseAfter: 2000);
            });
            await scene.PauseAsync(1500);
        });
    }

    private static async Task TimeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tm-1", async () =>
        {
            await OpenDesignerAsync(scene);
            await OpenScoringTabAsync(scene);
            var limit = Named(scene, "Timing.TimeLimitMinutes");
            await ScrollToAsync(limit, "center");
            await scene.PauseAsync(1000);
            await TypeInAsync(scene, limit, "15");
            await ShowAsync(scene, Wrap(limit), "Time to finish", 2200);
        });

        await scene.StepAsync("tm-2", async () =>
        {
            var grace = Named(scene, "Timing.GraceSeconds");
            await TypeInAsync(scene, grace, "30");
            await ShowAsync(scene, Wrap(grace), "Grace", 3000);
        });

        await scene.StepAsync("tm-3", async () =>
        {
            var auto = scene.Page.Locator("input[type=checkbox][name$='Timing.AutoSubmitAtDeadline']").First;
            await ShowAsync(scene, Wrap(auto), "Submit unfinished responses", 2800);
            await scene.ClickAsync(SaveDraft(scene), pauseAfter: 2000);
            await OpenScoringTabAsync(scene);
            await ScrollToAsync(Named(scene, "Timing.TimeLimitMinutes"), "center");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("tm-4", async () =>
        {
            await ScrollToAsync(scene.Page.Locator("text=Pages and Questions").First, "start");
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.Locator("button[data-survey-edit-page]").First, pauseAfter: 1200);
            var seconds = Named(scene, "TimeLimitSeconds");
            await ScrollToAsync(seconds, "center");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, seconds, "300");
            var save = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Page" }).First;
            await ScrollToAsync(save, "center");
            await scene.PauseAsync(500);
            await scene.ClickAsync(save, pauseAfter: 900);
            await ScrollToAsync(scene.Page.Locator("text=Pages and Questions").First, "start");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("tm-5", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Preview" }).First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("text=Time left:").First, "Time left", 3500);
            await scene.PauseAsync(1500);
            await scene.NavigateAsync("/Admin/surveys");
            await scene.PauseAsync(1200);
        });
    }

    private static async Task BandsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("bd-1", async () =>
        {
            await OpenDesignerAsync(scene);
            await OpenScoringTabAsync(scene);
            var add = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Category" }).First;
            await ScrollToAsync(add, "center");
            await scene.PauseAsync(1000);
            await scene.ClickAsync(add, pauseAfter: 600);
            await scene.ClickAsync(add, pauseAfter: 600);
            await TypeInAsync(scene, scene.Page.Locator("input[name$='Categories[0].Title']").First, "Fire safety");
            await TypeInAsync(scene, scene.Page.Locator("input[name$='Categories[0].Name']").First, "fire");
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("input[name$='Categories[1].Title']").First.FillAsync("First aid");
                await scene.Page.Locator("input[name$='Categories[1].Name']").First.FillAsync("aid");
            });
            await scene.PauseAsync(800);
            await scene.ClickAsync(SaveDraft(scene), pauseAfter: 2000);
        });

        await scene.StepAsync("bd-2", async () =>
        {
            await OpenQuestionAsync(scene, 0);
            var category = scene.Page.Locator("select[name$='CategoryId']").First;
            await ScrollToAsync(category, "center");
            await scene.PauseAsync(900);
            await OpenListAsync(scene, category, 4, 1800);
            await CloseListAsync(scene, category);
            await PickAsync(scene, category, "Fire safety", 900);
            await SaveQuestionAsync(scene);
            await scene.OffCameraAsync(async () =>
            {
                await OpenQuestionAsync(scene, 1);
                var second = scene.Page.Locator("select[name$='CategoryId']").First;
                await scene.Page.EvaluateAsync("() => { const s = document.querySelector(\"select[name$='CategoryId']\"); const o = [...s.options].find(x => x.text.includes('First aid')); s.value = o.value; s.dispatchEvent(new Event('change', { bubbles: true })); }");
                await SaveQuestionAsync(scene);
            });
        });

        await scene.StepAsync("bd-3", async () =>
        {
            await OpenScoringTabAsync(scene);
            var formula = Block(scene, "SurveyDefinition_Scoring_ScoreFormula");
            await ScrollToAsync(formula, "center");
            await scene.PauseAsync(800);
            await ShowAsync(scene, formula, "Total score formula", 3500);
        });

        await scene.StepAsync("bd-4", async () =>
        {
            var add = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Band" }).First;
            await ScrollToAsync(add, "center");
            await scene.PauseAsync(900);

            for (var i = 0; i < 3; i++)
            {
                await scene.ClickAsync(add, pauseAfter: 500);
            }

            var bands = new[] { ("90", "Excellent", "You know the safety basics."), ("70", "Passed", "Well done. Review the questions you missed."), ("0", "Try again", "Read the safety handbook and take the quiz again.") };

            await TypeInAsync(scene, scene.Page.Locator("input[name$='Bands[0].MinPercent']").First, bands[0].Item1);
            await TypeInAsync(scene, scene.Page.Locator("input[name$='Bands[0].Label']").First, bands[0].Item2);
            await TypeInAsync(scene, scene.Page.Locator("input[name$='Bands[0].Message']").First, bands[0].Item3, 12);

            await scene.OffCameraAsync(async () =>
            {
                for (var i = 1; i < bands.Length; i++)
                {
                    await scene.Page.Locator($"input[name$='Bands[{i}].MinPercent']").First.FillAsync(bands[i].Item1);
                    await scene.Page.Locator($"input[name$='Bands[{i}].Label']").First.FillAsync(bands[i].Item2);
                    await scene.Page.Locator($"input[name$='Bands[{i}].Message']").First.FillAsync(bands[i].Item3);
                }
            });

            await scene.PauseAsync(800);
            await scene.ClickAsync(SaveDraft(scene), pauseAfter: 1500);
            await OpenScoringTabAsync(scene);
            await ScrollToAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Band" }).First, "center");
            await scene.PauseAsync(900);
            await ScrollToAsync(scene.Page.Locator("body"), "start");
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save and Publish" }).First);
            await scene.PauseAsync(1500);
            var confirm = scene.Page.Locator("input[type=checkbox][name$='ConfirmDestructive']").First;
            await ScrollToAsync(confirm, "center");
            await scene.PauseAsync(500);
            await scene.ClickAsync(confirm, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish Version" }).First);
            await scene.PauseAsync(2500);
        });
    }

    private static async Task ReviewPageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rp-1", async () =>
        {
            // A real response of admin through the survey's web link, with question 1 wrong, made off camera.
            await scene.OffCameraAsync(async () =>
            {
                await OpenDesignerAsync(scene);
                var collectors = scene.Page.GetByRole(AriaRole.Link, new() { Name = "Collectors" });
                Console.WriteLine($"collectors links: {await collectors.CountAsync()}; href {await collectors.First.GetAttributeAsync("href")}");
                await scene.Page.GotoAsync(BaseUrl + await collectors.First.GetAttributeAsync("href"));
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                var html = await scene.Page.ContentAsync();
                var token = System.Text.RegularExpressions.Regex.Match(html, "/s/([A-Za-z0-9_-]{16,})").Groups[1].Value;
                Console.WriteLine($"collector page {scene.Page.Url}, token '{token}'");
                await scene.Page.GotoAsync(BaseUrl + "/s/" + token);
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

                var start = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Start" });

                if (await start.CountAsync() > 0)
                {
                    await start.First.ClickAsync();
                    await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                }

                async Task Tick(string text) => await scene.Page.Locator("label").Filter(new() { HasTextString = text }).First.ClickAsync();

                await Tick("Finish your task");
                await Tick("Bandages");
                await Tick("Gloves");
                await Tick("Scissors");
                await scene.Page.Locator("input[type=text][name^='q.']").First.FillAsync("green");
                await scene.Page.Locator("input[type=number][name^='q.']").First.FillAsync("1");
                var selects = scene.Page.Locator("select[name^='q.']");
                await selects.Nth(0).SelectOptionAsync(new SelectOptionValue { Label = "Prohibited" });
                await selects.Nth(1).SelectOptionAsync(new SelectOptionValue { Label = "Warning" });
                await selects.Nth(2).SelectOptionAsync(new SelectOptionValue { Label = "Mandatory" });
                await scene.Page.Locator("textarea[name^='q.']").First.FillAsync("I block off the area and report the spill.");
                await scene.Page.GetByRole(AriaRole.Button, new() { Name = "Submit" }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            });

            await scene.PauseAsync(1800);
            await ShowAsync(scene, scene.Page.Locator("text=Your score").First, "Score", 2200);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Review Your Answers" }).First, "Review Your Answers", 2200);
        });

        await scene.StepAsync("rp-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Review Your Answers" }).First);
            await scene.PauseAsync(2500);
            await ScrollAsync(scene, 0, 350);
            await scene.PauseAsync(2500);
            await ScrollAsync(scene, 0, 350);
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("rp-3", async () =>
        {
            await scene.NavigateAsync("/surveys/my");
            await scene.PauseAsync(1800);
            await ShowAsync(scene, scene.Page.Locator("div.list-group-item").Filter(new() { HasTextString = Quiz }).First, "My Surveys", 3500);
        });
    }
}

using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Surveys "survey settings and endings" video, one method per "clip" of storyboard.json. They start from the Contoso site
/// described in README.md (the survey Store visit feedback, as the designer video leaves it) and run in order:
/// each clip leaves the survey as the next one expects it. admin is the only user who signs in.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-general", GeneralAsync),
        ("04-presentation", PresentationAsync),
        ("05-navigation", NavigationAsync),
        ("06-page", PageAsync),
        ("07-endings", EndingsAsync),
        ("08-save", SaveAsync),
    ];

    // The designer asks its questions (delete, discard) with the browser's own window, which a headless capture does not draw:
    // answer yes, or no when the clip is about to cancel one.
    private static bool s_cancelNextDialog;

    private static async Task<Scene> NewDesignerSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.Dialog += (_, dialog) =>
        {
            var cancel = s_cancelNextDialog;
            s_cancelNextDialog = false;
            _ = cancel ? dialog.DismissAsync() : dialog.AcceptAsync();
        };

        return scene;
    }

    private static ILocator SurveyRow(Scene scene, string title)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = title, Visible = true }).First;

    // Scrolls the page with the mouse wheel until the element is on screen; stops when the page cannot scroll any more.
    private static async Task ScrollToAsync(Scene scene, ILocator target, double margin = 260)
    {
        await target.WaitForAsync();

        for (var i = 0; i < 8; i++)
        {
            var box = await target.BoundingBoxAsync();
            var height = await scene.Page.EvaluateAsync<double>("() => window.innerHeight");

            if (box is null)
            {
                return;
            }

            if (box.Y >= 120 && box.Y + Math.Min(box.Height, 200) <= height - 120)
            {
                return;
            }

            var before = await scene.Page.EvaluateAsync<double>("() => window.scrollY");
            await ScrollAsync(scene, 0, Math.Clamp(box.Y - margin, -900, 900));
            var after = await scene.Page.EvaluateAsync<double>("() => window.scrollY");

            if (Math.Abs(after - before) < 1)
            {
                return;
            }
        }
    }

    // Opens the designer of a survey without the camera, by its title in the list.
    private static async Task OpenSurveyAsync(Scene scene, string title)
    {
        await scene.OpenAsync("/Admin/surveys");
        var href = await SurveyRow(scene, title).Locator("a[href$='/design']").First.GetAttributeAsync("href");
        await scene.Page.GotoAsync(BaseUrl + href, new() { WaitUntil = WaitUntilState.NetworkIdle });
        await Task.Delay(800);
    }

    // The card of a page in the outline, counted from 0.
    private static ILocator PageCard(Scene scene, int index) => scene.Page.Locator("[data-survey-outline] > div.card[data-page-id]").Nth(index);

    private static ILocator OutlineButton(ILocator row, string label) => row.Locator($"button[aria-label='{label}']");

    private static ILocator QuestionRow(Scene scene, string text, int index = 0)
        => scene.Page.Locator("li[data-question-id]").Filter(new() { HasTextString = text }).Nth(index);

    // Types into a box that already has a value: selects it first.
    private static async Task ReplaceAsync(Scene scene, ILocator box, string text, int delay = 55)
    {
        await scene.ClickAsync(box, pauseAfter: 200);
        await scene.Page.Keyboard.PressAsync("Control+A");
        await box.PressSequentiallyAsync(text, new() { Delay = delay });
        await scene.PauseAsync(300);
    }

    private static ILocator Editor(Scene scene) => scene.Page.Locator("form").Filter(new() { Has = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Question" }) }).First;

    private static ILocator SavedMessage(Scene scene) => scene.Page.GetByText("Saved.", new() { Exact = true }).First;

    // The rows of the Choices card, or of the Rows card.
    private static ILocator ChoiceRows(Scene scene)
        => scene.Page.Locator("[data-repeater-item]").Filter(new() { Has = scene.Page.Locator("input[name^='SurveyQuestion.Choices['][name$='].Text']") });

    private static ILocator RowRows(Scene scene)
        => scene.Page.Locator("[data-repeater-item]").Filter(new() { Has = scene.Page.Locator("input[name^='SurveyQuestion.Rows['][name$='].Text']") });

    // The heading of a card of the question editor, and the card around it.
    private static ILocator Header(Scene scene, string title)
        => scene.Page.Locator("legend.card-header").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }).First;

    private static ILocator Card(Scene scene, string title) => Header(scene, title).Locator("xpath=..");

    private static async Task SaveQuestionAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Question" }), pauseAfter: 600);
        await SavedMessage(scene).WaitForAsync();
        await scene.PauseAsync(600);
    }

    // Opens the question picker of a page (the plus button) and picks a type; the editor of the new question opens.
    private static async Task AddQuestionAsync(Scene scene, int pageIndex, string type)
    {
        await scene.ClickAsync(PageCard(scene, pageIndex).Locator("button[data-survey-open-picker]"), pauseAfter: 900);
        await scene.ClickAsync(scene.Page.Locator($".modal.show [data-control-type='{type}']"), pauseAfter: 400);
        await scene.Page.Locator("#SurveyQuestion_Title").WaitForAsync();
        await scene.PauseAsync(700);
    }

    // Adds a page and opens it: the new page is the last card of the outline.
    private static async Task AddPageAsync(Scene scene, string title)
    {
        var before = await scene.Page.Locator("[data-survey-outline] > div.card[data-page-id]").CountAsync();
        await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Page" }), pauseAfter: 900);
        await Assertions.Expect(scene.Page.Locator("[data-survey-outline] > div.card[data-page-id]")).ToHaveCountAsync(before + 1);
        await scene.ClickAsync(PageCard(scene, before).Locator("button[data-survey-edit-page]"), pauseAfter: 700);
        await TypeFreshAsync(scene, scene.Page.Locator("#Title"), title);
        await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Page" }), pauseAfter: 600);
        await SavedMessage(scene).WaitForAsync();
        await scene.PauseAsync(600);
    }

    private static async Task TypeFreshAsync(Scene scene, ILocator box, string text)
    {
        if ((await box.InputValueAsync()).Length > 0)
        {
            await ReplaceAsync(scene, box, text);
        }
        else
        {
            await scene.TypeAsync(box, text);
        }
    }

    private const string Survey = "Store visit feedback";

    private static ILocator Hint(Scene scene, string text) => scene.Page.Locator("span.hint").Filter(new() { HasTextString = text }).First;

    // Opens a question of the outline, waits for its editor.
    private static async Task OpenQuestionAsync(Scene scene, string text)
    {
        await scene.ClickAsync(QuestionRow(scene, text).Locator("button[data-survey-edit-question]"), pauseAfter: 900);
        await scene.Page.Locator("#SurveyQuestion_Title").WaitForAsync();
        await scene.PauseAsync(500);
    }

    // Shows what a drop-down list offers: a headless browser draws no open list, so it picks each option in turn.
    private static async Task CycleAsync(Scene scene, ILocator select, string[] options, string final)
    {
        foreach (var option in options)
        {
            await scene.SelectAsync(select, option, 1000);
        }

        if (options[^1] != final)
        {
            await scene.SelectAsync(select, final, 1000);
        }
    }

    private static async Task SettingsAsync(Scene scene, string heading)
    {
        await ScrollToAsync(scene, Header(scene, heading), 200);
        await ShowAsync(scene, Header(scene, heading).Locator("xpath=.."), null, 1200);
    }

    private static ILocator Setting(Scene scene, string name) => scene.Page.Locator($"#SurveyQuestion_Settings_{name}");

    private static async Task SetNumberAsync(Scene scene, string name, string value)
    {
        await ScrollToAsync(scene, Setting(scene, name), 380);
        await ReplaceAsync(scene, Setting(scene, name), value);
        await scene.PauseAsync(500);
    }

    private static ILocator Def(Scene scene, string name) => scene.Page.Locator($"#SurveyDefinition_{name}");

    private static ILocator Ending(Scene scene, int index, string field) => scene.Page.Locator($"[name='SurveyDefinition.Endings[{index}].{field}']");

    // Saves the whole draft with the button at the bottom; the page reloads with the toast.
    private static async Task SaveDraftAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Draft" }).Last, pauseAfter: 600);
        await scene.Page.GetByText("The draft has been saved.").First.WaitForAsync();
        await scene.PauseAsync(1500);
    }

    // ----- 03-general -----

    private static async Task GeneralAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/surveys");
        await scene.StartCaptureAsync();

        await scene.StepAsync("gen-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SurveyRow(scene, Survey).Locator("a[href$='/design']").First);
            await scene.PauseAsync(1200);
            await ScrollToAsync(scene, scene.Page.GetByText("Survey Settings", new() { Exact = true }).First, 200);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Tablist).Last, null, 1800);
            await ScrollToAsync(scene, Def(scene, "DefinitionTitle"), 380);
            await ReplaceAsync(scene, Def(scene, "DefinitionTitle"), "Tell us about your visit");
        });

        await scene.StepAsync("gen-2", async () =>
        {
            await ScrollToAsync(scene, Def(scene, "Introduction"), 380);
            await scene.TypeAsync(Def(scene, "Introduction"), "Five short questions about your visit to Contoso today. It takes about two minutes.", 30);
            await ShowAsync(scene, Hint(scene, "Shown on the start page"), null, 2000);
            await SaveDraftAsync(scene);
        });
    }

    // ----- 04-presentation -----

    private static async Task PresentationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pres-1", async () =>
        {
            await ScrollToAsync(scene, Def(scene, "Presentation_ShowTitle"), 380);
            foreach (var name in new[] { "ShowTitle", "ShowQuestionNumbers", "ShowPageTitles", "ShowProgressBar" })
            {
                await ShowAsync(scene, Def(scene, "Presentation_" + name), null, 1300);
            }
        });

        await scene.StepAsync("pres-2", async () =>
        {
            await ScrollToAsync(scene, Def(scene, "Presentation_ProgressBasis"), 380);
            await CycleAsync(scene, Def(scene, "Presentation_ProgressBasis"), ["Pages", "Questions"], "Pages");
            await ShowAsync(scene, Def(scene, "Presentation_SkipLanding"), null, 1800);
        });

        await scene.StepAsync("pres-3", async () =>
        {
            await ScrollToAsync(scene, Def(scene, "Presentation_QuestionsPerPage"), 380);
            await ShowAsync(scene, Def(scene, "Presentation_QuestionsPerPage"), null, 1500);
            await ShowAsync(scene, Hint(scene, "0 keeps the pages as designed"), null, 2400);
        });

        await scene.StepAsync("pres-4", async () =>
        {
            await ScrollToAsync(scene, Def(scene, "Presentation_PageOrder"), 380);
            await CycleAsync(scene, Def(scene, "Presentation_PageOrder"), ["Shuffled (first and last pages keep their place)"], "As designed");
            await ShowAsync(scene, Hint(scene, "Pages shuffle only when"), null, 2600);
        });

        await scene.StepAsync("pres-5", async () =>
        {
            await ScrollToAsync(scene, Def(scene, "Presentation_CssClass"), 380);
            await ShowAsync(scene, Def(scene, "Presentation_CssClass"), null, 1400);
            await ShowAsync(scene, Def(scene, "Presentation_CompletedRedirectUrl"), null, 1500);
            await ShowAsync(scene, Hint(scene, "A page of this site"), null, 2200);
        });
    }

    // ----- 05-navigation -----

    private static async Task NavigationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("nav-1", async () =>
        {
            await ScrollToAsync(scene, Def(scene, "Navigation_AllowBack"), 380);
            await ShowAsync(scene, Def(scene, "Navigation_AllowBack").Locator("xpath=.."), null, 1800);
            await ShowAsync(scene, Def(scene, "Navigation_Sequential").Locator("xpath=.."), null, 1800);
        });

        await scene.StepAsync("nav-2", async () =>
        {
            await ShowAsync(scene, Def(scene, "Navigation_AutoAdvance").Locator("xpath=.."), null, 2200);
        });

        await scene.StepAsync("nav-3", async () =>
        {
            await ShowAsync(scene, Def(scene, "Navigation_AllowResume").Locator("xpath=.."), null, 2200);
        });

        await scene.StepAsync("nav-4", async () =>
        {
            await scene.ClickAsync(Def(scene, "Navigation_ConfirmBeforeSubmit"), pauseAfter: 800);
            await ShowAsync(scene, Def(scene, "Navigation_AllowEditAfterSubmit").Locator("xpath=.."), null, 2200);
            await SaveDraftAsync(scene);
        });
    }

    // ----- 06-page -----

    private static async Task PageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pg-1", async () =>
        {
            await scene.ClickAsync(PageCard(scene, 2).Locator("button[data-survey-edit-page]"), pauseAfter: 1000);
            await scene.Page.Locator("#AllowBack").WaitForAsync();
            await ShowAsync(scene, scene.Page.Locator("#AllowBack").Locator("xpath=.."), null, 1500);
            await scene.ClickAsync(scene.Page.Locator("#AllowBack"), pauseAfter: 900);
        });

        await scene.StepAsync("pg-2", async () =>
        {
            await ScrollToAsync(scene, scene.Page.Locator("#TimeLimitSeconds"), 380);
            await scene.TypeAsync(scene.Page.Locator("#TimeLimitSeconds"), "120");
            await ShowAsync(scene, Hint(scene, "Leave it empty for no limit."), null, 1800);
            await scene.Page.Locator("#TimeLimitSeconds").ClickAsync();
            await scene.Page.Keyboard.PressAsync("Control+A");
            await scene.Page.Keyboard.PressAsync("Delete");
            await scene.PauseAsync(700);
            await ShowAsync(scene, scene.Page.Locator("#QuestionOrder"), null, 1600);
            await scene.ClickAsync(scene.Page.Locator("#AllowBack"), pauseAfter: 800);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Page" }), pauseAfter: 600);
            await SavedMessage(scene).WaitForAsync();
            await ScrollToAsync(scene, SavedMessage(scene), 400);
            await ShowAsync(scene, SavedMessage(scene), null, 1800);
        });
    }

    // ----- 07-endings -----

    private static async Task EndingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("end-1", async () =>
        {
            var tab = scene.Page.GetByRole(AriaRole.Tab, new() { Name = "Endings" });
            await ScrollToAsync(scene, tab, 300);
            await scene.ClickAsync(tab, pauseAfter: 1000);
            await ShowAsync(scene, Ending(scene, 0, "Title").Locator("xpath=ancestor::*[contains(@class,'card')][1]"), null, 1600);
            await ReplaceAsync(scene, Ending(scene, 0, "Title"), "Thank you");
            await ReplaceAsync(scene, Ending(scene, 0, "Name"), "thanks");
            await ReplaceAsync(scene, Ending(scene, 0, "Message"), "Thank you for your feedback. See you soon at Contoso.", 30);
        });

        await scene.StepAsync("end-2", async () =>
        {
            await CycleAsync(scene, Ending(scene, 0, "Outcome"), ["Completed", "Screened out"], "Completed");
        });

        await scene.StepAsync("end-3", async () =>
        {
            await ShowAsync(scene, Ending(scene, 0, "RedirectUrl"), null, 2200);
        });

        await scene.StepAsync("end-4", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Ending" }), pauseAfter: 900);
            await ScrollToAsync(scene, Ending(scene, 1, "Title"), 300);
            await scene.TypeAsync(Ending(scene, 1, "Title"), "We are sorry");
            await scene.TypeAsync(Ending(scene, 1, "Name"), "sorry");
            await scene.TypeAsync(Ending(scene, 1, "Message"), "We are sorry your visit fell short. A manager will read your answers today.", 30);
            var rule = scene.Page.Locator("details").Filter(new() { HasTextString = "Use this ending when" }).Nth(1);
            await ScrollToAsync(scene, rule, 300);
            await scene.ClickAsync(rule.Locator("summary"), pauseAfter: 800);
            await scene.ClickAsync(rule.GetByRole(AriaRole.Button, new() { Name = "Add condition" }), pauseAfter: 900);
            var selects = rule.Locator("select");
            await scene.SelectAsync(selects.Nth(1), "q_satisfied: How satisfied are you with our service?", 900);
            await scene.SelectAsync(selects.Nth(2), "is at most", 900);
            await scene.TypeAsync(rule.Locator("input[type=text], input:not([type])").Last, "2");
            await ShowAsync(scene, scene.Page.GetByText("After the last page, the first ending").First, null, 2400);
        });

        await scene.StepAsync("end-5", async () =>
        {
            var first = scene.Page.Locator("input[name='SurveyDefinition.DefaultEndingId']").First;
            await ScrollToAsync(scene, first, 300);
            await scene.MoveToAsync(first);
            await ShowAsync(scene, first, null, 2400);
            await SaveDraftAsync(scene);
        });
    }

    // ----- 08-save -----

    private static async Task SaveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("save-1", async () =>
        {
            var save = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Draft" }).Last;
            await scene.MoveToAsync(save);
            var discard = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Discard Draft" });

            if (await discard.CountAsync() > 0)
            {
                await ShowAsync(scene, discard.First, null, 1600);
            }

            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save and Publish" }), null, 1600);
            await SaveDraftAsync(scene);
        });

        await scene.StepAsync("save-2", async () =>
        {
            // The saved toast covers the Preview button: close it first.
            var close = scene.Page.Locator(".toast .btn-close").First;

            if (await close.CountAsync() > 0)
            {
                await scene.ClickAsync(close, pauseAfter: 600);
            }

            await scene.ClickAsync(scene.Page.Locator("a[href$='/preview']").First, pauseAfter: 300);
            await scene.Page.WaitForURLAsync(url => url.Contains("preview=True", StringComparison.OrdinalIgnoreCase), new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await scene.PauseAsync(2000);
            await scene.NudgeAsync();
            await ShowAsync(scene, scene.Page.Locator("[data-control-type=Rating]").First, null, 2200);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("save-3", async () =>
        {
            var page = scene.Page;
            await scene.ClickAsync(page.Locator("[data-control-type=Rating] label[title='1']"), pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(page.Locator("button[name=direction][value=next]"));
            await scene.PauseAsync(1000);
            await scene.ClickAsync(page.Locator("label").Filter(new() { HasTextString = "Groceries" }).First, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(page.Locator("button[name=direction][value=next]"));
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(page.Locator("button[name=direction][value=finish]"));
            await scene.PauseAsync(3000);
        });
    }
}

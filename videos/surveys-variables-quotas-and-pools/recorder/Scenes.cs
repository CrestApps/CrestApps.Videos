using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Surveys "variables, quotas and pools" video, one method per "clip" of storyboard.json. They start from the Contoso site
/// described in README.md (the survey Reader survey, without variables, quotas or pools) and run in order:
/// each clip leaves the survey as the next one expects it. admin is the only user who signs in.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-variables", VariablesAsync),
        ("04-quotas", QuotasAsync),
        ("05-order", OrderAsync),
        ("06-pools", PoolsAsync),
        ("07-bank", BankAsync),
        ("08-try", TryAsync),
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

    private const string Survey = "Reader survey";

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


    // ----- rule builder helpers -----

    // The rule builder next to the hidden field with this id (the Logic card of a question).
    private static ILocator RuleOf(Scene scene, string id) => scene.Page.Locator($"[data-rule-field]:has(#{id}) [data-rule-builder]").First;

    private static ILocator RuleWrapper(Scene scene, string id) => scene.Page.Locator($"[data-rule-field]:has(#{id})").First;

    private static ILocator PageCardOf(Scene scene, string heading)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator("div.card-header").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(heading)}\s*$") }) }).Last;

    // Adds a condition line: the question, the comparison, then the value (a list for a choice question, a box otherwise).
    private static async Task AddConditionAsync(Scene scene, ILocator builder, string question, string comparison, string value)
    {
        await ScrollToAsync(scene, builder, 300);
        await scene.ClickAsync(builder.GetByRole(AriaRole.Button, new() { Name = "Add condition" }).First, pauseAfter: 900);
        await scene.SelectAsync(builder.Locator(".input-group").Last.Locator("select[aria-label='Question']"), question, 900);

        if (comparison != "is")
        {
            await scene.SelectAsync(builder.Locator(".input-group").Last.Locator("select[aria-label='Comparison']"), comparison, 900);
        }

        var box = builder.Locator(".input-group").Last.Locator("[aria-label='Value']").First;
        var tag = await box.EvaluateAsync<string>("e => e.tagName");

        if (tag == "SELECT")
        {
            await scene.SelectAsync(box, value, 900);
        }
        else
        {
            await scene.TypeAsync(box, value);
        }
    }



    private static ILocator Tab(Scene scene, string name) => scene.Page.GetByRole(AriaRole.Tab, new() { Name = name });

    private static ILocator Var(Scene scene, int index, string field) => scene.Page.Locator($"[name='SurveyDefinition.Variables[{index}].{field}']");

    private static ILocator Quota(Scene scene, int index, string field) => scene.Page.Locator($"[name='SurveyDefinition.Quotas[{index}].{field}']");

    private static ILocator Pool(Scene scene, int index, string field) => scene.Page.Locator($"[name='Pools[{index}].{field}']");

    // Scrolls to the tabs of Survey Settings and opens one.
    private static async Task OpenTabAsync(Scene scene, string name)
    {
        await ScrollToAsync(scene, scene.Page.GetByText("Survey Settings", new() { Exact = true }).First, 200);
        await scene.ClickAsync(Tab(scene, name), pauseAfter: 1000);
    }

    // ----- 03-variables -----

    private static async Task VariablesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/surveys");
        await scene.StartCaptureAsync();

        await scene.StepAsync("var-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SurveyRow(scene, Survey).Locator("a[href$='/design']").First);
            await scene.PauseAsync(1200);
            await OpenTabAsync(scene, "Variables");
            await ShowAsync(scene, scene.Page.Locator("#tab-variables p.hint").First, null, 2600);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Variable" }), pauseAfter: 900);
            await scene.TypeAsync(Var(scene, 0, "Name"), "source");
        });

        await scene.StepAsync("var-2", async () =>
        {
            await CycleAsync(scene, Var(scene, 0, "Kind"), ["Calculated"], "Hidden");
            await CycleAsync(scene, Var(scene, 0, "DataType"), ["Text", "Whole number", "Number", "Yes or no", "Date"], "Text");
        });

        await scene.StepAsync("var-3", async () =>
        {
            await scene.TypeAsync(Var(scene, 0, "DefaultValue"), "direct");
            await SaveDraftAsync(scene);
            await OpenTabAsync(scene, "Variables");
            await scene.ClickAsync(Var(scene, 0, "AcceptFromUrl"), pauseAfter: 1200);
        });

        await scene.StepAsync("var-4", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Variable" }), pauseAfter: 900);
            await scene.TypeAsync(Var(scene, 1, "Name"), "issues_read");
            await scene.SelectAsync(Var(scene, 1, "Kind"), "Calculated", 900);
            await scene.SelectAsync(Var(scene, 1, "DataType"), "Whole number", 900);
            await scene.TypeAsync(Var(scene, 1, "Formula"), "[q_print] + [q_digital]");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("var-5", async () =>
        {
            await SaveDraftAsync(scene);
            await OpenTabAsync(scene, "Variables");
            await ShowAsync(scene, scene.Page.Locator("#tab-variables"), null, 2600);
        });
    }

    // ----- 04-quotas -----

    private static async Task QuotasAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("qu-1", async () =>
        {
            await OpenTabAsync(scene, "Quotas");
            await ShowAsync(scene, scene.Page.Locator("#tab-quotas p.hint").First, null, 2600);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Quota" }), pauseAfter: 900);
            await scene.TypeAsync(Quota(scene, 0, "Title"), "Subscribers");
            await scene.TypeAsync(Quota(scene, 0, "Name"), "subscribers");
            await scene.TypeAsync(Quota(scene, 0, "Limit"), "200");
            await scene.PauseAsync(600);
            await SaveDraftAsync(scene);
        });

        await scene.StepAsync("qu-2", async () =>
        {
            await OpenTabAsync(scene, "Quotas");
            var details = scene.Page.Locator("#tab-quotas details[data-rule-field]").First;
            await scene.ClickAsync(details.Locator("summary"), pauseAfter: 900);
            await AddConditionAsync(scene, details.Locator("[data-rule-builder]").First, "q_subscriber: Do you subscribe to Contoso Monthly?", "is", "true");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("qu-3", async () =>
        {
            await CycleAsync(scene, Quota(scene, 0, "Action"), ["Close the survey", "Only count"], "Screen out new respondents");
        });

        await scene.StepAsync("qu-4", async () =>
        {
            await CycleAsync(scene, Quota(scene, 0, "EndingId"), ["Thank you", "Enough subscribers"], "Enough subscribers");
            await SaveDraftAsync(scene);
            await OpenTabAsync(scene, "Quotas");
            await ShowAsync(scene, scene.Page.Locator("#tab-quotas"), null, 2200);
        });
    }

    // ----- 05-order -----

    private static async Task OrderAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ord-1", async () =>
        {
            await scene.ClickAsync(PageCard(scene, 1).Locator("button[data-survey-edit-page]"), pauseAfter: 900);
            await scene.Page.Locator("#QuestionOrder").WaitForAsync();
            await ScrollToAsync(scene, scene.Page.Locator("#QuestionOrder"), 300);
            await CycleAsync(scene, scene.Page.Locator("#QuestionOrder"), ["Shuffled (pinned questions keep their place)"], "Shuffled (pinned questions keep their place)");
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Page" }), pauseAfter: 600);
            await SavedMessage(scene).WaitForAsync();
            await ScrollToAsync(scene, SavedMessage(scene), 300);
            await ShowAsync(scene, SavedMessage(scene), null, 1500);
        });

        await scene.StepAsync("ord-2", async () =>
        {
            await OpenQuestionAsync(scene, "How much do you agree with each statement?");
            var keep = scene.Page.GetByLabel("Keep its place when the page shuffles");
            await ScrollToAsync(scene, keep, 300);
            await scene.ClickAsync(keep, pauseAfter: 1200);
            await SaveQuestionAsync(scene);
        });
    }

    // ----- 06-pools -----

    private static async Task PoolsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pool-1", async () =>
        {
            await scene.ClickAsync(PageCard(scene, 1).Locator("button[data-survey-edit-page]"), pauseAfter: 900);
            await scene.Page.Locator("#QuestionOrder").WaitForAsync();
            var card = PageCardOf(scene, "Question Pools");
            await ScrollToAsync(scene, card, 200);
            await ShowAsync(scene, card.Locator("p.hint").First, null, 2600);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Pool" }), pauseAfter: 1000);
            await scene.TypeAsync(Pool(scene, 0, "Title"), "Statements");
        });

        await scene.StepAsync("pool-2", async () =>
        {
            await ReplaceAsync(scene, Pool(scene, 0, "DrawCount"), "2");
            await ShowAsync(scene, scene.Page.Locator("label[for='Pools_0__Shuffle']"), null, 2000);
        });

        await scene.StepAsync("pool-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("label[for='Pools_0__EvenlyPresent']"), pauseAfter: 1200);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Page" }), pauseAfter: 600);
            await SavedMessage(scene).WaitForAsync();
            await ScrollToAsync(scene, SavedMessage(scene), 300);
            await ShowAsync(scene, SavedMessage(scene), null, 1500);
        });

        await scene.StepAsync("pool-4", async () =>
        {
            foreach (var text in new[] { "The articles are the right length.", "The photos add to the stories.", "I trust what I read in it.", "I would miss it if it stopped." })
            {
                await OpenQuestionAsync(scene, text);
                var pool = scene.Page.GetByLabel("Question pool");
                await ScrollToAsync(scene, pool, 300);
                await scene.SelectAsync(pool, "Statements", 700);
                await SaveQuestionAsync(scene);
            }

            await ScrollAsync(scene, 0, -3000);
            await scene.PauseAsync(600);
            await ShowAsync(scene, PageCard(scene, 1), null, 2600);
        });
    }

    // ----- 07-bank -----

    private static async Task BankAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("bank-1", async () =>
        {
            await scene.ClickAsync(PageCard(scene, 2).Locator("button[data-survey-edit-page]"), pauseAfter: 900);
            await scene.Page.Locator("#QuestionOrder").WaitForAsync();
            var card = PageCardOf(scene, "Question Pools");
            await ScrollToAsync(scene, card, 200);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Pool" }), pauseAfter: 1000);
            await scene.TypeAsync(Pool(scene, 0, "Title"), "Quiz");
            await ReplaceAsync(scene, Pool(scene, 0, "DrawCount"), "2");
            await CycleAsync(scene, Pool(scene, 0, "BankId"), ["None", "General knowledge"], "General knowledge");
        });

        await scene.StepAsync("bank-2", async () =>
        {
            await ShowAsync(scene, Pool(scene, 0, "BankTags"), null, 1600);
            await ShowAsync(scene, Pool(scene, 0, "BankDifficulty"), null, 1600);
            await ShowAsync(scene, Pool(scene, 0, "BankMaxCandidates"), null, 1600);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Page" }), pauseAfter: 600);
            await SavedMessage(scene).WaitForAsync();
            await ScrollToAsync(scene, SavedMessage(scene), 300);
            await ShowAsync(scene, SavedMessage(scene), null, 1500);
        });
    }

    // ----- 08-try -----

    private static readonly string[] s_statements =
    [
        "The articles are the right length.", "The photos add to the stories.", "I trust what I read in it.", "I would miss it if it stopped.",
    ];

    private static async Task TryAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        var designUrl = scene.Page.Url;
        await scene.StartCaptureAsync();

        ILocator Option(string text) => scene.Page.Locator("label").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(text)}\s*$") }).First;

        async Task<string> AnswerAsync()
        {
            await scene.ClickAsync(Option("Yes"), pauseAfter: 700);
            await scene.TypeAsync(scene.Page.Locator("input[type=number]").Nth(0), "2");
            await scene.TypeAsync(scene.Page.Locator("input[type=number]").Nth(1), "3");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name=direction][value=next]"));
            await scene.PauseAsync(1800);
            var text = await scene.Page.Locator("body").InnerTextAsync();
            return string.Join("|", s_statements.Where(text.Contains));
        }

        async Task StartPreviewAsync()
        {
            await scene.ClickAsync(scene.Page.Locator("a[href$='/preview']").First, pauseAfter: 300);
            await scene.Page.WaitForURLAsync(url => url.Contains("preview=True", StringComparison.OrdinalIgnoreCase), new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await scene.PauseAsync(1600);
        }

        string first = null;

        await scene.StepAsync("try-1", async () =>
        {
            await SaveDraftAsync(scene);
            await scene.ClickAsync(scene.Page.Locator(".toast .btn-close").First, pauseAfter: 500);
            await StartPreviewAsync();
            first = await AnswerAsync();
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("try-2", async () =>
        {
            for (var attempt = 0; attempt < 6; attempt++)
            {
                await scene.Page.GotoAsync(designUrl, new() { WaitUntil = WaitUntilState.NetworkIdle });
                await scene.PauseAsync(800);
                await StartPreviewAsync();

                if (await AnswerAsync() != first)
                {
                    break;
                }
            }

            await scene.PauseAsync(4000);
        });
    }
}

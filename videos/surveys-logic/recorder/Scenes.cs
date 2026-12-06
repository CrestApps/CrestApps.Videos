using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Surveys "logic" video, one method per "clip" of storyboard.json. They start from the Contoso site
/// described in README.md (the survey Product feedback, without any rule) and run in order:
/// each clip leaves the survey as the next one expects it. admin is the only user who signs in.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-question", QuestionAsync),
        ("04-more", MoreAsync),
        ("05-choice-page", ChoicePageAsync),
        ("06-branches", BranchesAsync),
        ("07-overview", OverviewAsync),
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

    private const string Survey = "Product feedback";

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

    private const string Rating = "q_satisfied: How satisfied are you with it?";

    // ----- 03-question -----

    private static async Task QuestionAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/surveys");
        await scene.StartCaptureAsync();

        await scene.StepAsync("lg-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SurveyRow(scene, Survey).Locator("a[href$='/design']").First);
            await scene.PauseAsync(1200);
            await OpenQuestionAsync(scene, "What went wrong?");
            await ScrollToAsync(scene, Header(scene, "Logic"), 200);
            await ShowAsync(scene, Card(scene, "Logic"), null, 1500);
            await scene.SelectAsync(scene.Page.Locator("#SurveyQuestion_VisibilityMode"), "Only when", 1400);
        });

        var rule = RuleOf(scene, "SurveyQuestion_VisibilityRule");

        await scene.StepAsync("lg-2", async () =>
        {
            await AddConditionAsync(scene, rule, Rating, "is at most", "2");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("lg-3", async () =>
        {
            var comparison = rule.Locator("select[aria-label='Comparison']").First;
            await CycleAsync(scene, comparison, ["is", "is one of", "contains", "is greater than", "is between", "is answered"], "is at most");
            var value = rule.Locator("[aria-label='Value']").First;

            if (await value.CountAsync() == 0 || await value.InputValueAsync() != "2")
            {
                await ReplaceAsync(scene, rule.Locator("[aria-label='Value']").First, "2");
            }

            await CycleAsync(scene, scene.Page.Locator("#SurveyQuestion_VisibilityMode"), ["Unless"], "Only when");
        });

        await scene.StepAsync("lg-4", async () =>
        {
            await ShowAsync(scene, rule.GetByRole(AriaRole.Button, new() { Name = "Add condition" }).First, null, 1500);
            await ShowAsync(scene, rule.GetByRole(AriaRole.Button, new() { Name = "Add group" }).First, null, 1500);
            await ShowAsync(scene, rule.Locator("select").First, null, 1500);
            await SaveQuestionAsync(scene);
            await ScrollToAsync(scene, QuestionRow(scene, "What went wrong?"), 300);
            await ShowAsync(scene, QuestionRow(scene, "What went wrong?"), null, 2000);
        });

        await scene.StepAsync("lg-5", async () =>
        {
            await ScrollToAsync(scene, PageCard(scene, 1), 200);
            await ShowAsync(scene, PageCard(scene, 1), null, 3200);
        });
    }

    // ----- 04-more -----

    private static async Task MoreAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("more-1", async () =>
        {
            await OpenQuestionAsync(scene, "What went wrong?");
            await ScrollToAsync(scene, scene.Page.Locator("#SurveyQuestion_VisibilityFormula"), 380);
            await ShowAsync(scene, scene.Page.Locator("#SurveyQuestion_VisibilityFormula").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"), null, 2400);
        });

        await scene.StepAsync("more-2", async () =>
        {
            await OpenQuestionAsync(scene, "What is your e-mail address?");
            await AddConditionAsync(scene, RuleOf(scene, "SurveyQuestion_RequiredWhen"), "q_contact: May we contact you about it?", "is", "true");
            await ShowAsync(scene, Hint(scene, "When set, this rule decides whether an answer is required."), null, 2200);
        });

        await scene.StepAsync("more-3", async () =>
        {
            await ScrollToAsync(scene, RuleWrapper(scene, "SurveyQuestion_EnabledWhen"), 300);
            await ShowAsync(scene, RuleWrapper(scene, "SurveyQuestion_EnabledWhen"), null, 2600);
            await SaveQuestionAsync(scene);
        });
    }

    // ----- 05-choice-page -----

    private static async Task ChoicePageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cp-1", async () =>
        {
            await OpenQuestionAsync(scene, "Which features do you use?");
            var row = ChoiceRows(scene).Nth(2);
            await ScrollToAsync(scene, row, 300);
            await scene.ClickAsync(row.Locator("summary"), pauseAfter: 900);
            await AddConditionAsync(scene, row.Locator("[data-rule-builder]").First, "q_product: Which product do you own?", "is", "Rain Jacket");
            await scene.PauseAsync(800);
            await SaveQuestionAsync(scene);
            await ScrollToAsync(scene, row, 300);
            await ShowAsync(scene, row, null, 1600);
        });

        await scene.StepAsync("cp-2", async () =>
        {
            await scene.ClickAsync(PageCard(scene, 2).Locator("button[data-survey-edit-page]"), pauseAfter: 900);
            await scene.Page.Locator("#VisibilityMode").WaitForAsync();
            var card = PageCardOf(scene, "When the Page Shows");
            await ScrollToAsync(scene, card, 200);
            await scene.SelectAsync(scene.Page.Locator("#VisibilityMode"), "Only when", 1200);
            await AddConditionAsync(scene, card.Locator("[data-rule-builder]").First, Rating, "is at most", "2");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("cp-3", async () =>
        {
            var card = PageCardOf(scene, "When the Page Shows");
            await ShowAsync(scene, card.GetByText("A page rule may read questions of earlier pages.").First, null, 2200);
            await ShowAsync(scene, card.Locator("input.font-monospace").First, null, 2000);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Page" }), pauseAfter: 600);
            await SavedMessage(scene).WaitForAsync();
            await scene.PauseAsync(1200);
        });
    }

    // ----- 06-branches -----

    private static async Task BranchesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("br-1", async () =>
        {
            await scene.ClickAsync(PageCard(scene, 0).Locator("button[data-survey-edit-page]"), pauseAfter: 900);
            await scene.Page.Locator("#VisibilityMode").WaitForAsync();
            var card = PageCardOf(scene, "Branches");
            await ScrollToAsync(scene, card, 200);
            await ShowAsync(scene, card.Locator("p.hint").First, null, 2400);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Branch" }), pauseAfter: 1000);
        });

        await scene.StepAsync("br-2", async () =>
        {
            var branch = scene.Page.Locator("[data-repeater-item]").Filter(new() { Has = scene.Page.Locator("select[name$='.TargetId']") }).First;
            await AddConditionAsync(scene, branch.Locator("[data-rule-builder]").First, "q_owner: Do you own a Contoso product?", "is", "No");
            await ShowAsync(scene, scene.Page.Locator("#Branches_0__Formula"), null, 1800);
            await CycleAsync(scene, branch.Locator("select[name$='.TargetId']"), ["Page: Your product", "Page: Support", "Page: Last words", "Ending: Thank you"], "Ending: Not a customer");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("br-3", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Branch" }), null, 1800);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Page" }), pauseAfter: 600);
            await SavedMessage(scene).WaitForAsync();
            await scene.PauseAsync(1000);
            await SaveDraftAsync(scene);
        });
    }

    // ----- 07-overview -----

    private static ILocator OverviewCard(Scene scene, string heading)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator("div.card-header").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(heading)}\s*$") }) }).First;

    // Moves the page Support above Your product (or back) in a second tab, off camera, and saves the draft.
    private static async Task MoveSupportPageAsync(Scene scene, string designUrl, bool up)
    {
        var side = await scene.Page.Context.NewPageAsync();
        side.Dialog += (_, dialog) => _ = dialog.AcceptAsync();
        await side.GotoAsync(designUrl, new() { WaitUntil = WaitUntilState.NetworkIdle });
        var cards = side.Locator("[data-survey-outline] > div.card[data-page-id]");
        await cards.Nth(up ? 2 : 1).Locator(up ? "button[aria-label='Move Up']" : "button[aria-label='Move Down']").First.ClickAsync();
        await Task.Delay(1200);
        await side.GetByRole(AriaRole.Button, new() { Name = "Save Draft" }).Last.ClickAsync();
        await side.GetByText("The draft has been saved.").First.WaitForAsync();
        await Task.Delay(500);
        await side.CloseAsync();
    }

    private static async Task OverviewAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        var designUrl = scene.Page.Url;
        await scene.StartCaptureAsync();

        await scene.StepAsync("ov-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/logic']").First);
            await scene.PauseAsync(1800);
            await ShowAsync(scene, OverviewCard(scene, "About you"), null, 2600);
            await ShowAsync(scene, OverviewCard(scene, "Your product"), null, 2600);
            await ScrollToAsync(scene, OverviewCard(scene, "Support"), 260);
            await ShowAsync(scene, OverviewCard(scene, "Support"), null, 2600);
        });

        await scene.StepAsync("ov-2", async () =>
        {
            await ScrollToAsync(scene, OverviewCard(scene, "Endings"), 260);
            await ShowAsync(scene, OverviewCard(scene, "Endings"), null, 3200);
        });

        // Off camera: the page Support moves above the page whose question its rule reads.
        await MoveSupportPageAsync(scene, designUrl, true);

        await scene.StepAsync("ov-3", async () =>
        {
            await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
            await scene.PauseAsync(1200);
            await ScrollAsync(scene, 0, -2000);
            await ShowAsync(scene, OverviewCard(scene, "Problems to Fix Before Publishing"), null, 4200);
        });

        await MoveSupportPageAsync(scene, designUrl, false);
    }

    // ----- 08-try -----

    private static async Task TryAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        var designUrl = scene.Page.Url;
        await scene.StartCaptureAsync();

        ILocator Option(string text) => scene.Page.Locator("label").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(text)}\s*$") }).First;

        await scene.StepAsync("try-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("a[href$='/preview']").First, pauseAfter: 300);
            await scene.Page.WaitForURLAsync(url => url.Contains("preview=True", StringComparison.OrdinalIgnoreCase), new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await scene.PauseAsync(1800);
            await scene.ClickAsync(Option("Yes"), pauseAfter: 700);
            await scene.ClickAsync(Option("Rain Jacket"), pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name=direction][value=next]"));
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("[data-control-type=Rating] label[title='2']"), pauseAfter: 1200);
            var wrong = scene.Page.Locator("textarea").First;
            await wrong.WaitForAsync();
            await scene.TypeAsync(wrong, "The zipper broke after a week.", 40);
            await ShowAsync(scene, Option("Waterproof lining"), null, 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name=direction][value=next]"));
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("try-2", async () =>
        {
            await scene.Page.GotoAsync(designUrl, new() { WaitUntil = WaitUntilState.NetworkIdle });
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.Locator("a[href$='/preview']").First, pauseAfter: 300);
            await scene.Page.WaitForURLAsync(url => url.Contains("preview=True", StringComparison.OrdinalIgnoreCase), new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await scene.PauseAsync(1600);
            await scene.ClickAsync(Option("No"), pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name=direction][value=next]"));
            await scene.PauseAsync(4200);
        });
    }
}

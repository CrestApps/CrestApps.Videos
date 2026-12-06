using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Surveys "designer" video, one method per "clip" of storyboard.json. They start from the Contoso site
/// described in README.md (the survey Store visit feedback, made from the template Customer satisfaction) and run in order:
/// each clip leaves the survey as the next one expects it. admin is the only user who signs in.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-pages", PagesAsync),
        ("04-question", QuestionAsync),
        ("05-choices", ChoicesAsync),
        ("06-rows", RowsAsync),
        ("07-arrange", ArrangeAsync),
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

    // ----- 03-pages -----

    private static async Task PagesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/surveys");
        await scene.StartCaptureAsync();

        await scene.StepAsync("page-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SurveyRow(scene, "Store visit feedback").Locator("a[href$='/design']").First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("#survey-outline"), null, 1500);
            await scene.ClickAsync(PageCard(scene, 0).Locator("button[data-survey-edit-page]"), pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator("#Title").Locator("xpath=ancestor::div[contains(@class,'card')][1]"), null, 1800);
        });

        await scene.StepAsync("page-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#Title"), "Your visit");
            await scene.PauseAsync(500);
            await ReplaceAsync(scene, scene.Page.Locator("#Name"), "visit");
            await scene.PauseAsync(500);
            await scene.TypeAsync(scene.Page.Locator("#Description"), "Tell us about today.");
            await scene.PauseAsync(500);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Page" }), pauseAfter: 600);
            await SavedMessage(scene).WaitForAsync();
            await ShowAsync(scene, SavedMessage(scene), null, 1200);
            await ShowAsync(scene, PageCard(scene, 0).Locator("button[data-survey-edit-page]"), null, 1500);
        });

        await scene.StepAsync("page-3", async () =>
        {
            await AddPageAsync(scene, "Your purchase");
            var card = PageCard(scene, 1).Locator("div.card-header").First;

            foreach (var label in new[] { "Move Up", "Move Down", "Duplicate", "Delete" })
            {
                await scene.MoveToAsync(OutlineButton(card, label));
                await scene.PauseAsync(900);
            }

            await ShowAsync(scene, PageCard(scene, 0), null, 1000);
            await ShowAsync(scene, PageCard(scene, 1), null, 1200);
        });
    }

    // ----- 04-question -----

    private static async Task QuestionAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, "Store visit feedback");
        await scene.StartCaptureAsync();

        await scene.StepAsync("q-1", async () =>
        {
            await scene.ClickAsync(PageCard(scene, 1).Locator("button[data-survey-open-picker]"), pauseAfter: 1200);
            var body = scene.Page.Locator(".modal.show .modal-body");
            await scene.MoveToAsync(body);

            foreach (var group in new[] { "Choice", "Text", "Number", "Rating", "Grid", "Date", "Content", "Files", "Quiz", "Advanced" })
            {
                var heading = scene.Page.Locator(".modal.show h6").Filter(new() { HasTextRegex = new Regex($@"^\s*{group}\s*$", RegexOptions.IgnoreCase) }).First;
                await heading.ScrollIntoViewIfNeededAsync();
                await scene.HighlightAsync(heading, null, 4);
                await scene.PauseAsync(group is "Choice" ? 1100 : 750);
                await scene.ClearHighlightsAsync();
            }

            await body.EvaluateAsync("e => e.scrollTop = 0");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("q-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator(".modal.show [data-control-type='MultipleChoice']"), pauseAfter: 400);
            await scene.Page.Locator("#SurveyQuestion_Title").WaitForAsync();
            await scene.PauseAsync(900);
            await ShowAsync(scene, Card(scene, "Question"), null, 1600);
            await ReplaceAsync(scene, scene.Page.Locator("#SurveyQuestion_Title"), "What did you buy today?");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("q-3", async () =>
        {
            await ReplaceAsync(scene, scene.Page.Locator("#SurveyQuestion_Name"), "q_bought");
            await scene.PauseAsync(500);
            await scene.TypeAsync(scene.Page.Locator("#SurveyQuestion_Description"), "Pick everything that applies.");
            await scene.PauseAsync(500);
            await ScrollToAsync(scene, scene.Page.Locator("#SurveyQuestion_Placeholder"), 420);
            await ShowAsync(scene, scene.Page.Locator("#SurveyQuestion_Placeholder"), null, 1800);
        });

        await scene.StepAsync("q-4", async () =>
        {
            await ScrollToAsync(scene, scene.Page.Locator("#SurveyQuestion_Required"), 420);
            await scene.ClickAsync(scene.Page.Locator("#SurveyQuestion_Required"), pauseAfter: 900);
            await ScrollToAsync(scene, scene.Page.Locator("#SurveyQuestion_Title"), 300);
            await ShowAsync(scene, Hint(scene, "Use {code}"), null, 2600);
            await SaveQuestionAsync(scene);
        });
    }

    private static ILocator Hint(Scene scene, string text) => scene.Page.Locator("span.hint").Filter(new() { HasTextString = text }).First;

    // ----- 05-choices -----

    private static async Task ChoicesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, "Store visit feedback");
        await scene.ClickAsync(QuestionRow(scene, "What did you buy today?").Locator("button[data-survey-edit-question]"), pauseAfter: 900);
        await scene.Page.Locator("#SurveyQuestion_Title").WaitForAsync();
        await scene.StartCaptureAsync();

        var rows = ChoiceRows(scene);

        await scene.StepAsync("ch-1", async () =>
        {
            await ScrollToAsync(scene, Header(scene, "Choices"), 220);
            await ShowAsync(scene, Card(scene, "Choices"), null, 1400);
            var texts = new[] { "Groceries", "Clothing", "Electronics", "Something else", "Nothing" };

            for (var i = 0; i < texts.Length; i++)
            {
                if (i >= await rows.CountAsync())
                {
                    await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Choice" }), pauseAfter: 600);
                }

                await ReplaceAsync(scene, rows.Nth(i).Locator("input[aria-label='Choice']"), texts[i], 25);
            }

            await scene.DragToAsync(rows.Nth(1).Locator("span[title='Drag to reorder']"), rows.Nth(0).Locator("span[title='Drag to reorder']"), 0, -6);
            await scene.PauseAsync(900);
            await scene.DragToAsync(rows.Nth(0).Locator("span[title='Drag to reorder']"), rows.Nth(1), 0, 28);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("ch-2", async () =>
        {
            var groceries = rows.Nth(0);
            await ScrollToAsync(scene, groceries, 260);
            await ReplaceAsync(scene, groceries.Locator("input[aria-label='Export value']"), "grocery");
            await ShowAsync(scene, groceries.Locator("input[aria-label='Export value']"), null, 1800);
            await ShowAsync(scene, groceries.Locator("input[aria-label='Image path']"), null, 1800);
        });

        await scene.StepAsync("ch-3", async () =>
        {
            var other = rows.Nth(3);
            await ScrollToAsync(scene, other, 260);
            await scene.ClickAsync(other.Locator("input[name$='.IsOther']"), pauseAfter: 900);
            await ShowAsync(scene, other.Locator("label").Filter(new() { HasTextString = "Other with text" }), null, 1400);
            var nothing = rows.Nth(4);
            await ScrollToAsync(scene, nothing, 260);
            await scene.ClickAsync(nothing.Locator("input[name$='.IsExclusive']"), pauseAfter: 900);
            await ShowAsync(scene, nothing.Locator("label").Filter(new() { HasTextString = "Clears the others" }), null, 1400);
        });

        await scene.StepAsync("ch-4", async () =>
        {
            var nothing = rows.Nth(4);
            await ShowAsync(scene, nothing.Locator("label").Filter(new() { HasTextString = "Pinned" }), null, 1400);
            await ShowAsync(scene, nothing.Locator("label").Filter(new() { HasTextString = "Retired" }), null, 1400);
            await scene.ClickAsync(nothing.Locator("input[name$='.Pinned']"), pauseAfter: 900);
        });

        await scene.StepAsync("ch-5", async () =>
        {
            var shuffle = scene.Page.Locator("#SurveyQuestion_ShuffleChoices");
            await ScrollToAsync(scene, shuffle, 420);
            await scene.ClickAsync(shuffle, pauseAfter: 700);
            await ShowAsync(scene, Hint(scene, "Pinned, other and clearing choices"), null, 2000);
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("ch-6", async () =>
        {
            await ScrollToAsync(scene, scene.Page.Locator("#survey-outline"), 200);
            await AddPageAsync(scene, "More detail");
            await AddQuestionAsync(scene, 2, "SingleChoice");
            await ReplaceAsync(scene, scene.Page.Locator("#SurveyQuestion_Title"), "Which purchase mattered most to you?");
            var from = scene.Page.Locator("#SurveyQuestion_ChoicesFrom");
            await ScrollToAsync(scene, from, 360);
            var label = await from.Locator("option").AllInnerTextsAsync();
            await scene.SelectAsync(from, label.First(text => text.Contains("What did you buy today?")), 900);
            var mode = scene.Page.Locator("#SurveyQuestion_ChoicesFromMode");
            await ShowAsync(scene, mode, null, 1400);
            await scene.SelectAsync(mode, "The choices picked", 900);
            await SaveQuestionAsync(scene);
        });
    }

    // ----- 06-rows -----

    private static async Task RowsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, "Store visit feedback");
        await scene.StartCaptureAsync();

        var rows = RowRows(scene);

        await scene.StepAsync("row-1", async () =>
        {
            await AddQuestionAsync(scene, 0, "Matrix");
            await ReplaceAsync(scene, scene.Page.Locator("#SurveyQuestion_Title"), "How do you rate each part of the store?");
            await ScrollToAsync(scene, Header(scene, "Rows"), 200);
            await ShowAsync(scene, Card(scene, "Rows"), null, 1400);
            var texts = new[] { "Staff", "Cleanliness", "Checkout" };

            for (var i = 0; i < texts.Length; i++)
            {
                if (i >= await rows.CountAsync())
                {
                    await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Row" }), pauseAfter: 600);
                }

                await ReplaceAsync(scene, rows.Nth(i).Locator("input[aria-label='Row']"), texts[i]);
            }
        });

        await scene.StepAsync("row-2", async () =>
        {
            await ShowAsync(scene, rows.Nth(0).Locator("input[aria-label='Code']"), null, 1600);
            await ShowAsync(scene, rows.Nth(0).Locator("input[name$='.Retired']"), null, 1600);
            var choices = ChoiceRows(scene);
            await ScrollToAsync(scene, Header(scene, "Choices"), 200);
            var texts = new[] { "Poor", "Fair", "Good", "Excellent" };

            for (var i = 0; i < texts.Length; i++)
            {
                if (i >= await choices.CountAsync())
                {
                    await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Choice" }), pauseAfter: 600);
                }

                await ReplaceAsync(scene, choices.Nth(i).Locator("input[aria-label='Choice']"), texts[i]);
            }

            await SaveQuestionAsync(scene);
        });
    }

    // ----- 07-arrange -----

    private static async Task ArrangeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, "Store visit feedback");
        await scene.StartCaptureAsync();

        await scene.StepAsync("arr-1", async () =>
        {
            // Dropping a question on a row of another page moves it there (the outline puts it at the end of that page).
            var matrix = QuestionRow(scene, "How do you rate each part");
            var bought = QuestionRow(scene, "What did you buy today?");
            await scene.DragToAsync(matrix.Locator("i[title='Drag to move']"), bought.Locator("i[title='Drag to move']"), 0, 8);
            await Assertions.Expect(PageCard(scene, 1).Locator("li[data-question-id]")).ToHaveCountAsync(2);
            await scene.PauseAsync(1200);
            matrix = QuestionRow(scene, "How do you rate each part");
            var better = QuestionRow(scene, "What could we do better?");
            await scene.DragToAsync(matrix.Locator("i[title='Drag to move']"), better.Locator("i[title='Drag to move']"), 0, -8);
            await Assertions.Expect(PageCard(scene, 0).Locator("li[data-question-id]")).ToHaveCountAsync(4);
            await scene.PauseAsync(1200);
            matrix = QuestionRow(scene, "How do you rate each part");
            await scene.ClickAsync(OutlineButton(matrix, "Move Up"), pauseAfter: 1400);

            var row = QuestionRow(scene, "What could we do better?");

            foreach (var label in new[] { "Move Up", "Move Down", "Duplicate", "Delete" })
            {
                await scene.MoveToAsync(OutlineButton(row, label));
                await scene.PauseAsync(700);
            }

            await scene.ClickAsync(OutlineButton(row, "Duplicate"), pauseAfter: 1400);
            var copy = QuestionRow(scene, "What could we do better?", 1);
            await scene.ClickAsync(OutlineButton(copy, "Delete"), pauseAfter: 1400);
        });

        await scene.StepAsync("arr-2", async () =>
        {
            var rating = QuestionRow(scene, "How satisfied are you");
            await ShowAsync(scene, rating.Locator("span[title='Question type']"), null, 1600);
            var bought = QuestionRow(scene, "What did you buy today?");
            await ScrollToAsync(scene, bought, 300);
            await ShowAsync(scene, bought.Locator("span[title='Required']"), null, 1800);
            await ShowAsync(scene, bought.Locator("span[title='Question type']"), null, 1400);
        });

        await scene.StepAsync("arr-3", async () =>
        {
            await scene.ClickAsync(QuestionRow(scene, "What could we do better?").Locator("button[data-survey-edit-question]"), pauseAfter: 1000);
            await ReplaceAsync(scene, scene.Page.Locator("#SurveyQuestion_Description"), "Tell us anything.");
            await scene.PauseAsync(500);
            s_cancelNextDialog = true;
            await scene.ClickAsync(QuestionRow(scene, "How satisfied are you").Locator("button[data-survey-edit-question]"), pauseAfter: 1800);
            await ShowAsync(scene, scene.Page.Locator("#SurveyQuestion_Description"), null, 1600);
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("arr-4", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Draft" }).Last, pauseAfter: 600);
            await scene.Page.GetByText("The draft has been saved.").First.WaitForAsync();
            await scene.PauseAsync(1800);

            // The message sits over the Preview button: close it first.
            await scene.ClickAsync(scene.Page.GetByText("The draft has been saved.").First.Locator("xpath=ancestor::*[.//button][1]//button").First, pauseAfter: 600);
            await scene.ClickAsync(scene.Page.Locator("a[href$='/preview']").First, pauseAfter: 300);
            await scene.Page.WaitForURLAsync(url => url.Contains("preview=True", StringComparison.OrdinalIgnoreCase), new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await scene.PauseAsync(1200);
            await scene.NudgeAsync();
            await ShowAsync(scene, scene.Page.GetByText("Preview: this test response").First, null, 1800);
            await ShowAsync(scene, scene.Page.Locator("table").First, null, 2400);
        });
    }
}

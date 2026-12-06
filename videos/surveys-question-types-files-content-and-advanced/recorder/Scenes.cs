using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Surveys "files, signatures, text blocks and advanced questions" video, one method per "clip" of storyboard.json. They start from the Contoso site
/// described in README.md (the survey Equipment order form, seeded by the recipe in README.md) and run in order:
/// each clip leaves the survey as the next one expects it. admin is the only user who signs in.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-files", FilesAsync),
        ("04-block", BlockAsync),
        ("05-hidden", HiddenAsync),
        ("06-calc", CalcAsync),
        ("07-quiz", QuizAsync),
        ("08-preview", PreviewAsync),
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

    private const string Survey = "Equipment order form";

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

    // ----- 03-files -----

    private static async Task FilesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/surveys");
        await scene.StartCaptureAsync();

        await scene.StepAsync("fu-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SurveyRow(scene, Survey).Locator("a[href$='/design']").First);
            await scene.PauseAsync(1200);
            await OpenQuestionAsync(scene, "Attach your purchase approval.");
            await SettingsAsync(scene, "File Upload Settings");
            await SetNumberAsync(scene, "MaxFiles", "2");
        });

        await scene.StepAsync("fu-2", async () =>
        {
            await SetNumberAsync(scene, "MaxMegabytes", "5");
            await ShowAsync(scene, Hint(scene, "Empty for 10 MB."), null, 1800);
        });

        await scene.StepAsync("fu-3", async () =>
        {
            var types = Card(scene, "File Upload Settings").Locator("input[type=text]");
            await ScrollToAsync(scene, types.First, 380);
            await scene.TypeAsync(types.Nth(0), ".pdf");
            await scene.TypeAsync(types.Nth(1), ".png");
            await ShowAsync(scene, Hint(scene, "Extensions such as"), null, 2000);
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("sg-1", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "Sign to confirm the order."), 200);
            await OpenQuestionAsync(scene, "Sign to confirm the order.");
            await SettingsAsync(scene, "Signature Settings");
            await SetNumberAsync(scene, "Height", "160");
            await ShowAsync(scene, Card(scene, "Signature Settings"), null, 1500);
            await SaveQuestionAsync(scene);
        });
    }

    // ----- 04-block -----

    private static async Task BlockAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tb-1", async () =>
        {
            await OpenQuestionAsync(scene, "Before you start");
            await SettingsAsync(scene, "Text Block Settings");
            await scene.TypeAsync(Setting(scene, "Html"), "Orders over 1,000 USD need a signed approval. Have the document ready before you start.", 25);
            await ShowAsync(scene, Hint(scene, "HTML is cleaned when it is saved."), null, 1800);
        });

        await scene.StepAsync("tb-2", async () =>
        {
            await ScrollToAsync(scene, Setting(scene, "ImageUrl"), 380);
            await ShowAsync(scene, Setting(scene, "ImageUrl"), null, 1500);
            await ShowAsync(scene, Hint(scene, "The address of an image"), null, 2200);
            await SaveQuestionAsync(scene);
        });
    }

    // ----- 05-hidden -----

    private static async Task HiddenAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);

        // A retake starts with the Variable box empty.
        await OpenQuestionAsync(scene, "Source");

        if ((await Setting(scene, "VariableName").InputValueAsync()).Length > 0)
        {
            await Setting(scene, "VariableName").FillAsync(string.Empty);
            await SaveQuestionAsync(scene);
        }

        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("hv-1", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "Source"), 200);
            await OpenQuestionAsync(scene, "Source");
            await SettingsAsync(scene, "Hidden Value Settings");
        });

        await scene.StepAsync("hv-2", async () =>
        {
            await scene.TypeAsync(Setting(scene, "VariableName"), "source");
            await ShowAsync(scene, Hint(scene, "The hidden variable this question records"), null, 2200);
            await SaveQuestionAsync(scene);
            var tab = scene.Page.GetByRole(AriaRole.Tab, new() { Name = "Variables" });
            await ScrollToAsync(scene, tab, 300);
            await scene.ClickAsync(tab, pauseAfter: 900);
            var variable = scene.Page.Locator("[name='SurveyDefinition.Variables[0].Name']");
            await ScrollToAsync(scene, variable, 420);
            await ShowAsync(scene, variable, null, 2200);
            await ScrollToAsync(scene, scene.Page.Locator("[data-survey-outline]"), 200);
            await scene.MoveToAsync(scene.Page.GetByText("Pages and Questions", new() { Exact = true }).First, 260, 0);
        });
    }

    // ----- 06-calc -----

    private static async Task CalcAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);

        // A retake starts with the card empty again.
        await OpenQuestionAsync(scene, "Order total");

        if ((await Setting(scene, "Formula").InputValueAsync()).Length > 0)
        {
            await Setting(scene, "Formula").FillAsync(string.Empty);
            await Setting(scene, "Format").FillAsync(string.Empty);
            await Setting(scene, "Display").SelectOptionAsync(new SelectOptionValue { Label = "Do not see the value" });
            await SaveQuestionAsync(scene);
        }

        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cv-1", async () =>
        {
            await OpenQuestionAsync(scene, "Order total");
            await SettingsAsync(scene, "Calculated Value Settings");
            await scene.TypeAsync(Setting(scene, "Formula"), "[q_price] * [q_quantity]");
            await ShowAsync(scene, Hint(scene, "A formula over questions"), null, 2000);
        });

        await scene.StepAsync("cv-2", async () =>
        {
            await CycleAsync(scene, Setting(scene, "Display"), ["Do not see the value", "See the value"], "See the value");
        });

        await scene.StepAsync("cv-3", async () =>
        {
            await ScrollToAsync(scene, Setting(scene, "Format"), 380);
            await scene.TypeAsync(Setting(scene, "Format"), "N2");
            await ShowAsync(scene, Hint(scene, "A number format"), null, 1800);
            await SaveQuestionAsync(scene);
        });
    }

    // ----- 07-quiz -----

    private static async Task QuizAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("qz-1", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "Match each sign with its meaning."), 200);
            await OpenQuestionAsync(scene, "Match each sign with its meaning.");
            await ScrollToAsync(scene, Header(scene, "Rows"), 200);
            await ShowAsync(scene, Card(scene, "Rows"), null, 1800);
            await ScrollToAsync(scene, Header(scene, "Choices"), 200);
            await ShowAsync(scene, Card(scene, "Choices"), null, 1800);
            await SettingsAsync(scene, "Matching Settings");
            await ShowAsync(scene, Setting(scene, "ShuffleAnswers"), null, 1600);
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("qz-2", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "Complete the sentence."), 200);
            await OpenQuestionAsync(scene, "Complete the sentence.");
            await SettingsAsync(scene, "Fill in the Blanks Settings");
            await scene.TypeAsync(Setting(scene, "Text"), "A fire extinguisher is checked every [[year]], and its pin is sealed with a [[tag|seal]].", 25);
            await ShowAsync(scene, Card(scene, "Fill in the Blanks Settings").Locator("span.hint").First, null, 2000);
        });

        await scene.StepAsync("qz-3", async () =>
        {
            await ScrollToAsync(scene, Setting(scene, "CaseSensitive"), 380);
            await ShowAsync(scene, Setting(scene, "CaseSensitive"), null, 1600);
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("qz-4", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "Pick the right words."), 200);
            await OpenQuestionAsync(scene, "Pick the right words.");
            await SettingsAsync(scene, "Choose the Missing Words Settings");
            await scene.TypeAsync(Setting(scene, "Text"), "Wear [[gloves]] when you lift and [[goggles]] when you cut.", 25);
            var wrong = Card(scene, "Choose the Missing Words Settings").Locator("input[type=text]");
            await ScrollToAsync(scene, wrong.First, 380);
            await scene.TypeAsync(wrong.Nth(0), "sandals");
            await scene.TypeAsync(wrong.Nth(1), "a scarf");
            await scene.PauseAsync(700);
        });

        await scene.StepAsync("qz-5", async () =>
        {
            await CycleAsync(scene, Setting(scene, "Display"), ["Words dragged into the blanks"], "A drop-down in each blank");
            await ScrollToAsync(scene, Setting(scene, "CaseSensitive"), 380);
            await ShowAsync(scene, Setting(scene, "CaseSensitive"), null, 1500);
            await SaveQuestionAsync(scene);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Draft" }).Last, pauseAfter: 600);
            await scene.Page.GetByText("The draft has been saved.").First.WaitForAsync();
            await scene.PauseAsync(1800);
        });
    }

    // ----- 08-preview -----

    private static async Task PreviewAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pre-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("a[href$='/preview']").First, pauseAfter: 300);
            await scene.Page.WaitForURLAsync(url => url.Contains("preview=True", StringComparison.OrdinalIgnoreCase), new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await scene.PauseAsync(1200);
            await scene.NudgeAsync();
            var page = scene.Page;
            await ShowAsync(scene, page.Locator("[data-control-type=TextBlock]").First, null, 1800);
            var numbers = page.Locator("[data-control-type=Number] input");
            await scene.TypeAsync(numbers.Nth(0), "250");
            await scene.TypeAsync(numbers.Nth(1), "6");
            await scene.PauseAsync(1500);
            var canvas = page.Locator("[data-control-type=Signature] canvas").First;
            await ScrollToAsync(scene, canvas, 300);
            var box = await canvas.BoundingBoxAsync();
            var x = (float)box.X + 40f;
            var y = (float)(box.Y + box.Height / 2);
            await page.Mouse.MoveAsync(x, y);
            await page.Mouse.DownAsync();

            foreach (var (dx, dy) in new (float, float)[] { (25f, -22f), (50f, 18f), (80f, -26f), (110f, 14f), (140f, -20f), (175f, 10f), (210f, -14f), (245f, 6f) })
            {
                await page.Mouse.MoveAsync(x + dx, y + dy, new() { Steps = 8 });
                await scene.PauseAsync(120);
            }

            await page.Mouse.UpAsync();
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("pre-2", async () =>
        {
            var page = scene.Page;
            await ScrollToAsync(scene, page.Locator("button[name=direction][value=next]"), 400);
            await scene.ClickAndWaitForNavigationAsync(page.Locator("button[name=direction][value=next]"));
            await scene.PauseAsync(900);
            var match = page.Locator("[data-control-type=Matching] select");
            await ScrollToAsync(scene, match.First, 380);
            await scene.SelectAsync(match.Nth(0), "Prohibited", 1000);
            await ShowAsync(scene, page.Locator("[data-control-type=FillInBlanks]"), null, 2200);
            await ShowAsync(scene, page.Locator("[data-control-type=ChoiceBlanks]"), null, 2400);
        });
    }
}

using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Surveys "number, rating, grid and date questions" video, one method per "clip" of storyboard.json. They start from the Contoso site
/// described in README.md (the survey Workshop feedback, seeded by the recipe in README.md) and run in order:
/// each clip leaves the survey as the next one expects it. admin is the only user who signs in.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-number", NumberAsync),
        ("04-sum", SumAsync),
        ("05-rating", RatingAsync),
        ("06-matrix", MatrixAsync),
        ("07-date", DateAsync),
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

    private const string Survey = "Workshop feedback";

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

    // ----- 03-number -----

    private static async Task NumberAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/surveys");
        await scene.StartCaptureAsync();

        await scene.StepAsync("num-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SurveyRow(scene, Survey).Locator("a[href$='/design']").First);
            await scene.PauseAsync(1200);
            await OpenQuestionAsync(scene, "How far did you travel to the workshop?");
            await SettingsAsync(scene, "Number Settings");
            await SetNumberAsync(scene, "Min", "0");
            await SetNumberAsync(scene, "Max", "500");
        });

        await scene.StepAsync("num-2", async () =>
        {
            await SetNumberAsync(scene, "Step", "0.5");
            await ShowAsync(scene, Hint(scene, "Empty for any value."), null, 1500);
            await SetNumberAsync(scene, "Decimals", "1");
            await ShowAsync(scene, Hint(scene, "Empty for any."), null, 1500);
        });

        await scene.StepAsync("num-3", async () =>
        {
            await ScrollToAsync(scene, Setting(scene, "Unit"), 380);
            await scene.TypeAsync(Setting(scene, "Unit"), "km");
            await ShowAsync(scene, Hint(scene, "Shown after the box"), null, 1600);
            await CycleAsync(scene, Setting(scene, "Display"), ["A number box", "A slider"], "A number box");
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("sl-1", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "How much of the content was useful to you?"), 200);
            await OpenQuestionAsync(scene, "How much of the content was useful to you?");
            await SettingsAsync(scene, "Slider Settings");
            await SetNumberAsync(scene, "Min", "0");
            await SetNumberAsync(scene, "Max", "100");
            await SetNumberAsync(scene, "Step", "10");
            await ScrollToAsync(scene, Setting(scene, "MinLabel"), 380);
            await scene.TypeAsync(Setting(scene, "MinLabel"), "None of it");
            await scene.TypeAsync(Setting(scene, "MaxLabel"), "All of it");
            await ShowAsync(scene, Card(scene, "Slider Settings"), null, 1500);
            await SaveQuestionAsync(scene);
        });
    }

    // ----- 04-sum -----

    private static async Task SumAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cs-1", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "How did you split your day?"), 200);
            await OpenQuestionAsync(scene, "How did you split your day?");
            await SettingsAsync(scene, "Constant Sum Settings");
            await SetNumberAsync(scene, "Total", "100");
            await ShowAsync(scene, Hint(scene, "must add up to it"), null, 1800);
        });

        await scene.StepAsync("cs-2", async () =>
        {
            await ScrollToAsync(scene, Header(scene, "Rows"), 200);
            await ShowAsync(scene, Card(scene, "Rows"), null, 1800);
            await ScrollToAsync(scene, Setting(scene, "Unit"), 380);
            await scene.TypeAsync(Setting(scene, "Unit"), "%");
            await ShowAsync(scene, Hint(scene, "Shown after each box"), null, 1600);
            await SaveQuestionAsync(scene);
        });
    }

    // ----- 05-rating -----

    private static async Task RatingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rt-1", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "How do you rate the workshop overall?"), 200);
            await OpenQuestionAsync(scene, "How do you rate the workshop overall?");
            await SettingsAsync(scene, "Rating Settings");
            await ShowAsync(scene, Setting(scene, "Min"), null, 1200);
            await ShowAsync(scene, Setting(scene, "Max"), null, 1200);
            await ShowAsync(scene, Hint(scene, "At most 11"), null, 1800);
        });

        await scene.StepAsync("rt-2", async () =>
        {
            await CycleAsync(scene, Setting(scene, "Style"), ["Stars", "Numbers", "Faces"], "Stars");
            await ScrollToAsync(scene, Setting(scene, "MinLabel"), 380);
            await scene.TypeAsync(Setting(scene, "MinLabel"), "Poor");
            await scene.TypeAsync(Setting(scene, "MaxLabel"), "Excellent");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("rt-3", async () =>
        {
            await ScrollToAsync(scene, Setting(scene, "Metric"), 380);
            await CycleAsync(scene, Setting(scene, "Metric"), ["The average", "The Net Promoter Score", "The customer satisfaction score"], "The average");
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("rt-4", async () =>
        {
            await ScrollToAsync(scene, PageCard(scene, 1), 200);
            await scene.ClickAsync(PageCard(scene, 1).Locator("button[data-survey-open-picker]"), pauseAfter: 1000);
            var modal = scene.Page.Locator(".modal.show");
            await ShowAsync(scene, modal.Locator("h6").Filter(new() { HasTextString = "Rating" }).First, null, 1200);
            await ShowAsync(scene, modal.Locator("[data-control-type='Rating'][data-preset='Nps']"), null, 2400);
            await ShowAsync(scene, modal.Locator("[data-control-type='Rating'][data-preset='Csat']"), null, 2400);
            await scene.ClickAsync(modal.Locator("button[data-bs-dismiss='modal']").First, pauseAfter: 900);
        });
    }

    // ----- 06-matrix -----

    private static async Task MatrixAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);

        // A new matrix asks for every row by default: make sure the take starts that way (a retake may have unticked it).
        await OpenQuestionAsync(scene, "How do you rate each part?");
        if (!await Setting(scene, "AllRowsRequired").IsCheckedAsync())
        {
            await Setting(scene, "AllRowsRequired").CheckAsync();
            await SaveQuestionAsync(scene);
        }

        // The drop-down matrix starts without columns: clear the ones a retake left.
        await OpenQuestionAsync(scene, "How confident are you with each tool?");
        var left = Card(scene, "Drop-Down Matrix Settings").Locator("input[type=text]");

        if ((await left.CountAsync()) > 0 && (await left.First.InputValueAsync()).Length > 0)
        {
            for (var i = 0; i < await left.CountAsync(); i++)
            {
                await left.Nth(i).FillAsync(string.Empty);
            }

            await SaveQuestionAsync(scene);
        }

        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("mx-1", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "How do you rate each part?"), 200);
            await OpenQuestionAsync(scene, "How do you rate each part?");
            await ScrollToAsync(scene, Header(scene, "Choices"), 200);
            await ShowAsync(scene, Card(scene, "Choices"), null, 1800);
            await ScrollToAsync(scene, Header(scene, "Rows"), 200);
            await ShowAsync(scene, Card(scene, "Rows"), null, 1800);
        });

        await scene.StepAsync("mx-2", async () =>
        {
            await SettingsAsync(scene, "Matrix Settings");
            await CycleAsync(scene, Setting(scene, "Mode"), ["One column", "Several columns"], "One column");
            await ShowAsync(scene, Setting(scene, "AllRowsRequired"), null, 1400);
            await ShowAsync(scene, Hint(scene, "Applies when the question is required."), null, 1600);
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("md-1", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "How confident are you with each tool?"), 200);
            await OpenQuestionAsync(scene, "How confident are you with each tool?");
            await SettingsAsync(scene, "Drop-Down Matrix Settings");
            var columns = Card(scene, "Drop-Down Matrix Settings").Locator("input[type=text]");
            await scene.TypeAsync(columns.Nth(0), "Today");
            await scene.TypeAsync(columns.Nth(1), "After the workshop");
            await ShowAsync(scene, Hint(scene, "Each cell offers"), null, 2000);
        });

        await scene.StepAsync("md-2", async () =>
        {
            await ScrollToAsync(scene, Header(scene, "Choices"), 200);
            await ShowAsync(scene, Card(scene, "Choices"), null, 1800);
            await ScrollToAsync(scene, Setting(scene, "AllCellsRequired"), 380);
            await ShowAsync(scene, Setting(scene, "AllCellsRequired"), null, 1500);
            await SaveQuestionAsync(scene);
            await ShowAsync(scene, Card(scene, "Drop-Down Matrix Settings"), null, 2000);
        });
    }

    // ----- 07-date -----

    private static async Task DateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("dt-1", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "When would you like the next workshop?"), 200);
            await OpenQuestionAsync(scene, "When would you like the next workshop?");
            await SettingsAsync(scene, "Date and Time Settings");
            await CycleAsync(scene, Setting(scene, "Mode"), ["A date", "A time", "A date and a time"], "A date");
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("dt-2", async () =>
        {
            await ScrollToAsync(scene, Setting(scene, "Min"), 380);
            var first = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(1);
            await scene.ClickAsync(Setting(scene, "Min"), pauseAfter: 300);
            await Setting(scene, "Min").PressSequentiallyAsync(first.ToString("MMddyyyy"), new() { Delay = 120 });
            await scene.PauseAsync(500);
            await ShowAsync(scene, Hint(scene, "own date and time"), null, 2000);
            await scene.ClickAsync(Setting(scene, "Max"), pauseAfter: 300);
            await Setting(scene, "Max").PressSequentiallyAsync(first.AddMonths(6).ToString("MMddyyyy"), new() { Delay = 120 });
            await scene.PauseAsync(800);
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
            await scene.TypeAsync(page.Locator("[data-control-type=Number] input").First, "12.5");
            await scene.PauseAsync(600);
            var slider = page.Locator("[data-control-type=Slider] input[type=range]").First;
            await ScrollToAsync(scene, slider, 300);
            await scene.ClickAsync(slider, pauseAfter: 300);
            await page.Keyboard.PressAsync("Home");

            for (var i = 0; i < 8; i++)
            {
                await page.Keyboard.PressAsync("ArrowRight");
                await scene.PauseAsync(160);
            }

            await scene.PauseAsync(800);
            var sum = page.Locator("[data-control-type=ConstantSum] input");
            await ScrollToAsync(scene, sum.First, 300);
            await scene.TypeAsync(sum.Nth(0), "50");
            await scene.TypeAsync(sum.Nth(1), "30");
            await scene.TypeAsync(sum.Nth(2), "20");
            await ShowAsync(scene, page.Locator("[data-control-type=ConstantSum]"), null, 2200);
            await ScrollToAsync(scene, page.Locator("button[name=direction][value=next]"), 400);
            await scene.ClickAndWaitForNavigationAsync(page.Locator("button[name=direction][value=next]"));
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("pre-2", async () =>
        {
            var page = scene.Page;
            await scene.ClickAsync(page.Locator("[data-control-type=Rating] label[title='4']"), pauseAfter: 900);
            await ShowAsync(scene, page.Locator("[data-control-type=Rating]"), null, 1500);

            foreach (var row in new[] { "Speakers", "Venue", "Catering" })
            {
                var radio = page.GetByLabel($"{row}: Good", new() { Exact = true });
                await ScrollToAsync(scene, radio, 380);
                await scene.ClickAsync(radio, pauseAfter: 600);
            }

            var cells = page.Locator("[data-control-type=MatrixDropdown] select");
            await ScrollToAsync(scene, cells.First, 380);
            await scene.SelectAsync(cells.Nth(0), "Low", 900);
            await scene.SelectAsync(cells.Nth(1), "Medium", 900);
            await scene.SelectAsync(cells.Nth(2), "High", 900);
            var date = page.Locator("[data-control-type=Date] input").First;
            await ScrollToAsync(scene, date, 380);
            await scene.ClickAsync(date, pauseAfter: 300);
            var pick = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(2).AddDays(14);
            await date.PressSequentiallyAsync(pick.ToString("MMddyyyy"), new() { Delay = 120 });
            await scene.PauseAsync(1800);
        });
    }
}

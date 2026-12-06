using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Surveys "choice and text questions" video, one method per "clip" of storyboard.json. They start from the Contoso site
/// described in README.md (the survey Member sign-up form, seeded by the recipe in README.md) and run in order:
/// each clip leaves the survey as the next one expects it. admin is the only user who signs in.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-choice", ChoiceAsync),
        ("04-yesno", YesNoAsync),
        ("05-text", TextAsync),
        ("06-contact", ContactAsync),
        ("07-validation", ValidationAsync),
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

    private const string Survey = "Member sign-up form";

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

    // ----- 03-choice -----

    private static async Task ChoiceAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/surveys");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sc-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SurveyRow(scene, Survey).Locator("a[href$='/design']").First);
            await scene.PauseAsync(1200);
            await OpenQuestionAsync(scene, "Which plan do you want?");
            await SettingsAsync(scene, "Single Choice Settings");
            await CycleAsync(scene, Setting(scene, "Display"), ["Radio buttons", "Buttons", "A drop-down list", "Image tiles"], "Buttons");
        });

        await scene.StepAsync("sc-2", async () =>
        {
            await ScrollToAsync(scene, Setting(scene, "Columns"), 380);
            await ShowAsync(scene, Setting(scene, "Columns"), null, 1600);
            await ShowAsync(scene, Hint(scene, "How many columns radio buttons"), null, 1800);
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("mc-1", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "Which activities interest you?"), 200);
            await OpenQuestionAsync(scene, "Which activities interest you?");
            await SettingsAsync(scene, "Multiple Choice Settings");
            await CycleAsync(scene, Setting(scene, "Display"), ["Check boxes", "Image tiles", "Tags"], "Check boxes");
            await SetNumberAsync(scene, "MinSelected", "1");
            await SetNumberAsync(scene, "MaxSelected", "3");
            await ShowAsync(scene, Setting(scene, "Columns"), null, 1500);
            await SaveQuestionAsync(scene);
        });
    }

    // ----- 04-yesno -----

    private static async Task YesNoAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("yn-1", async () =>
        {
            await OpenQuestionAsync(scene, "I agree to the club rules.");
            await SettingsAsync(scene, "Yes or No Settings");
            await CycleAsync(scene, Setting(scene, "Display"), ["Yes and No", "True and False", "A switch", "A consent check box"], "A consent check box");
        });

        await scene.StepAsync("yn-2", async () =>
        {
            await ScrollToAsync(scene, Setting(scene, "TrueLabel"), 380);
            await scene.TypeAsync(Setting(scene, "TrueLabel"), "I agree");
            await ShowAsync(scene, Hint(scene, "Empty for Yes or True."), null, 1600);
            await ShowAsync(scene, Setting(scene, "FalseLabel"), null, 1400);
            await ShowAsync(scene, Hint(scene, "Empty for No or False."), null, 1600);
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("rk-1", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "Rank what matters most to you."), 200);
            await OpenQuestionAsync(scene, "Rank what matters most to you.");
            await SettingsAsync(scene, "Ranking Settings");
            await SetNumberAsync(scene, "MaxRanked", "3");
            await ShowAsync(scene, Hint(scene, "Empty to rank them all."), null, 1800);
        });

        await scene.StepAsync("rk-2", async () =>
        {
            await CycleAsync(scene, Setting(scene, "Display"), ["A rank for each item"], "A list with move buttons");
            await SaveQuestionAsync(scene);
        });
    }

    // ----- 05-text -----

    private static async Task TextAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("st-1", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "What is your e-mail address?"), 200);
            await OpenQuestionAsync(scene, "What is your e-mail address?");
            await SettingsAsync(scene, "Short Text Settings");
            await CycleAsync(scene, Setting(scene, "InputType"), ["Any text", "An e-mail address", "A web address", "A phone number"], "An e-mail address");
        });

        await scene.StepAsync("st-2", async () =>
        {
            await ScrollToAsync(scene, Setting(scene, "MaxLength"), 380);
            await ShowAsync(scene, Setting(scene, "MaxLength"), null, 1500);
            await ShowAsync(scene, Hint(scene, "Empty for 500."), null, 1500);
            await ShowAsync(scene, Setting(scene, "Mask"), null, 1500);
            await ShowAsync(scene, Hint(scene, "A regular expression"), null, 2000);
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("lt-1", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "What are your goals?"), 200);
            await OpenQuestionAsync(scene, "What are your goals?");
            await SettingsAsync(scene, "Long Text Settings");
            await SetNumberAsync(scene, "Rows", "4");
            await SetNumberAsync(scene, "MinWords", "10");
            await SetNumberAsync(scene, "MaxWords", "200");
            await SaveQuestionAsync(scene);
        });
    }

    // ----- 06-contact -----

    private static async Task ContactAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.StartCaptureAsync();

        await scene.StepAsync("mt-1", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "Who should we call in an emergency?"), 200);
            await OpenQuestionAsync(scene, "Who should we call in an emergency?");
            await ScrollToAsync(scene, Header(scene, "Rows"), 200);
            await ShowAsync(scene, Card(scene, "Rows"), null, 1800);
            await SettingsAsync(scene, "Multiple Text Settings");
            await ShowAsync(scene, Setting(scene, "MaxLength"), null, 1200);
            await ShowAsync(scene, Hint(scene, "Empty for 500."), null, 1400);
            await scene.ClickAsync(Setting(scene, "AllItemsRequired"), pauseAfter: 700);
            await ShowAsync(scene, Hint(scene, "Applies when the question is required."), null, 1600);
            await SaveQuestionAsync(scene);
        });

        await scene.StepAsync("ci-1", async () =>
        {
            await ScrollToAsync(scene, QuestionRow(scene, "Your details"), 200);
            await OpenQuestionAsync(scene, "Your details");
            await SettingsAsync(scene, "Contact Information Settings");
            var modes = new[] { "Required", "Required", "Optional", "Not asked", "Not asked" };

            for (var i = 0; i < modes.Length; i++)
            {
                await scene.SelectAsync(scene.Page.Locator($"#SurveyQuestion_Fields_{i}__Mode"), modes[i], 800);
            }

            await ShowAsync(scene, Card(scene, "Contact Information Settings"), null, 1500);
        });

        await scene.StepAsync("ci-2", async () =>
        {
            var label = scene.Page.Locator("#SurveyQuestion_Fields_2__Label");
            await ScrollToAsync(scene, label, 380);
            await scene.TypeAsync(label, "Mobile number");
            await scene.PauseAsync(600);
            await SaveQuestionAsync(scene);
        });
    }

    // ----- 07-validation -----

    private static async Task ValidationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewDesignerSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, Survey);
        await scene.ClickAsync(QuestionRow(scene, "What is your e-mail address?").Locator("button[data-survey-edit-question]"), pauseAfter: 900);
        await scene.Page.Locator("#SurveyQuestion_Title").WaitForAsync();
        await scene.StartCaptureAsync();

        var checks = scene.Page.Locator("[name^='SurveyQuestion.ValidationRules['][name$='].Kind']");

        await scene.StepAsync("val-1", async () =>
        {
            await ScrollToAsync(scene, Header(scene, "Validation"), 200);
            await ShowAsync(scene, Card(scene, "Validation"), null, 1200);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Check" }), pauseAfter: 900);
            await CycleAsync(scene, checks.First, ["At least this many characters", "At most this many characters", "At least this number", "At most this number", "Matches a pattern", "Is an e-mail address", "Is a web address", "A formula holds"], "Is an e-mail address");
        });

        await scene.StepAsync("val-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("[name='SurveyQuestion.ValidationRules[0].Value']"), null, 1500);
            await scene.TypeAsync(scene.Page.Locator("[name='SurveyQuestion.ValidationRules[0].Message']"), "Enter an address like name@example.com.");
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Check" }), pauseAfter: 900);
            await scene.SelectAsync(checks.Nth(1), "At most this many characters", 800);
            await scene.TypeAsync(scene.Page.Locator("[name='SurveyQuestion.ValidationRules[1].Value']"), "80");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("val-3", async () =>
        {
            await ShowAsync(scene, Hint(scene, "Patterns are checked"), null, 2200);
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
            await scene.ClickAsync(page.GetByLabel("Plus", new() { Exact = true }), pauseAfter: 800);
            await scene.ClickAsync(page.GetByLabel("Gym", new() { Exact = true }), pauseAfter: 600);
            await scene.ClickAsync(page.GetByLabel("Pool", new() { Exact = true }), pauseAfter: 800);
            await scene.ClickAsync(page.GetByLabel("I agree to the club rules.", new() { Exact = true }), pauseAfter: 800);
            var up = page.GetByRole(AriaRole.Button, new() { Name = "Move Location up" });
            await ScrollToAsync(scene, up, 300);

            // Location moves up until it is first (its up button is disabled there).
            for (var i = 0; i < 4 && await up.IsEnabledAsync(); i++)
            {
                await scene.ClickAsync(up, pauseAfter: 900);
            }

            await scene.ClickAndWaitForNavigationAsync(page.Locator("button[name=direction][value=next]"));
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("pre-2", async () =>
        {
            var page = scene.Page;
            await scene.TypeAsync(page.Locator("[data-control-type=ShortText] input").First, "jamie");
            await scene.TypeAsync(page.Locator("[data-control-type=LongText] textarea").First, "Run five kilometers without stopping and swim twice a week this year.", 25);
            var emergency = page.Locator("[data-control-type=MultipleText] input");
            await scene.TypeAsync(emergency.Nth(0), "Priya Patel");
            await scene.TypeAsync(emergency.Nth(1), "555-0142");
            var contact = page.Locator("[data-control-type=ContactInfo] input");
            await scene.TypeAsync(contact.Nth(0), "Jamie Chen");
            await scene.TypeAsync(contact.Nth(1), "jamie.chen@example.com");
            await ScrollToAsync(scene, page.Locator("button[type=submit]").Last, 500);
            await scene.ClickAndWaitForNavigationAsync(page.Locator("button[type=submit]").Last);
            await scene.PauseAsync(900);
            var email = page.Locator("[data-control-type=ShortText]").First;
            await ShowAsync(scene, email, null, 2400);
            await ReplaceAsync(scene, page.Locator("[data-control-type=ShortText] input").First, "jamie.chen@example.com");
            await scene.ClickAndWaitForNavigationAsync(page.Locator("button[type=submit]").Last);
            await scene.PauseAsync(1500);
        });
    }
}

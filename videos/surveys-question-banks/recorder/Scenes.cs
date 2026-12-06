using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. The site has the banks Product knowledge (five questions, one
/// retired) and Archive, the draft survey "Safety refresher" and the QTI feature, all made before the clips from a recipe. Record the
/// clips in order on one site; the files to import are in the folder VIDEO_FILES (made off camera, never shown).
/// </summary>
public static partial class Scenes
{
    private const string Bank = "Workplace safety";
    private const string Survey = "Safety refresher";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-create", CreateAsync),
        ("04-questions", QuestionsAsync),
        ("05-organize", OrganizeAsync),
        ("06-import", ImportAsync),
        ("07-qti", QtiAsync),
        ("08-pool", PoolAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static string Files => Environment.GetEnvironmentVariable("VIDEO_FILES") ?? Path.Combine(Root, "files");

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

    private static ILocator Wrap(ILocator input)
        => input.Locator("xpath=ancestor::*[contains(@class,'ocat-wrapper') or contains(@class,'mb-3') or contains(@class,'form-check') or contains(@class,'form-group')][1]");

    private static async Task OpenBanksAsync(Scene scene)
    {
        await scene.NavigateAsync("/Admin/surveys/banks");
        await scene.PauseAsync(900);
    }

    private static async Task OpenBankAsync(Scene scene, string title)
    {
        await OpenBanksAsync(scene);
        await scene.ClickAndWaitForNavigationAsync(Item(scene, title).Locator("a").Filter(new() { HasTextString = "Questions" }).First);
        await scene.PauseAsync(1200);
    }

    private static async Task FeedAsync(Scene scene, int milliseconds)
    {
        await scene.PauseAsync(milliseconds);
    }

    private static async Task CreateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("bk-1", async () =>
        {
            await OpenBanksAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Question Bank" }).First);
            await scene.PauseAsync(800);
            await TypeInAsync(scene, scene.Page.Locator("#Title"), "Workplace safety");
            await TypeInAsync(scene, scene.Page.Locator("#Name"), "workplace-safety");
            await ShowAsync(scene, Wrap(scene.Page.Locator("#Name")), "Technical name", 2800);
        });

        await scene.StepAsync("bk-2", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("#Description"), "Questions for the yearly safety quizzes.", 18);
            await TypeInAsync(scene, scene.Page.Locator("#Tags"), "safety, training");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).First);
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("bk-3", async () =>
        {
            await OpenBanksAsync(scene);
            var row = Item(scene, "Product knowledge");
            await ShowAsync(scene, row, "A question bank", 2800);
            await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: 2800);
        });

        await scene.StepAsync("bk-4", async () =>
        {
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.NavigateAsync("/Admin");
            await scene.ClickAsync(scene.Page.Locator("#left-nav button, #left-nav a").Filter(new() { HasTextString = "Access Control" }).First, pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#left-nav a").Filter(new() { HasTextString = "Roles" }).First);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "Editor").GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            await scene.PauseAsync(1200);
            var filter = scene.Page.Locator("input[type=search], input[placeholder*='ilter'], input[placeholder*='earch']").First;
            await TypeInAsync(scene, filter, "question bank");
            await scene.PauseAsync(2800);
        });
    }

    private static async Task QuestionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("q-1", async () =>
        {
            await OpenBankAsync(scene, Bank);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Question" }).First, pauseAfter: 2800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Single choice" }).First);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("q-2", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("#SurveyQuestion_Title"), "What do you do first when the fire alarm sounds?", 18);
            await TypeInAsync(scene, scene.Page.Locator("#SurveyQuestion_Name"), "q_alarm");
            await TypeInAsync(scene, scene.Page.Locator("[name='SurveyQuestion.Choices[0].Text']"), "Leave by the nearest exit");
            await TypeInAsync(scene, scene.Page.Locator("[name='SurveyQuestion.Choices[1].Text']"), "Finish your task");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("q-3", async () =>
        {
            var tags = scene.Page.Locator("#Bank_Tags");
            await ScrollToAsync(tags, "center");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, tags, "fire");
            await ShowAsync(scene, Wrap(tags), "Tags", 2400);
            var difficulty = scene.Page.Locator("#Bank_Difficulty");
            await OpenListAsync(scene, difficulty, 5, 1800);
            await CloseListAsync(scene, difficulty);
            await PickAsync(scene, difficulty, "2 - Easy", 900);
            await ShowAsync(scene, Wrap(scene.Page.Locator("#Bank_Retired")), "Retired", 2400);
        });

        await scene.StepAsync("q-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).First);
            await scene.PauseAsync(1800);
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "What do you do first").GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            await scene.PauseAsync(1000);
            var tags = scene.Page.Locator("#Bank_Tags");
            await ScrollToAsync(tags, "center");
            await scene.PauseAsync(1500);
            var first = scene.Page.Locator("text=/Revision [0-9]/").First;
            await ScrollToAsync(first, "center");
            await scene.PauseAsync(600);
            await ShowAsync(scene, first, "Revision", 2200);
            var tagsAgain = scene.Page.Locator("#Bank_Tags");
            await ScrollToAsync(tagsAgain, "center");
            await scene.PauseAsync(500);
            await TypeInAsync(scene, tagsAgain, "fire, alarm");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).First);
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "What do you do first").GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            await scene.PauseAsync(800);
            var revision = scene.Page.Locator("text=/Revision \\d/").First;
            await ScrollToAsync(revision, "center");
            await scene.PauseAsync(600);
            await ShowAsync(scene, revision, "Revision", 3000);
        });
    }

    private static async Task OrganizeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        ILocator Filter(string text) => scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = text }).First;

        await scene.StepAsync("org-1", async () =>
        {
            await OpenBankAsync(scene, "Product knowledge");
            var search = scene.Page.Locator("#search-box");
            await TypeInAsync(scene, search, "plan");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1800);
            await TypeInAsync(scene, scene.Page.Locator("#search-box"), "");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(Filter("All types"), pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(Filter("All tags"), pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(Filter("Any difficulty"), pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("org-2", async () =>
        {
            await scene.ClickAsync(Filter("Active questions"), pauseAfter: 1500);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show li").Filter(new() { HasTextString = "All questions" }).First, pauseAfter: 600);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("org-3", async () =>
        {
            var row = Item(scene, "loyalty program");
            await scene.ClickAsync(row.Locator("input[type=checkbox]").First, pauseAfter: 1500);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("org-4", async () =>
        {
            await scene.PauseAsync(1500);
        });
    }

    private static async Task ImportAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("imp-1", async () =>
        {
            await OpenBankAsync(scene, Bank);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Import", Exact = true }).First);
            await scene.PauseAsync(1000);
            var format = scene.Page.Locator("#Format");
            await OpenListAsync(scene, format, 3, 2000);
            await CloseListAsync(scene, format);
            await PickAsync(scene, format, "CSV file", 800);
            await scene.Page.Locator("input[type=file]").SetInputFilesAsync(Path.Combine(Files, "workplace-safety.csv"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("imp-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("input[type=file]").Locator("xpath=following-sibling::span[contains(@class,'hint')]"), "Columns", 4000);
        });

        await scene.StepAsync("imp-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Check the File" }).First);
            await scene.PauseAsync(3500);
        });

        await scene.StepAsync("imp-4", async () =>
        {
            await scene.Page.Locator("input[type=file]").SetInputFilesAsync(Path.Combine(Files, "workplace-safety.csv"));
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Import", Exact = true }).First);
            await scene.PauseAsync(2500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Back" }).First);
            await scene.PauseAsync(2500);
        });
    }

    private static async Task QtiAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("qti-1", async () =>
        {
            await scene.NavigateAsync("/Admin/Features");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, scene.Page.Locator("input[type=search], #search-box").First, "QTI");
            await scene.PauseAsync(2500);
            await OpenBankAsync(scene, Bank);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Import", Exact = true }).First);
            await scene.PauseAsync(800);
            var format = scene.Page.Locator("#Format");
            await PickAsync(scene, format, "QTI", 800);
            await scene.Page.Locator("input[type=file]").SetInputFilesAsync(Path.Combine(Files, "fire-extinguisher.xml"));
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Check the File" }).First);
            await scene.PauseAsync(1800);
            await scene.Page.Locator("input[type=file]").SetInputFilesAsync(Path.Combine(Files, "fire-extinguisher.xml"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Import", Exact = true }).First);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("qti-2", async () =>
        {
            await scene.Page.Locator("input[type=file]").SetInputFilesAsync(Path.Combine(Files, "timed-item.xml"));
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Check the File" }).First);
            await scene.PauseAsync(3500);
        });

        await scene.StepAsync("qti-3", async () =>
        {
            await scene.NavigateAsync("/Admin/Media");
            await scene.PauseAsync(3000);
        });
    }

    private static async Task PoolAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pl-1", async () =>
        {
            await scene.NavigateAsync("/Admin/surveys");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(Item(scene, Survey).GetByRole(AriaRole.Link, new() { Name = "Design", Exact = true }).First);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("button[data-survey-edit-page]").First, pauseAfter: 1200);
            var add = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Pool" }).First;
            await ScrollToAsync(add, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("p.hint").Filter(new() { HasTextString = "A pool shows each respondent" }).First, "Question pools", 2400);
            await scene.ClickAsync(add, pauseAfter: 600);
            await TypeInAsync(scene, scene.Page.Locator("input[placeholder='Pool name']").First, "Safety draw");
        });

        await scene.StepAsync("pl-2", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("input[name$='DrawCount']").First, "3");
            await scene.ClickAsync(scene.Page.GetByLabel("Shuffle").First, pauseAfter: 600);
            await ShowAsync(scene, scene.Page.GetByLabel("Present evenly").First.Locator("xpath=.."), "Present evenly", 2400);
        });

        await scene.StepAsync("pl-3", async () =>
        {
            var bank = scene.Page.Locator("select[name$='BankId']").First;
            await OpenListAsync(scene, bank, 4, 1500);
            await CloseListAsync(scene, bank);
            await PickAsync(scene, bank, Bank, 800);
            await TypeInAsync(scene, scene.Page.Locator("input[name$='BankTags']").First, "fire");
            await ShowAsync(scene, scene.Page.Locator("input[name$='BankDifficulty']").First, "Difficulty", 1600);
            await ShowAsync(scene, scene.Page.Locator("input[name$='BankMaxCandidates']").First, "Most questions", 1800);
            var save = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Page" }).First;
            await ScrollToAsync(save, "center");
            await scene.PauseAsync(500);
            await scene.ClickAsync(save, pauseAfter: 1000);
            await ScrollToAsync(scene.Page.Locator("text=Pages and Questions").First, "start");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("pl-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button[data-survey-edit-question]").First, pauseAfter: 1200);
            var pool = scene.Page.Locator("select[name$='PoolId']").First;
            await ScrollToAsync(pool, "center");
            await scene.PauseAsync(900);
            await OpenListAsync(scene, pool, 3, 2500);
            await CloseListAsync(scene, pool);
        });

        await scene.StepAsync("pl-5", async () =>
        {
            await ScrollToAsync(scene.Page.Locator("body"), "start");
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save and Publish" }).First);
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish Version" }).First);
            await scene.PauseAsync(2500);
            var token = System.Text.RegularExpressions.Regex.Match(await scene.Page.ContentAsync(), "/s/([A-Za-z0-9_-]{16,})").Groups[1].Value;
            await scene.NavigateAsync("/s/" + token);
            await scene.PauseAsync(1200);
            var start = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Start" });
            if (await start.CountAsync() > 0)
            {
                await scene.ClickAndWaitForNavigationAsync(start.First);
            }

            await scene.PauseAsync(4500);
        });
    }
}

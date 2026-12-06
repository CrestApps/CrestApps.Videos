using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Learning Quizzes: Attempts, Review and Accommodations" video, one method per "clip" of storyboard.json.
/// The site is the Learning site of batch 2-13 right after learning-quizzes (README.md). Marcus Hill's first attempt is seeded
/// off camera before 03-start, his second between 05-review and 06-accommodations.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-start", StartAsync),
        ("04-take", TakeAsync),
        ("05-review", ReviewAsync),
        ("06-accommodations", AccommodationsAsync),
        ("07-staff", StaffAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private const string QuizTitle = "Safety Basics Quiz";

    private static ILocator QuizLink(Scene scene) => scene.Page.Locator("a:not(.notification-link)").Filter(new() { HasTextString = QuizTitle, Visible = true }).First;

    private static ILocator QuizPanel(Scene scene) => scene.Page.Locator(".learning-player .card-body").Filter(new() { HasTextString = "Pass mark" }).First;

    private static ILocator Terms(Scene scene) => scene.Page.Locator("ul.list-inline").Filter(new() { HasTextString = "Pass mark" }).First;

    private static ILocator Attempts(Scene scene) => scene.Page.Locator("table.table-sm").First;

    private static ILocator Label(Scene scene, string text) => Exactly(scene.Page.Locator("body"), "label", text);

    // The quiz as a learner sees it, off camera: signs the person in and opens the quiz in the player.
    private static async Task CutToQuizAsync(Scene scene, string user)
        => await scene.OffCameraAsync(async () =>
        {
            await SwitchUserAsync(scene, user, "/courses/workplace-safety-basics");
            await QuizLink(scene).ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }, 300);

    private static async Task StartAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "jamie.chen", "/learning");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("st-1", async () =>
        {
            await scene.PauseAsync(1200);
            await SubmitAsync(scene, page.Locator("a:not(.notification-link)").Filter(new() { HasTextString = "Workplace Safety Basics", Visible = true }).First);
            await scene.PauseAsync(800);
            await SubmitAsync(scene, QuizLink(scene));
            await scene.PauseAsync(900);
            await HoldAsync(scene, Terms(scene), 3000);
        });

        await scene.StepAsync("st-2", async () =>
        {
            await HoldAsync(scene, page.Locator("p[id^='quiz-statement']").First, 1800);
            await scene.ClickAsync(page.Locator("input[name='acceptStatement']").First, pauseAfter: 900);
            await SubmitAsync(scene, Btn(scene, "Start the Quiz"));
            await scene.PauseAsync(1500);
        });
    }

    private static async Task TakeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "jamie.chen", "/courses/workplace-safety-basics");
        var page = scene.Page;
        await QuizLink(scene).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.Locator("button, a.btn").Filter(new() { HasTextString = "Continue Your Attempt" }).First.ClickAsync();
        await page.WaitForURLAsync("**/s/r/**");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tk-1", async () =>
        {
            await scene.PauseAsync(1000);
            await HoldAsync(scene, page.GetByText("Time left").First, 2500);
            await ShowManyAsync(scene, 2500, Label(scene, "Mark it and report it"), Label(scene, "Bend your knees"), Label(scene, "In the Safety Handbook lesson of this course"));
        });

        await scene.StepAsync("tk-2", async () =>
        {
            await scene.ClickAsync(Label(scene, "Mark it and report it"), pauseAfter: 600);
            await scene.ClickAsync(Label(scene, "Bend your knees"), pauseAfter: 500);
            await scene.ClickAsync(Label(scene, "Keep the load close to your body"), pauseAfter: 600);
            await scene.ClickAsync(Label(scene, "In the Safety Handbook lesson of this course"), pauseAfter: 800);
            await SubmitAsync(scene, page.Locator("button[name='direction'][value='finish']").First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("tk-3", async () =>
        {
            await ShowManyAsync(scene, 2800, page.GetByText("Your score").First, page.Locator(".badge").First);
            await HoldAsync(scene, page.Locator("a.btn-primary").First, 1500);
            await SubmitAsync(scene, page.Locator("a.btn-primary").First);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task ReviewAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "jamie.chen", "/courses/workplace-safety-basics");
        var page = scene.Page;
        await QuizLink(scene).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rv-1", async () =>
        {
            await scene.PauseAsync(1000);
            await HoldAsync(scene, Attempts(scene), 3000);
            await ShowManyAsync(scene, 2500, page.Locator("li.list-inline-item").Filter(new() { HasTextString = "attempts left" }).First, page.Locator("a.active, .list-group-item.active").First);
        });

        await scene.StepAsync("rv-2", async () =>
        {
            await SubmitAsync(scene, page.Locator("table.table-sm a").Filter(new() { HasTextString = "Review" }).First);
            await scene.PauseAsync(1500);
            await HoldAsync(scene, page.GetByText("Your score").First, 3000);
        });

        await scene.StepAsync("rv-3", async () =>
        {
            await CutToQuizAsync(scene, "marcus.hill");
            await scene.PauseAsync(800);
            await HoldAsync(scene, Attempts(scene), 2500);
            await ShowManyAsync(scene, 2500, page.Locator("li.list-inline-item").Filter(new() { HasTextString = "attempts left" }).First, Btn(scene, "Attempt Again"));
        });

        await scene.StepAsync("rv-4", async () =>
        {
            await scene.ClickAsync(page.Locator("input[name='acceptStatement']").First, pauseAfter: 700);
            await SubmitAsync(scene, Btn(scene, "Attempt Again"));
            await scene.PauseAsync(1500);
            await scene.OffCameraAsync(async () =>
            {
                await page.GoBackAsync();
                await page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 300);
            await scene.PauseAsync(800);
            await HoldAsync(scene, Attempts(scene), 3000);
            await HoldAsync(scene, page.Locator("button, a.btn").Filter(new() { HasTextString = "Continue Your Attempt" }).First, 2500);
        });
    }

    private static async Task AccommodationsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "marcus.hill", "/courses/workplace-safety-basics");
        var page = scene.Page;
        await QuizLink(scene).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ac-1", async () =>
        {
            await scene.PauseAsync(1000);
            await HoldAsync(scene, QuizPanel(scene), 3500);
            await scene.OffCameraAsync(async () => await SwitchUserAsync(scene, "admin", "/Admin"), 300);
            await scene.PauseAsync(1000);
            await OpenAsync(scene, "Learning");
            await SubmitAsync(scene, Link(scene, "/Admin/Contents/ContentItems/Course"));
            await SubmitAsync(scene, page.Locator("li.list-group-item a").Filter(new() { HasTextString = "Workplace Safety Basics" }).First);
            await SubmitAsync(scene, RowOf(scene, QuizTitle).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await HoldAsync(scene, Btn(scene, "Accommodations"), 1800);
            await SubmitAsync(scene, Btn(scene, "Accommodations"));
            await scene.PauseAsync(1000);
            await HoldAsync(scene, page.GetByText("Nothing here").First, 2000);
        });

        await scene.StepAsync("ac-2", async () =>
        {
            await SubmitAsync(scene, Btn(scene, "Grant Accommodation"));
            await scene.PauseAsync(800);
            await FillTypeAsync(scene, page.Locator("#UserName"), "marcus.hill");
            await scene.PauseAsync(500);
            await HoldAsync(scene, GroupOf(page.Locator("#AudienceId")), 2500);
        });

        await scene.StepAsync("ac-3", async () =>
        {
            await FillTypeAsync(scene, page.Locator("#ExtraMinutes"), "10");
            await FillTypeAsync(scene, page.Locator("#ExtraAttempts"), "1");
            await ShowManyAsync(scene, 3000, GroupOf(page.Locator("#Opens")), GroupOf(page.Locator("#Closes")));
        });

        await scene.StepAsync("ac-4", async () =>
        {
            await FillTypeAsync(scene, page.Locator("#Reason"), "Fire alarm during the second attempt.");
            await SubmitAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Grant\s*$"), Visible = true }).First);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.Locator("li.list-group-item").Filter(new() { Visible = true }).First, 3500);
            await HoldAsync(scene, Btn(scene, "Revoke"), 2500);
        });

        await scene.StepAsync("ac-5", async () =>
        {
            await CutToQuizAsync(scene, "marcus.hill");
            await scene.PauseAsync(800);
            await HoldAsync(scene, Terms(scene), 2800);
            await HoldAsync(scene, Btn(scene, "Attempt Again"), 2200);
        });
    }

    private static async Task StaffAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "admin", "/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("al-1", async () =>
        {
            await scene.PauseAsync(1000);
            await OpenAsync(scene, "Learning");
            await SubmitAsync(scene, Link(scene, "/Admin/Contents/ContentItems/Course"));
            await SubmitAsync(scene, page.Locator("li.list-group-item a").Filter(new() { HasTextString = "Workplace Safety Basics" }).First);
            await SubmitAsync(scene, RowOf(scene, QuizTitle).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await SubmitAsync(scene, Btn(scene, "Attempts"));
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.Locator("li.list-group-item").Filter(new() { Visible = true }).First, 3000);
            await scene.ClickAsync(page.Locator("button, a").Filter(new() { HasTextString = "All statuses", Visible = true }).First, pauseAfter: 1800);
            await page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(400);
            await HoldAsync(scene, page.GetByPlaceholder("Search by number").First, 2200);
        });

        await scene.StepAsync("al-2", async () =>
        {
            await SubmitAsync(scene, RowOf(scene, "Jamie Chen").Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*View\s*$") }).First);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, CardOf(scene, "Summary"), 4000);
            await HoldAsync(scene, CardOf(scene, "Answers"), 2500);
        });
    }
}

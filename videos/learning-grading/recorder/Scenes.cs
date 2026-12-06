using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Learning Grading: Grade Quiz Answers and Change Scores" video, one method per "clip" of storyboard.json.
/// The site is the Learning site of batch 2-13 after learning-quiz-attempts-and-accommodations, plus the seed of README.md
/// (the Incident Response Quiz, the waiting attempts of Sofia Reyes and Daniel Okafor, Daniel's waiting hand-in).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-list", ListAsync),
        ("04-grade", GradeAsync),
        ("05-change", ChangeAsync),
        ("06-void", VoidAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private const string Incident = "Incident Response Quiz";

    private static ILocator Attempts(Scene scene) => scene.Page.Locator("table.table-sm").First;

    private static ILocator Points(Scene scene, int index) => scene.Page.Locator("input[id^='points-']").Nth(index);

    private static ILocator Comment(Scene scene, int index) => scene.Page.Locator("textarea[id^='comment-']").Nth(index);

    // The card (or fieldset) that holds an input.
    private static ILocator CardAround(ILocator input) => input.Locator("xpath=ancestor::*[contains(@class,'card') or self::fieldset][1]");

    // The row of the Grading list of a learner's work.
    private static ILocator WorkRow(Scene scene, string learner, string work)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = learner }).Filter(new() { HasTextString = work }).First;

    private static async Task GoToGradingAsync(Scene scene)
    {
        await OpenAsync(scene, "Learning");
        await SubmitAsync(scene, Link(scene, "/Admin/learning/grading"));
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "priya.patel", "/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("ls-1", async () =>
        {
            await scene.PauseAsync(1200);
            await GoToGradingAsync(scene);
            await scene.PauseAsync(1000);
            await HoldAsync(scene, page.Locator("li.list-group-item").First, 1800);
            await ShowManyAsync(scene, 2200, page.Locator("li.list-group-item a").Nth(0), page.Locator("li.list-group-item a").Nth(2), page.Locator("li.list-group-item a").Nth(4));
            await ShowManyAsync(scene, 2500, WorkRow(scene, "Sofia Reyes", Incident).Locator(".badge").Nth(0), WorkRow(scene, "Sofia Reyes", Incident).Locator(".badge").Nth(1));
        });

        await scene.StepAsync("ls-2", async () =>
        {
            var row = WorkRow(scene, "Sofia Reyes", Incident);
            await ShowManyAsync(scene, 2500, page.GetByText("R0000004").First, row.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Grade\s*$") }).First);
            await SubmitAsync(scene, row.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Grade\s*$") }).First);
            await scene.PauseAsync(1200);
        });
    }

    private static async Task GradeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "priya.patel", "/Admin/learning/grading");
        var page = scene.Page;
        await WorkRow(scene, "Sofia Reyes", Incident).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Grade\s*$") }).First.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();

        await scene.StepAsync("gr-1", async () =>
        {
            await scene.PauseAsync(1000);
            await HoldAsync(scene, CardOf(scene, "Response"), 4500);
        });

        await scene.StepAsync("gr-2", async () =>
        {
            var essay = Points(scene, 1);
            await GoToAsync(scene, essay);
            await ShowManyAsync(scene, 3500, page.GetByText("Needs grading").First, page.GetByText("Guidance").First, page.GetByText("Looks for three actions").First);
            await FillTypeAsync(scene, essay, "4");
            await FillTypeAsync(scene, Comment(scene, 1), "All three actions, in the right order.");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("gr-3", async () =>
        {
            await GoToAsync(scene, Points(scene, 0));
            await HoldAsync(scene, GroupOf(Points(scene, 0)), 3500);
        });

        await scene.StepAsync("gr-4", async () =>
        {
            var feedback = page.Locator("#Feedback");
            await GoToAsync(scene, feedback);
            await FillTypeAsync(scene, feedback, "Clear and complete. Well done.");
            await SubmitAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save Grades\s*$"), Visible = true }).First);
            await scene.PauseAsync(1500);
            await HoldAsync(scene, page.GetByText("has been graded").First, 2500);
        });

        await scene.StepAsync("gr-5", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SwitchUserAsync(scene, "sofia.reyes", "/courses/workplace-safety-basics");
                await page.Locator("a:not(.notification-link)").Filter(new() { HasTextString = Incident, Visible = true }).First.ClickAsync();
                await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 300);
            await scene.PauseAsync(800);
            await HoldAsync(scene, Attempts(scene), 3500);
            await HoldAsync(scene, page.Locator("a.active, .list-group-item.active").First, 2500);
        });
    }

    private static async Task ChangeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "admin", "/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("ch-1", async () =>
        {
            await scene.PauseAsync(1000);
            await GoToGradingAsync(scene);
            await scene.PauseAsync(800);
            await SubmitAsync(scene, WorkRow(scene, "Daniel Okafor", Incident).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Grade\s*$") }).First);
            await scene.PauseAsync(1200);
            await GoToAsync(scene, page.Locator("#NewScore"));
            await ShowManyAsync(scene, 4000, CardAround(page.Locator("#NewScore")), CardAround(page.Locator("#regrade-reason")));
        });

        await scene.StepAsync("ch-2", async () =>
        {
            await FillTypeAsync(scene, page.Locator("#NewScore"), "3");
            await FillTypeAsync(scene, page.Locator("#change-reason"), "Half credit for the essay after a second reading.");
            await HoldAsync(scene, page.GetByText("The reason is kept in the score history").First, 2200);
            await SubmitSameAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Change Score\s*$"), Visible = true }).First);
            await scene.PauseAsync(1000);
            await HoldAsync(scene, page.GetByText("The score has been changed").First, 2500);
        });

        await scene.StepAsync("ch-3", async () =>
        {
            await GoToAsync(scene, page.Locator("#regrade-reason"));
            await HoldAsync(scene, page.GetByText("Scores the response again with the key of its version").First, 3000);
            await FillTypeAsync(scene, page.Locator("#regrade-reason"), "Checked against the key.");
            await SubmitSameAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Score Again\s*$"), Visible = true }).First);
            await scene.PauseAsync(1000);
            await HoldAsync(scene, page.GetByText("has been scored again").First, 2500);
        });

        await scene.StepAsync("ch-4", async () =>
        {
            var history = CardOf(scene, "Score History");
            await GoToAsync(scene, history);
            await HoldAsync(scene, history, 5000);
        });
    }

    private static async Task VoidAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "admin", "/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("vd-1", async () =>
        {
            await scene.PauseAsync(1000);
            await OpenAsync(scene, "Learning");
            await SubmitAsync(scene, Link(scene, "/Admin/Contents/ContentItems/Course"));
            await SubmitAsync(scene, page.Locator("li.list-group-item a").Filter(new() { HasTextString = "Workplace Safety Basics" }).First);
            await SubmitAsync(scene, RowOf(scene, "Safety Basics Quiz").Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await SubmitAsync(scene, Btn(scene, "Attempts"));
            await scene.PauseAsync(1200);
            var row = RowOf(scene, "R0000001");
            await scene.ClickAsync(row.Locator("button").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 900);
            await HoldAsync(scene, row.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextString = "Void" }).First, 1500);
            await scene.ClickAsync(row.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextString = "Void" }).First, pauseAfter: 1200);
            await HoldAsync(scene, page.Locator(".modal.show"), 3500);
            await SubmitSameAsync(scene, page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Void\s*$") }).First);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.GetByText("Voided").First, 2500);
            await SubmitAsync(scene, page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Responses\s*$"), Visible = true }).First);
            await scene.PauseAsync(1000);
            await HoldAsync(scene, RowOf(scene, "R0000001"), 3000);
        });

        await scene.StepAsync("vd-2", async () =>
        {
            var row = RowOf(scene, "R0000001");
            await scene.ClickAsync(row.Locator("button").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 900);
            var delete = row.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextString = "Delete" }).First;
            await HoldAsync(scene, delete, 1800);
            await scene.ClickAsync(delete, pauseAfter: 1200);
            await HoldAsync(scene, page.Locator(".modal.show"), 3500);
            await scene.ClickAsync(page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Cancel\s*$") }).First, pauseAfter: 1200);
            await scene.PauseAsync(1500);
        });
    }
}

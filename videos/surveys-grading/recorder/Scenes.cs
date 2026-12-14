using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Surveys: grade written answers" video, one method per "clip" of storyboard.json. The site is the
/// Surveys site of batch 2-18 plus the seed of the batch (four quiz responses wait for grading). Everything is recorded as admin.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-queue", QueueAsync),
        ("04-grade", GradeAsync),
        ("05-change", ChangeAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private const string Quiz = "Product knowledge quiz";

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text, Visible = true }).First;

    private static ILocator ActionsButton(ILocator row) => row.Locator(".btn-group[title='Actions'] button, button[title='Actions']").First;

    // The card of a question on the grade page.
    private static ILocator QuestionCard(Scene scene, string question) => scene.Page.Locator(".card").Filter(new() { HasTextString = question }).Filter(new() { Has = scene.Page.Locator("input[name^='Points']") }).First;

    private static async Task GradeLinkAsync(Scene scene, string who)
    {
        await SubmitAsync(scene, Row(scene, who).Locator("a.btn", new() { HasTextString = "Grade" }).First);
        await scene.PauseAsync(900);
    }

    private static async Task QueueAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("queue-1", async () =>
        {
            await scene.PauseAsync(1000);
            await OpenAsync(scene, "Surveys");
            await SubmitAsync(scene, Link(scene, "/Admin/surveys/grading"));
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.Locator("li.list-group-item.item").First, 1500);
            await ShowManyAsync(scene, 3500, page.Locator("li.list-group-item.item"));
        });

        await scene.StepAsync("queue-2", async () =>
        {
            var row = Row(scene, "Jamie Chen");
            await scene.MoveToAsync(row.Locator("a").First);
            await ShowManyAsync(scene, 7500, row.Locator("a").First, row.Locator(".badge").Filter(new() { HasTextString = "Product knowledge quiz" }).First, row.Locator(".badge").Filter(new() { HasTextString = "1 question" }).First, row.Locator(".badge").Filter(new() { HasTextRegex = new Regex(@"\d+/\d+/\d{4}") }).First);
        });

        await scene.StepAsync("queue-3", async () =>
        {
            await SubmitAsync(scene, Link(scene, "/Admin/surveys"));
            await scene.PauseAsync(800);
            var row = Row(scene, Quiz);
            await scene.ClickAsync(ActionsButton(row), pauseAfter: 700);
            await SubmitAsync(scene, row.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Grading\s*$") }).First);
            await scene.PauseAsync(900);
            await HoldAsync(scene, page.Locator("h1, .ta-page-title, header h2").First, 3500);
        });
    }

    private static async Task GradeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/surveys/grading");
        await scene.StartCaptureAsync();
        var page = scene.Page;
        var greeting = QuestionCard(scene, "Describe how you greet a customer");

        await scene.StepAsync("grade-1", async () =>
        {
            await scene.PauseAsync(900);
            await GradeLinkAsync(scene, "Jamie Chen");
            await HoldAsync(scene, CardOf(scene, "Response"), 5500);
        });

        await scene.StepAsync("grade-2", async () =>
        {
            foreach (var q in new[] { "How long is the standard warranty?", "Which payment methods does the store accept?", "Which brand makes the Trail Runner shoe?" })
            {
                await HoldAsync(scene, QuestionCard(scene, q), 1800);
            }

            await HoldAsync(scene, greeting, 3200);
        });

        await scene.StepAsync("grade-3", async () =>
        {
            await HoldAsync(scene, greeting.Locator(".ocat-wrapper").Nth(0), 4500);
            await HoldAsync(scene, greeting.Locator(".ocat-wrapper").Nth(1), 4500);
        });

        await scene.StepAsync("grade-4", async () =>
        {
            await FillTypeAsync(scene, greeting.Locator("input[name^='Points']").First, "6");
            await FillTypeAsync(scene, greeting.Locator("textarea[name^='Comments']").First, "A greeting, an offer to help and a friendly tone: all three.");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("grade-5", async () =>
        {
            await HoldAsync(scene, greeting.Locator("input[name='AIAssisted']").Locator("xpath=ancestor::*[.//label][1]"), 4500);
        });

        await scene.StepAsync("grade-6", async () =>
        {
            var feedback = page.Locator("#Feedback");
            await feedback.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
            await scene.PauseAsync(600);
            await FillTypeAsync(scene, feedback, "Well done, Jamie.");
            await scene.PauseAsync(600);
            await SubmitAsync(scene, Btn(scene, "Save Grades"));
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.Locator("li.list-group-item.item").First, 3500);
        });
    }

    private static async Task ChangeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/surveys/grading");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("chg-1", async () =>
        {
            await scene.PauseAsync(900);
            await GradeLinkAsync(scene, "Marcus Hill");
            await HoldAsync(scene, CardOf(scene, "Change the Total Score"), 4500);
        });

        await scene.StepAsync("chg-2", async () =>
        {
            await FillTypeAsync(scene, page.Locator("#NewScore"), "4");
            await FillTypeAsync(scene, page.Locator("#change-reason"), "One bonus point for the store visit exercise.");
            await scene.PauseAsync(1200);
            await SubmitSameAsync(scene, Btn(scene, "Change Score"));
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.GetByText("The score has been changed").First, 3000);
        });

        await scene.StepAsync("chg-3", async () =>
        {
            var card = CardOf(scene, "Change the Total Score");
            await ShowManyAsync(scene, 7000, page.Locator("#regrade-reason").Locator("xpath=ancestor::*[.//button][1]"), Btn(scene, "Score Again"));
        });

        await scene.StepAsync("chg-4", async () =>
        {
            await HoldAsync(scene, CardOf(scene, "Score History"), 7000);
        });
    }
}

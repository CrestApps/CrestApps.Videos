using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Surveys: read and manage responses" video, one method per "clip" of storyboard.json. The site is the
/// Surveys site of batch 2-18 plus the seed of README.md. Everything is recorded as admin.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-open", OpenAsync_),
        ("04-filter", FilterAsync),
        ("05-read", ReadAsync),
        ("06-remove", RemoveAsync),
        ("07-anonymous", AnonymousAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private const string Store = "Store visit survey";
    private const string Quiz = "Product knowledge quiz";
    private const string Poll = "Lunch poll";
    private const string Anonymous = "Customer satisfaction";

    // A row of an admin list.
    private static ILocator Row(Scene scene, string title) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = title, Visible = true }).First;

    private static ILocator SideItem(Scene scene, string text) => scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$"), Visible = true }).First;

    private static ILocator Badge(ILocator row, string title) => row.Locator($".badge[title='{title}']").First;

    private static ILocator ActionsButton(ILocator row) => row.Locator(".btn-group[title='Actions'] button, button[title='Actions']").First;

    private static async Task<string> SurveyIdAsync(IBrowser browser, string title)
    {
        var page = await AdminPageAsync(browser);
        try
        {
            await GoAsync(page, "/Admin/surveys");
            var href = await page.Locator("li.list-group-item").Filter(new() { HasTextString = title }).First.Locator("a[href*='/design']").First.GetAttributeAsync("href");
            return Regex.Match(href, "surveys/([^/]+)/design").Groups[1].Value;
        }
        finally
        {
            await page.Context.CloseAsync();
        }
    }

    // On the surveys list: the row menu of a survey, then one of its items.
    private static async Task OpenFromListAsync(Scene scene, string title, string item)
    {
        var row = Row(scene, title);
        await scene.ClickAsync(ActionsButton(row), pauseAfter: 600);
        await SubmitAsync(scene, row.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(item) + "\\s*$") }).First);
    }

    // Opens the dialog that asks for a confirmation, holds it, and confirms it (the page reloads).
    private static async Task ConfirmAsync(Scene scene, int holdMs)
    {
        var modal = scene.Page.Locator(".modal.show");
        await HoldAsync(scene, modal, holdMs);
        await scene.PauseAsync(300);
        await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
        await scene.ClickAsync(modal.Locator("#modalOkButton"), pauseAfter: 200);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 60000 }), 200);
        await scene.PauseAsync(900);
    }

    private static async Task SearchAsync(Scene scene, string text)
    {
        var box = scene.Page.Locator("#search-box");
        await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
        await FillTypeAsync(scene, box, text);
        await scene.PauseAsync(500);
        await scene.Page.Keyboard.PressAsync("Enter");
        await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 60000 }), 200);
        await scene.PauseAsync(900);
    }

    private static async Task OpenAsync_(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var quizId = await SurveyIdAsync(browser, Quiz);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("open-1", async () =>
        {
            await scene.PauseAsync(1000);
            await OpenAsync(scene, "Surveys");
            await SubmitAsync(scene, Link(scene, "/Admin/surveys"));
            await scene.PauseAsync(700);
            await OpenFromListAsync(scene, Store, "Responses");
            await scene.PauseAsync(1200);
            await HoldAsync(scene, SideItem(scene, "Responses"), 2500);
        });

        await scene.StepAsync("open-2", async () =>
        {
            var first = Row(scene, "R0000012");
            await HoldAsync(scene, first.Locator("a").First, 2200);
            await HoldAsync(scene, Badge(first, "Status"), 2200);
            var progress = Row(scene, "R0000013");
            await ShowManyAsync(scene, 3200, progress.Locator("a").First, Badge(progress, "Status"));
        });

        await scene.StepAsync("open-3", async () =>
        {
            var row = Row(scene, "R0000012");
            await scene.MoveToAsync(Badge(row, "Version"));
            await ShowManyAsync(scene, 4800, Badge(row, "Version"), Badge(row, "Started"), row.Locator(".badge").Filter(new() { HasTextRegex = new Regex(@"^\s*0:\d\d:\d\d\s*$") }).First, Badge(row, "Respondent"));
        });

        await scene.StepAsync("open-4", async () =>
        {
            await scene.NavigateAsync("/Admin/surveys");
            await scene.PauseAsync(800);
            await OpenFromListAsync(scene, Quiz, "Responses");
            await scene.PauseAsync(1200);
            var jamie = Row(scene, "Jamie Chen");
            await ShowManyAsync(scene, 4500, jamie.Locator(".badge").Filter(new() { HasTextString = "%" }).First, jamie.Locator(".badge").Filter(new() { HasTextString = "Needs grading" }).First);
        });
    }

    private static async Task FilterAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser, Store);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/surveys/{id}/responses");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("filter-1", async () =>
        {
            await scene.PauseAsync(1000);
            await HoldAsync(scene, page.Locator("#search-box"), 1500);
            await SearchAsync(scene, "6");
            await scene.PauseAsync(1500);
            await SearchAsync(scene, "");
        });

        await scene.StepAsync("filter-2", async () =>
        {
            await BsPeekAsync(scene, "Status", 3800);
            await BsPickAsync(scene, "Status", "In progress", true, 800);
            await scene.PauseAsync(2200);
            await BsPickAsync(scene, "Status", "All statuses", true, 600);
        });

        await scene.StepAsync("filter-3", async () =>
        {
            await BsPeekAsync(scene, "Version", 2600);
            await BsPeekAsync(scene, "Collector", 2600);
        });

        await scene.StepAsync("filter-4", async () =>
        {
            await HoldAsync(scene, Exactly(page.Locator("body"), "a.btn", "Preview"), 4500);
        });

        await scene.StepAsync("filter-5", async () =>
        {
            await BsPickAsync(scene, "IncludeTest", "With test responses", true, 1500);
            await HoldAsync(scene, page.Locator("li.list-group-item").Filter(new() { Has = page.Locator(".badge", new() { HasTextString = "Test" }) }).First, 3000);
            await BsPickAsync(scene, "IncludeTest", "Without test responses", true, 600);
        });
    }

    private static async Task ReadAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser, Store);
        var quizId = await SurveyIdAsync(browser, Quiz);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/surveys/{id}/responses?Search=6");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("read-1", async () =>
        {
            await scene.PauseAsync(1200);
            await SubmitAsync(scene, Row(scene, "R0000006").Locator("a.btn", new() { HasTextString = "View" }).First);
            await scene.PauseAsync(1000);
            await HoldAsync(scene, CardOf(scene, "Summary"), 4500);
        });

        await scene.StepAsync("read-2", async () =>
        {
            await HoldAsync(scene, CardOf(scene, "Answers"), 6500);
        });

        await scene.StepAsync("read-3", async () =>
        {
            await HoldAsync(scene, CardOf(scene, "Page Visits"), 5500);
        });

        await scene.StepAsync("read-4", async () =>
        {
            await scene.NavigateAsync($"/Admin/surveys/{quizId}/responses");
            await scene.PauseAsync(1000);
            await SubmitAsync(scene, Row(scene, "Jamie Chen").Locator("a.btn", new() { HasTextString = "View" }).First);
            await scene.PauseAsync(1000);
            await HoldAsync(scene, page.GetByText("Score", new() { Exact = true }).First, 2500);
            await HoldAsync(scene, CardOf(scene, "Score by Category"), 4000);
        });

        await scene.StepAsync("read-5", async () =>
        {
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, document.body.scrollHeight)");
            await scene.PauseAsync(5500);
        });
    }

    private static async Task RemoveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser, Store);
        var pollId = await SurveyIdAsync(browser, Poll);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/surveys/{id}/responses");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("rem-1", async () =>
        {
            await scene.PauseAsync(1000);
            var row = Row(scene, "R0000013");
            await scene.ClickAsync(ActionsButton(row), pauseAfter: 700);
            await HoldAsync(scene, row.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Void\s*$") }).First, 1500);
            await scene.ClickAsync(row.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Void\s*$") }).First, pauseAfter: 700);
            await ConfirmAsync(scene, 3200);
            await HoldAsync(scene, page.GetByText("The response was voided").First, 2200);
            await SubmitAsync(scene, Btn(scene, "Back"));
            await scene.PauseAsync(800);
            await HoldAsync(scene, Row(scene, "R0000013"), 2500);
        });

        await scene.StepAsync("rem-2", async () =>
        {
            await scene.NavigateAsync($"/Admin/surveys/{pollId}/responses");
            await scene.PauseAsync(1200);
            var row = page.Locator("li.list-group-item").Filter(new() { Has = page.Locator("input[name='itemIds']"), Visible = true }).First;
            await scene.ClickAsync(ActionsButton(row), pauseAfter: 700);
            var delete = row.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Delete\s*$") }).First;
            await scene.ClickAsync(delete, pauseAfter: 700);
            await ConfirmAsync(scene, 3200);
            await HoldAsync(scene, page.GetByText("The response was deleted").First, 2500);
        });

        await scene.StepAsync("rem-3", async () =>
        {
            var boxes = page.Locator("li.list-group-item input[name='itemIds']");
            await scene.ClickAsync(boxes.Nth(0).Locator("xpath=following-sibling::label"), pauseAfter: 600);
            await scene.ClickAsync(boxes.Nth(1).Locator("xpath=following-sibling::label"), pauseAfter: 900);
            var bulk = page.Locator(".admin-list-toolbar-strip button.dropdown-toggle").Filter(new() { HasTextRegex = new Regex(@"^\s*Actions\s*$"), Visible = true }).First;
            await scene.ClickAsync(bulk, pauseAfter: 900);
            var menu = page.Locator(".dropdown-menu.show").Last;
            await ShowManyAsync(scene, 2500, menu.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Void\s*$") }).First, menu.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Delete\s*$") }).First);
            await page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("rem-4", async () =>
        {
            await scene.NavigateAsync($"/Admin/surveys/{id}/responses");
            await scene.PauseAsync(1000);
            await SubmitAsync(scene, Row(scene, "R0000012").Locator("a.btn", new() { HasTextString = "View" }).First);
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, document.body.scrollHeight)");
            await scene.PauseAsync(800);
            await HoldAsync(scene, page.Locator(".action-bar-bottom").Last, 4500);
        });
    }

    private static async Task AnonymousAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser, Anonymous);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/surveys/{id}/responses");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("anon-1", async () =>
        {
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.Locator(".alert-info").First, 6000);
        });

        await scene.StepAsync("anon-2", async () =>
        {
            await scene.PauseAsync(2500);
            await HoldAsync(scene, BsWrap(scene, "Status"), 3500);
        });

        await scene.StepAsync("anon-3", async () =>
        {
            await HoldAsync(scene, page.Locator("#search-box"), 5000);
        });
    }
}

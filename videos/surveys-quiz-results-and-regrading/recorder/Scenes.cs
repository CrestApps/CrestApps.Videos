using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Surveys: quiz results and regrading" video, one method per "clip" of storyboard.json. The site is the
/// Surveys site of batch 2-18 with the four quiz responses already graded (off camera). Everything is recorded as admin.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-scores", ScoresAsync),
        ("04-items", ItemsAsync),
        ("05-regrade", RegradeAsync),
        ("06-check", CheckAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private const string Quiz = "Product knowledge quiz";

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text, Visible = true }).First;

    private static ILocator ActionsButton(ILocator row) => row.Locator(".btn-group[title='Actions'] button, button[title='Actions']").First;

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id);

    // A section of a report, found by its heading.
    private static ILocator Section(Scene scene, string heading) => scene.Page.Locator("section.report-section").Filter(new() { Has = scene.Page.Locator("h1, h2, h3, h4, h5, h6", new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(heading) + "\\s*$") }) }).First;

    private static Task ShowAsync(Scene scene) => SubmitSameAsync(scene, Btn(scene, "Show"));

    private static async Task OpenReportAsync(Scene scene, string report)
    {
        await OpenAsync(scene, "Reports");
        var category = Nav(scene).Locator("button.report-category").First;

        if (await category.GetAttributeAsync("aria-expanded") != "true")
        {
            await scene.ClickAsync(category, pauseAfter: 350);
        }

        await SubmitAsync(scene, Link(scene, "/Admin/Reports/view/" + report));
        await scene.PauseAsync(900);
    }

    private static async Task PickQuizAllVersionsAsync(Scene scene)
    {
        await scene.SelectAsync(Field(scene, "ReportFilter_SurveyId"), Quiz);
        await ShowAsync(scene);
        await scene.PauseAsync(1200);
    }

    private static async Task OpenFromListAsync(Scene scene, string title, string item)
    {
        var row = Row(scene, title);
        await scene.ClickAsync(ActionsButton(row), pauseAfter: 700);
        await SubmitAsync(scene, row.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(item) + "\\s*$") }).First);
    }

    private static async Task ScoresAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("sc-1", async () =>
        {
            await scene.PauseAsync(900);
            await OpenReportAsync(scene, "survey-scores");
            await PickQuizAllVersionsAsync(scene);
            await HoldAsync(scene, Field(scene, "ReportFilter_Version"), 2200);
            await scene.SelectAsync(Field(scene, "ReportFilter_Version"), "All versions");
            await ShowAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("sc-2", async () =>
        {
            await ShowManyAsync(scene, 8000, Figure(scene, "Scored responses"), Figure(scene, "Average"), Figure(scene, "Median"), Figure(scene, "Pass rate"));
        });

        await scene.StepAsync("sc-3", async () =>
        {
            await HoldAsync(scene, Section(scene, "How scores spread"), 6500);
        });

        await scene.StepAsync("sc-4", async () =>
        {
            await HoldAsync(scene, Section(scene, "Score categories"), 6000);
        });

        await scene.StepAsync("sc-5", async () =>
        {
            await HoldAsync(scene, Section(scene, "People"), 7000);
        });
    }

    // A figure of the report: the card whose label is the text.
    private static ILocator Figure(Scene scene, string label) => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".text-uppercase", new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$", RegexOptions.IgnoreCase) }) }).Last;

    private static async Task ItemsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("it-1", async () =>
        {
            await scene.PauseAsync(900);
            await OpenReportAsync(scene, "survey-item-analysis");
            await scene.SelectAsync(Field(scene, "ReportFilter_SurveyId"), Quiz);
            await ShowAsync(scene);
            await scene.PauseAsync(800);
            await scene.SelectAsync(Field(scene, "ReportFilter_Version"), "All versions");
            await ShowAsync(scene);
            await scene.PauseAsync(1000);
            await HoldAsync(scene, page.Locator("table").Last, 4500);
        });

        await scene.StepAsync("it-2", async () =>
        {
            await ShowManyAsync(scene, 8000, page.Locator("table th").Filter(new() { HasTextRegex = new Regex("^\\s*Difficulty\\s*$") }).First, page.GetByText("Difficulty is the share of the points").First);
        });

        await scene.StepAsync("it-3", async () =>
        {
            await ShowManyAsync(scene, 8500, page.Locator("table th").Filter(new() { HasTextRegex = new Regex("^\\s*Discrimination\\s*$") }).First, page.GetByText("Discrimination compares").First);
        });

        await scene.StepAsync("it-4", async () =>
        {
            await HoldAsync(scene, page.Locator("table tr").Filter(new() { HasTextString = "How long is the standard warranty?" }).First, 8000);
        });
    }

    private static async Task RegradeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/surveys");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("rg-1", async () =>
        {
            await scene.PauseAsync(1000);
            var row = Row(scene, Quiz);
            await ShowManyAsync(scene, 5000, row.Locator(".badge").Filter(new() { HasTextString = "Version 2" }).First);
        });

        await scene.StepAsync("rg-2", async () =>
        {
            await OpenFromListAsync(scene, Quiz, "Regrade Versions");
            await scene.PauseAsync(1200);
            await HoldAsync(scene, CardOf(scene, "Versions"), 4500);
        });

        await scene.StepAsync("rg-3", async () =>
        {
            var one = page.Locator("label").Filter(new() { HasTextRegex = new Regex("^\\s*Version 1\\s*$") }).First;
            await scene.ClickAsync(one, pauseAfter: 900);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("rg-4", async () =>
        {
            await scene.SelectAsync(Field(scene, "KeyVersionId"), "Version 2");
            await HoldAsync(scene, page.GetByText("Only questions whose type did not change").First, 5500);
        });

        await scene.StepAsync("rg-5", async () =>
        {
            await FillTypeAsync(scene, Field(scene, "Reason"), "The key of the warranty question was wrong.");
            await scene.PauseAsync(900);
            await SubmitSameAsync(scene, Btn(scene, "Score Again"));
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.GetByText("4 responses have been scored again").First, 4000);
        });

        await scene.StepAsync("rg-6", async () =>
        {
            await scene.PauseAsync(6000);
        });
    }

    private static async Task CheckAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("ck-1", async () =>
        {
            await scene.PauseAsync(900);
            await OpenReportAsync(scene, "survey-scores");
            await scene.SelectAsync(Field(scene, "ReportFilter_SurveyId"), Quiz);
            await ShowAsync(scene);
            await scene.PauseAsync(800);
            await scene.SelectAsync(Field(scene, "ReportFilter_Version"), "All versions");
            await ShowAsync(scene);
            await scene.PauseAsync(1000);
            await HoldAsync(scene, Section(scene, "People"), 9000);
        });

        await scene.StepAsync("ck-2", async () =>
        {
            await OpenAsync(scene, "Surveys");
            await SubmitAsync(scene, Link(scene, "/Admin/surveys"));
            await scene.PauseAsync(800);
            await OpenFromListAsync(scene, Quiz, "Responses");
            await scene.PauseAsync(1000);
            await SubmitAsync(scene, Row(scene, "Jamie Chen").Locator("a.btn", new() { HasTextString = "View" }).First);
            await scene.PauseAsync(900);
            await HoldAsync(scene, CardOf(scene, "Score History"), 8000);
        });
    }
}

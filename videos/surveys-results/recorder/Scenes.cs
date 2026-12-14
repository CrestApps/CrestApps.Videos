using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Surveys: read the results" video, one method per "clip" of storyboard.json. The site is the Surveys
/// site of batch 2-18 plus the seed of the batch. Everything is recorded as admin.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-open", OpenAsync_),
        ("04-questions", QuestionsAsync),
        ("05-filter", FilterAsync),
        ("06-trend", TrendAsync),
        ("07-funnel", FunnelAsync),
        ("08-public", PublicAsync),
        ("09-anonymous", AnonymousAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private const string Store = "Store visit survey";
    private const string Poll = "Lunch poll";
    private const string Anonymous = "Customer satisfaction";

    private static ILocator Row(Scene scene, string title) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = title, Visible = true }).First;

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

    private static async Task<string> PublicLinkAsync(IBrowser browser, string id)
    {
        var page = await AdminPageAsync(browser);
        try
        {
            await GoAsync(page, $"/Admin/surveys/{id}/collectors");
            var text = await page.Locator("main").InnerTextAsync();
            return "http://" + Regex.Match(text, @"http://(\S+)").Groups[1].Value;
        }
        finally
        {
            await page.Context.CloseAsync();
        }
    }

    // A figure of the report ("Completed responses", "Median time", ...): the card whose label is the text.
    private static ILocator Figure(Scene scene, string label) => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".text-uppercase", new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$", RegexOptions.IgnoreCase) }) }).Last;

    // The section of a question of the report.
    private static ILocator Section(Scene scene, string question) => scene.Page.Locator("section.report-section").Filter(new() { Has = scene.Page.Locator("h2", new() { HasTextString = question }) }).First;

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id);

    // Applies the filters: clicks Show; the page reloads.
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

    private static async Task OpenAsync_(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser, Store);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/surveys/{id}/design");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("open-1", async () =>
        {
            await scene.PauseAsync(1200);
            var results = page.Locator("a[title='Opens the Survey results report']").First;
            await HoldAsync(scene, results, 1800);
            await SubmitAsync(scene, results);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("open-2", async () =>
        {
            await ShowManyAsync(scene, 4200, Figure(scene, "Completed responses"), Figure(scene, "Started"));
        });

        await scene.StepAsync("open-3", async () =>
        {
            await ShowManyAsync(scene, 4800, Figure(scene, "Completion rate"), Figure(scene, "Median time"));
        });
    }

    private static async Task QuestionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser, Store);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/Reports/view/survey-results?ReportFilter.SurveyId={id}");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("q-1", async () =>
        {
            await scene.PauseAsync(800);
            await HoldAsync(scene, Section(scene, "Which store did you visit?"), 6500);
        });

        await scene.StepAsync("q-2", async () =>
        {
            var section = Section(scene, "How satisfied are you with your visit?");
            await ShowManyAsync(scene, 7000, section.Locator(".card").Filter(new() { HasTextRegex = new Regex("Answered|Average|Median|Lowest|Highest", RegexOptions.IgnoreCase) }).First, section.Locator("canvas, svg").First);
        });

        await scene.StepAsync("q-3", async () =>
        {
            var section = Section(scene, "How likely are you to recommend us to a friend or colleague?");
            await ShowManyAsync(scene, 7000, Figure(scene, "Net Promoter Score"), Figure(scene, "Promoters (9-10)"), Figure(scene, "Passives (7-8)"), Figure(scene, "Detractors (0-6)"));
        });

        await scene.StepAsync("q-4", async () =>
        {
            await ShowManyAsync(scene, 5500, Figure(scene, "CSAT"));
        });

        await scene.StepAsync("q-5", async () =>
        {
            var section = Section(scene, "What could we do better?");
            await HoldAsync(scene, section, 6500);
        });
    }

    private static async Task FilterAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser, Store);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/Reports/view/survey-results?ReportFilter.SurveyId={id}");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("f-1", async () =>
        {
            await scene.PauseAsync(1000);
            await page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(700);
            await HoldAsync(scene, Field(scene, "ReportFilter_SurveyId"), 2600);
            await HoldAsync(scene, Field(scene, "ReportFilter_Version"), 3400);
        });

        await scene.StepAsync("f-2", async () =>
        {
            await HoldAsync(scene, Field(scene, "ReportFilter_CollectorId"), 3000);
            var toggle = page.Locator("button[data-drp-toggle]").First;
            await scene.ClickAsync(toggle, pauseAfter: 1800);
            await page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("f-3", async () =>
        {
            var test = Field(scene, "ReportFilter_IncludeTest");
            await scene.ClickAsync(test, pauseAfter: 600);
            await scene.SelectAsync(Field(scene, "ReportFilter_Version"), "All versions");
            await ShowAsync(scene);
            await HoldAsync(scene, Figure(scene, "Completed responses"), 3200);
            await scene.ClickAsync(Field(scene, "ReportFilter_IncludeTest"), pauseAfter: 600);
            await scene.SelectAsync(Field(scene, "ReportFilter_Version"), "Published version");
            await ShowAsync(scene);
            await HoldAsync(scene, Figure(scene, "Completed responses"), 2400);
        });

        await scene.StepAsync("f-4", async () =>
        {
            await HoldAsync(scene, Field(scene, "ReportFilter_SegmentQuestionId"), 1800);
            await scene.SelectAsync(Field(scene, "ReportFilter_SegmentQuestionId"), "Which store did you visit?");
            await ShowAsync(scene);
            await HoldAsync(scene, Field(scene, "ReportFilter_SegmentQuestionId"), 2200);
        });

        await scene.StepAsync("f-5", async () =>
        {
            var table = page.Locator("table").Filter(new() { HasTextString = "Downtown" }).Filter(new() { HasTextString = "Airport" }).Last;
            await HoldAsync(scene, table, 7000);
        });
    }

    private static async Task TrendAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser, Store);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("trend-1", async () =>
        {
            await scene.PauseAsync(900);
            await OpenReportAsync(scene, "survey-trend");
            await scene.SelectAsync(Field(scene, "ReportFilter_SurveyId"), Store);
            await ShowAsync(scene);
            await HoldAsync(scene, page.GetByText("Choose a rating, score or number question.").First, 2200);
            await scene.SelectAsync(Field(scene, "ReportFilter_TrendQuestionId"), "How satisfied are you with your visit?");
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("trend-2", async () =>
        {
            await HoldAsync(scene, Field(scene, "ReportFilter_TrendPeriod"), 1800);
            await scene.SelectAsync(Field(scene, "ReportFilter_TrendPeriod"), "By day");
            await ShowAsync(scene);
            await HoldAsync(scene, page.Locator("table").Last, 6000);
        });
    }

    private static async Task FunnelAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("fun-1", async () =>
        {
            await scene.PauseAsync(900);
            await OpenReportAsync(scene, "survey-funnel");
            await scene.SelectAsync(Field(scene, "ReportFilter_SurveyId"), Store);
            await ShowAsync(scene);
            await HoldAsync(scene, page.Locator("table").Last, 4500);
        });

        await scene.StepAsync("fun-2", async () =>
        {
            await ShowManyAsync(scene, 5000, page.Locator("table th").Filter(new() { HasTextRegex = new Regex("^\\s*Reached\\s*$") }).First, page.Locator("table th").Filter(new() { HasTextRegex = new Regex("^\\s*Share of starts\\s*$") }).First);
        });

        await scene.StepAsync("fun-3", async () =>
        {
            await ShowManyAsync(scene, 7000, page.Locator("table th").Filter(new() { HasTextRegex = new Regex("^\\s*Left here\\s*$") }).First, page.Locator("table th").Filter(new() { HasTextRegex = new Regex("^\\s*Median time\\s*$") }).First);
        });
    }

    private static async Task PublicAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser, Poll);
        var link = await PublicLinkAsync(browser, id);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/surveys/{id}/design");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("pub-1", async () =>
        {
            await scene.PauseAsync(900);
            var settings = page.Locator("text=Survey Settings").First;
            await settings.EvaluateAsync("e => e.scrollIntoView({ block: 'start' })");
            await scene.PauseAsync(900);
            await scene.ClickAsync(page.GetByRole(AriaRole.Tab, new() { Name = "Scoring", Exact = true }).First, pauseAfter: 900);
            var select = Field(scene, "SurveyDefinition_ResultsVisibility");
            await HoldAsync(scene, select.Locator("xpath=ancestor::*[.//label[@for='SurveyDefinition_ResultsVisibility']][1]"), 3500);
            await scene.SelectAsync(select, "Always");
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("pub-2", async () =>
        {
            await scene.NavigateAsync(new Uri(link).PathAndQuery);
            await scene.PauseAsync(1200);
            var see = page.GetByRole(AriaRole.Link, new() { Name = "See the results" }).First;
            await HoldAsync(scene, see, 2200);
            await SubmitAsync(scene, see);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.Locator("main, body").Last, 6000);
        });
    }

    private static async Task AnonymousAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser, Anonymous);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/Reports/view/survey-results?ReportFilter.SurveyId={id}");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("anon-1", async () =>
        {
            await scene.PauseAsync(1000);
            await HoldAsync(scene, page.GetByText("This survey is anonymous").First, 6500);
        });

        await scene.StepAsync("anon-2", async () =>
        {
            await scene.PauseAsync(7500);
        });
    }
}

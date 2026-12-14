using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Surveys: the responses report and export" video, one method per "clip" of storyboard.json. The site is
/// the Surveys site of batch 2-18 with the four quiz responses graded and the Survey Activity widget on the dashboard (both
/// off camera). Everything is recorded as admin. The chapter 07 is a slide.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-report", ReportAsync),
        ("04-export", ExportAsync),
        ("05-participation", ParticipationAsync),
        ("06-activity", ActivityAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private const string Store = "Store visit survey";
    private const string Quiz = "Product knowledge quiz";
    private const string Anonymous = "Customer satisfaction";

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id);

    private static Task ShowAsync(Scene scene) => SubmitSameAsync(scene, Btn(scene, "Show"));

    // A figure of the report: the card whose label is the text.
    private static ILocator Figure(Scene scene, string label) => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".text-uppercase", new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$", RegexOptions.IgnoreCase) }) }).Last;

    private static ILocator Header(Scene scene, string text) => scene.Page.Locator("table th").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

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

    // Picks the survey and clicks Show, so the other filters of the survey appear.
    private static async Task PickSurveyAsync(Scene scene, string survey)
    {
        await scene.SelectAsync(Field(scene, "ReportFilter_SurveyId"), survey);
        await ShowAsync(scene);
        await scene.PauseAsync(900);
    }

    private static async Task ReportAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("rep-1", async () =>
        {
            await scene.PauseAsync(900);
            await OpenReportAsync(scene, "survey-responses");
            await PickSurveyAsync(scene, Store);
            await HoldAsync(scene, page.Locator("table").Last, 3500);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            foreach (var name in new[] { "Number", "Status", "Respondent", "Version", "Started", "Completed", "Time taken", "Score", "Percent", "Passed" })
            {
                await scene.MoveToAsync(Header(scene, name));
                await scene.PauseAsync(450);
            }

            await scene.PauseAsync(900);
        });

        await scene.StepAsync("rep-3", async () =>
        {
            var wrap = page.Locator(".table-responsive").Last;
            await wrap.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
            await scene.PauseAsync(500);

            for (var i = 0; i < 6; i++)
            {
                await wrap.EvaluateAsync("e => e.scrollBy({ left: 220, behavior: 'smooth' })");
                await scene.PauseAsync(900);
            }

            await scene.PauseAsync(800);
        });

        await scene.StepAsync("rep-4", async () =>
        {
            var index = await page.EvaluateAsync<int>("() => [...document.querySelectorAll('table th')].findIndex(t => t.textContent.trim().startsWith('How likely')) + 1");
            var rows = page.Locator("table tbody tr");
            await ShowManyAsync(scene, 7000, Header(scene, "How likely are you to recommend us to a friend or colleague?"), rows.Nth(0).Locator($"td:nth-child({index})"), rows.Nth(3).Locator($"td:nth-child({index})"), rows.Nth(5).Locator($"td:nth-child({index})"));
        });

        await scene.StepAsync("rep-5", async () =>
        {
            var status = Field(scene, "ReportFilter_Status");
            await HoldAsync(scene, status, 1500);
            await scene.SelectAsync(status, "Every status");
            await ShowAsync(scene);
            await HoldAsync(scene, page.Locator("table").Last, 2800);
            await scene.SelectAsync(Field(scene, "ReportFilter_Status"), "Completed");
            await ShowAsync(scene);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("rep-6", async () =>
        {
            await HoldAsync(scene, Field(scene, "ReportFilter_Page"), 5500);
        });
    }

    private static async Task ExportAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser, Store);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/Reports/view/survey-responses?ReportFilter.SurveyId={id}");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("exp-1", async () =>
        {
            await scene.PauseAsync(900);
            await page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(600);

            foreach (var target in new[] { Field(scene, "ReportFilter_SurveyId"), Field(scene, "ReportFilter_Version"), Field(scene, "ReportFilter_CollectorId"), Field(scene, "ReportFilter_Status"), page.Locator("button[data-drp-toggle]").First })
            {
                await scene.MoveToAsync(target);
                await scene.HighlightAsync(target);
                await scene.PauseAsync(1400);
                await scene.ClearHighlightsAsync();
            }
        });

        await scene.StepAsync("exp-2", async () =>
        {
            var export = page.Locator("#report-export-menu-button");
            await scene.ClickAsync(export, pauseAfter: 900);
            var menu = page.Locator(".dropdown-menu.show").Last;
            await ShowManyAsync(scene, 3500, menu.Locator("button, a").Filter(new() { HasTextString = "Export CSV" }).First, menu.Locator("button, a").Filter(new() { HasTextString = "Export Excel" }).First);
            await scene.ClickAsync(menu.Locator("button, a").Filter(new() { HasTextString = "Export Excel" }).First, pauseAfter: 1500);
        });

        await scene.StepAsync("exp-3", async () =>
        {
            await scene.PauseAsync(600);
            await HoldAsync(scene, page.Locator("table").Last, 5500);
        });

        await scene.StepAsync("exp-4", async () =>
        {
            await scene.SelectAsync(Field(scene, "ReportFilter_SurveyId"), Anonymous);
            await ShowAsync(scene);
            await HoldAsync(scene, page.GetByText("This survey is anonymous").First, 5500);
        });
    }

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

    private static async Task ParticipationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("par-1", async () =>
        {
            await scene.PauseAsync(900);
            await OpenReportAsync(scene, "survey-participation");
            await PickSurveyAsync(scene, Quiz);
            await HoldAsync(scene, page.GetByText("Choose a user audience").First, 1800);
            await scene.SelectAsync(Field(scene, "ReportFilter_Version"), "All versions");
            await HoldAsync(scene, Field(scene, "ReportFilter_AudienceId"), 1200);
            await scene.SelectAsync(Field(scene, "ReportFilter_AudienceId"), "Store staff");
            await ShowAsync(scene);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("par-2", async () =>
        {
            await ShowManyAsync(scene, 7000, Figure(scene, "Members"), Figure(scene, "Completed"), Figure(scene, "Participation"));
        });

        await scene.StepAsync("par-3", async () =>
        {
            await HoldAsync(scene, page.Locator("table").Last, 8000);
        });

        await scene.StepAsync("par-4", async () =>
        {
            await scene.SelectAsync(Field(scene, "ReportFilter_SurveyId"), Anonymous);
            await ShowAsync(scene);
            await HoldAsync(scene, page.GetByText("does not record who responded").First, 5500);
        });
    }

    private static async Task ActivityAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("act-1", async () =>
        {
            await scene.PauseAsync(900);
            await OpenReportAsync(scene, "survey-activity");
            await scene.ClickAsync(page.Locator("button[data-drp-toggle]").First, pauseAfter: 700);
            await scene.ClickAsync(page.Locator(".dropdown-menu.show label").Filter(new() { HasTextRegex = new Regex("^\\s*Last 30 Days\\s*$") }).First, pauseAfter: 500);
            await page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene);
            await scene.PauseAsync(900);
            await ShowManyAsync(scene, 4500, Figure(scene, "Completed responses"), Figure(scene, "Waiting for a grader"));
            await HoldAsync(scene, page.Locator("table").Last, 4500);
        });

        await scene.StepAsync("act-2", async () =>
        {
            await scene.NavigateAsync("/Admin");
            await scene.PauseAsync(1500);
            await HoldAsync(scene, page.Locator(".card, .widget").Filter(new() { HasTextString = "Waiting for a grader" }).Last, 7000);
        });
    }
}

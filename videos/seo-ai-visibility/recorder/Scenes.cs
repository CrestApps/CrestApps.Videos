using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, on the Contoso site with eight audited pages: the Guide content type has the Search Optimization part
/// and the tomatoes guide has a focus keyphrase and two questions. Advanced SEO is switched off at the start (03-on turns it on).
/// </summary>
public static partial class Scenes
{
    private const string TomatoesId = "seoguidetomatoes000000001";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-on", OnAsync),
        ("04-scores", ScoresAsync),
        ("05-part", PartAsync),
        ("06-ai", AiAsync),
    ];

    private static async Task ScrollToAsync(ILocator target, string block = "center")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator Tab(Scene scene, string name)
        => scene.Page.Locator(".nav-tabs a.nav-link").Filter(new() { HasTextString = name }).First;

    private static ILocator Button(Scene scene, string name)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    // The check box row of a settings tab, with its hint.
    private static ILocator CheckRow(Scene scene, string label)
        => scene.Page.Locator("div.form-check").Filter(new() { HasTextString = label }).First;

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("fieldset").Filter(new() { Has = scene.Page.Locator("legend", new() { HasTextString = title }) }).First;

    // Clicks a button that sends a form; the wait for the server is cut from the clip.
    private static async Task SubmitAsync(Scene scene, ILocator button, int pauseAfter = 300)
    {
        var navigation = scene.Page.WaitForNavigationAsync(new() { Timeout = 120_000 });
        await scene.ClickAsync(button, pauseAfter: pauseAfter);
        await scene.OffCameraAsync(async () =>
        {
            await navigation;
            await scene.Page.WaitForLoadStateAsync(LoadState.Load);
        });
    }

    private static async Task OnAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(120_000);

        await scene.OpenAsync("/Admin/Features");
        await scene.StartCaptureAsync();

        await scene.StepAsync("on-1", async () =>
        {
            await scene.PauseAsync(500);
            var search = scene.Page.Locator("#search-box");
            await scene.ClickAsync(search, pauseAfter: 200);
            await scene.TypeAsync(search, "Advanced SEO", delay: 45);
            await scene.PauseAsync(900);
            var toggle = scene.Page.Locator("#feature-toggle-CrestApps_OrchardCore_Seo");
            var row = scene.Page.Locator("li, div.list-group-item").Filter(new() { Has = toggle }).Last;
            await scene.HighlightAsync(row);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("label[for='feature-toggle-CrestApps_OrchardCore_Seo']").Or(toggle).First, pauseAfter: 700);
            await scene.ClickAsync(Button(scene, "Apply"), pauseAfter: 1800);
            await SubmitAsync(scene, Button(scene, "Apply and restart"), pauseAfter: 200);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("on-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.NavigateAsync("/Admin/Settings/advanced-seo");
                await scene.Page.WaitForSelectorAsync(".nav-tabs");
            });
            await scene.PauseAsync(500);
            foreach (var tab in new[] { "Structured data", "llms.txt", "Audits", "IndexNow" })
            {
                await scene.HighlightAsync(Tab(scene, tab));
                await scene.PauseAsync(1700);
                await scene.ClearHighlightsAsync();
            }

            await scene.HighlightAsync(Menu(scene, "/Admin/Settings/robotsSettings"));
            await scene.PauseAsync(2300);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Tab(scene, "Structured data"), pauseAfter: 300);
        });

        await scene.StepAsync("on-3", async () =>
        {
            await ShowAsync(scene, CheckRow(scene, "Add structured data to pages"), null, 1700);
            await scene.ClickAsync(Tab(scene, "Audits"), pauseAfter: 400);
            await ShowAsync(scene, CheckRow(scene, "Audit pages after they are published"), null, 1700);
            await scene.ClickAsync(Tab(scene, "llms.txt"), pauseAfter: 400);
            await ShowAsync(scene, CheckRow(scene, "Serve /llms.txt"), null, 2200);
        });
    }

    private static async Task ScoresAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(120_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sc-1", async () =>
        {
            await scene.PauseAsync(400);
            await scene.NavigateAsync("/Admin/seo");
            await scene.PauseAsync(1000);
            var heads = scene.Page.Locator("main .card, .ta-content .card").Filter(new() { HasTextString = "optimization:" });
            await scene.HighlightAsync(heads.First);
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(heads.Last);
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.ScrollAsync(0, 380);
            await scene.PauseAsync(1200);
            var top = scene.Page.Locator(".card").Filter(new() { HasTextString = "Top issues" }).Last;
            await scene.HighlightAsync(top);
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("sc-2", async () =>
        {
            await scene.NavigateAsync("/Admin/seo/pages");
            await scene.PauseAsync(1200);
            var row = scene.Page.Locator("li, tr").Filter(new() { HasTextString = "Watering tomatoes" }).Last;
            var report = row.GetByRole(AriaRole.Link, new() { Name = "Report" }).First;
            await scene.ClickAndWaitForNavigationAsync(report);
            await scene.PauseAsync(1200);
            await scene.ScrollAsync(0, 420);
            await scene.PauseAsync(1700);
            await scene.ScrollAsync(0, 420);
            await scene.PauseAsync(2500);
        });
    }

    private static async Task PartAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(120_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pt-1", async () =>
        {
            await scene.PauseAsync(300);
            await scene.NavigateAsync($"/Admin/Contents/ContentItems/{TomatoesId}/Edit");
            await scene.ClickAsync(scene.Page.Locator("a[href^='#tab-s-e-o']").First, pauseAfter: 700);
            var panel = scene.Page.Locator("div.border.rounded").Filter(new() { HasTextString = "SEO score" }).First;
            await scene.HighlightAsync(panel);
            await scene.PauseAsync(2800);
            await scene.ClearHighlightsAsync();
            await ScrollToAsync(scene.Page.GetByLabel("Focus keyphrase"));
            await scene.HighlightAsync(Field(scene, "Focus keyphrase"));
            await scene.PauseAsync(1700);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Field(scene, "Questions this page answers"));
            await scene.PauseAsync(1900);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("pt-2", async () =>
        {
            await ShowAsync(scene, CheckRow(scene, "Cornerstone page"), null, 1700);
            await ShowAsync(scene, CheckRow(scene, "Do not offer this page to AI agents"), null, 1700);
            await ShowAsync(scene, CheckRow(scene, "Do not audit this page"), null, 1700);
        });
    }

    private static async Task AiAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(120_000);

        await scene.OpenAsync("/Admin/Settings/advanced-seo");
        await scene.Page.WaitForSelectorAsync(".nav-tabs");
        await scene.Page.Locator("a[href='#tab-llms-txt']").ClickAsync();
        await scene.StartCaptureAsync();

        await scene.StepAsync("ai-1", async () =>
        {
            await scene.PauseAsync(500);
            await scene.ClickAsync(CheckRow(scene, "Serve /llms.txt").Locator("input").First, pauseAfter: 900);
            var types = Field(scene, "Content types");
            await ScrollToAsync(types);
            await scene.PauseAsync(500);
            await scene.ClickAsync(types.Locator("button.dropdown-toggle").First, pauseAfter: 800);
            var guide = scene.Page.Locator(".dropdown-menu.show a.dropdown-item").Filter(new() { HasTextString = "Guide" }).First;
            await scene.ClickAsync(guide, pauseAfter: 700);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await SubmitAsync(scene, Button(scene, "Save"), pauseAfter: 200);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("ai-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                var tab = Tab(scene, "llms.txt");
                if (!await scene.Page.Locator("#tab-llms-txt.active, #tab-llms-txt.show").First.IsVisibleAsync())
                {
                    await tab.ClickAsync();
                }
            });

            await ScrollToAsync(Card(scene, "Preview"));
            await scene.HighlightAsync(Card(scene, "Preview"));
            await scene.PauseAsync(3500);
            await scene.ClearHighlightsAsync();
            await scene.ScrollAsync(0, -4000);
            await scene.PauseAsync(500);
            await ShowAsync(scene, CheckRow(scene, "Serve Markdown versions of pages"), null, 2200);
        });

        await scene.StepAsync("ai-3", async () =>
        {
            await scene.ScrollAsync(0, -4000);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Settings/robotsSettings"));
            await scene.PauseAsync(700);
            var crawlers = Card(scene, "AI crawlers");
            await ScrollToAsync(crawlers, "start");
            await scene.PauseAsync(900);
            await PickAsync(scene, Field(scene, "Preset").Locator("select").First, "Allow AI search, block training", 900);
            await SubmitAsync(scene, Button(scene, "Save"), pauseAfter: 200);

            await ScrollToAsync(Card(scene, "Preview"));
            await scene.HighlightAsync(Card(scene, "Preview"));
            await scene.PauseAsync(3500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("ai-4", async () =>
        {
            await scene.ScrollAsync(0, -4000);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Settings/advanced-seo"));
            await scene.PauseAsync(500);
            await scene.ClickAsync(Tab(scene, "IndexNow"), pauseAfter: 900);
            await scene.HighlightAsync(scene.Page.Locator(".alert-info").First);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, CheckRow(scene, "Send changed pages to IndexNow"), null, 2000);
        });
    }
}

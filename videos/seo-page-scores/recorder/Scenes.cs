using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the SEO Page Scores video, one method per "clip" of storyboard.json. The site is seeded outside the
/// capture (see README.md).
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5505";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-overview", OverviewAsync),
        ("04-pages", PagesAsync),
        ("05-report", ReportAsync),
        ("06-editor", EditorAsync),
        ("07-fix", FixAsync),
    ];

    public static async Task RecordAsync(IBrowser browser, string outputRoot, IReadOnlyDictionary<string, double> durations, string[] names)
    {
        var selected = names is ["all"] ? s_clips : s_clips.Where(clip => names.Contains(clip.Name)).ToArray();

        foreach (var (name, record) in selected)
        {
            Console.WriteLine($"Recording {name}");
            await record(browser, Path.Combine(outputRoot, name), durations);
        }
    }

    private static Task<Scene> NewSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath, Path.GetDirectoryName(directory), durations);

    // The first clip starts signed out: a state path that does not exist gives a context with no session.
    private static Task<Scene> NewSignedOutSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath + ".none", Path.GetDirectoryName(directory), durations);

    // ----- Helpers -----

    // Visits pages before the capture starts, so their first (slow) load is not in the video.
    private static async Task WarmAsync(Scene scene, params string[] paths)
    {
        foreach (var path in paths)
        {
            await scene.OpenAsync(path);
        }
    }

    // Clicks a link or button that loads a page; the wait for the next page is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000, WaitUntil = WaitUntilState.DOMContentLoaded }), 200);
        await scene.PauseAsync(500);
    }

    private static ILocator Nav(Scene scene) => scene.Page.Locator("#left-nav");

    private static ILocator Exactly(ILocator scope, string selector, string text) => scope.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    // A menu link, found by the end of its address, so that two items with one name (Templates, Profiles) stay apart.
    private static ILocator Link(Scene scene, string hrefEnd) => Nav(scene).Locator($"a[href$='{hrefEnd}']").First;

    // Opens the groups of the admin menu, outermost first, unless they are open already.
    private static async Task OpenAsync(Scene scene, params string[] groups)
    {
        foreach (var group in groups)
        {
            var button = Exactly(Nav(scene), "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 350);
            }
        }
    }

    // Opens the groups off camera, for a clip that starts with part of the menu open.
    private static async Task OpenQuietlyAsync(Scene scene, params string[] groups)
    {
        foreach (var group in groups)
        {
            var button = Exactly(Nav(scene), "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await button.ClickAsync();
                await scene.PauseAsync(400);
            }
        }

        await scene.Page.Mouse.MoveAsync(900, 500);
    }

    // Highlights a menu item for a moment and clears it.
    private static async Task PointAsync(Scene scene, ILocator target, int ms = 1100)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(target);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    private static async Task PointAtAsync(Scene scene, int ms, params string[] hrefEnds)
    {
        foreach (var hrefEnd in hrefEnds)
        {
            await PointAsync(scene, Link(scene, hrefEnd), ms);
        }
    }

    private static ILocator UserMenu(Scene scene) => scene.Page.Locator("#navbarDropdown");

    private static ILocator Modal(Scene scene) => scene.Page.Locator(".modal.show");

    // ----- Helpers of this video -----

    private const string OverviewHref = "/Admin/seo";
    private const string PagesHref = "/Admin/seo/pages";
    private const string WateringId = "seoguidewatering000000001";
    private const string ReportHref = "/Admin/seo/pages/" + WateringId;
    private const string EditHref = "/Admin/Contents/ContentItems/" + WateringId + "/Edit?returnUrl=%2FAdmin%2Fseo%2Fpages%2F" + WateringId;

    private static async Task HoldAsync(Scene scene, ILocator target, int ms = 1500)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(target);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    private static async Task GoAsync(Scene scene, ILocator link)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(link, pauseAfter: 50);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000, WaitUntil = WaitUntilState.DOMContentLoaded }), 150);
        await scene.PauseAsync(250);
    }

    // A form that posts and redirects (or reloads the same address): the wait is cut out of the video.
    private static async Task PostAsync(Scene scene, ILocator button, int ms = 500)
    {
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 250);
        await scene.PauseAsync(ms);
    }

    // A headless browser draws no open drop-down list, so the list is shown as a list box (a larger size).
    private static Task ShowListAsync(ILocator select, int size) => select.EvaluateAsync($"e => {{ e.size = {size}; }}");

    private static Task HideListAsync(ILocator select) => select.EvaluateAsync("e => { e.removeAttribute('size'); }");

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(text).Locator("visible=true").First;

    private static ILocator Btn(Scene scene, string text) => scene.Page.Locator("main button, main a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    // The card of the overview or report whose header says so.
    private static ILocator CardOf(Scene scene, string header) => scene.Page.Locator("main .card").Filter(new() { Has = scene.Page.Locator(".card-header").Filter(new() { HasTextString = header }) }).First;

    // One check of the report, by its title.
    private static ILocator CheckOf(Scene scene, string title) => scene.Page.Locator("main li.list-group-item").Filter(new() { Has = scene.Page.Locator("strong").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }) }).First;

    private static ILocator ActionBar(Scene scene) => scene.Page.Locator(".action-bar").First;

    private static ILocator FirstRow(Scene scene) => scene.Page.Locator("main li.list-group-item:not(:has(.admin-list-toolbar-strip))").First;

    private static ILocator RowOf(Scene scene, string title) => scene.Page.Locator("main li.list-group-item").Filter(new() { HasTextString = title }).First;

    private static ILocator ScoreCards(Scene scene) => scene.Page.Locator("main .row-cols-md-3, main .row-cols-md-5").First;

    private static async Task OpenSeoMenuAsync(Scene scene)
    {
        await OpenAsync(scene, "Content", "SEO");
    }

    private static async Task OverviewAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, OverviewHref, PagesHref);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ov-1", async () =>
        {
            await OpenSeoMenuAsync(scene);
            await GoAsync(scene, Link(scene, OverviewHref));
            await scene.Page.Mouse.MoveAsync(900, 520);
            await HoldAsync(scene, scene.Page.Locator(".action-bar .text-body-secondary").First, 1700);
            await HoldAsync(scene, scene.Page.Locator("main p.hint").First, 3200);
        });

        await scene.StepAsync("ov-2", async () =>
        {
            var cards = scene.Page.Locator("main .row-cols-xl-5 .card");
            for (var i = 0; i < 5; i++)
            {
                await HoldAsync(scene, cards.Nth(i), 900);
            }
        });

        await scene.StepAsync("ov-3", async () =>
        {
            var grades = CardOf(scene, "Pages by SEO grade");
            await HoldAsync(scene, grades.Locator(".card-header"), 1200);
            await HoldAsync(scene, grades.Locator("ul"), 2800);
            var issues = CardOf(scene, "Top issues");
            await HoldAsync(scene, issues.Locator(".card-header"), 1200);
            await HoldAsync(scene, issues.Locator("li").First, 1800);
            await HoldAsync(scene, issues.Locator("li").Filter(new() { HasTextString = "Critical" }).First, 3000);
        });

        await scene.StepAsync("ov-4", async () =>
        {
            await HoldAsync(scene, Btn(scene, "Audit all pages"), 600);
            await PostAsync(scene, Btn(scene, "Audit all pages"), 600);
            await scene.Page.Mouse.MoveAsync(900, 520);
            await HoldAsync(scene, scene.Page.GetByText("pages will be audited again").First, 2400);
            await HoldAsync(scene, scene.Page.Locator(".action-bar .badge").First, 2400);
        });
    }

    private static async Task PagesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, PagesHref, OverviewHref);
        await scene.OpenAsync(OverviewHref);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pg-1", async () =>
        {
            await GoAsync(scene, Btn(scene, "All pages"));
            await scene.Page.Mouse.MoveAsync(900, 520);
            var row = FirstRow(scene);
            await HoldAsync(scene, row.Locator("a").First, 1500);
            await HoldAsync(scene, row.Locator(".badge").First, 1500);
            await HoldAsync(scene, row.Locator(".metadata .badge").First, 1400);
            await HoldAsync(scene, row.Locator(".metadata .badge").Nth(1), 1400);
            await HoldAsync(scene, row.Locator(".admin-list-secondary").First, 2600);
            await HoldAsync(scene, row.GetByRole(AriaRole.Link, new() { Name = "Report" }).First, 1500);
            await scene.Page.Mouse.MoveAsync(900, 520);
        });

        await scene.StepAsync("pg-2", async () =>
        {
            var row = RowOf(scene, "Holiday opening hours");
            await HoldAsync(scene, row.Locator("a").First, 1200);
            await HoldAsync(scene, row, 3800);
            await HoldAsync(scene, row.Locator(".admin-list-secondary .text-danger").First, 3200);
        });

        await scene.StepAsync("pg-3", async () =>
        {
            var search = scene.Page.Locator("#search-box");
            await scene.ClickAsync(search, pauseAfter: 100);
            await scene.TypeAsync(search, "tomatoes", 40);
            await search.PressAsync("Enter");
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 200);
            await scene.PauseAsync(600);
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(scene.BaseUrl + PagesHref, new() { WaitUntil = WaitUntilState.NetworkIdle }), 200);
            await scene.PauseAsync(300);
            var type = scene.Page.Locator("select[name='type']");
            await scene.SelectAsync(type, "Guide", 300);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 200);
            await scene.PauseAsync(450);
            var grade = scene.Page.Locator("select[name='grade']");
            await ShowListAsync(grade, 6);
            await HoldAsync(scene, grade, 900);
            await HideListAsync(grade);
        });

        await scene.StepAsync("pg-4", async () =>
        {
            await GoAsync(scene, Btn(scene, "Overview"));
            var issue = CardOf(scene, "Top issues").Locator("a").Nth(1);
            await HoldAsync(scene, issue, 500);
            await GoAsync(scene, issue);
            await HoldAsync(scene, scene.Page.Locator(".alert-info").First, 1200);
            await GoAsync(scene, Btn(scene, "Show all pages"));
            await scene.PauseAsync(600);
        });
    }

    private static async Task ReportAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, ReportHref, PagesHref);
        await scene.OpenAsync(PagesHref);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await GoAsync(scene, RowOf(scene, "Watering tomatoes").GetByRole(AriaRole.Link, new() { Name = "Report" }).First);
            await scene.Page.Mouse.MoveAsync(900, 520);
            var bar = ActionBar(scene);
            await HoldAsync(scene, bar.Locator("a[target='_blank']").First, 1500);
            await HoldAsync(scene, bar.Locator(".text-body-secondary").First, 1200);
            await HoldAsync(scene, Btn(scene, "Edit content"), 1000);
            await HoldAsync(scene, Btn(scene, "Audit now"), 1000);
            await HoldAsync(scene, scene.Page.Locator("main .row-cols-md-5").First, 4200);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await HoldAsync(scene, scene.Page.Locator("main p.small").First, 3000);
            foreach (var group in new[] { "Crawling and indexing", "Content", "Structured data", "Answers", "Generative engines", "AI access" })
            {
                await scene.Page.Locator(".card-header").Filter(new() { HasTextString = group }).First.ScrollIntoViewIfNeededAsync();
                await HoldAsync(scene, scene.Page.Locator(".card-header").Filter(new() { HasTextString = group }).First, 1000);
            }

            await CardOf(scene, "Content").Locator(".card-header").ScrollIntoViewIfNeededAsync();
        });

        await scene.StepAsync("rep-3", async () =>
        {
            var card = CardOf(scene, "Content");
            await card.ScrollIntoViewIfNeededAsync();
            await HoldAsync(scene, card.Locator("li i.text-danger").First, 1500);
            await HoldAsync(scene, card.Locator("li i.text-warning").First, 1500);
            await HoldAsync(scene, card.Locator("li i.text-success").First, 1500);
            var check = CheckOf(scene, "The title is clear and of the right length");
            await HoldAsync(scene, check.Locator(".badge").First, 1800);
            await HoldAsync(scene, check.Locator(".badge").Nth(1), 1800);
        });

        await scene.StepAsync("rep-4", async () =>
        {
            var meta = CheckOf(scene, "The page has a meta description");
            await HoldAsync(scene, meta, 3400);
            var answers = CheckOf(scene, "Answers come first and are short");
            await HoldAsync(scene, answers, 5600);
        });

        await scene.StepAsync("rep-5", async () =>
        {
            var answers = CheckOf(scene, "Answers come first and are short");
            await HoldAsync(scene, answers.Locator("a[target='_blank']").First, 3600);
            var secure = CheckOf(scene, "The page is secure");
            await HoldAsync(scene, secure, 3500);
        });
    }

    private static async Task EditorAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, EditHref, ReportHref);
        await scene.OpenAsync(ReportHref);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ed-1", async () =>
        {
            await scene.Page.Mouse.MoveAsync(900, 520);
            await scene.PauseAsync(500);
            await GoAsync(scene, Btn(scene, "Edit content"));
            await scene.ClickAsync(scene.Page.Locator("a[href^='#tab-s-e-o']").First, pauseAfter: 500);
            var panel = scene.Page.Locator("main .border.rounded").Filter(new() { HasTextString = "SEO score" }).First;
            await HoldAsync(scene, panel, 1800);
            await HoldAsync(scene, panel.Locator(".badge").First, 1500);
            await HoldAsync(scene, panel.Locator(".badge").Nth(1), 1300);
            await HoldAsync(scene, panel.Locator("a").Last, 1500);
        });

        await scene.StepAsync("ed-2", async () =>
        {
            var panel = scene.Page.Locator("main .border.rounded").Filter(new() { HasTextString = "SEO score" }).First;
            await HoldAsync(scene, panel.Locator(".text-body-secondary").First, 2200);
            var meta = scene.Page.Locator("#SeoMetaPart_MetaDescription");
            await HoldAsync(scene, scene.Page.Locator("#SeoMetaPart_PageTitle"), 900);
            await HoldAsync(scene, meta, 2400);
        });
    }

    private static async Task FixAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, ReportHref);
        await scene.OpenAsync(EditHref);
        await scene.Page.Locator("a[href^='#tab-s-e-o']").First.ClickAsync();
        await scene.Page.Mouse.MoveAsync(900, 520);
        await scene.StartCaptureAsync();

        await scene.StepAsync("fix-1", async () =>
        {
            var meta = scene.Page.Locator("#SeoMetaPart_MetaDescription");
            await scene.ClickAsync(meta, pauseAfter: 200);
            await scene.TypeAsync(meta, "How often to water tomatoes in pots and beds, how much water they need, and how to keep their fruit from splitting.", 22);
            await HoldAsync(scene, meta, 1500);
        });

        await scene.StepAsync("fix-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("a[href^='#tab-content']").First, pauseAfter: 500);
            var body = scene.Page.Locator("#MarkdownBodyPart_Markdown");
            await body.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(body, pauseAfter: 200);
            await scene.Page.Keyboard.PressAsync("Control+End");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.Keyboard.TypeAsync("## How often should you water tomatoes?", new() { Delay = 22 });
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.Keyboard.TypeAsync("Water tomatoes deeply two or three times a week in beds, and every day in pots in hot weather. Give each plant about 10 litres a week, at the base and in the morning, so the leaves stay dry.", new() { Delay = 8 });
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("fix-3", async () =>
        {
            var body = scene.Page.Locator("#MarkdownBodyPart_Markdown");
            await scene.Page.Keyboard.PressAsync("Control+End");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.Keyboard.TypeAsync("- Water when the top 2 cm of soil feels dry.", new() { Delay = 18 });
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.Keyboard.TypeAsync("- Read [how to grow tomatoes in containers](/guides/how-to-grow-tomatoes-in-containers).", new() { Delay = 12 });
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("fix-4", async () =>
        {
            await PostAsync(scene, scene.Page.Locator("button.publish, button[name='submit.Publish']").First, 1200);
            await HoldAsync(scene, scene.Page.Locator("main .row-cols-md-5").First, 1200);
            await PostAsync(scene, Btn(scene, "Audit now"), 800);
        });

        await scene.StepAsync("fix-5", async () =>
        {
            await scene.Page.Mouse.MoveAsync(900, 520);
            await HoldAsync(scene, scene.Page.Locator(".alert-success, .notification-message, .toast").First, 1500);
            await HoldAsync(scene, scene.Page.Locator("main .row-cols-md-5").First, 2000);
            var answers = CardOf(scene, "Answers");
            await HoldAsync(scene, CheckOf(scene, "Subheadings ask the readers' questions"), 1100);
            await HoldAsync(scene, CheckOf(scene, "Answers come first and are short"), 1100);
            await HoldAsync(scene, CheckOf(scene, "Steps and comparisons use lists and tables"), 1100);
        });

        await scene.StepAsync("fix-6", async () =>
        {
            var last = scene.Page.Locator("main .card").Last;
            await last.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1200);
            await scene.ScrollAsync(0, 400, 6);
            await scene.PauseAsync(800);
        });
    }
}

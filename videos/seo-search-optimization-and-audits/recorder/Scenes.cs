using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Search Optimization and SEO audits" video, one method per "clip" of storyboard.json.
/// They run in order on one site: 04 needs the part added by 03, and 05 the values typed in 04.
/// </summary>
public static partial class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private const string CompostId = "seoguidecompost000000001";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-part", PartAsync),
        ("04-fill", FillAsync),
        ("05-checks", ChecksAsync),
        ("06-breadcrumbs", BreadcrumbsAsync),
        ("07-settings", SettingsAsync),
        ("08-task", TaskAsync),
        ("09-roles", RolesAsync),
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

    private static Regex Exact(string text) => new($@"^\s*{Regex.Escape(text)}\s*$");

    // Clicks the entries of the admin menu in order (the sections open, the last one is a page).
    private static async Task MenuAsync(Scene scene, params string[] path)
    {
        for (var i = 0; i < path.Length; i++)
        {
            var item = scene.Page.Locator("ul.menu-admin button, ul.menu-admin a").Filter(new() { HasTextRegex = Exact(path[i]) }).Filter(new() { Visible = true }).Last;

            if (i == path.Length - 1)
            {
                await scene.ClickAndWaitForNavigationAsync(item);
            }
            else
            {
                await scene.ClickAsync(item, pauseAfter: 700);
            }
        }
    }

    // The whole row of a field: the label, the control and its hint.
    private static ILocator Field(Scene scene, string id)
        => scene.Page.Locator("#" + id).Locator("xpath=ancestor::*[contains(@class,'ocat-wrapper') or contains(@class,'form-check') or contains(@class,'mb-3')][1]");

    private static ILocator Check(Scene scene, string title)
        => scene.Page.Locator("li.list-group-item").Filter(new() { Has = scene.Page.Locator("strong", new() { HasTextRegex = Exact(title) }) }).First;

    private static async Task ShowAsync(Scene scene, ILocator target, int milliseconds = 1800, int padding = 6)
    {
        await scene.HighlightAsync(target, padding: padding);
        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    private static async Task PartAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("part-1", async () =>
        {
            await scene.PauseAsync(900);
            await MenuAsync(scene, "Design", "Content definition", "Content types");
            await scene.PauseAsync(600);
            var edit = scene.Page.Locator("a[href$='/Admin/ContentTypes/Edit/Guide']").Filter(new() { HasTextRegex = Exact("Edit") }).First;
            await scene.ClickAndWaitForNavigationAsync(edit);
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextRegex = Exact("Add parts") }).First);
            await scene.PauseAsync(600);

            var row = scene.Page.Locator("li, .list-group-item, tr, .form-check").Filter(new() { HasTextString = "Search Optimization" }).Last;
            await scene.HighlightAsync(row, padding: 4);
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(row.Locator("input[type=checkbox]").First, pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Add selected parts") }).First);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("part-2", async () =>
        {
            var part = scene.Page.Locator("text=Search Optimization").First;
            await part.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, part.Locator("xpath=ancestor::*[contains(@class,'list-group-item') or contains(@class,'card') or self::li or self::tr][1]"), 3500, 4);
        });
    }

    private static async Task FillAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Contents/ContentItems");
        await scene.StartCaptureAsync();

        await scene.StepAsync("fill-1", async () =>
        {
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"a[href*='{CompostId}/Edit']").Filter(new() { Visible = true }).First);
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.Locator("a.nav-link").Filter(new() { HasTextRegex = Exact("SEO") }).First, pauseAfter: 1000);
            await ShowAsync(scene, scene.Page.GetByText("Open the report").First.Locator("xpath=ancestor::*[contains(@class,'card') or contains(@class,'mb-3')][1]"), 2200);
            await scene.Page.Locator("#SeoMetaPart_MetaDescription").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await scene.ScrollAsync(0, 500);
            await ShowAsync(scene, Field(scene, "SearchOptimizationPart_FocusKeyphrase"), 1800);
        });

        await scene.StepAsync("fill-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#SearchOptimizationPart_FocusKeyphrase"), "compost bin", delay: 70);
            await scene.PauseAsync(900);
            await scene.HighlightAsync(Field(scene, "SearchOptimizationPart_FocusKeyphrase"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            var related = scene.Page.Locator("#SearchOptimizationPart_RelatedKeyphrases");
            await scene.TypeAsync(related, "compost heap", delay: 60);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.PauseAsync(250);
            await related.PressSequentiallyAsync("composter", new() { Delay = 60 });
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("fill-3", async () =>
        {
            var questions = scene.Page.Locator("#SearchOptimizationPart_TargetQuestions");
            await scene.TypeAsync(questions, "What can go in a compost bin?", delay: 45);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.PauseAsync(250);
            await questions.PressSequentiallyAsync("How long does compost take?", new() { Delay = 45 });
            await scene.PauseAsync(900);
            await ShowAsync(scene, Field(scene, "SearchOptimizationPart_TargetQuestions"), 1500);
        });

        await scene.StepAsync("fill-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#SearchOptimizationPart_Cornerstone"), pauseAfter: 900);
            await ShowAsync(scene, Field(scene, "SearchOptimizationPart_Cornerstone"), 2200);
            await ShowAsync(scene, Field(scene, "SearchOptimizationPart_ExcludeFromAI"), 3000);
        });

        await scene.StepAsync("fill-5", async () =>
        {
            await ShowAsync(scene, Field(scene, "SearchOptimizationPart_ExcludeFromAudits"), 2600);
            var publish = scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Publish") }).First;
            await scene.ClickAndWaitForNavigationAsync(publish);
            await scene.PauseAsync(1200);
        });
    }

    private static async Task ChecksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("chk-1", async () =>
        {
            await scene.PauseAsync(700);
            await MenuAsync(scene, "Content", "SEO", "Pages");
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"a[href$='/Admin/seo/pages/{CompostId}']").First);
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button, a.btn").Filter(new() { HasTextRegex = Exact("Audit now") }).First);
            await scene.PauseAsync(1500);
            var placement = Check(scene, "The focus keyphrase is in the right places");
            await placement.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, placement, 3800);
        });

        await scene.StepAsync("chk-2", async () =>
        {
            await ShowAsync(scene, Check(scene, "The title is clear and of the right length"), 2800);
            await ShowAsync(scene, Check(scene, "The page has a meta description"), 2200);
            await ShowAsync(scene, Check(scene, "The focus keyphrase is not overused"), 2200);
        });

        await scene.StepAsync("chk-3", async () =>
        {
            var heading = Check(scene, "Subheadings ask the readers' questions");
            await heading.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, heading, 3500);
        });

        await scene.StepAsync("chk-4", async () =>
        {
            var length = Check(scene, "The page has enough text");
            await length.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, length, 3500);
        });
    }

    private static async Task BreadcrumbsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/seo/pages/{CompostId}");
        await scene.StartCaptureAsync();

        await scene.StepAsync("bc-1", async () =>
        {
            await scene.PauseAsync(700);
            var crumbs = Check(scene, "The page has breadcrumbs");
            await crumbs.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, crumbs, 2600);
            await ShowAsync(scene, crumbs.Locator("a").Filter(new() { HasTextString = "Breadcrumb structured data" }).First, 1800, 3);
        });

        await scene.StepAsync("bc-2", async () =>
        {
            await scene.ScrollAsync(0, -4000, steps: 20);
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator("a[href$='/guides/composting-at-home'], a:has-text('/guides/composting-at-home')").First, 1800, 4);
            await MenuAsync(scene, "Settings", "Search", "Search engine optimization", "Advanced SEO");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Field(scene, "ISite_StructuredDataSettings_IncludeBreadcrumbs"), 4500);
        });
    }

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Settings/advanced-seo");
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("a.nav-link").Filter(new() { HasTextRegex = Exact("Audits") }).First, pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator("text=The audit opens each published page").First, 2400);
            await ShowAsync(scene, Field(scene, "ISite_SeoAuditSettings_AuditOnPublish"), 2400);
        });

        await scene.StepAsync("set-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "ISite_SeoAuditSettings_ReauditDays"), 3200);
            await ShowAsync(scene, Field(scene, "ISite_SeoAuditSettings_PagesPerRun"), 3200);
        });

        await scene.StepAsync("set-3", async () =>
        {
            var types = Field(scene, "ISite_SeoAuditSettings_ContentTypes");
            await types.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.ClickAsync(types.Locator("button.dropdown-toggle").First, pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await ShowAsync(scene, types, 2800);
        });

        await scene.StepAsync("set-4", async () =>
        {
            var quotes = scene.Page.Locator("label[for='EnabledChecks-generative-quotations']").First;
            await quotes.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.Locator("#EnabledChecks-generative-quotations"), pauseAfter: 900);
            await ShowAsync(scene, quotes, 2200);
            await ShowAsync(scene, scene.Page.Locator("text=A check turned off does not count").First, 2800);
        });

        await scene.StepAsync("set-5", async () =>
        {
            await ShowAsync(scene, Field(scene, "ISite_SeoAuditSettings_MinimumWords"), 1500);
            await ShowAsync(scene, Field(scene, "ISite_SeoAuditSettings_MinimumCornerstoneWords"), 1500);
            await ShowAsync(scene, Field(scene, "ISite_SeoAuditSettings_MaximumSectionWords"), 1500);
            await ShowAsync(scene, Field(scene, "ISite_SeoAuditSettings_MinimumReadingEase"), 2000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Save") }).First);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task TaskAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("task-1", async () =>
        {
            await scene.PauseAsync(800);
            await MenuAsync(scene, "Tools", "Background tasks");
            await scene.PauseAsync(800);
            var row = TaskRow(scene);
            await ShowAsync(scene, row, 4800, 4);
        });

        await scene.StepAsync("task-2", async () =>
        {
            var row = TaskRow(scene);
            await scene.ClickAsync(row.GetByText("Actions").First, pauseAfter: 900);
            await scene.HighlightAsync(scene.Page.Locator(".dropdown-menu.show").First, padding: 4);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = Exact("Run now") }).First, pauseAfter: 1500);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, TaskRow(scene), 1500, 4);
            await ShowAsync(scene, TaskRow(scene).Locator("a, button").Filter(new() { HasTextRegex = Exact("Disable") }).First, 3500, 4);
        });
    }

    private static ILocator TaskRow(Scene scene)
        => scene.Page.Locator("li.list-group-item, .list-group-item, tr").Filter(new() { HasTextString = "SEO page audits" }).Last;

    private static async Task RolesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await scene.PauseAsync(800);
            await MenuAsync(scene, "Access control", "Roles");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.edit[href$='/Admin/Roles/Edit/Editor']").First);
            await scene.PauseAsync(800);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "SEO", delay: 90);
            await scene.PauseAsync(900);
            await ShowAsync(scene, PermissionRow(scene, "View the SEO scores and reports of pages"), 3200, 4);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await ShowAsync(scene, PermissionRow(scene, "Audit pages for SEO on demand"), 3200, 4);
            await ShowAsync(scene, PermissionRow(scene, "Manage the advanced SEO settings"), 3800, 4);
            await scene.PauseAsync(600);
        });
    }

    private static ILocator PermissionRow(Scene scene, string name)
        => scene.Page.Locator("tr").Filter(new() { Has = scene.Page.GetByText(name, new() { Exact = true }) }).First;
}

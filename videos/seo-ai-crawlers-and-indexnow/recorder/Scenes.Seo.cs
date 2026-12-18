using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string SettingsPath = "/Admin/Settings/advanced-seo";

    private static ILocator SettingsTab(Scene scene, string href)
        => scene.Page.Locator($"a.nav-link[href='#{href}']").First;

    private static ILocator Crawlers(Scene scene, string id)
        => scene.Page.Locator("#ISite_AICrawlerSettings_" + id);

    // Opens the settings page on a tab, before the capture starts.
    private static async Task OpenTabAsync(Scene scene, string href)
    {
        await scene.OpenAsync(SettingsPath);
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await SettingsTab(scene, href).ClickAsync();
        await scene.PauseAsync(700);
    }

    // After a save the page can reopen on the first tab: that click is not part of the story.
    private static async Task EnsureTabAsync(Scene scene, string href)
    {
        var tab = SettingsTab(scene, href);
        if (!(await tab.GetAttributeAsync("class") ?? string.Empty).Contains("active"))
        {
            await scene.OffCameraAsync(async () => await tab.ClickAsync(), 200);
            await scene.PauseAsync(500);
        }
    }

    private static ILocator SaveButton(Scene scene)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).Last;

    private static async Task SaveAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        await scene.PauseAsync(900);
    }

    // The AI crawler cards are on Orchard Core's Robots page, below its own Rules card.
    private const string RobotsPath = "/Admin/Settings/robotsSettings";

    private static ILocator Card(Scene scene, string name)
        => scene.Page.Locator(".ocat-card-" + name).First;

    private static ILocator RobotsPreview(Scene scene)
        => Card(scene, "preview").Locator("pre").Last;

    // A plain-text page (robots.txt, the key file) is shown larger, with room around it, so it reads on screen.
    private static async Task EnlargeTextAsync(Scene scene, int fontSize)
        => await scene.Page.EvaluateAsync($$"""
            () => {
              document.body.style.margin = '0';
              document.body.style.padding = '48px 72px';
              const holder = document.querySelector('pre') || document.body;
              holder.style.fontSize = '{{fontSize}}px';
              holder.style.lineHeight = '1.35';
              holder.style.margin = '0';
            }
            """);

    // Selects a stretch of the text of a plain-text page (the browser's own selection color), so the viewer sees where to look.
    private static async Task SelectTextAsync(Scene scene, string from, string to, string after = "")
    {
        await scene.Page.EvaluateAsync("""
            ([a, b, after]) => {
              const holder = document.querySelector('pre') || document.body;
              const node = [...holder.childNodes].find(n => n.nodeType === 3) || holder.firstChild;
              const text = node.textContent;
              const start = after ? text.indexOf(after) : 0;
              const i = text.indexOf(a, start);
              const j = text.indexOf(b, i);
              if (i < 0 || j < 0) return;
              const range = document.createRange();
              range.setStart(node, i);
              range.setEnd(node, j + b.length);
              const selection = getSelection();
              selection.removeAllRanges();
              selection.addRange(range);
            }
            """, new[] { from, to, after });
        await scene.PauseAsync(300);
    }

    // ----- 03-kinds -----

    private static async Task KindsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(800);
        // The Settings, Search and Search engine optimization groups are opened before the capture; the rest of the way is shown.
        foreach (var group in new[] { SideLink(scene, "Settings"), SideLinkLast(scene, "Search"), SideLinkLast(scene, "Search engine optimization") })
        {
            if (await group.GetAttributeAsync("aria-expanded") != "true")
            {
                await group.ClickAsync();
                await scene.PauseAsync(500);
            }
        }

        await scene.StartCaptureAsync();

        await scene.StepAsync("kinds-1", async () =>
        {
            await MenuAsync(scene, "Settings", "Search", "Search engine optimization", "Robots");
            await scene.PauseAsync(600);
            await ShowAsync(scene, Card(scene, "rules"), 1400);
            await ToLocatorAsync(scene, Card(scene, "a-i-crawlers"));
            await ShowAsync(scene, scene.Page.GetByText("Tells the crawlers of AI companies in robots.txt").First, 2200);
            await ToLocatorAsync(scene, RobotsPreview(scene));
            await ShowAsync(scene, Card(scene, "preview"), 2200);
            await ToLocatorAsync(scene, Crawlers(scene, "Preset"));
            await scene.PauseAsync(300);
        });

        await scene.StepAsync("kinds-2", async () =>
        {
            await scene.ClearHighlightsAsync();
            var search = Crawlers(scene, "SearchPolicy");
            await scene.ClickAsync(search, pauseAfter: 900);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(400);
            await scene.HighlightAsync(RowOf2(scene, "SearchPolicy"));
        });

        await scene.StepAsync("kinds-3", async () =>
        {
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, RowOf2(scene, "UserFetchPolicy"), 3600);
            await scene.HighlightAsync(RowOf2(scene, "TrainingPolicy"));
        });

        await scene.StepAsync("kinds-4", async () =>
        {
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(RowOf2(scene, "UseTokenPolicy"));
        });
    }

    // The row of a field of the AI crawlers card: its label, the list and the hint.
    private static ILocator RowOf2(Scene scene, string id)
        => Card(scene, "a-i-crawlers").Locator(".ocat-wrapper").Filter(new() { Has = Crawlers(scene, id) }).First;

    // ----- 04-preset -----

    private static async Task PresetAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(RobotsPath);
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.PauseAsync(500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("preset-1", async () =>
        {
            var preset = Crawlers(scene, "Preset");
            await ToLocatorAsync(scene, preset);
            await scene.ClickAsync(preset, pauseAfter: 800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(preset, "AllowSearchBlockTraining", 900);
            await scene.HighlightAsync(RowOf2(scene, "Preset"));
        });

        await scene.StepAsync("preset-2", async () =>
        {
            await scene.ClearHighlightsAsync();
            var hint = scene.Page.GetByText("An allowed crawler gets a group of its own").First;
            await ToLocatorAsync(scene, hint);
            await ShowAsync(scene, hint, 2800);
            var rules = Id(scene, "ISite_RobotsSettings_AdditionalRules");
            await ToLocatorAsync(scene, rules);
            await scene.TypeAsync(rules, "Disallow: /members", delay: 80);
            await scene.PauseAsync(1000);
            await ToLocatorAsync(scene, Card(scene, "a-i-crawlers"));
        });

        await scene.StepAsync("preset-3", async () =>
        {
            await scene.ClearHighlightsAsync();
            var signals = Crawlers(scene, "WriteContentSignals");
            await ToLocatorAsync(scene, signals);
            await scene.ClickAsync(signals, pauseAfter: 900);
            await SaveAsync(scene);
            await ShowAsync(scene, scene.Page.Locator(".message-success, .alert-success, .toast, .message").First, 1800);
        });

        await scene.StepAsync("preset-4", async () =>
        {
            await ToLocatorAsync(scene, Crawlers(scene, "Preset"));
            await scene.PauseAsync(1500);
            await ToLocatorAsync(scene, Crawlers(scene, "UseTokenPolicy"));
            await scene.PauseAsync(1200);
            await ToLocatorAsync(scene, RobotsPreview(scene));
            await ShowAsync(scene, RobotsPreview(scene), 1500);
            await scene.ScrollPreviewAsync(RobotsPreview(scene), 160);
            await scene.PauseAsync(700);
            await scene.ScrollPreviewAsync(RobotsPreview(scene), 99999);
            await scene.PauseAsync(1500);
        });
    }

    // ----- 05-crawler -----

    private static ILocator CrawlerRow(Scene scene, string userAgent)
        => scene.Page.Locator("[data-ai-crawler-rows] tr").Filter(new() { Has = scene.Page.Locator("span.font-monospace", new() { HasTextRegex = new Regex("^" + Regex.Escape(userAgent) + "$") }) }).First;

    private static async Task CrawlerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(RobotsPath);
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await ToLocatorAsync(scene, Card(scene, "a-i-crawler-list"));
        await scene.StartCaptureAsync();

        await scene.StepAsync("crawler-1", async () =>
        {
            var table = scene.Page.Locator("[data-ai-crawlers] table").First;
            await ShowAsync(scene, scene.Page.GetByText("The AI crawlers the site knows").First, 1800);
            await scene.ScrollAsync(0, 160);
            await scene.PauseAsync(600);
            await scene.MoveToAsync(scene.Page.Locator("a[title='About GPTBot']").First);
            await scene.PauseAsync(2500);
            await ShowAsync(scene, table, 2200);
        });

        await scene.StepAsync("crawler-2", async () =>
        {
            var select = CrawlerRow(scene, "CCBot").Locator("select");
            await ToLocatorAsync(scene, select);
            await scene.ClickAsync(select, pauseAfter: 900);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(select, "Allow", 900);
            await ShowAsync(scene, CrawlerRow(scene, "CCBot"), 3200);
        });
    }

    // ----- 06-add -----

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(RobotsPath);
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        // CCBot's own policy from the previous clip is set again here, so this clip stands on its own.
        await CrawlerRow(scene, "CCBot").Locator("select").SelectOptionAsync("Allow");
        await ToLocatorAsync(scene, scene.Page.Locator("[data-add-ai-crawler]").First);
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("[data-add-ai-crawler]").First, pauseAfter: 900);
            var row = scene.Page.Locator("tr[data-ai-crawler-custom]").Last;
            await scene.TypeAsync(row.Locator("input[aria-label='User agent']"), "ExampleBot", delay: 90);
            await scene.TypeAsync(row.Locator("input[aria-label='Company']"), "Example Labs", delay: 75);
            await ShowAsync(scene, row, 1800);
        });

        await scene.StepAsync("add-2", async () =>
        {
            var row = scene.Page.Locator("tr[data-ai-crawler-custom]").Last;
            var kind = row.Locator("select[aria-label='Kind']");
            await scene.ClickAsync(kind, pauseAfter: 1000);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await scene.MoveToAsync(row.Locator("[data-remove-ai-crawler]"));
            await scene.PauseAsync(1200);
            await SaveAsync(scene);
            await ShowAsync(scene, scene.Page.Locator(".message-success, .alert-success, .toast, .message").First, 1500);
        });

        await scene.StepAsync("add-3", async () =>
        {
            var last = scene.Page.Locator("tr[data-ai-crawler-custom]").Last;
            await ToLocatorAsync(scene, last);
            await ShowAsync(scene, CrawlerRow(scene, "CCBot"), 2000);
            await ShowAsync(scene, last, 2200);
        });
    }

    // ----- 07-robots -----

    private static async Task RobotsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(RobotsPath);
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await ToLocatorAsync(scene, RobotsPreview(scene));
        await scene.StartCaptureAsync();

        await scene.StepAsync("robots-1", async () =>
        {
            var link = scene.Page.GetByRole(AriaRole.Link, new() { Name = "Open robots.txt" }).First;
            await ToLocatorAsync(scene, link);
            await scene.MoveToAsync(link);
            await scene.PauseAsync(1200);
            await scene.NavigateAsync("/robots.txt");
            await EnlargeTextAsync(scene, 20);
            await scene.PauseAsync(1500);
            await SelectTextAsync(scene, "User-agent: GPTBot", "Disallow: /");
            await scene.PauseAsync(2600);
            await SelectTextAsync(scene, "User-agent: OAI-SearchBot", "Disallow: /members");
            await scene.PauseAsync(2800);
            await SelectTextAsync(scene, "Disallow: /members", "Disallow: /members", "User-agent: OAI-SearchBot");
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("robots-2", async () =>
        {
            await SelectTextAsync(scene, "Content-Signal:", "ai-train=no");
            await scene.PauseAsync(3000);
        });
    }

    // ----- 08-indexnow -----

    private static async Task IndexNowAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(SettingsPath);
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("index-1", async () =>
        {
            await scene.ClickAsync(SettingsTab(scene, "tab-index-now"), pauseAfter: 700);
            await ShowAsync(scene, scene.Page.GetByText("IndexNow tells search engines at once").First, 2600);
            await scene.MoveToAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "indexnow.org" }).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("index-2", async () =>
        {
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator("#tab-index-now .alert-info").First);
        });

        await scene.StepAsync("index-3", async () =>
        {
            await scene.ClearHighlightsAsync();
            var enabled = scene.Page.Locator("#ISite_IndexNowSettings_Enabled");
            await scene.ClickAsync(enabled, pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator("#tab-index-now .form-check").First, 1300);
            await SaveAsync(scene);
            await EnsureTabAsync(scene, "tab-index-now");
            await scene.HighlightAsync(scene.Page.Locator("#ISite_IndexNowSettings_Key"));
        });

        await scene.StepAsync("index-4", async () =>
        {
            await scene.ClearHighlightsAsync();
            var link = scene.Page.Locator("#tab-index-now a[href$='.txt']").First;
            await ShowAsync(scene, link, 2600);
            var path = new Uri(await link.GetAttributeAsync("href")).PathAndQuery;
            await scene.NavigateAsync(path);
            await EnlargeTextAsync(scene, 40);
            await scene.PauseAsync(2400);
            await scene.NavigateAsync(SettingsPath);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await EnsureTabAsync(scene, "tab-index-now");
            await scene.HighlightAsync(scene.Page.Locator("#tab-index-now .ocat-wrapper").Filter(new() { Has = scene.Page.Locator("#ISite_IndexNowSettings_Key") }).First);
        });

        await scene.StepAsync("index-5", async () =>
        {
            await scene.ClearHighlightsAsync();
            var endpoint = scene.Page.Locator("#ISite_IndexNowSettings_Endpoint");
            await ToLocatorAsync(scene, endpoint);
            await scene.ClickAsync(endpoint, pauseAfter: 1200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(400);
            await scene.HighlightAsync(scene.Page.Locator("#tab-index-now .ocat-wrapper").Filter(new() { Has = endpoint }).First);
        });
    }
}

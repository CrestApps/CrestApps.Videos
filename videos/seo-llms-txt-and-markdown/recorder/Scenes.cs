using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "llms.txt and Markdown pages" video. The site is the Blog recipe (Contoso) with Advanced SEO on,
/// the Search Optimization part on Blog Post, four blog posts and the llms.txt settings at their defaults
/// (see README.md).
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    // A throwaway local site: see references/recording.md.
    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private const string SettingsPath = "/Admin/Settings/advanced-seo";
    private const string ContentTypesSelect = "ISite.LlmsTxtSettings.ContentTypes";
    private const string OptionalTypesSelect = "ISite.LlmsTxtSettings.OptionalContentTypes";

    private const string TitleText = "Contoso Hiking Club";
    private const string SummaryText = "The blog of Contoso Hiking Club: trail tips, packing lists and trip planning for beginners and regular hikers.";
    private const string DetailsText = "Club volunteers write every post. Each one covers a single topic, such as planning a hike, packing or trail etiquette.";
    private const string KeyLinksHeading = "Start here";
    private const string KeyLinksText = "[About the club](/about): Who we are, where we hike and how to join";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-files", FilesAsync),
        ("04-content", ContentAsync),
        ("05-limits", LimitsAsync),
        ("06-open", OpenAsync),
        ("07-markdown", MarkdownAsync),
        ("08-current", CurrentAsync),
        ("09-out", OutAsync),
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

    // ----- Helpers -----

    private static ILocator Nav(Scene scene) => scene.Page.Locator("#left-nav");

    private static ILocator Exactly(ILocator scope, string selector, string text)
        => scope.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static async Task ShowAsync(Scene scene, ILocator target, int hold = 1500, string caption = null)
    {
        await scene.HighlightAsync(target, caption);
        await scene.PauseAsync(hold);
        await scene.ClearHighlightsAsync();
    }

    private static async Task CenterAsync(Scene scene, ILocator locator)
    {
        await locator.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(250);
        await scene.NudgeAsync();
    }

    // Clicks a button or link that reloads the page; the wait is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button, int settle = 500)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(settle);
    }

    // Opens Settings, Search, Search engine optimization, Advanced SEO from the left menu.
    private static async Task OpenSettingsFromMenuAsync(Scene scene)
    {
        var nav = Nav(scene);
        ILocator scope = nav;

        foreach (var group in new[] { "Settings", "Search", "Search engine optimization" })
        {
            var button = Exactly(scope, "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await button.ScrollIntoViewIfNeededAsync();
                await scene.ClickAsync(button, pauseAfter: 350);
            }

            scope = nav.Locator("li").Filter(new() { Has = scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(group) + "\\s*$") }) }).Last;
        }

        var link = Exactly(scope, "a", "Advanced SEO");
        await link.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(250);
        var before = scene.Page.Url;
        await scene.ClickAsync(link, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(500);
    }

    private static ILocator Tab(IPage page, string name) => page.GetByRole(AriaRole.Tab, new() { Name = name, Exact = true });

    private static ILocator Box(IPage page, string label) => page.GetByLabel(label, new() { Exact = true }).Filter(new() { Visible = true }).First;

    private static ILocator Input(IPage page, string label) => Field(page, label).Locator("input:not([type=hidden]), textarea").First;

    // The row of a setting: its label, field and hint.
    private static ILocator Field(IPage page, string label) => page.Locator(".ocat-wrapper").Filter(new() { Has = page.Locator("label.ocat-label").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$") }) }).Filter(new() { Visible = true }).First;

    private static ILocator BoxRow(IPage page, string label) => page.Locator(".ocat-wrapper").Filter(new() { Has = page.Locator("label.form-check-label").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$") }) }).Filter(new() { Visible = true }).First;

    private static ILocator SaveButton(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).First;

    // The two content type pickers (bootstrap-select) of the Content part of the tab.
    private static ILocator Picker(IPage page, string selectName)
        => page.Locator("div.bootstrap-select").Filter(new() { Has = page.Locator("select[name='" + selectName + "']") }).First;

    // Chooses one entry of a picker and closes it. On camera when `scene` is given.
    private static async Task PickAsync(IPage page, Scene scene, string selectName, string option, int hold = 900)
    {
        var picker = Picker(page, selectName);
        var toggle = picker.Locator("button.dropdown-toggle").First;
        await toggle.ScrollIntoViewIfNeededAsync();

        if (scene is not null)
        {
            await scene.ClickAsync(toggle, pauseAfter: hold);
        }
        else
        {
            await toggle.ClickAsync();
        }

        var item = picker.Locator(".dropdown-menu a, .dropdown-menu .dropdown-item").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(option) + "\\s*$") }).First;

        if (scene is not null)
        {
            await scene.ClickAsync(item, pauseAfter: hold);
        }
        else
        {
            await item.ClickAsync();
        }

        await page.Keyboard.PressAsync("Escape");
        await page.WaitForTimeoutAsync(300);
    }

    // The state each settings clip starts from, done off camera: the clips of the settings session are one session.
    private static async Task PrefillFilesAsync(IPage page)
    {
        foreach (var label in new[] { "Serve /llms.txt", "Serve /llms-full.txt", "Serve Markdown versions of pages" })
        {
            await Box(page, label).CheckAsync();
        }
    }

    private static async Task PrefillContentAsync(IPage page)
    {
        await Input(page, "Title").FillAsync(TitleText);
        await Input(page, "Summary").FillAsync(SummaryText);
        await Input(page, "Details").FillAsync(DetailsText);
        await Input(page, "Key links heading").FillAsync(KeyLinksHeading);
        await Input(page, "Key links").FillAsync(KeyLinksText);
        await PickAsync(page, null, ContentTypesSelect, "Blog Post");
        await PickAsync(page, null, OptionalTypesSelect, "Blog");
    }

    private static async Task<Scene> OpenLlmsTabAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(SettingsPath);
        await Tab(scene.Page, "llms.txt").ClickAsync();
        await scene.PauseAsync(400);
        return scene;
    }

    // Highlights a stretch of the plain text the browser shows (from `start` to `end`, or the whole of `start`).
    private static async Task<bool> HighlightTextAsync(Scene scene, string start, string end = null, bool frontMatter = false)
    {
        var found = await scene.Page.EvaluateAsync<bool>("""
            ({ start, end, frontMatter }) => {
              const walker = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT);
              let node;
              while ((node = walker.nextNode())) {
                const i = node.nodeValue.indexOf(start);
                if (i < 0) continue;
                let j = i + start.length;
                if (frontMatter) j = node.nodeValue.indexOf('\n---', i + 3) + 4;
                else if (end) j = node.nodeValue.indexOf(end, j) + end.length;
                const range = document.createRange();
                range.setStart(node, i);
                range.setEnd(node, j);
                for (const box of range.getClientRects()) {
                  if (box.width < 2) continue;
                  const ring = document.createElement('div');
                  ring.className = 'demo-highlight';
                  Object.assign(ring.style, { left: (box.left - 5) + 'px', top: (box.top - 2) + 'px', width: (box.width + 10) + 'px', height: (box.height + 4) + 'px' });
                  document.documentElement.appendChild(ring);
                }
                return true;
              }
              return false;
            }
            """, new { start, end, frontMatter });

        if (!found)
        {
            Console.WriteLine($"  (text not found: {start})");
        }

        return found;
    }

    private static async Task ShowTextAsync(Scene scene, string start, int hold, string end = null, bool frontMatter = false)
    {
        await HighlightTextAsync(scene, start, end, frontMatter);
        await scene.PauseAsync(hold);
        await scene.ClearHighlightsAsync();
    }

    // The files are plain text: make them easy to read.
    private static async Task ZoomAsync(Scene scene, double zoom = 1.45)
    {
        await scene.Page.EvaluateAsync("z => { document.body.style.zoom = z; window.scrollTo(0, 0); }", zoom);
        await scene.PauseAsync(300);
        await scene.NudgeAsync();
    }

    private static async Task GoToFileAsync(Scene scene, string path)
    {
        await scene.NavigateAsync(path);
        await ZoomAsync(scene);
    }

    // ----- 03-files -----

    private static async Task FilesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("files-1", async () =>
        {
            await OpenSettingsFromMenuAsync(scene);
            await scene.ClickAsync(Tab(page, "llms.txt"), pauseAfter: 600);
            var hint = page.Locator(".tab-pane.active p.hint, .tab-pane.show p.hint").First;
            await ShowAsync(scene, hint, 2200);
            await scene.MoveToAsync(page.GetByRole(AriaRole.Link, new() { Name = "llmstxt.org" }).First);
            await scene.HighlightAsync(page.GetByRole(AriaRole.Link, new() { Name = "llmstxt.org" }).First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("files-2", async () =>
        {
            await scene.ClickAsync(Box(page, "Serve /llms.txt"), pauseAfter: 600);
            await ShowAsync(scene, BoxRow(page, "Serve /llms.txt"), 1500);
            await scene.ClickAsync(Box(page, "Serve /llms-full.txt"), pauseAfter: 600);
            await ShowAsync(scene, BoxRow(page, "Serve /llms-full.txt"), 1500);
        });

        await scene.StepAsync("files-3", async () =>
        {
            await scene.ClickAsync(Box(page, "Serve Markdown versions of pages"), pauseAfter: 600);
            await ShowAsync(scene, BoxRow(page, "Serve Markdown versions of pages"), 2500);
        });

        await scene.StepAsync("files-4", async () =>
        {
            await ShowAsync(scene, BoxRow(page, "Point pages to their Markdown version"), 3500);
            await scene.MoveToAsync(BoxRow(page, "Point pages to their Markdown version"), 600, 0);
        });
    }

    // ----- 04-content -----

    private static async Task ContentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await OpenLlmsTabAsync(browser, directory, durations);
        var page = scene.Page;
        await PrefillFilesAsync(page);
        await Field(page, "Title").ScrollIntoViewIfNeededAsync();
        await page.EvaluateAsync("() => window.scrollTo(0, 280)");
        await scene.StartCaptureAsync();

        await scene.StepAsync("content-1", async () =>
        {
            await scene.TypeAsync(Input(page, "Title"), TitleText, 40);
            await ShowAsync(scene, Field(page, "Title").Locator(".hint"), 900);
            await scene.TypeAsync(Input(page, "Summary"), SummaryText, 22);
            await ShowAsync(scene, Field(page, "Summary").Locator(".hint"), 900);
        });

        await scene.StepAsync("content-2", async () =>
        {
            await CenterAsync(scene, Field(page, "Details"));
            await scene.TypeAsync(Input(page, "Details"), DetailsText, 22);
            await ShowAsync(scene, Field(page, "Details").Locator(".hint"), 1500);
        });

        await scene.StepAsync("content-3", async () =>
        {
            await CenterAsync(scene, Field(page, "Key links heading"));
            await scene.TypeAsync(Input(page, "Key links heading"), KeyLinksHeading, 70);
            await scene.TypeAsync(Input(page, "Key links"), KeyLinksText, 28);
            await ShowAsync(scene, Field(page, "Key links").Locator(".hint"), 1800);
        });

        await scene.StepAsync("content-4", async () =>
        {
            await CenterAsync(scene, Field(page, "Content types"));
            await PickAsync(page, scene, ContentTypesSelect, "Blog Post", 1400);
            await ShowAsync(scene, Field(page, "Content types").Locator(".hint"), 1500);
        });

        await scene.StepAsync("content-5", async () =>
        {
            await CenterAsync(scene, Field(page, "Optional content types"));
            await PickAsync(page, scene, OptionalTypesSelect, "Blog", 1400);
            await ShowAsync(scene, Field(page, "Optional content types").Locator(".hint"), 1500);
        });
    }

    // ----- 05-limits -----

    private static async Task LimitsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await OpenLlmsTabAsync(browser, directory, durations);
        var page = scene.Page;
        await PrefillFilesAsync(page);
        await PrefillContentAsync(page);
        await Field(page, "Links per section").ScrollIntoViewIfNeededAsync();
        await page.EvaluateAsync("() => document.querySelector('label[for$=ItemsPerType]').scrollIntoView({ block: 'center' })");
        await scene.StartCaptureAsync();

        await scene.StepAsync("limits-1", async () =>
        {
            await ShowAsync(scene, Field(page, "Links per section"), 3200);
        });

        await scene.StepAsync("limits-2", async () =>
        {
            await ShowAsync(scene, Field(page, "Pages in llms-full.txt"), 2200);
            await ShowAsync(scene, Field(page, "Size of llms-full.txt (KB)"), 2200);
        });

        await scene.StepAsync("limits-3", async () =>
        {
            await CenterAsync(scene, Field(page, "Cache time (minutes)"));
            await ShowAsync(scene, Field(page, "Cache time (minutes)"), 3500);
        });

        await scene.StepAsync("limits-4", async () =>
        {
            await scene.WaitForNavigationAsync(async () => await scene.ClickAsync(SaveButton(page), pauseAfter: 200));
            await scene.ClickAsync(Tab(page, "llms.txt"), pauseAfter: 500);
            var preview = page.Locator("pre").First;
            await preview.EvaluateAsync("e => e.scrollIntoView({ block: 'start' })");
            await scene.PauseAsync(300);
            await page.EvaluateAsync("() => window.scrollBy(0, -170)");
            await scene.PauseAsync(1400);
            await ShowAsync(scene, page.Locator("pre").First, 3000);

            for (var i = 0; i < 40; i++)
            {
                await page.Locator("pre").First.EvaluateAsync("e => { e.scrollTop += 24; }");
                await scene.PauseAsync(60);
            }
        });
    }

    // ----- 06-open -----

    private static async Task OpenAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await OpenLlmsTabAsync(browser, directory, durations);
        var page = scene.Page;
        await page.Locator("pre").First.EvaluateAsync("e => e.scrollIntoView({ block: 'start' })");
        await page.EvaluateAsync("() => window.scrollBy(0, -170)");
        await scene.StartCaptureAsync();

        await scene.StepAsync("open-1", async () =>
        {
            var link = page.GetByRole(AriaRole.Link, new() { Name = "Open llms.txt" }).First;
            await scene.MoveToAsync(link);
            await scene.HighlightAsync(link);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await GoToFileAsync(scene, "/llms.txt");
        });

        await scene.StepAsync("open-2", async () =>
        {
            await ShowTextAsync(scene, "## Start here", 1000, "and how to join");
            await ShowTextAsync(scene, "## Blog Post", 1000, "planning-a-spring-hike.md)");
            await ShowTextAsync(scene, ".md)", 1500);
            await HighlightTextAsync(scene, "## Blog Post", "sharing-the-trail.md)");
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("open-3", async () =>
        {
            await GoToFileAsync(scene, "/llms-full.txt");
            await scene.PauseAsync(1200);
            await scene.ScrollAsync(0, 700, 30);
            await scene.PauseAsync(1500);
            await scene.ScrollAsync(0, 600, 30);
        });
    }

    // ----- 07-markdown -----

    private static async Task MarkdownAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/blog/planning-a-spring-hike");
        await scene.StartCaptureAsync();

        await scene.StepAsync("md-1", async () =>
        {
            await scene.PauseAsync(2200);
            await GoToFileAsync(scene, "/blog/planning-a-spring-hike.md");
        });

        await scene.StepAsync("md-2", async () =>
        {
            await ShowTextAsync(scene, "---", 4500, frontMatter: true);
        });

        await scene.StepAsync("md-3", async () =>
        {
            await GoToFileAsync(scene, "/index.md");
            await scene.PauseAsync(2500);
            await scene.ScrollAsync(0, 300, 20);
        });
    }

    // ----- 08-current -----

    private static ILocator PostRow(IPage page, string title)
        => page.Locator("li.list-group-item").Filter(new() { HasTextString = title }).First;

    private static async Task CurrentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var page = scene.Page;

        // The file is loaded once, so the browser keeps a copy (it is sent to be kept for five minutes).
        await scene.OpenAsync("/llms.txt");
        await scene.OpenAsync("/Admin/Contents/ContentItems?options.selectedContentType=BlogPost");
        await scene.StartCaptureAsync();

        await scene.StepAsync("cur-1", async () =>
        {
            var edit = PostRow(page, "Sharing the trail with bikes and horses").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Edit\\s*$") }).First;
            await SubmitAsync(scene, edit, 600);
            var title = page.Locator("input[name='TitlePart.Title']");
            await scene.ClickAsync(title, pauseAfter: 300);
            await page.Keyboard.PressAsync("Control+A");
            await page.Keyboard.PressAsync("Backspace");
            await title.PressSequentiallyAsync("How to share the trail with bikes and horses", new() { Delay = 40 });
            await scene.PauseAsync(700);
            await SubmitAsync(scene, page.Locator("button.publish:not(.publish-continue)").First, 1200);
        });

        await scene.StepAsync("cur-2", async () =>
        {
            await scene.NavigateAsync("/llms.txt");
            await ZoomAsync(scene);
            await scene.PauseAsync(900);
            await scene.WaitForNavigationAsync(async () => await page.ReloadAsync());
            await ZoomAsync(scene);
            await ShowTextAsync(scene, "How to share the trail with bikes and horses", 2500, null);
        });
    }

    // ----- 09-out -----

    private static async Task OutAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var page = scene.Page;
        await scene.OpenAsync("/llms.txt");
        await scene.OpenAsync("/Admin/Contents/ContentItems?options.selectedContentType=BlogPost");
        await scene.StartCaptureAsync();

        await scene.StepAsync("out-1", async () =>
        {
            var edit = PostRow(page, "Behind the scenes: our volunteer retreat").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Edit\\s*$") }).First;
            await SubmitAsync(scene, edit, 600);
            await scene.ClickAsync(Tab(page, "SEO"), pauseAfter: 800);
            await page.EvaluateAsync("() => document.querySelector('input[name$=ExcludeFromAI]').scrollIntoView({ block: 'center' })");
            await scene.PauseAsync(400);
            await ShowAsync(scene, BoxRow(page, "Do not offer this page to AI agents"), 2500);
        });

        await scene.StepAsync("out-2", async () =>
        {
            await scene.ClickAsync(Box(page, "Do not offer this page to AI agents"), pauseAfter: 600);
            await ShowAsync(scene, BoxRow(page, "Do not offer this page to AI agents"), 1200);
            await SubmitAsync(scene, page.Locator("button.publish:not(.publish-continue)").First, 900);
            await scene.NavigateAsync("/blog/volunteer-retreat");
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("out-3", async () =>
        {
            await scene.NavigateAsync("/llms.txt");
            await ZoomAsync(scene);
            await scene.WaitForNavigationAsync(async () => await page.ReloadAsync());
            await ZoomAsync(scene);
            await ShowTextAsync(scene, "## Blog Post", 2200, "sharing-the-trail.md)");
            await scene.NavigateAsync("/blog/volunteer-retreat.md");
            await page.EvaluateAsync("""
                () => {
                  const label = document.createElement('div');
                  label.className = 'demo-caption';
                  label.textContent = 'Not found (404)';
                  Object.assign(label.style, { left: '50%', top: '45%', transform: 'translateX(-50%)', fontSize: '28px', padding: '14px 28px' });
                  document.documentElement.appendChild(label);
                }
                """);
            await scene.PauseAsync(2500);
        });
    }
}

using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator Tab(Scene scene, string name)
        => scene.Page.Locator("[data-report-designer] .nav-link").Filter(new() { HasTextString = name });

    private static ILocator Field(Scene scene, string key)
        => scene.Page.Locator($".report-designer-field[data-field-key=\"{key}\"]");

    private static ILocator Shelf(Scene scene, string kind)
        => scene.Page.Locator($".report-designer-shelf-zone[data-shelf={kind}]");

    private static ILocator Property(Scene scene, string label)
        => scene.Page.Locator(".report-designer-properties .mb-2, .report-designer-properties .mb-3").Filter(new() { Has = scene.Page.Locator("label", new() { HasTextString = label }) }).Last;

    private static ILocator Button(Scene scene, string name)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    private static ILocator Modal(Scene scene) => scene.Page.Locator(".modal.show");

    private static ILocator Source(Scene scene, string name)
        => Modal(scene).Locator("nav .nav-link").Filter(new() { HasTextString = name }).First;

    private static ILocator DataSetCard(Scene scene, string title)
        => Modal(scene).Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-title", new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }) }).First;

    private static ILocator DataSetInPane(Scene scene, string title)
        => scene.Page.Locator(".report-designer-dataset").Filter(new() { Has = scene.Page.Locator($"[title='{title}']") }).First;

    private static ILocator PreviewTable(Scene scene) => scene.Page.Locator(".report-designer-preview table").First;

    private static async Task CompactMenuAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await Task.Delay(400);
    }

    private static async Task OpenDesignAsync(Scene scene, string title)
    {
        await scene.OpenAsync("/Admin/reports/designs");
        var item = scene.Page.Locator(".list-group-item.item").Filter(new() { HasTextString = title }).First;
        var href = await item.Locator("a").Filter(new() { HasTextString = "Edit" }).First.GetAttributeAsync("href");
        await scene.OpenAsync(href);
        await CompactMenuAsync(scene);
        await scene.PauseAsync(1500);
    }


    private static ILocator Pill(Scene scene, string text)
        => scene.Page.Locator(".report-designer-pill").Filter(new() { HasTextString = text }).First;

    private static ILocator Select(Scene scene, string label) => Property(scene, label).Locator("select").First;

    private static ILocator Check(Scene scene, string label)
        => scene.Page.Locator(".report-designer-properties .form-check").Filter(new() { HasTextString = label }).Locator("input").First;

    private static ILocator Sharing(Scene scene) => scene.Page.Locator(".report-designer-sharing");

    private static ILocator PeopleSearch(Scene scene, int index)
        => Sharing(scene).Locator("input[aria-label='Search people']").Nth(index);

    private static ILocator Person(Scene scene, string name)
        => scene.Page.Locator(".report-designer-user-results button").Filter(new() { HasTextString = name }).First;

    private static ILocator ShareBox(Scene scene, string label)
        => Sharing(scene).Locator(".form-check").Filter(new() { HasTextString = label }).First;

    private static ILocator ReportList(Scene scene, int index)
        => scene.Page.Locator(".bootstrap-select > button.dropdown-toggle").Nth(index);

    private static ILocator OpenItem(Scene scene, string text)
        => scene.Page.Locator(".bootstrap-select.show .dropdown-menu li, .bootstrap-select .dropdown-menu.show li").Filter(new() { HasTextString = text }).First;

    private static string LinkFile => Path.Combine(Path.GetTempPath(), "rb-share-link.txt");

    private static Task<Scene> NewSceneAs(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations, string user)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl,
            user is null ? Path.Combine(Root, "state-none.json") : user == "admin" ? StatePath : Path.Combine(Root, $"state-{user}.json"),
            Path.GetDirectoryName(directory), durations);

    // Signs the page's browser context in as another person (or out, for null) by swapping the saved cookies.
    private static async Task SwitchUserAsync(Scene scene, string user)
    {
        await scene.Context.ClearCookiesAsync();

        if (user is null)
        {
            return;
        }

        var file = user == "admin" ? StatePath : Path.Combine(Root, $"state-{user}.json");
        using var json = JsonDocument.Parse(File.ReadAllText(file));
        var cookies = json.RootElement.GetProperty("cookies").EnumerateArray().Select(c => new Cookie
        {
            Name = c.GetProperty("name").GetString(),
            Value = c.GetProperty("value").GetString(),
            Domain = c.GetProperty("domain").GetString(),
            Path = c.GetProperty("path").GetString(),
            Expires = c.GetProperty("expires").GetSingle(),
            HttpOnly = c.GetProperty("httpOnly").GetBoolean(),
            Secure = c.GetProperty("secure").GetBoolean(),
            SameSite = c.GetProperty("sameSite").GetString() switch { "Strict" => SameSiteAttribute.Strict, "None" => SameSiteAttribute.None, _ => SameSiteAttribute.Lax },
        });

        await scene.Context.AddCookiesAsync(cookies);
    }

    private static async Task ShareAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAs(browser, directory, durations, "admin");
        await OpenDesignAsync(scene, "Activity outcomes by agent");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ppl-1", async () =>
        {
            await scene.ClickAsync(Tab(scene, "Sharing"), pauseAfter: 700);
            await scene.TypeAsync(PeopleSearch(scene, 0), "jamie", delay: 70);
            await scene.ClickAsync(Person(scene, "jamie.chen"), pauseAfter: 1800);
            await scene.HighlightAsync(Sharing(scene).Locator("p").First);
            await scene.PauseAsync(1200);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("ppl-2", async () =>
        {
            await scene.ClickAsync(ShareBox(scene, "Sales team").Locator("input"), pauseAfter: 600);
            await scene.HighlightAsync(ShareBox(scene, "Authenticated"));
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("ppl-3", async () =>
        {
            await scene.ClickAsync(Tab(scene, "Settings"), pauseAfter: 800);
            await scene.HighlightAsync(scene.Page.Locator("#report-designer-settings label").Filter(new() { HasTextString = "Let people the report is shared with export it" }).First);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Button(scene, "Publish"), pauseAfter: 1200);
        });
    }

    private static async Task ViewerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAs(browser, directory, durations, "jamie.chen");
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("vw-1", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Reports", Exact = true }).First, pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Shared Reports", Exact = true }).First);
            await scene.HighlightAsync(scene.Page.Locator(".list-group-item.item").First);
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("vw-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".list-group-item.item a").Filter(new() { HasTextString = "Run" }).First);
            await scene.ClickAsync(ReportList(scene, 0), pauseAfter: 600);
            await scene.ClickAsync(OpenItem(scene, "Phone"), pauseAfter: 200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(Button(scene, "Show"), pauseAfter: 900);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Export" }).First, pauseAfter: 1500);
        });
    }

    private static async Task PublicAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAs(browser, directory, durations, "admin");
        await OpenDesignAsync(scene, "Weekly scoreboard");
        await Tab(scene, "Sharing").ClickAsync();
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pub-1", async () =>
        {
            await scene.HighlightAsync(ShareBox(scene, "Anonymous"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(ShareBox(scene, "Anonymous").Locator("input"), pauseAfter: 600);
            await scene.ClickAsync(Button(scene, "Publish"), pauseAfter: 1000);
        });

        await scene.StepAsync("pub-2", async () =>
        {
            await SwitchUserAsync(scene, null);
            await scene.NavigateAsync("/reports/view/rb-sharing-scoreboard");
            await scene.PauseAsync(1500);
        });
    }

    private static async Task LinksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAs(browser, directory, durations, "admin");
        await OpenDesignAsync(scene, "Activity outcomes by agent");
        await Tab(scene, "Sharing").ClickAsync();
        await scene.PauseAsync(600);
        await scene.Page.AddStyleTagAsync(new() { Content = ".report-designer-sharing .alert input { filter: blur(7px); }" });
        await scene.Page.GetByRole(AriaRole.Heading, new() { Name = "Share links" }).EvaluateAsync("el => el.scrollIntoView({ block: 'start' })");
        await scene.PauseAsync(500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("link-1", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator(".report-designer-sharing h2 + p").First);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.TypeAsync(PeopleSearch(scene, 1), "maria", delay: 70);
            await scene.ClickAsync(Person(scene, "maria.lopez"), pauseAfter: 600);
            await scene.TypeAsync(scene.Page.Locator("#rd-link-note"), "Weekly operations review", delay: 35);
        });

        await scene.StepAsync("link-2", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("#rd-link-days"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.Page.Locator("#rd-link-uses").FillAsync(string.Empty);
            await scene.TypeAsync(scene.Page.Locator("#rd-link-uses"), "10", delay: 80);
            await scene.HighlightAsync(scene.Page.Locator("#rd-link-uses").Locator("xpath=following-sibling::span[1]"));
            await scene.PauseAsync(1800);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("link-3", async () =>
        {
            await scene.ClickAsync(ShareBox(scene, "Allow export").Locator("input"), pauseAfter: 400);
            await scene.HighlightAsync(ShareBox(scene, "Email the link"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            var email = ShareBox(scene, "Email the link").Locator("input");
            if (await email.IsCheckedAsync())
            {
                await scene.ClickAsync(email, pauseAfter: 300);
            }

            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create link" }), pauseAfter: 1200);
            var address = await Sharing(scene).Locator(".alert input").First.InputValueAsync();
            File.WriteAllText(LinkFile, new Uri(address).PathAndQuery);
            await Sharing(scene).Locator(".alert").First.EvaluateAsync("el => el.scrollIntoView({ block: 'center', behavior: 'smooth' })");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("link-4", async () =>
        {
            await scene.ClickAsync(Sharing(scene).Locator(".alert button").Filter(new() { HasTextString = "Copy" }).First, pauseAfter: 700);
            await Sharing(scene).Locator("table").First.EvaluateAsync("el => el.scrollIntoView({ block: 'center', behavior: 'smooth' })");
            await scene.PauseAsync(800);
            await scene.HighlightAsync(Sharing(scene).Locator("table tbody tr").Filter(new() { HasTextString = "maria.lopez" }).First);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task OpenAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var path = File.ReadAllText(LinkFile).Trim();
        await using var scene = await NewSceneAs(browser, directory, durations, "maria.lopez");
        await scene.OpenAsync("/Admin/reports/designs");
        await scene.StartCaptureAsync();

        await scene.StepAsync("open-1", async () =>
        {
            await scene.NavigateAsync(path);
            await scene.PauseAsync(2500);
            await SwitchUserAsync(scene, "jamie.chen");
            await scene.NavigateAsync(path);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("open-2", async () =>
        {
            await SwitchUserAsync(scene, "admin");
            await scene.NavigateAsync("/Admin/SharedLinks");
            await scene.HighlightAsync(scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "maria.lopez" }).First);
            await scene.PauseAsync(1500);
        });
    }
}

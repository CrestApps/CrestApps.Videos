using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the External Tools video, one method per "clip" of storyboard.json. The site is seeded outside the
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
        ("03-server", ServerAsync),
        ("04-register", RegisterAsync),
        ("05-privacy", PrivacyAsync),
        ("06-platform", PlatformAsync),
        ("07-list", ListAsync),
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


    private static async Task GoToAsync(Scene scene, ILocator target)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.MoveToAsync(target);
    }

    private static async Task HoldAsync(Scene scene, ILocator target, int ms = 1500)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(target);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator Btn(Scene scene, string text) => scene.Page.Locator("button, a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(text).Locator("visible=true").First;

    private static ILocator Hint(ILocator field) => field.Locator("xpath=following::*[contains(@class,'hint')][1]");

    private static async Task GoAsync(Scene scene, ILocator link)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(link, pauseAfter: 50);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000, WaitUntil = WaitUntilState.DOMContentLoaded }), 150);
        await scene.PauseAsync(250);
    }

    // A click on a button whose form answers on the same page or reloads it: the wait is cut out of the video.
    private static async Task ClickAndWaitAsync(Scene scene, ILocator button, int ms = 500)
    {
        await scene.ClickAsync(button, pauseAfter: 200);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
        await scene.PauseAsync(ms);
    }

    // A headless browser draws no open drop-down list, so the list is shown as a list box (a larger size), with its own groups and options.
    private static Task ShowListAsync(ILocator select, int size) => select.EvaluateAsync($"e => {{ e.size = {size}; }}");

    private static Task HideListAsync(ILocator select) => select.EvaluateAsync("e => { e.removeAttribute('size'); }");

    private static ILocator OptionOf(ILocator select, string label) => select.Locator("option").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$") }).First;

    private static async Task SignInQuietlyAsync(Scene scene, string user)
    {
        await scene.Page.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(scene.BaseUrl + "/Login", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
        await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private static ILocator RowOfText(Scene scene, string text) => scene.Page.Locator("tr, li.list-group-item").Filter(new() { HasTextString = text }).First;

    private const string CourseHref = "/Admin/Contents/ContentItems/Course";
    private const string ToolsHref = "/Admin/learning/external-tools";
    private const string CreateHref = "/Admin/learning/external-tools/create";

    // The public key set of the tool, made by the lane and never shown: it is put into the form by script, off camera.
    private const string KeySetFile = "C:/cavideo/r4/L5/tools/lab_jwks.json";

    private static ILocator Field(Scene scene, string name) => scene.Page.Locator("#ExternalTool_" + name);

    // The placeholder of the key set field prints a sample of a key set: it is made invisible, so no code is shown.
    private static Task HideKeySetPlaceholderAsync(Scene scene) => scene.Page.AddStyleTagAsync(new() { Content = "#ExternalTool_KeySet::placeholder { color: transparent !important; }" });

    private static async Task FillQuietlyAsync(Scene scene, string name, string value) => await Field(scene, name).FillAsync(value);

    // The fields of the Virtual Warehouse Lab that the clip before showed, filled off camera.
    private static async Task FillToolQuietlyAsync(Scene scene)
    {
        await FillQuietlyAsync(scene, "Name", "Virtual Warehouse Lab");
        await FillQuietlyAsync(scene, "Description", "Fabrikam's warehouse simulator. Contact: support@example.com.");
        await FillQuietlyAsync(scene, "ClientId", "virtual-warehouse-lab");
        await FillQuietlyAsync(scene, "RedirectUris", "https://lab.example.com/lti/launch");
        await FillQuietlyAsync(scene, "KeySet", await File.ReadAllTextAsync(KeySetFile));
        await FillQuietlyAsync(scene, "LoginInitiationUrl", "https://lab.example.com/lti/login");
        await FillQuietlyAsync(scene, "TargetLinkUri", "https://lab.example.com/lti/launch");
        await FillQuietlyAsync(scene, "DeepLinkingUrl", "https://lab.example.com/lti/deep-link");
        await FillQuietlyAsync(scene, "CustomParameters", "level=beginner");
    }

    private static async Task ServerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/OpenId/ServerConfiguration", "/Admin/OpenId/ValidationConfiguration");
        await scene.OpenAsync(CourseHref);
        await scene.StartCaptureAsync();

        await scene.StepAsync("srv-1", async () =>
        {
            await OpenAsync(scene, "Settings");
            await Link(scene, "/Admin/OpenId/ServerConfiguration").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(400);
            await GoAsync(scene, Link(scene, "/Admin/OpenId/ServerConfiguration"));
            await HoldAsync(scene, scene.Page.Locator("#OpenIdServerSettings_EnableTokenEndpoint"), 1500);
            var flow = scene.Page.Locator("#OpenIdServerSettings_AllowClientCredentialsFlow");
            await flow.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(flow, pauseAfter: 400);
            await HoldAsync(scene, flow, 700);
            await HoldAsync(scene, scene.Page.Locator("#OpenIdServerSettings_AccessTokenFormat"), 1500);
            await ClickAndWaitAsync(scene, Btn(scene, "Save"), 700);
            await scene.Page.Mouse.MoveAsync(900, 500);
        });

        await scene.StepAsync("srv-2", async () =>
        {
            await GoAsync(scene, Link(scene, "/Admin/OpenId/ValidationConfiguration"));
            var tenant = scene.Page.Locator("#OpenIdValidationSettings_Tenant");
            await HoldAsync(scene, Text(scene, "To be able to validate tokens issued by a separate tenant"), 900);
            await scene.ClickAsync(tenant, pauseAfter: 200);
            await HoldAsync(scene, tenant, 1100);
            await ClickAndWaitAsync(scene, Btn(scene, "Save"), 400);
        });
    }

    private static async Task RegisterAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, ToolsHref, CreateHref);
        await scene.OpenAsync(CourseHref);
        await scene.StartCaptureAsync();

        await scene.StepAsync("reg-1", async () =>
        {
            await OpenAsync(scene, "Learning");
            await GoAsync(scene, Link(scene, ToolsHref));
            await HoldAsync(scene, Text(scene, "No LTI tool is registered yet."), 800);
            await GoAsync(scene, Btn(scene, "Add External Tool"));
            await HideKeySetPlaceholderAsync(scene);
            var name = Field(scene, "Name");
            await scene.ClickAsync(name, pauseAfter: 100);
            await scene.TypeAsync(name, "Virtual Warehouse Lab", 25);
            await HoldAsync(scene, Hint(name), 900);
            var notes = Field(scene, "Description");
            await scene.ClickAsync(notes, pauseAfter: 100);
            await scene.TypeAsync(notes, "Fabrikam's warehouse simulator. Contact: support@example.com.", 12);
            await HoldAsync(scene, Field(scene, "Enabled"), 900);
        });

        await scene.StepAsync("reg-2", async () =>
        {
            var id = Field(scene, "ClientId");
            await id.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(id, pauseAfter: 100);
            await scene.TypeAsync(id, "virtual-warehouse-lab", 30);
            await HoldAsync(scene, Hint(id), 4500);
        });

        await scene.StepAsync("reg-3", async () =>
        {
            var uris = Field(scene, "RedirectUris");
            await scene.ClickAsync(uris, pauseAfter: 100);
            await scene.TypeAsync(uris, "https://lab.example.com/lti/launch", 25);
            await HoldAsync(scene, Hint(uris), 5000);
        });

        await scene.StepAsync("reg-4", async () =>
        {
            var jwks = Field(scene, "JwksUrl");
            await HoldAsync(scene, jwks, 1000);
            await HoldAsync(scene, Hint(jwks), 3800);
            var keys = Field(scene, "KeySet");
            await HoldAsync(scene, keys, 1000);
            await HoldAsync(scene, Hint(keys), 4800);
        });

        await scene.StepAsync("reg-5", async () =>
        {
            var deployment = Field(scene, "DeploymentId");
            await deployment.ScrollIntoViewIfNeededAsync();
            await HoldAsync(scene, deployment, 1000);
            await HoldAsync(scene, Hint(deployment), 2500);
            var login = Field(scene, "LoginInitiationUrl");
            await scene.ClickAsync(login, pauseAfter: 100);
            await scene.TypeAsync(login, "https://lab.example.com/lti/login", 20);
            var target = Field(scene, "TargetLinkUri");
            await scene.ClickAsync(target, pauseAfter: 100);
            await scene.TypeAsync(target, "https://lab.example.com/lti/launch", 20);
            await HoldAsync(scene, target, 1500);
        });

        await scene.StepAsync("reg-6", async () =>
        {
            var deep = Field(scene, "DeepLinkingUrl");
            await deep.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(deep, pauseAfter: 100);
            await scene.TypeAsync(deep, "https://lab.example.com/lti/deep-link", 20);
            var custom = Field(scene, "CustomParameters");
            await scene.ClickAsync(custom, pauseAfter: 100);
            await scene.TypeAsync(custom, "level=beginner", 40);
            await HoldAsync(scene, Hint(custom), 3500);
        });
    }

    private static async Task PrivacyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, ToolsHref);
        await scene.Page.GotoAsync(scene.BaseUrl + CreateHref, new() { WaitUntil = WaitUntilState.NetworkIdle });
        await FillToolQuietlyAsync(scene);
        await HideKeySetPlaceholderAsync(scene);
        await Text(scene, "Privacy and Services").ScrollIntoViewIfNeededAsync();
        await scene.Page.EvaluateAsync("() => { const h = [...document.querySelectorAll('.card-header, h2, h3, h4')].find(e => e.textContent.trim().startsWith('Privacy and Services')); if (h) { h.scrollIntoView({ block: 'start' }); window.scrollBy(0, -90); } }");
        await scene.Page.Mouse.MoveAsync(900, 500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("prv-1", async () =>
        {
            var level = Field(scene, "PrivacyLevel");
            await HoldAsync(scene, level, 700);
            await ShowListAsync(level, 3);
            await HoldAsync(scene, level, 3500);
            await scene.ClickAsync(OptionOf(level, "The id and the person's name"), pauseAfter: 600);
            await HideListAsync(level);
            await HoldAsync(scene, level, 1500);
        });

        await scene.StepAsync("prv-2", async () =>
        {
            await HoldAsync(scene, Text(scene, "The tool always gets an id made for it"), 6500);
        });

        await scene.StepAsync("prv-3", async () =>
        {
            var roster = Field(scene, "AllowNamesAndRoles");
            await roster.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(roster, pauseAfter: 400);
            await HoldAsync(scene, Hint(roster), 2500);
            var grades = Field(scene, "AllowGrades");
            await grades.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(grades, pauseAfter: 400);
            await HoldAsync(scene, Hint(grades), 2800);
            await SubmitAsync(scene, Btn(scene, "Save"));
            try { await HoldAsync(scene, Text(scene, "The tool has been registered."), 1500); } catch (TimeoutException) { await scene.PauseAsync(1500); } catch (PlaywrightException) { await scene.PauseAsync(1500); }
        });
    }

    private static async Task PlatformAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        // Off camera: the tool is registered, so that the clip starts on the list with the site's message.
        await WarmAsync(scene, ToolsHref);
        await scene.Page.GotoAsync(scene.BaseUrl + CreateHref, new() { WaitUntil = WaitUntilState.NetworkIdle });
        await FillToolQuietlyAsync(scene);
        await Field(scene, "PrivacyLevel").SelectOptionAsync(new SelectOptionValue { Label = "The id and the person's name" });
        await Field(scene, "AllowNamesAndRoles").CheckAsync();
        await Field(scene, "AllowGrades").CheckAsync();
        await Btn(scene, "Save").ClickAsync();
        await scene.Page.WaitForURLAsync(url => !url.Contains("/create", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.Page.Mouse.MoveAsync(900, 500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("plt-1", async () =>
        {
            await HoldAsync(scene, Text(scene, "The tool has been registered."), 1500);
            await GoAsync(scene, scene.Page.Locator("main a[href*='/Admin/learning/external-tools/edit/']").Locator("visible=true").First);
            await scene.Page.EvaluateAsync("() => { const h = [...document.querySelectorAll('*')].find(e => e.children.length === 0 && e.textContent.trim() === 'Platform Details'); if (h) { h.scrollIntoView({ block: 'start' }); window.scrollBy(0, -90); } }");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("plt-2", async () =>
        {
            var card = scene.Page.Locator(".card").Filter(new() { HasTextString = "Platform Details" }).Last;
            foreach (var label in new[] { "Issuer", "Client ID", "Deployment ID", "Authorization endpoint", "Token endpoint", "Platform JWKS URL", "Deep Linking return URL" })
            {
                var text = card.GetByText(label, new() { Exact = true }).First;
                await HoldAsync(scene, text, label == "Token endpoint" ? 1900 : 1100);
            }
        });

        await scene.StepAsync("plt-3", async () =>
        {
            var card = scene.Page.Locator(".card").Filter(new() { HasTextString = "Platform Details" }).Last;
            var issuer = card.Locator("input").First;
            await issuer.ScrollIntoViewIfNeededAsync();
            await scene.MoveToAsync(issuer);
            await issuer.ClickAsync(new() { ClickCount = 3 });
            await scene.PauseAsync(1500);
            await GoAsync(scene, Btn(scene, "Cancel"));
            await scene.PauseAsync(500);
        });
    }

    private static ILocator ToolRow(Scene scene, string text) => scene.Page.Locator("li.list-group-item, tr, .list-group-item").Filter(new() { HasTextString = text }).First;

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, ToolsHref, "/Admin/Roles/Index", "/Admin/Roles/Edit/Learning%20Administrator");
        await scene.OpenAsync(ToolsHref);
        await scene.StartCaptureAsync();

        await scene.StepAsync("lst-1", async () =>
        {
            var lab = ToolRow(scene, "Virtual Warehouse Lab");
            foreach (var badge in new[] { "virtual-warehouse-lab", "Deep Linking", "Roster", "Grades" })
            {
                await HoldAsync(scene, lab.Locator(".badge").Filter(new() { HasTextString = badge }).First, 900);
            }

            var publisher = ToolRow(scene, "Publisher Exercises");
            await HoldAsync(scene, publisher.Locator(".badge").Filter(new() { HasTextString = "publisher-exercises" }).First, 900);
            var search = scene.Page.Locator("input[type='search'], input[placeholder*='Search']").Locator("visible=true").First;
            await scene.ClickAsync(search, pauseAfter: 100);
            await scene.TypeAsync(search, "lab", 60);
            await search.PressAsync("Enter");
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 200);
            await scene.PauseAsync(900);
            await search.FillAsync(string.Empty);
            await search.PressAsync("Enter");
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 200);
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("lst-2", async () =>
        {
            await GoAsync(scene, ToolRow(scene, "Publisher Exercises").GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            var enabled = Field(scene, "Enabled");
            await HoldAsync(scene, Hint(enabled), 1800);
            await scene.ClickAsync(enabled, pauseAfter: 500);
            await SubmitAsync(scene, Btn(scene, "Save"));
            await HoldAsync(scene, ToolRow(scene, "Publisher Exercises").Locator(".badge").Filter(new() { HasTextString = "Disabled" }).First, 2500);
        });

        await scene.StepAsync("lst-3", async () =>
        {
            await scene.ClickAsync(ToolRow(scene, "Publisher Exercises").GetByRole(AriaRole.Link, new() { Name = "Delete" }).First, pauseAfter: 300);
            await scene.OffCameraAsync(async () => await scene.Page.Locator(".modal.show").First.WaitForAsync(), 200);
            await HoldAsync(scene, Text(scene, "Are you sure you want to remove this tool?"), 3500);
            await scene.ClickAsync(Btn(scene, "Cancel"), pauseAfter: 800);
        });

        await scene.StepAsync("lst-4", async () =>
        {
            await OpenAsync(scene, "Access Control");
            await GoAsync(scene, Link(scene, "/Admin/Roles/Index"));
            await GoAsync(scene, scene.Page.Locator("main a[href$='/Admin/Roles/Edit/Learning%20Administrator']").Locator("visible=true").First);
            var search = scene.Page.Locator("#search-box");
            await scene.ClickAsync(search, pauseAfter: 200);
            await scene.TypeAsync(search, "external", 50);
            await scene.PauseAsync(700);
            await scene.Page.EvaluateAsync("() => { const h = [...document.querySelectorAll('h1,h2,h3,h4,legend')].find(e => e.textContent.trim().startsWith('External Tools')); if (h) { h.scrollIntoView({ block: 'start' }); window.scrollBy(0, -200); } }");
            await HoldAsync(scene, Text(scene, "Manage external tools"), 3500);
        });
    }
}

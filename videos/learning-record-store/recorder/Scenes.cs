using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Learning Record Store video, one method per "clip" of storyboard.json. The site is seeded outside the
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
        ("03-list", ListAsync),
        ("04-statement", StatementAsync),
        ("05-clients", ClientsAsync),
        ("06-automation", AutomateAsync),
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
    private const string StatementsHref = "/Admin/learning/statements";
    private const string PassedHref = "/Admin/learning/statements?Options.Verb=http%3A%2F%2Fadlnet.gov%2Fexpapi%2Fverbs%2Fpassed";

    private static ILocator Row(Scene scene, params string[] texts)
    {
        var row = scene.Page.Locator("li.list-group-item.item");

        foreach (var text in texts)
        {
            row = row.Filter(new() { HasTextString = text });
        }

        return row.First;
    }

    private static ILocator Badge(ILocator scope, string text) => scope.Locator(".badge").Filter(new() { HasTextString = text }).First;

    // The card with the statement's own text is never shown: its body is hidden, its header and hint stay.
    private static Task HideStatementJsonAsync(Scene scene) => scene.Page.EvaluateAsync("() => { for (const e of document.querySelectorAll('main pre, main textarea')) { e.style.display = 'none'; } }");

    // The statement's own text is never shown: a style rule applied to every page of the clip hides the card's body before it is drawn.
    private static Task HideStatementTextAlwaysAsync(Scene scene) => scene.Page.Context.AddInitScriptAsync("(() => { const add = () => { if (!document.documentElement) { return false; } const s = document.createElement('style'); s.textContent = 'main pre { display: none !important; }'; document.documentElement.appendChild(s); return true; }; if (!add()) { const o = new MutationObserver(() => { if (add()) { o.disconnect(); } }); o.observe(document, { childList: true }); } })();");

    private static async Task SearchAsync(Scene scene, string actor)
    {
        var search = scene.Page.Locator("#Options_Actor");
        await scene.ClickAsync(search, pauseAfter: 200);
        await scene.TypeAsync(search, actor, 30);
        await SubmitAsync(scene, search.Locator("xpath=following::button[1]"));
        await scene.PauseAsync(600);
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, StatementsHref);
        await scene.OpenAsync(CourseHref);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ls-1", async () =>
        {
            await OpenAsync(scene, "Learning");
            await GoAsync(scene, Link(scene, StatementsHref));
            await HoldAsync(scene, Text(scene, "Learning Statements"), 700);
            var row = Row(scene, "sofia.reyes", "passed");
            await HoldAsync(scene, row.Locator("a").First, 2600);
            await HoldAsync(scene, Text(scene, "http://adlnet.gov/expapi/verbs/passed"), 2600);
            await scene.Page.Mouse.MoveAsync(900, 600);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("ls-2", async () =>
        {
            var sofia = Row(scene, "sofia.reyes", "passed");
            await HoldAsync(scene, Badge(sofia, "Success"), 1300);
            await HoldAsync(scene, Badge(sofia, "Complete"), 1000);
            await HoldAsync(scene, Badge(sofia, "92%"), 1100);
            var marcus = Row(scene, "marcus.hill", "failed");
            await HoldAsync(scene, Badge(marcus, "No success"), 1500);
            var jamie = Row(scene, "jamie.chen", "initialized");
            await HoldAsync(scene, Badge(jamie, "4f450a01"), 1800);
            await HoldAsync(scene, Badge(sofia, "12/6/2026"), 2200);
        });

        await scene.StepAsync("ls-3", async () =>
        {
            await SearchAsync(scene, "marcus.hill");
            await HoldAsync(scene, Badge(Row(scene, "completed"), "Voided"), 1300);
        });

        await scene.StepAsync("ls-4", async () =>
        {
            await GoAsync(scene, Btn(scene, "Clear"));
            var verb = scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "Any verb" }).First;
            await scene.ClickAsync(verb, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show li").Filter(new() { HasTextRegex = new Regex("^[ ]*passed[ ]*$") }).First, pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url.Contains("Verb=", StringComparison.OrdinalIgnoreCase), new() { Timeout = 30000 }), 300);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, scene.Page.Locator("input[name='Options.Activity']"), 1800);
            await HoldAsync(scene, scene.Page.Locator("input[name='Options.Registration']"), 1800);
        });

        await scene.StepAsync("ls-5", async () =>
        {
            var from = scene.Page.Locator("input[name='Options.From']");
            var to = scene.Page.Locator("input[name='Options.To']");
            await HoldAsync(scene, from, 800);
            await HoldAsync(scene, to, 800);
            await from.FillAsync("2026-12-06");
            await to.FillAsync("2026-12-06");
            await scene.PauseAsync(300);
            await SubmitAsync(scene, Btn(scene, "Filter"));
            await scene.PauseAsync(500);
            await GoAsync(scene, Btn(scene, "Clear"));
            await scene.PauseAsync(300);
        });
    }

    private static async Task StatementAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await HideStatementTextAlwaysAsync(scene);
        await WarmAsync(scene, StatementsHref, "/Admin/learning/statements/a1afcead-7dc6-471a-8f7c-9661aed58945", "/Admin/learning/statements?Options.Registration=4f450a01-2331-4263-8ef4-a235cccd2eaf");
        await scene.OpenAsync(PassedHref);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sv-1", async () =>
        {
            await GoAsync(scene, Row(scene, "jamie.chen").GetByRole(AriaRole.Link, new() { Name = "View" }).First);
            await HideStatementJsonAsync(scene);
            await HoldAsync(scene, Text(scene, "Statement id"), 1500);
            await HoldAsync(scene, scene.Page.GetByText("Verb", new() { Exact = true }).First, 1500);
            await HoldAsync(scene, scene.Page.GetByText("Object", new() { Exact = true }).First, 1500);
            await HoldAsync(scene, scene.Page.GetByText("Stored", new() { Exact = true }).First, 1400);
            await HoldAsync(scene, scene.Page.GetByText("Timestamp", new() { Exact = true }).First, 1500);
            await HoldAsync(scene, scene.Page.GetByText("Stored by", new() { Exact = true }).First, 1600);
        });

        await scene.StepAsync("sv-2", async () =>
        {
            await HoldAsync(scene, scene.Page.GetByText("Registration", new() { Exact = true }).First, 800);
            await GoAsync(scene, scene.Page.Locator("main a[href*='Options.Registration']").Locator("visible=true").First);
            await scene.PauseAsync(500);
            var rows = scene.Page.Locator("li.list-group-item.item");
            var count = await rows.CountAsync();

            for (var i = count - 1; i >= Math.Max(0, count - 6); i--)
            {
                await scene.MoveToAsync(rows.Nth(i));
                await scene.PauseAsync(450);
            }
        });

        await scene.StepAsync("sv-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GoBackAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
                await HideStatementJsonAsync(scene);
            }, 200);
            await HoldAsync(scene, Text(scene, "Statement as stored"), 2600);
            await HoldAsync(scene, Text(scene, "The times inside the statement are in UTC"), 3200);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("sv-4", async () =>
        {
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(scene.BaseUrl + StatementsHref, new() { WaitUntil = WaitUntilState.NetworkIdle }), 200);
            await SearchAsync(scene, "marcus.hill");
            var row = Row(scene, "completed");
            await HoldAsync(scene, Badge(row, "Voided"), 1300);
            await GoAsync(scene, row.GetByRole(AriaRole.Link, new() { Name = "View" }).First);
            await HideStatementJsonAsync(scene);
            await HoldAsync(scene, Text(scene, "Voided by"), 1100);
            await GoAsync(scene, scene.Page.Locator("main a[href*='/Admin/learning/statements/']").Last);
            await HideStatementJsonAsync(scene);
            await HoldAsync(scene, Text(scene, "Voids"), 1500);
        });
    }

    private static async Task ClientsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await HideStatementTextAlwaysAsync(scene);
        await WarmAsync(scene, "/Admin/Roles/Index", "/Admin/Roles/Edit/LRS%20Client", "/Admin/OpenId/Application", StatementsHref);
        await scene.OpenAsync(CourseHref);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cl-1", async () =>
        {
            await OpenAsync(scene, "Access Control");
            await GoAsync(scene, Link(scene, "/Admin/Roles/Index"));
            await HoldAsync(scene, Text(scene, "LRS Client"), 1200);
            await GoAsync(scene, scene.Page.Locator("main a[href$='/Admin/Roles/Edit/LRS%20Client']").Locator("visible=true").First);
            await scene.PauseAsync(600);
            await scene.Page.EvaluateAsync("() => { const h = [...document.querySelectorAll('h1,h2,h3,h4,legend')].find(e => e.textContent.trim().startsWith('Learning Record Store')); if (h) { h.scrollIntoView({ block: 'start' }); window.scrollBy(0, -200); } }");
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("cl-2", async () =>
        {
            await HoldAsync(scene, Text(scene, "Write learning statements to the Learning Record Store"), 3000);
            await HoldAsync(scene, Text(scene, "Read the learning statements the client stored"), 3300);
            await HoldAsync(scene, Text(scene, "Read all learning statements of the Learning Record Store"), 3300);
        });

        await scene.StepAsync("cl-3", async () =>
        {
            await HoldAsync(scene, Text(scene, "Manage the documents of the Learning Record Store"), 4200);
            await scene.Page.Mouse.MoveAsync(900, 650);
            await scene.PauseAsync(5000);
        });

        await scene.StepAsync("cl-4", async () =>
        {
            await OpenAsync(scene, "Access Control", "OpenID Connect");
            await GoAsync(scene, Link(scene, "/Admin/OpenId/Application"));
            await GoAsync(scene, scene.Page.Locator("main a[href*='/Admin/OpenId/Application/Edit']").Locator("visible=true").First);
            await HoldAsync(scene, scene.Page.Locator("#ClientId"), 1800);
            await HoldAsync(scene, scene.Page.Locator("#ClientSecret"), 1800);
            await HoldAsync(scene, scene.Page.Locator("#AllowClientCredentialsFlow"), 1800);
            var role = scene.Page.Locator("label").Filter(new() { HasTextRegex = new Regex("^[ ]*LRS Client[ ]*$") }).First;
            await HoldAsync(scene, role, 3200);
        });

        await scene.StepAsync("cl-5", async () =>
        {
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(scene.BaseUrl + StatementsHref, new() { WaitUntil = WaitUntilState.NetworkIdle }), 200);
            await GoAsync(scene, Row(scene, "sofia.reyes", "passed").GetByRole(AriaRole.Link, new() { Name = "View" }).First);
            await HideStatementJsonAsync(scene);
            await HoldAsync(scene, Text(scene, "warehouse-simulator"), 2800);
            await scene.PauseAsync(600);
        });
    }

    private static ILocator Card2(Scene scene, string title) => scene.Page.Locator("button.wfd-toolbox-card").Filter(new() { HasTextString = title }).First;

    private static async Task AutomateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/DeploymentPlan/Display/38", "/Admin/reports/builder/create");
        await scene.OpenAsync("/Admin/Workflows/Types/Edit/43");
        await scene.Page.WaitForTimeoutAsync(1500);
        var learning = scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex("^[ ]*Learning[ ]*[0-9]+[ ]*$") }).First;
        await learning.ClickAsync();
        await scene.Page.WaitForTimeoutAsync(500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("wf-1", async () =>
        {
            await scene.ClickAsync(Card2(scene, "Learning Statement Stored"), pauseAfter: 300);
            var field = scene.Page.Locator(".modal.show textarea, .wfd-editor textarea, form textarea").First;
            await scene.TypeAsync(field, "http://adlnet.gov/expapi/verbs/failed", 10);
            await HoldAsync(scene, Hint(field), 2200);
            await ClickAndWaitAsync(scene, Btn(scene, "Apply"), 300);
        });

        await scene.StepAsync("dep-1", async () =>
        {
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/DeploymentPlan/Display/38", new() { WaitUntil = WaitUntilState.NetworkIdle }), 200);
            await scene.ClickAsync(Btn(scene, "Add Step"), pauseAfter: 300);
            await scene.TypeAsync(scene.Page.Locator("input[placeholder='Filter']"), "statements", 20);
            await HoldAsync(scene, scene.Page.Locator("h4.card-title").Filter(new() { HasTextString = "Learning statements" }).First.Locator("xpath=ancestor::div[contains(@class,'card')][1]"), 1800);
            await GoAsync(scene, scene.Page.Locator("a.btn[href*='LearningStatementsDeploymentStep']").First);
            await HoldAsync(scene, Text(scene, "Exports every xAPI statement of the Learning Record Store"), 3800);
        });

        await scene.StepAsync("rb-1", async () =>
        {
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(scene.BaseUrl + "/admin/reports/builder/create", new() { WaitUntil = WaitUntilState.NetworkIdle }), 200);
            await scene.Page.WaitForTimeoutAsync(1500);
            await scene.ClickAsync(Btn(scene, "Add data set"), pauseAfter: 400);
            await HoldAsync(scene, Text(scene, "Learning statements"), 1800);
            await scene.PauseAsync(300);
            var card = scene.Page.Locator(".modal.show .card").Filter(new() { HasTextString = "Learning statements" }).Last;
            await scene.ClickAsync(card.Locator("button").Filter(new() { HasTextString = "Add" }).First, pauseAfter: 100);
            await scene.OffCameraAsync(async () => await Text(scene, "Actor account").WaitForAsync(new() { Timeout = 20000 }), 300);
            await scene.PauseAsync(2500);
        });
    }
}

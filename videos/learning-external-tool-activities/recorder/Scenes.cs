using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the External Tools: Activities video, one method per "clip" of storyboard.json. The site is seeded outside the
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
        ("03-item", ItemAsync),
        ("04-pick", PickAsync),
        ("05-learner", LearnerAsync),
        ("07-automation", AutomateAsync),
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
    private const string CourseId = "4jwqwey8acsrjxswswakkatkd5";
    private const string CourseItems = "/Admin/Contents/ContentItems/" + CourseId + "/Display";
    private const string CourseEdit = "/Admin/Contents/ContentItems/" + CourseId + "/Edit";
    private const string ToolsHref = "/Admin/learning/external-tools";

    private static ILocator Part(Scene scene, string name) => scene.Page.Locator("#ExternalToolItemPart_" + name);

    private static ILocator Item(Scene scene, string name) => scene.Page.Locator("#CourseItemPart_" + name);

    private static async Task ItemAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, CourseItems);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("act-1", async () =>
        {
            await OpenAsync(scene, "Learning");
            await GoAsync(scene, Link(scene, CourseHref));
            var row = RowOfText(scene, "Workplace Safety Basics");
            await GoAsync(scene, row.GetByRole(AriaRole.Link, new() { Name = "List Items" }).First);
            await scene.ClickAsync(scene.Page.Locator("main a:text-is('New')").First, pauseAfter: 500);
            await GoAsync(scene, scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "External tool" }).First);
            var title = scene.Page.Locator("#TitlePart_Title");
            await scene.ClickAsync(title, pauseAfter: 100);
            await scene.TypeAsync(title, "Virtual Warehouse Lab: Loading Dock", 8);
            var intro = scene.Page.Locator(".trumbowyg-editor").First;
            await scene.ClickAsync(intro, pauseAfter: 100);
            await intro.FillAsync("Practice loading a truck in the simulator. Your score comes back to this course.");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("act-2", async () =>
        {
            var tool = Part(scene, "ToolId");
            await tool.ScrollIntoViewIfNeededAsync();
            await HoldAsync(scene, tool, 600);
            await ShowListAsync(tool, 4);
            await HoldAsync(scene, tool, 1800);
            await scene.ClickAsync(OptionOf(tool, "Virtual Warehouse Lab"), pauseAfter: 400);
            await HideListAsync(tool);
            await HoldAsync(scene, Hint(tool), 1800);
            var target = Part(scene, "TargetLinkUri");
            await scene.ClickAsync(target, pauseAfter: 100);
            await scene.TypeAsync(target, "https://lab.example.com/lti/launch/loading-dock", 15);
            await HoldAsync(scene, Hint(target), 2600);
        });

        await scene.StepAsync("act-3", async () =>
        {
            var custom = Part(scene, "CustomParameters");
            await custom.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(custom, pauseAfter: 100);
            await scene.TypeAsync(custom, "scenario=loading-dock", 40);
            await HoldAsync(scene, Hint(custom), 5200);
        });

        await scene.StepAsync("act-4", async () =>
        {
            var max = Part(scene, "ScoreMaximum");
            await max.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(max, pauseAfter: 100);
            await scene.TypeAsync(max, "100", 60);
            await HoldAsync(scene, Hint(max), 4200);
            var label = Part(scene, "LineItemLabel");
            await scene.ClickAsync(label, pauseAfter: 100);
            await scene.TypeAsync(label, "Loading Dock", 40);
            await HoldAsync(scene, Hint(label), 2800);
        });

        await scene.StepAsync("act-5", async () =>
        {
            var mode = Item(scene, "CompletionMode");
            await mode.ScrollIntoViewIfNeededAsync();
            await HoldAsync(scene, mode, 1200);
            var gradable = Item(scene, "Gradable");
            await scene.ClickAsync(gradable, pauseAfter: 300);
            var weight = Item(scene, "Weight");
            await weight.FillAsync("1");
            await HoldAsync(scene, weight, 900);
            var pass = Item(scene, "PassMark");
            await scene.ClickAsync(pass, pauseAfter: 100);
            await scene.TypeAsync(pass, "70", 80);
            await scene.PauseAsync(500);
            await SubmitAsync(scene, scene.Page.Locator("button.publish, button[name='submit.Publish']").First);
            await scene.PauseAsync(1200);
        });
    }

    private static async Task PickAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, CourseHref, CourseEdit);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dl-1", async () =>
        {
            await OpenAsync(scene, "Learning");
            await GoAsync(scene, Link(scene, CourseHref));
            var row = RowOfText(scene, "Workplace Safety Basics");
            await GoAsync(scene, row.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            var heading = Text(scene, "Content from external tools");
            await heading.ScrollIntoViewIfNeededAsync();
            await scene.Page.EvaluateAsync("() => { const h = [...document.querySelectorAll('*')].find(e => e.children.length === 0 && e.textContent.trim() === 'Content from external tools'); if (h) { h.scrollIntoView({ block: 'center' }); } }");
            await scene.PauseAsync(600);
            await HoldAsync(scene, heading, 1500);
            await HoldAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Pick From Virtual Warehouse Lab" }).First, 2500);
        });

        await scene.StepAsync("dl-2", async () =>
        {
            var button = scene.Page.Locator("a").Filter(new() { HasTextString = "Pick From Virtual Warehouse Lab" }).First;
            await HoldAsync(scene, Text(scene, "Pick activities in a tool"), 2400);
            await scene.MoveToAsync(button);
            await scene.PauseAsync(1800);
        });
    }

    private static async Task AutomateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/DeploymentPlan/Display/46");
        await scene.OpenAsync("/Admin/Workflows/Types/Edit/48");
        await scene.Page.WaitForTimeoutAsync(1500);
        var learning = scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex("^[ ]*Learning[ ]*[0-9]+[ ]*$") }).First;
        await learning.ClickAsync();
        await scene.Page.WaitForTimeoutAsync(500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("wf-1", async () =>
        {
            await scene.ClickAsync(Card2(scene, "External Score Received"), pauseAfter: 300);
            var field = scene.Page.Locator(".modal.show textarea, .wfd-editor textarea, form textarea").First;
            await scene.TypeAsync(field, "FullyGraded", 40);
            await HoldAsync(scene, Hint(field), 3200);
            await ClickAndWaitAsync(scene, Btn(scene, "Apply"), 300);
        });

        await scene.StepAsync("dep-1", async () =>
        {
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/DeploymentPlan/Display/46", new() { WaitUntil = WaitUntilState.NetworkIdle }), 200);
            await scene.ClickAsync(Btn(scene, "Add Step"), pauseAfter: 300);
            await scene.TypeAsync(scene.Page.Locator("input[placeholder='Filter']"), "external", 20);
            await HoldAsync(scene, scene.Page.Locator("h4.card-title").Filter(new() { HasTextString = "External tools" }).First.Locator("xpath=ancestor::div[contains(@class,'card')][1]"), 1500);
            await GoAsync(scene, scene.Page.Locator("a.btn[href*='LearningExternalToolsDeploymentStep']").First);
            await HoldAsync(scene, Text(scene, "Exports every LTI external tool"), 4500);
        });
    }


    // The administrator turns the tool on or off in a session of its own (off camera), so the learner's page stays as it is.
    private static async Task SetToolEnabledAsync(IBrowser browser, bool enabled)
    {
        await using var context = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1536, Height = 864 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync(BaseUrl + ToolsHref, new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.Locator("main a[href*='/Admin/learning/external-tools/edit/']").Filter(new() { HasTextString = "Virtual Warehouse Lab" }).First.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var box = page.Locator("#ExternalTool_Enabled");

        if (await box.IsCheckedAsync() != enabled)
        {
            await box.SetCheckedAsync(enabled);
        }

        await page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).First.ClickAsync();
        await page.WaitForURLAsync(url => !url.Contains("/edit/", StringComparison.OrdinalIgnoreCase));
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private static async Task LearnerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await SignInQuietlyAsync(scene, "jamie.chen");
        await scene.Page.GotoAsync(scene.BaseUrl + "/courses/workplace-safety-basics", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.GetByRole(AriaRole.Link, new() { Name = "Virtual Warehouse Lab: Loading Dock" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var itemUrl = scene.Page.Url;
        await scene.Page.Mouse.MoveAsync(900, 600);
        await scene.PauseAsync(300);
        await scene.StartCaptureAsync();

        var launch = scene.Page.Locator("a[href*='/learning/lti/launch/']").First;

        await scene.StepAsync("ln-1", async () =>
        {
            await HoldAsync(scene, Text(scene, "To do: Receive a grade"), 1500);
            await HoldAsync(scene, scene.Page.Locator("main").GetByText("Virtual Warehouse Lab", new() { Exact = true }).Locator("visible=true").Last, 1800);
            await HoldAsync(scene, Text(scene, "The activity opens in the tool, in a new window."), 2600);
            await HoldAsync(scene, launch, 2500);
        });

        await scene.StepAsync("ln-2", async () =>
        {
            await scene.MoveToAsync(launch);
            await scene.PauseAsync(3800);
            await scene.Page.Mouse.MoveAsync(900, 600);
            await scene.PauseAsync(3800);
        });

        await scene.OffCameraAsync(async () => await SetToolEnabledAsync(browser, false), 200);

        await scene.StepAsync("ln-3", async () =>
        {
            await launch.EvaluateAsync("e => e.removeAttribute('target')");
            await GoAsync(scene, launch);
            await HoldAsync(scene, Text(scene, "This activity is not available right now."), 1700);
            await GoAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Back to my learning" }).First);
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(itemUrl, new() { WaitUntil = WaitUntilState.NetworkIdle }), 200);
            await HoldAsync(scene, Text(scene, "This activity is not available right now."), 2300);
        });

        await scene.OffCameraAsync(async () => await SetToolEnabledAsync(browser, true), 200);
    }

    private static ILocator Card2(Scene scene, string title) => scene.Page.Locator("button.wfd-toolbox-card").Filter(new() { HasTextString = title }).First;
}

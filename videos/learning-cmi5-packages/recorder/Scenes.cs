using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the cmi5 Courses video, one method per "clip" of storyboard.json. The site is seeded outside the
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
        ("03-import", ImportAsync),
        ("04-learner", LearnerAsync),
        ("05-statements", StatementsAsync),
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
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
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
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 150);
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

    // Picks the media file in the Select Media dialog (on or off camera: the same clicks).

    private const string CourseId = "4jwqwey8acsrjxswswakkatkd5";
    private const string CourseHref = "/Admin/Contents/ContentItems/Course";
    private const string PackageDir = "C:/cavideo/r4/L5/pkgs/";
    private const string NewPackageHref = "/Admin/Contents/ContentTypes/LearningPackage/Create?ListPart.ContainerId=" + CourseId + "&ListPart.ContainerContentType=Course&ListPart.ContentType=LearningPackage&ListPart.EnableOrdering=False&returnUrl=%2FAdmin%2FContents%2FContentItems%2F" + CourseId + "%2FDisplay";
    private static string CourseItems => "/Admin/Contents/ContentItems/" + CourseId + "/Display";

    private static ILocator RowOfText(Scene scene, string text) => scene.Page.Locator("tr, li.list-group-item").Filter(new() { HasTextString = text }).First;

    // The editor of a course item, opened from the course's list of items (off camera).
    private static async Task OpenItemEditorQuietlyAsync(Scene scene, string title)
    {
        await scene.Page.GotoAsync(scene.BaseUrl + CourseItems, new() { WaitUntil = WaitUntilState.NetworkIdle });
        var row = RowOfText(scene, title);
        await row.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    // A new Learning package, saved as a draft with its editor still open (off camera).
    private static async Task CreatePackageQuietlyAsync(Scene scene, string title)
    {
        await scene.Page.GotoAsync(scene.BaseUrl + NewPackageHref, new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("#TitlePart_Title").FillAsync(title);
        await scene.Page.Locator("button.draft").First.Locator("xpath=following-sibling::button[contains(@class,'dropdown-toggle')]").ClickAsync();
        await scene.Page.Locator("button.draft-continue").ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private static async Task ImportAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, CourseItems, NewPackageHref);
        await CreatePackageQuietlyAsync(scene, "Spill Response");
        await scene.Page.Mouse.MoveAsync(900, 500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("c5-1", async () =>
        {
            await HoldAsync(scene, Text(scene, "No package is imported yet."), 1200);
            await GoAsync(scene, Btn(scene, "Import a Package"));
            await HoldAsync(scene, Text(scene, "Or a cmi5 course"), 2800);
            await HoldAsync(scene, Text(scene, "A .zip file of up to"), 1600);
        });

        await scene.StepAsync("c5-2", async () =>
        {
            await scene.Page.Locator("#package").SetInputFilesAsync(PackageDir + "spill-response.zip");
            await HoldAsync(scene, scene.Page.Locator("#package"), 1000);
            await SubmitAsync(scene, Btn(scene, "Import"));
            await HoldAsync(scene, Text(scene, "was imported with 2 AUs"), 2500);
        });

        await scene.StepAsync("c5-3", async () =>
        {
            await HoldAsync(scene, Text(scene, "spill-response.zip, 4 files."), 1300);
            await HoldAsync(scene, Text(scene, "https://contoso.example.com/cmi5/spill-response"), 1500);
            await HoldAsync(scene, Text(scene, "Assignable units"), 900);
            await HoldAsync(scene, Text(scene, "CompletedAndPassed"), 1400);
            await HoldAsync(scene, Text(scene, "Mastery 0.8"), 1000);
            await HoldAsync(scene, Text(scene, "kit.html"), 1400);
        });

        await scene.StepAsync("c5-4", async () =>
        {
            var frameBadge = scene.Page.Locator(".badge").Filter(new() { HasTextRegex = new Regex("^[ ]*Frame[ ]*$") }).First;
            await frameBadge.ScrollIntoViewIfNeededAsync();
            await scene.MoveToAsync(frameBadge);
            await scene.PauseAsync(1200);
            var windowBadge = scene.Page.Locator(".badge").Filter(new() { HasTextRegex = new Regex("^[ ]*Own window[ ]*$") }).First;
            await scene.MoveToAsync(windowBadge);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, Text(scene, "The item completes when the course is satisfied"), 3200);
        });

        await scene.StepAsync("c5-5", async () =>
        {
            await HoldAsync(scene, Text(scene, "Course item: Learning package"), 1800);
            await HoldAsync(scene, scene.Page.Locator("#CourseItemPart_CompletionMode"), 2200);
            await ClickAndWaitAsync(scene, scene.Page.Locator("button.publish, button[name='submit.Publish']").First, 1500);
        });
    }

    private static ILocator Unit(Scene scene, string title) => scene.Page.Locator("li, tr, .list-group-item, .card-body > div").Filter(new() { HasTextString = title }).Filter(new() { Has = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Launch" }) }).Last;

    private static async Task LearnerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await SignInQuietlyAsync(scene, "jamie.chen");
        await scene.Page.GotoAsync(scene.BaseUrl + "/courses/workplace-safety-basics", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.GetByRole(AriaRole.Link, new() { Name = "Spill Response" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.Page.WaitForTimeoutAsync(1000);
        await scene.Page.Mouse.MoveAsync(900, 500);
        await scene.StartCaptureAsync();

        var frame = scene.Page.FrameLocator("iframe.learning-package-frame");
        var launch = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Launch" });

        await scene.StepAsync("au-1", async () =>
        {
            await HoldAsync(scene, Text(scene, "The Three Steps"), 1500);
            await HoldAsync(scene, Text(scene, "Spill Kit Check"), 1500);
            await HoldAsync(scene, launch.First, 1800);
        });

        await scene.StepAsync("au-2", async () =>
        {
            await scene.ClickAsync(launch.First, pauseAfter: 300);
            await scene.OffCameraAsync(async () => await frame.Locator("h1").WaitForAsync(), 300);
            await scene.OffCameraAsync(async () => await frame.Locator("#finish:not([disabled])").WaitForAsync(), 100);
            await HoldAsync(scene, scene.Page.Locator("iframe.learning-package-frame"), 3500);
        });

        await scene.StepAsync("au-3", async () =>
        {
            await scene.ClickAsync(frame.Locator("#finish"), pauseAfter: 300);
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("Satisfied").First.WaitForAsync(), 300);
            await scene.Page.Mouse.MoveAsync(900, 500);
            await HoldAsync(scene, Text(scene, "Satisfied"), 1800);
            await HoldAsync(scene, Btn(scene, "Launch Again"), 1800);
        });

        await scene.StepAsync("au-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                var popupTask = scene.Page.Context.WaitForPageAsync();
                await launch.Last.ClickAsync();
                var popup = await popupTask;
                await popup.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await popup.Locator("#finish:not([disabled])").ClickAsync();
                await popup.WaitForURLAsync(url => url.Contains("/learning/cmi5/return", StringComparison.OrdinalIgnoreCase));
                await popup.CloseAsync();
                await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
                await scene.Page.Mouse.MoveAsync(900, 500);
            }, 300);
            await HoldAsync(scene, Text(scene, "You completed this item."), 1800);
            await HoldAsync(scene, Text(scene, "The package reports your progress itself"), 2600);
        });

        await scene.StepAsync("au-5", async () =>
        {
            var again = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Launch Again" });
            await scene.MoveToAsync(again.First);
            await scene.PauseAsync(1800);
            await scene.MoveToAsync(again.Last);
            await scene.PauseAsync(1800);
        });

        // Off camera, after the last step: an unfinished session of The Three Steps, abandoned by the next launch.
        await scene.Page.GetByRole(AriaRole.Button, new() { Name = "Launch Again" }).First.ClickAsync();
        await frame.Locator("#finish:not([disabled])").WaitForAsync();
        await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.GetByRole(AriaRole.Button, new() { Name = "Launch Again" }).First.ClickAsync();
        await frame.Locator("#finish:not([disabled])").WaitForAsync();
    }

    private static async Task StatementsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/learning/statements");
        await scene.OpenAsync(CourseHref);
        await scene.StartCaptureAsync();

        await scene.StepAsync("st-1", async () =>
        {
            await OpenAsync(scene, "Learning");
            await GoAsync(scene, Link(scene, "/Admin/learning/statements"));
            await HoldAsync(scene, Text(scene, "Learning Statements"), 800);
            await scene.Page.Mouse.MoveAsync(800, 300);
            await scene.Page.Mouse.WheelAsync(0, 250);
            await scene.PauseAsync(1500);
            await scene.Page.Mouse.WheelAsync(0, 400);
            await scene.PauseAsync(1500);
            await scene.Page.Mouse.WheelAsync(0, -650);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("st-2", async () =>
        {
            var row = scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = "completed" }).First;
            await HoldAsync(scene, row, 3500);
            var search = scene.Page.Locator("#Options_Actor");
            await scene.ClickAsync(search, pauseAfter: 200);
            await scene.TypeAsync(search, "jamie.chen", 40);
            await SubmitAsync(scene, search.Locator("xpath=following::button[1]"));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("st-3", async () =>
        {
            await GoAsync(scene, scene.Page.Locator("a.page-link").Filter(new() { HasTextRegex = new Regex("^[ ]*2[ ]*$") }).First);
            var row = scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = "passed" }).Filter(new() { HasTextString = "Success" }).First;
            await GoAsync(scene, row.GetByRole(AriaRole.Link, new() { Name = "View" }).First);
            await scene.Page.EvaluateAsync("() => { for (const c of document.querySelectorAll('.card')) { if (c.textContent.includes('Statement as stored') && !c.textContent.includes('Registration')) { c.style.display = 'none'; } } }");
            await HoldAsync(scene, scene.Page.GetByText("Verb", new() { Exact = true }).First, 1500);
            await HoldAsync(scene, scene.Page.GetByText("Object", new() { Exact = true }).First, 1700);
            await HoldAsync(scene, scene.Page.GetByText("Registration", new() { Exact = true }).First, 1500);
            await HoldAsync(scene, scene.Page.GetByText("Stored by", new() { Exact = true }).First, 1500);
        });
    }
}

using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Learning Packages (SCORM) video, one method per "clip" of storyboard.json. The site is seeded outside the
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
        ("04-settings", SettingsAsync),
        ("05-learner", LearnerAsync),
        ("06-record", RecordCardAsync),
        ("07-host", HostAsync),
        ("08-admin", AdminAsync),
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

    private static async Task ImportClipAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, CourseItems, NewPackageHref);
        await scene.OpenAsync(CourseHref);
        await OpenQuietlyAsync(scene, "Learning");
        await scene.StartCaptureAsync();

        await scene.StepAsync("imp-1", async () =>
        {
            await GoAsync(scene, RowOfText(scene, "Workplace Safety Basics").GetByRole(AriaRole.Link, new() { Name = "List Items" }).First);
            await scene.ClickAsync(Btn(scene, "New"), pauseAfter: 400);
            await GoAsync(scene, scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "Learning package" }).First);
            await scene.TypeAsync(scene.Page.Locator("#TitlePart_Title"), "Fire Extinguisher Basics", 30);
            await scene.TypeAsync(scene.Page.Locator(".trumbowyg-editor").First, "Learn the four steps of using a fire extinguisher, then answer one question.", 10);
            await scene.ClickAsync(scene.Page.Locator("button.draft").First.Locator("xpath=following-sibling::button[contains(@class,'dropdown-toggle')]"), pauseAfter: 300);
            await SubmitAsync(scene, scene.Page.Locator("button.draft-continue"));
        });

        await scene.StepAsync("imp-2", async () =>
        {
            await HoldAsync(scene, Text(scene, "No package is imported yet."), 1500);
            await HoldAsync(scene, Text(scene, "A .zip file of a SCORM 1.2"), 1800);
            await GoAsync(scene, Btn(scene, "Import a Package"));
        });

        await scene.StepAsync("imp-3", async () =>
        {
            await scene.Page.Locator("#package").SetInputFilesAsync(PackageDir + "fire-extinguisher-basics.zip");
            await HoldAsync(scene, scene.Page.Locator("#package"), 1500);
            await HoldAsync(scene, Text(scene, "A .zip file of up to"), 2800);
            await SubmitAsync(scene, Btn(scene, "Import"));
            await HoldAsync(scene, Text(scene, "was imported. Publish the item"), 1500);
        });

        await scene.StepAsync("imp-4", async () =>
        {
            await HoldAsync(scene, Text(scene, "fire-extinguisher-basics.zip, 2 files."), 1400);
            await HoldAsync(scene, Text(scene, "Detected from the package's manifest."), 1400);
            await HoldAsync(scene, Text(scene, "index.html"), 1400);
            await HoldAsync(scene, Text(scene, "From the manifest."), 1400);
            await HoldAsync(scene, scene.Page.GetByText(new Regex("[0-9]+/[0-9]+/20[0-9][0-9]")).First, 1400);
        });

        await scene.StepAsync("imp-5", async () =>
        {
            await HoldAsync(scene, Btn(scene, "Import Another Package"), 2200);
            await HoldAsync(scene, Text(scene, "The import goes into a draft"), 2500);
        });
    }

    private static Task ImportAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations) => ImportClipAsync(browser, directory, durations);

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenItemEditorQuietlyAsync(scene, "Fire Extinguisher Basics");
        await scene.Page.Mouse.MoveAsync(900, 500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await HoldAsync(scene, Text(scene, "How learners run it"), 1200);
            await HoldAsync(scene, Text(scene, "Open in a new window"), 1500);
            await HoldAsync(scene, Text(scene, "The package runs in a window of its own"), 2000);
        });

        await scene.StepAsync("set-2", async () =>
        {
            var attempts = scene.Page.Locator("#LearningPackagePart_MaxAttempts");
            await attempts.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(attempts, pauseAfter: 200);
            await scene.TypeAsync(attempts, "2", 60);
            await scene.Page.Keyboard.PressAsync("Tab");
            await HoldAsync(scene, Hint(attempts), 2800);
        });

        await scene.StepAsync("set-3", async () =>
        {
            var score = scene.Page.Locator("#LearningPackagePart_GradingMethod");
            await ShowListAsync(score, 5);
            await HoldAsync(scene, score, 2500);
            await scene.ClickAsync(OptionOf(score, "The best attempt"), pauseAfter: 600);
            await HoldAsync(scene, score, 1500);
            await HideListAsync(score);
        });

        await scene.StepAsync("set-4", async () =>
        {
            var completed = scene.Page.Locator("#CourseItemPart_CompletionMode");
            await completed.ScrollIntoViewIfNeededAsync();
            await ShowListAsync(completed, 6);
            await HoldAsync(scene, completed, 3000);
            await scene.ClickAsync(OptionOf(completed, "When the learner passes"), pauseAfter: 600);
            await HoldAsync(scene, completed, 1500);
            await HideListAsync(completed);
        });

        await scene.StepAsync("set-5", async () =>
        {
            var gradable = scene.Page.Locator("#CourseItemPart_Gradable");
            await gradable.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(gradable, pauseAfter: 300);
            var pass = scene.Page.Locator("#CourseItemPart_PassMark");
            await scene.ClickAsync(pass, pauseAfter: 200);
            await scene.TypeAsync(pass, "80", 60);
            await scene.Page.Keyboard.PressAsync("Tab");
            await HoldAsync(scene, scene.Page.Locator("#CourseItemPart_Weight"), 1200);
        });

        await scene.StepAsync("set-6", async () =>
        {
            await HoldAsync(scene, Text(scene, "Let a result reported by the browser"), 2000);
            await HoldAsync(scene, Text(scene, "Off by default. A learning package reports"), 2000);
            await SubmitAsync(scene, scene.Page.Locator("button.publish, button[name='submit.Publish']").First);
        });
    }

    private static async Task LearnerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await SignInQuietlyAsync(scene, "jamie.chen");
        await scene.Page.GotoAsync(scene.BaseUrl + "/courses/workplace-safety-basics", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.GetByRole(AriaRole.Link, new() { Name = "Fire Extinguisher Basics" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.Page.WaitForTimeoutAsync(1000);
        await scene.Page.Mouse.MoveAsync(900, 500);
        await scene.StartCaptureAsync();

        var frame = scene.Page.FrameLocator("iframe.learning-package-frame");

        await scene.StepAsync("run-1", async () =>
        {
            await HoldAsync(scene, Text(scene, "Not started"), 1600);
            await HoldAsync(scene, Text(scene, "Attempts: 0 of 2"), 1600);
            await HoldAsync(scene, Btn(scene, "Launch"), 1800);
        });

        await scene.StepAsync("run-2", async () =>
        {
            await scene.ClickAsync(Btn(scene, "Launch"), pauseAfter: 300);
            await scene.OffCameraAsync(async () => await frame.Locator("h1").WaitForAsync(), 300);
            await HoldAsync(scene, scene.Page.Locator("iframe.learning-package-frame"), 3500);
        });

        await scene.StepAsync("run-3", async () =>
        {
            await scene.ClickAsync(frame.Locator("input[value='1']"), pauseAfter: 400);
            await scene.ClickAsync(frame.Locator("#finish"), pauseAfter: 300);
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("Score: 90%").First.WaitForAsync(), 300);
            await HoldAsync(scene, Text(scene, "Score: 90%"), 1500);
            await HoldAsync(scene, Text(scene, "The package reports your progress itself"), 2200);
        });

        await scene.StepAsync("run-4", async () =>
        {
            await HoldAsync(scene, Btn(scene, "Launch Again"), 2400);
            await HoldAsync(scene, Text(scene, "You completed this item."), 2200);
        });
    }

    private static async Task RecordCardAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/learning/enrollments");
        await scene.OpenAsync(CourseHref);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rec-1", async () =>
        {
            await OpenAsync(scene, "Learning");
            await GoAsync(scene, Link(scene, "/Admin/learning/enrollments"));
            await GoAsync(scene, RowOfText(scene, "Jamie Chen").GetByRole(AriaRole.Link, new() { Name = "Open" }).First);
            await HoldAsync(scene, Text(scene, "Progress"), 900);
            await HoldAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Fire Extinguisher Basics" }).First, 3500);
        });
    }

    private static async Task HostAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Settings/learning-packages");
        await CreatePackageQuietlyAsync(scene, "Evacuation Map");
        await scene.Page.Mouse.MoveAsync(900, 500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ims-1", async () =>
        {
            await GoAsync(scene, Btn(scene, "Import a Package"));
            await scene.Page.Locator("#package").SetInputFilesAsync(PackageDir + "evacuation-map.zip");
            await HoldAsync(scene, scene.Page.Locator("#package"), 1000);
            await SubmitAsync(scene, Btn(scene, "Import"));
            await HoldAsync(scene, Text(scene, "It plays without tracking"), 2800);
            await HoldAsync(scene, Text(scene, "IMS Content Package"), 1400);
            await HoldAsync(scene, scene.Page.Locator("#CourseItemPart_CompletionMode"), 1600);
        });

        await scene.StepAsync("host-1", async () =>
        {
            await scene.Page.Mouse.MoveAsync(900, 400);
            await GoAsync(scene, Btn(scene, "Import Another Package"));
            await HoldAsync(scene, Text(scene, "Packages that run in several frames"), 3500);
            await GoAsync(scene, Btn(scene, "Set the package content host"));
        });

        await scene.StepAsync("host-2", async () =>
        {
            await HoldAsync(scene, Text(scene, "Package Content Host"), 1200);
            await HoldAsync(scene, scene.Page.GetByPlaceholder("https://packages.example.com"), 1800);
            await HoldAsync(scene, Text(scene, "Use a separate domain"), 3500);
        });
    }

    private static async Task AdminAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Roles/Edit/Course%20Author", "/Admin/DeploymentPlan/Index");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await OpenAsync(scene, "Access Control");
            await GoAsync(scene, Link(scene, "/Admin/Roles/Index"));
            await GoAsync(scene, scene.Page.Locator("a[href$='/Admin/Roles/Edit/Course%20Author']").First);
            var search = scene.Page.Locator("#search-box");
            await scene.ClickAsync(search, pauseAfter: 200);
            await scene.TypeAsync(search, "package", 25);
            await scene.PauseAsync(150);
            await HoldAsync(scene, Text(scene, "Import learning packages"), 900);
            await HoldAsync(scene, Text(scene, "Manage learning package settings"), 1000);
        });

        await scene.StepAsync("dep-1", async () =>
        {
            await OpenAsync(scene, "Tools", "Deployments");
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/DeploymentPlan/Index", new() { WaitUntil = WaitUntilState.NetworkIdle }), 150);
            await GoAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Learner records" }).First);
            await scene.ClickAsync(Btn(scene, "Add Step"), pauseAfter: 250);
            await scene.TypeAsync(scene.Page.Locator("input[placeholder='Filter']"), "learning package", 20);
            await GoAsync(scene, scene.Page.Locator("a.btn[href*='RuntimeStates']").First);
            await HoldAsync(scene, Text(scene, "Exports every learner's SCORM runtime state"), 2300);
        });
    }
}

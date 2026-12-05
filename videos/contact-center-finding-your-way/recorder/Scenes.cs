using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Finding your way video, one method per "clip" of storyboard.json. The site is seeded outside the
/// capture (queues, campaign, dispositions, contacts, business hours: see README.md).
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
        ("03-signin", SignInAsync),
        ("04-interaction-center", InteractionCenterAsync),
        ("04-management", ManagementAsync),
        ("04-messaging-reports", MessagingReportsAsync),
        ("05-admin", AdminAsync),
        ("06-profile", ProfileAsync),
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

    // ----- Clips -----

    private static async Task SignInAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSignedOutSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("signin-1", async () =>
        {
            await scene.PauseAsync(500);
            await scene.TypeAsync(scene.Page.Locator("#LoginForm_UserName"), UserName);
            await scene.TypeAsync(scene.Page.Locator("#LoginForm_Password"), Password);
            await scene.PauseAsync(500);
            await SubmitAsync(scene, scene.Page.Locator("main button[type=submit], form button[type=submit]").First);
        });

        await scene.StepAsync("signin-2", async () =>
        {
            await scene.PauseAsync(1200);
            await scene.MoveToAsync(150, 300);
            await OpenAsync(scene, "Interaction Center");
            await scene.PauseAsync(1500);
        });
    }

    private static async Task InteractionCenterAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/contact-center/workspace", "/Admin/omnichannel/activities", "/Admin/Contents/ContentItems/Contact", "/Admin/contact-center/dashboard");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ic-1", async () =>
        {
            await scene.PauseAsync(400);
            await OpenAsync(scene, "Interaction Center");
            await PointAsync(scene, Link(scene, "/contact-center/workspace"), 1300);
            await SubmitAsync(scene, Link(scene, "/contact-center/workspace"));
            await scene.PauseAsync(1500);
            await PointAsync(scene, Link(scene, "/omnichannel/activities"), 1300);
            await SubmitAsync(scene, Link(scene, "/omnichannel/activities"));
        });

        await scene.StepAsync("ic-2", async () =>
        {
            await SubmitAsync(scene, Link(scene, "/ContentItems/Contact"));
            await scene.PauseAsync(1200);
            await PointAsync(scene, Link(scene, "/ContentItems/Lead?q=converted%3Afalse"), 1200);
            await PointAsync(scene, Link(scene, "/ContentItems/Account"), 1200);
            await PointAsync(scene, Link(scene, "/ContentItems/SalesOpportunity?q=closed%3Afalse"), 1200);
        });

        await scene.StepAsync("ic-3", async () =>
        {
            await PointAsync(scene, Link(scene, "/contact-center/dashboard"), 1000);
            await SubmitAsync(scene, Link(scene, "/contact-center/dashboard"));
            await scene.PauseAsync(1500);
            await PointAtAsync(scene, 2300, "/contact-center/call-recordings", "/contact-center/shared-voicemail", "/contact-center/my-voicemail-greeting");
        });
    }

    private static async Task ManagementAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/omnichannel/dispositions", "/Admin/contact-center/queues");
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Interaction Center");
        await scene.StartCaptureAsync();

        await scene.StepAsync("mgmt-1", async () =>
        {
            await scene.PauseAsync(400);
            await OpenAsync(scene, "Management");
            await PointAtAsync(scene, 1300, "/omnichannel/manage-activities", "/omnichannel/activity/batches", "/omnichannel/subject-flows");
            await PointAsync(scene, Link(scene, "/omnichannel/dispositions"), 1300);
            await PointAtAsync(scene, 1300, "/omnichannel/campaigns", "/omnichannel/cadences");
            await SubmitAsync(scene, Link(scene, "/omnichannel/dispositions"));
        });

        await scene.StepAsync("mgmt-2", async () =>
        {
            await PointAtAsync(scene, 1400, "/omnichannel/channel-endpoints", "/contact-center/entry-points");
            await PointAsync(scene, Link(scene, "/contact-center/queues"), 1400);
            await PointAtAsync(scene, 1400, "/contact-center/queue-groups", "/contact-center/voice-media");
            await SubmitAsync(scene, Link(scene, "/contact-center/queues"));
        });

        await scene.StepAsync("mgmt-3", async () =>
        {
            await PointAtAsync(scene, 2200, "/contact-center/agent-entitlements", "/contact-center/agent-states", "/telephony/extensions", "/contact-center/dialers");
        });
    }

    private static async Task MessagingReportsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/messaging");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("mr-1", async () =>
        {
            await scene.PauseAsync(400);
            await OpenAsync(scene, "Messaging");
            await SubmitAsync(scene, Link(scene, "/Admin/messaging"));
            await scene.PauseAsync(1200);
            await PointAtAsync(scene, 2500, "/messaging/broadcasts", "/messaging/templates", "/messaging/routing-rules");
        });

        await scene.StepAsync("mr-2", async () =>
        {
            await OpenAsync(scene, "Reports");
            await PointAsync(scene, Exactly(Nav(scene), "button", "Agent Performance"), 900);
            await OpenAsync(scene, "Agent Performance");
            var report = Nav(scene).Locator("a[href*='/Admin/Reports/view/contact-center-agent-handle-time']").First;
            await report.ScrollIntoViewIfNeededAsync();
            await scene.MoveToAsync(report);
            await scene.HighlightAsync(report);
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
        });
    }

    private static async Task AdminAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Features");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("admin-1", async () =>
        {
            await scene.PauseAsync(400);
            await OpenAsync(scene, "Artificial Intelligence");
            await PointAtAsync(scene, 1900, "/ai/profiles", "/ai/provider/connections", "/ai/deployments", "/ai/data-sources", "/ai/tool-instances");
        });

        await scene.StepAsync("admin-2", async () =>
        {
            await OpenAsync(scene, "Content");
            await PointAtAsync(scene, 2000, "/Admin/Contents/ContentItems", "/content-transfer-entries", "/export/contents", "/Admin/skills", "/Admin/business-hours");
        });

        await scene.StepAsync("admin-3", async () =>
        {
            await OpenAsync(scene, "Access Control");
            await PointAtAsync(scene, 1400, "/Users/Index", "/Roles/Index");
            await OpenAsync(scene, "Settings");
            await PointAsync(scene, Link(scene, "/Settings/contactcenter"), 1200);
            await OpenAsync(scene, "Communication");
            await PointAsync(scene, Link(scene, "/Settings/telephony"), 1500);
        });

        await scene.StepAsync("admin-4", async () =>
        {
            await OpenAsync(scene, "Tools");
            await SubmitAsync(scene, Link(scene, "/Admin/Features"));
            await scene.PauseAsync(800);
            var search = scene.Page.Locator("main input[type=search], main input[type=text], #search-box").First;
            await scene.TypeAsync(search, "contact center");
            await scene.PauseAsync(1500);
        });
    }

    private static async Task ProfileAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Users/Edit");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("profile-1", async () =>
        {
            await scene.PauseAsync(500);
            await scene.ClickAsync(UserMenu(scene), pauseAfter: 900);
            await SubmitAsync(scene, scene.Page.Locator("a.dropdown-item[href='/Admin/Users/Edit']"));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("profile-2", async () =>
        {
            await scene.ClickAsync(UserMenu(scene), pauseAfter: 400);
            var change = scene.Page.Locator("a.dropdown-item[href*='/Admin/Users/EditPassword']");
            await PointAsync(scene, change, 600);
            await SubmitAsync(scene, change);
            await scene.PauseAsync(500);
            await scene.ClickAsync(UserMenu(scene), pauseAfter: 400);
            await scene.HighlightAsync(scene.Page.Locator(".dropdown-menu.show button.dropdown-item").Filter(new() { HasTextString = "Log off" }).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("profile-3", async () =>
        {
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(600);
            await SubmitAsync(scene, scene.Page.Locator("a.navbar-brand, a[href='/Admin']").First);
        });
    }
}

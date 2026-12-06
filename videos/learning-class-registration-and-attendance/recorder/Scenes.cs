using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Learning Classes: Registration, Waitlist and Attendance" video, one method per "clip" of
/// storyboard.json. The site is the state the video "Learning Classes: Sessions Learners Attend" leaves (README.md).
/// The learners and the instructor sign in off camera between steps.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-register", RegisterClipAsync),
        ("04-waitlist", WaitlistAsync),
        ("05-roster", RosterAsync),
        ("06-attendance", AttendanceAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private const string Fire = "Hands-On Fire Drill";
    private const string Morning = "Fire Drill, Morning Group";
    private const string Late = "Fire Drill, Late Group";

    private static ILocator Panel(Scene scene) => scene.Page.Locator(".learning-class").First;

    private static ILocator Entry(Scene scene, string session) => scene.Page.Locator(".learning-class li.list-group-item").Filter(new() { HasTextString = session }).First;

    // From My learning: the course card, then the class in the outline.
    private static async Task OpenClassAsync(Scene scene)
    {
        await SubmitAsync(scene, scene.Page.Locator("a:not(.notification-link)").Filter(new() { HasTextString = "Workplace Safety Basics", Visible = true }).First);
        await scene.PauseAsync(800);
        await SubmitAsync(scene, scene.Page.Locator("a:not(.notification-link)").Filter(new() { HasTextString = Fire, Visible = true }).First);
        await scene.PauseAsync(800);
    }

    // The class item as a learner sees it, off camera, for the next step.
    private static async Task CutToAsync(Scene scene, string user, string path = "/courses/workplace-safety-basics")
        => await scene.OffCameraAsync(async () =>
        {
            await SwitchUserAsync(scene, user, path);
            await scene.Page.Locator("a:not(.notification-link)").Filter(new() { HasTextString = Fire, Visible = true }).First.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }, 300);

    private static ILocator PanelButton(Scene scene, string text) => scene.Page.Locator(".learning-class button").Filter(new() { HasTextString = text }).First;

    private static async Task RegisterClipAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "jamie.chen", "/learning");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("reg-1", async () =>
        {
            await scene.PauseAsync(1200);
            await OpenClassAsync(scene);
            await HoldAsync(scene, Panel(scene), 2000);
        });

        await scene.StepAsync("reg-2", async () =>
        {
            await SubmitSameAsync(scene, Entry(scene, Morning).Locator("button").Filter(new() { HasTextString = "Register" }).First);
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 2500, page.Locator(".alert").First, Entry(scene, Morning).Locator(".badge").Filter(new() { HasTextString = "Yours" }).First);
        });

        await scene.StepAsync("reg-3", async () =>
        {
            await HoldAsync(scene, Entry(scene, Morning).Locator("a").Filter(new() { HasTextString = "Join the meeting" }).First, 2200);
            await HoldAsync(scene, PanelButton(scene, "Give Up My Place"), 2500);
        });
    }

    private static async Task WaitlistAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "marcus.hill", "/courses/workplace-safety-basics");
        await scene.Page.Locator("a:not(.notification-link)").Filter(new() { HasTextString = Fire, Visible = true }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("wait-1", async () =>
        {
            await scene.PauseAsync(1000);
            await HoldAsync(scene, Entry(scene, Morning), 3000);
        });

        await scene.StepAsync("wait-2", async () =>
        {
            await SubmitSameAsync(scene, PanelButton(scene, "Join the Waitlist"));
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 3500, page.Locator(".alert").First, PanelButton(scene, "Leave the Waitlist"));
        });

        await scene.StepAsync("wait-3", async () =>
        {
            await CutToAsync(scene, "sofia.reyes");
            await SubmitSameAsync(scene, PanelButton(scene, "Give Up My Place"));
            await scene.PauseAsync(1500);
            await CutToAsync(scene, "marcus.hill");
            await scene.ClickAsync(page.Locator("a:has(.fa-bell), button:has(.fa-bell)").First, pauseAfter: 1500);
            await scene.PauseAsync(2500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(600);
            await HoldAsync(scene, page.Locator(".learning-class .alert").First, 3500);
        });

        await scene.StepAsync("wait-4", async () =>
        {
            await scene.MoveToAsync(PanelButton(scene, "Decline the Place"));
            await scene.PauseAsync(1200);
            await SubmitSameAsync(scene, PanelButton(scene, "Accept the Place"));
            await scene.PauseAsync(2000);
            await HoldAsync(scene, Panel(scene), 2500);
        });
    }

    private static async Task<string> ClassIdOfAsync(IPage page)
    {
        await GoAsync(page, $"/Admin/Contents/ContentItems/{await CourseIdAsync(page)}/Display");
        var href = await page.Locator("li.list-group-item").Filter(new() { HasTextString = Fire }).First.Locator("a[href*='/Edit']").First.GetAttributeAsync("href");
        return Regex.Match(href, "ContentItems/([^/?]+)/Edit").Groups[1].Value;
    }

    private static async Task RosterAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        // Off camera: Sofia registers again, so she waits (the session is full with Jamie and Marcus).
        await LearnerClickAsync(browser, "sofia.reyes", Morning, "Join the Waitlist");

        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "priya.patel", "/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("roster-1", async () =>
        {
            await OpenAsync(scene, "Learning");
            await SubmitAsync(scene, Link(scene, "/Admin/Contents/ContentItems/Course"));
            await SubmitAsync(scene, page.Locator("li.list-group-item a").Filter(new() { HasTextString = "Workplace Safety Basics" }).First);
            await SubmitAsync(scene, RowOf(scene, Fire).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await SubmitAsync(scene, page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Sessions\s*$"), Visible = true }).First);
            await SubmitAsync(scene, RowOf(scene, Morning).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Roster\s*$") }).First);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.Locator("p, .alert, .text-muted").Filter(new() { HasTextString = "Mark each learner" }).First, 3000);
        });

        await scene.StepAsync("roster-2", async () =>
        {
            await HoldAsync(scene, page.GetByText("Waitlist", new() { Exact = true }).First, 800);
            await ShowManyAsync(scene, 3500, page.Locator("li.list-group-item").Filter(new() { HasTextString = "sofia.reyes" }).Last);
        });
    }

    // Opens the roster of the Morning Group as the instructor, off camera, and returns nothing: the clip keeps the page.
    private static async Task OpenRosterAsync(Scene scene)
        => await scene.OffCameraAsync(async () =>
        {
            await SwitchUserAsync(scene, "priya.patel", "/Admin/Contents/ContentItems/Course");
            await scene.Page.Locator("li.list-group-item a").Filter(new() { HasTextString = "Workplace Safety Basics" }).First.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await RowOf(scene, Fire).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Sessions\s*$"), Visible = true }).First.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await RowOf(scene, Morning).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Roster\s*$") }).First.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }, 300);

    private static ILocator Learner(Scene scene, string name) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = name }).First;

    private static async Task AttendanceAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "priya.patel", "/Admin/Contents/ContentItems/Course");
        await scene.Page.Locator("li.list-group-item a").Filter(new() { HasTextString = "Workplace Safety Basics" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await RowOf(scene, Fire).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var editUrl = scene.Page.Url;
        await scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Sessions\s*$"), Visible = true }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await RowOf(scene, Morning).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Roster\s*$") }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("att-1", async () =>
        {
            await scene.PauseAsync(800);
            var jamie = Learner(scene, "jamie.chen").Locator("select").First;
            await scene.ClickAsync(jamie, pauseAfter: 600);
            await scene.HighlightAsync(jamie, "Not marked, Attended, Partly attended, Absent");
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(jamie, "Attended");
        });

        await scene.StepAsync("att-2", async () =>
        {
            var marcus = Learner(scene, "marcus.hill");
            await scene.SelectAsync(marcus.Locator("select").First, "Partly attended");
            await FillTypeAsync(scene, marcus.Locator("input[type=number]").First, "45");
            await scene.PauseAsync(800);
            await SubmitSameAsync(scene, Btn(scene, "Save Attendance"));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("att-3", async () =>
        {
            await ShowManyAsync(scene, 3000, page.Locator(".badge").Filter(new() { HasTextString = "Attended" }).First, page.Locator(".badge").Filter(new() { HasTextString = "Partly attended" }).First);
            await scene.OffCameraAsync(async () => await page.GotoAsync(editUrl, new() { WaitUntil = WaitUntilState.NetworkIdle }), 300);
            await HoldAsync(scene, page.Locator("#ClassPart_MinimumMinutes"), 3000);
        });

        await scene.StepAsync("att-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SwitchUserAsync(scene, "jamie.chen", "/courses/workplace-safety-basics");
                await page.Locator("a:not(.notification-link)").Filter(new() { HasTextString = Fire, Visible = true }).First.ClickAsync();
                await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 300);
            await scene.PauseAsync(1500);
            await HoldAsync(scene, page.Locator(".learning-class").First, 3000);
            await scene.OffCameraAsync(async () =>
            {
                await SwitchUserAsync(scene, "marcus.hill", "/courses/workplace-safety-basics");
                await page.Locator("a:not(.notification-link)").Filter(new() { HasTextString = Fire, Visible = true }).First.ClickAsync();
                await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 300);
            await scene.PauseAsync(1500);
            await HoldAsync(scene, page.Locator(".learning-class").First, 3500);
        });
    }

    // A learner opens the class from the course page and presses the button of a session (off camera).
    private static async Task LearnerClickAsync(IBrowser browser, string user, string session, string button)
    {
        var page = await SignedInPageAsync(browser, user);

        try
        {
            await GoAsync(page, "/courses/workplace-safety-basics");
            await page.Locator("a:not(.notification-link)").Filter(new() { HasTextString = Fire, Visible = true }).First.ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            var row = page.Locator(".learning-class li.list-group-item").Filter(new() { HasTextString = session }).First;
            await row.Locator("button").Filter(new() { HasTextString = button }).First.ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await page.WaitForTimeoutAsync(800);
        }
        finally
        {
            await page.Context.CloseAsync();
        }
    }
}

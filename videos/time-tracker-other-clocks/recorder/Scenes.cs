using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Time Tracker and the Other Clocks" video, one method per "clip" of storyboard.json. The site is the one
/// README.md describes: Workforce Time Clock, My Work Portal, Contact Center Time Tracker, Deployment and Audit Trail, with Priya
/// Patel clocked in on the time clock. Signed in as admin, as marcus.hill (state-marcus.json) or as priya.patel (state-priya.json).
/// </summary>
public static partial class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    // A throwaway local site: see references/recording.md.
    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-activity", ActivityAsync),
        ("04-entries", EntriesAsync),
        ("05-states", StatesAsync),
        ("06-deploy", DeployAsync),
        ("07-audit", AuditAsync),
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

    private static Task<Scene> NewUserSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations, string user)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, Path.Combine(Root, $"state-{user}.json"), Path.GetDirectoryName(directory), durations);

    // ----- helpers -----

    private static ILocator Block(Scene scene, string id)
        => scene.Page.Locator($"#{id}").First.Locator("xpath=ancestor::div[1]");

    private static ILocator CheckRow(Scene scene, string text) => scene.Page.Locator(".form-check").Filter(new() { HasTextString = text }).First;

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator("li, tr").Filter(new() { HasTextString = text }).Last;

    private static ILocator Link(Scene scene, string text) => scene.Page.Locator("a, button").Filter(new() { HasTextString = text }).First;

    private static ILocator SaveButton(Scene scene) => scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last;

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.GetByText(title, new() { Exact = true }) }).First;

    private static async Task ShowAsync(Scene scene, ILocator target, int hold = 1800)
    {
        await scene.HighlightAsync(target);
        await scene.PauseAsync(hold);
        await scene.ClearHighlightsAsync();
    }

    // Clicks and waits for the page that answers, then lets it paint before the next frame is taken.
    private static async Task GoAsync(Scene scene, ILocator button)
    {
        await scene.ClickAndWaitForNavigationAsync(button);
        await scene.PauseAsync(700);
        await scene.NudgeAsync();
    }

    private static async Task CenterAsync(Scene scene, ILocator locator)
    {
        await locator.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(400);
        await scene.NudgeAsync();
    }

    private static async Task SetNumberAsync(Scene scene, string id, string value)
    {
        var box = scene.Page.Locator($"#{id}");
        await scene.ClickAsync(box, pauseAfter: 200);
        await box.PressAsync("Control+A");
        await scene.Page.Keyboard.TypeAsync(value, new() { Delay = 80 });
        await scene.PauseAsync(300);
    }

    // Signs the same browser in as another person, without leaving the page being captured.
    private static async Task AsUserAsync(Scene scene, string user)
    {
        var state = System.Text.Json.JsonDocument.Parse(File.ReadAllText(user == "admin" ? StatePath : Path.Combine(Root, $"state-{user}.json")));
        var cookies = new List<Cookie>();

        foreach (var item in state.RootElement.GetProperty("cookies").EnumerateArray())
        {
            cookies.Add(new Cookie
            {
                Name = item.GetProperty("name").GetString(),
                Value = item.GetProperty("value").GetString(),
                Domain = item.GetProperty("domain").GetString(),
                Path = item.GetProperty("path").GetString(),
                HttpOnly = item.GetProperty("httpOnly").GetBoolean(),
                Secure = item.GetProperty("secure").GetBoolean(),
                SameSite = SameSiteAttribute.Lax,
            });
        }

        await scene.Context.ClearCookiesAsync();
        await scene.Context.AddCookiesAsync(cookies);
    }

    private static ILocator Hint(Scene scene) => scene.Page.GetByText("Time clocked in this activity").First;

    // ----- 03: stages for the time clock -----

    private static async Task ActivityAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/activity-codes");
        await scene.StartCaptureAsync();

        await scene.StepAsync("act-1", async () =>
        {
            await ShowAsync(scene, Row(scene, "WRK"), 900);
            await GoAsync(scene, Row(scene, "WRK").GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            await ShowAsync(scene, Card(scene, "Details"), 900);
            await ShowAsync(scene, Card(scene, "How It Counts"), 900);
            var stage = scene.Page.Locator("#StageId");
            await CenterAsync(scene, stage);
            await ShowAsync(scene, Block(scene, "StageId"), 1200);
        });

        await scene.StepAsync("act-2", async () =>
        {
            await ShowAsync(scene, Hint(scene), 2500);
            await scene.SelectAsync(scene.Page.Locator("#StageId"), "Work");
            await GoAsync(scene, SaveButton(scene));
        });

        await scene.StepAsync("act-3", async () =>
        {
            await GoAsync(scene, Row(scene, "MEL").GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            await CenterAsync(scene, scene.Page.Locator("#StageId"));
            await ShowAsync(scene, Block(scene, "StageId"), 1500);
            await ShowAsync(scene, Hint(scene), 3500);
        });
    }

    // ----- 04: what people see -----

    private static async Task EntriesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "marcus");
        await scene.OpenAsync("/Admin/time/entries?Q=priya");
        await scene.StartCaptureAsync();

        await scene.StepAsync("see-1", async () =>
        {
            await scene.NudgeAsync();
            await ShowAsync(scene, Row(scene, "From the Time Clock").GetByText("From the Time Clock").First, 2000);
            var view = Row(scene, "From the Time Clock").GetByRole(AriaRole.Link, new() { Name = "View" }).First;
            await ShowAsync(scene, view, 1200);
            await GoAsync(scene, view);
            await ShowAsync(scene, scene.Page.GetByText("This time comes from the Time Clock").First, 3000);
        });

        await scene.StepAsync("see-2", async () =>
        {
            await AsUserAsync(scene, "priya");
            await scene.NavigateAsync("/Admin/time/my");
            await scene.PauseAsync(700);
            await scene.NudgeAsync();
            await ShowAsync(scene, scene.Page.GetByText("Your time is kept by the Time Clock").First, 2200);
            await ShowAsync(scene, scene.Page.Locator(".my-work-clock").First, 3000);
        });
    }

    // ----- 05: stages for agent states -----

    private static async Task StatesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/time/contact-center-stages");
        await scene.StartCaptureAsync();

        await scene.StepAsync("st-1", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("While agents are signed in").First, 2000);
            await ShowAsync(scene, Card(scene, "Agent States"), 1800);
            await ShowAsync(scene, scene.Page.Locator("#state-0"), 1200);
            await ShowAsync(scene, scene.Page.Locator("#state-2"), 1000);
        });

        await scene.StepAsync("st-2", async () =>
        {
            await scene.SelectAsync(scene.Page.Locator("#state-0"), "Work");
            await ShowAsync(scene, scene.Page.Locator("#state-0"), 900);
            await CenterAsync(scene, scene.Page.Locator("#state-10"));
            await scene.SelectAsync(scene.Page.Locator("#state-10"), "Not tracked");
            await ShowAsync(scene, scene.Page.Locator("#state-10"), 1100);
        });

        await scene.StepAsync("st-3", async () =>
        {
            var lunch = scene.Page.Locator("#reason-1");
            await CenterAsync(scene, lunch);
            await scene.SelectAsync(lunch, "Lunch");
            await ShowAsync(scene, lunch, 900);
            await GoAsync(scene, SaveButton(scene));
            await CenterAsync(scene, scene.Page.Locator("#reason-1"));
            await ShowAsync(scene, scene.Page.Locator("#reason-1"), 1000);
        });

        await scene.StepAsync("st-4", async () =>
        {
            await scene.Page.Locator("#ta-main").EvaluateAsync("e => window.scrollTo(0, 0)");
            await scene.PauseAsync(500);
            await scene.NudgeAsync();
            await ShowAsync(scene, scene.Page.GetByText("While agents are signed in").First, 4000);
        });
    }

    // ----- 06: move the setup -----

    private static async Task DeployAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/DeploymentPlan/Display/15");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByText("Add Step", new() { Exact = true }).First, pauseAfter: 800);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "Time stages", delay: 70);
            await scene.PauseAsync(500);
            var card = scene.Page.Locator("#cards .card").Filter(new() { HasTextString = "Time stages, categories and entries" }).First;
            await ShowAsync(scene, card, 1500);
            await GoAsync(scene, card.GetByRole(AriaRole.Link, new() { Name = "Add" }));
            await ShowAsync(scene, scene.Page.GetByText("Exports every category and stage.").First, 900);
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#TimeTrackerDeploymentStep_IncludeEntries"), pauseAfter: 700);
            await SetNumberAsync(scene, "TimeTrackerDeploymentStep_Days", "30");
            await GoAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create" }));
        });
    }

    // ----- 07: the audit trail -----

    private static async Task AuditAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Settings/auditTrail");
        await scene.StartCaptureAsync();

        await scene.StepAsync("aud-1", async () =>
        {
            var first = scene.Page.Locator("tr").Filter(new() { HasTextString = "Time entry recorded" }).First;
            await CenterAsync(scene, first);
            foreach (var name in new[] { "Time entry recorded", "Time entry ended", "Time entry changed", "Time entry removed" })
            {
                await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = name }).First, 1700);
            }

            await ShowAsync(scene, scene.Page.Locator("input[id$='Events_0__IsEnabled']").Last, 1500);
        });

        await scene.StepAsync("aud-2", async () =>
        {
            await scene.NavigateAsync("/Admin/AuditTrail");
            await scene.PauseAsync(700);
            await scene.NudgeAsync();
            await GoAsync(scene, scene.Page.Locator("a[href='?q=category:TimeTracker']:visible").First);
            var details = scene.Page.GetByRole(AriaRole.Link, new() { Name = "Details" }).First;
            await ShowAsync(scene, details, 1000);
            await GoAsync(scene, details);
        });
    }
}

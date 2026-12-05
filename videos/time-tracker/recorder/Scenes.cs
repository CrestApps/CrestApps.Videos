using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Time Tracker" video, one method per "clip" of storyboard.json. The site is seeded by seed.recipe.json (the
/// roles, the people Marcus Hill, Jamie Chen and Priya Patel, the categories Billable and Break and the stages Lunch and
/// Training), then by what the earlier clips save and by the week of time README.md describes. Signed in as admin, as
/// jamie.chen (state-jamie.json) or as marcus.hill (state-marcus.json).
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
        ("03-setup", SetupAsync),
        ("04-clock", ClockAsync),
        ("04-day", DayAsync),
        ("05-correct", CorrectAsync),
        ("06-clocks", ClocksAsync),
        ("07-report", ReportAsync),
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

    // ----- 03: categories and stages -----

    private static async Task SetupAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/time/settings/categories");
        await scene.StartCaptureAsync();

        await scene.StepAsync("setup-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Add Category"));
            await scene.PauseAsync(500);
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Payable", delay: 70);
            await scene.TypeAsync(scene.Page.Locator("#Code"), "PAY", delay: 90);
            await ShowAsync(scene, Block(scene, "Code"), 1800);
            await SetNumberAsync(scene, "Position", "1");
            await ShowAsync(scene, Block(scene, "Position"), 1500);
        });

        await scene.StepAsync("setup-2", async () =>
        {
            await CenterAsync(scene, scene.Page.Locator("#Factor"));
            await ShowAsync(scene, Block(scene, "Factor"), 2500);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("setup-3", async () =>
        {
            await scene.NavigateAsync("/Admin/time/settings/stages");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Add Stage"));
            await scene.PauseAsync(500);
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Work", delay: 80);
            await scene.TypeAsync(scene.Page.Locator("#Code"), "WORK", delay: 80);
            await scene.Page.Locator("#Color").EvaluateAsync("e => { e.value = '#2f9e44'; e.dispatchEvent(new Event('input', { bubbles: true })); e.dispatchEvent(new Event('change', { bubbles: true })); }");
            await scene.PauseAsync(500);
            await scene.NudgeAsync();
            var payable = CheckRow(scene, "Payable");
            await CenterAsync(scene, payable);
            await scene.ClickAsync(payable.Locator("input[type='checkbox']"), pauseAfter: 600);
            await scene.ClickAsync(CheckRow(scene, "Billable").Locator("input[type='checkbox']"), pauseAfter: 800);
        });

        await scene.StepAsync("setup-4", async () =>
        {
            await CenterAsync(scene, scene.Page.Locator("#SelfService"));
            await ShowAsync(scene, Block(scene, "SelfService"), 2800);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("setup-5", async () =>
        {
            await scene.NudgeAsync();
            foreach (var stage in new[] { "Work", "Lunch", "Training" })
            {
                await scene.HighlightAsync(Row(scene, stage));
                await scene.PauseAsync(1400);
                await scene.ClearHighlightsAsync();
            }

            await ShowAsync(scene, Row(scene, "Training").GetByRole(AriaRole.Button, new() { Name = "Turn Off" }), 2200);
        });
    }

    // ----- 04: track your time -----

    private static async Task ClockAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "jamie");
        await scene.OpenAsync("/Admin/time/my");
        await scene.StartCaptureAsync();
        var stage = scene.Page.Locator("#my-time-stage");

        await scene.StepAsync("clock-1", async () =>
        {
            await ShowAsync(scene, Card(scene, "Now"), 1500);
            await scene.SelectAsync(stage, "Work");
            await GoAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Clock In" }));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("clock-2", async () =>
        {
            await ShowAsync(scene, Card(scene, "Now"), 2500);
            await scene.SelectAsync(stage, "Lunch");
            await GoAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Switch" }));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("clock-3", async () =>
        {
            await scene.SelectAsync(stage, "Work");
            await GoAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Switch" }));
            await GoAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Clock Out" }));
            await scene.PauseAsync(600);
            await scene.NudgeAsync();
        });
    }

    private static async Task DayAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "jamie");
        await scene.OpenAsync("/Admin/time/my");
        await scene.StartCaptureAsync();

        await scene.StepAsync("day-1", async () =>
        {
            await CenterAsync(scene, Card(scene, "Today"));
            await scene.HighlightAsync(Card(scene, "Today"));
            await scene.PauseAsync(5000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("day-2", async () =>
        {
            await CenterAsync(scene, Card(scene, "This week"));
            var table = scene.Page.Locator("table").Last;
            await ShowAsync(scene, table.Locator("thead"), 2500);
            await ShowAsync(scene, table.Locator("tbody tr").Last, 3000);
        });
    }

    // ----- 05: correct someone's time -----

    private static async Task CorrectAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "marcus");
        await scene.OpenAsync("/Admin/time/entries");
        await scene.StartCaptureAsync();

        await scene.StepAsync("fix-1", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#Q"), "jamie", delay: 90);
            await scene.Page.Locator("#Q").PressAsync("Enter");
            await scene.PauseAsync(1500);
            await scene.NudgeAsync();
            await ShowAsync(scene, scene.Page.Locator("select[name='stageId']").Locator("xpath=ancestor::*[self::div or self::form][1]"), 1500);
            await ShowAsync(scene, scene.Page.Locator("#time-entries-day"), 1500);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "19:40").GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            await scene.PauseAsync(700);
        });

        await scene.StepAsync("fix-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#StageId"), 1400);
            await ShowAsync(scene, scene.Page.Locator("#Start"), 1000);
            await ShowAsync(scene, scene.Page.Locator("#End"), 1000);
            await ShowAsync(scene, scene.Page.Locator("#Note"), 1000);
            var end = scene.Page.Locator("#End");
            var current = await end.InputValueAsync();
            await scene.ClickAsync(end, pauseAfter: 300);
            await end.FillAsync(current[..11] + "17:00");
            await scene.PauseAsync(800);
            await CenterAsync(scene, scene.Page.Locator("#Reason"));
            await scene.TypeAsync(scene.Page.Locator("#Reason"), "Forgot to clock out", delay: 60);
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("fix-3", async () =>
        {
            await ShowAsync(scene, Row(scene, "Changed").GetByText("Changed").First, 2000);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Changed").GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            await scene.PauseAsync(600);
            var before = scene.Page.GetByText("Changed before").First;
            await CenterAsync(scene, before);
            await ShowAsync(scene, before.Locator("xpath=ancestor::div[contains(@class,'mb-3') or contains(@class,'form-group')][1]"), 3500);
        });

        await scene.StepAsync("fix-4", async () =>
        {
            await scene.NavigateAsync("/Admin/time/entries");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Add Time"));
            await scene.PauseAsync(600);
            var picker = scene.Page.Locator("button").Filter(new() { HasTextString = "Choose a person" }).First;
            await scene.ClickAsync(picker, pauseAfter: 1200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.Locator("#StageId"), 1200);
            await ShowAsync(scene, scene.Page.Locator("#Start"), 900);
            await ShowAsync(scene, scene.Page.Locator("#End"), 900);
            await ShowAsync(scene, scene.Page.Locator("#Note"), 900);
            await CenterAsync(scene, scene.Page.Locator("#Reason"));
            await ShowAsync(scene, scene.Page.Locator("#Reason"), 1200);
            await scene.NavigateAsync("/Admin/time/entries");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Changed").GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            await scene.PauseAsync(600);
            var remove = Card(scene, "Remove this time");
            await CenterAsync(scene, remove);
            await ShowAsync(scene, remove, 3500);
        });
    }

    // ----- 06: time from other clocks -----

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

    private static async Task ClocksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "marcus");
        await scene.OpenAsync("/Admin/time/entries?Q=priya");
        await scene.StartCaptureAsync();

        await scene.StepAsync("other-1", async () =>
        {
            await scene.NudgeAsync();
            await ShowAsync(scene, Row(scene, "From the Time Clock").GetByText("From the Time Clock").First, 2200);
            var view = Row(scene, "From the Time Clock").GetByRole(AriaRole.Link, new() { Name = "View" }).First;
            await ShowAsync(scene, view, 1500);
            await scene.ClickAndWaitForNavigationAsync(view);
            await scene.PauseAsync(800);
            await scene.NudgeAsync();
            await ShowAsync(scene, scene.Page.GetByText("This time comes from the Time Clock").First, 3500);
        });

        await scene.StepAsync("other-2", async () =>
        {
            await AsUserAsync(scene, "priya");
            await scene.NavigateAsync("/Admin/time/my");
            await scene.PauseAsync(700);
            await scene.NudgeAsync();
            await ShowAsync(scene, scene.Page.GetByText("Your time is kept by the Time Clock").First, 2500);
            await ShowAsync(scene, scene.Page.GetByText("Time clock", new() { Exact = true }).First.Locator("xpath=ancestor::div[contains(@class,'card') or contains(@class,'border')][1]"), 2000);
        });

        await scene.StepAsync("other-3", async () =>
        {
            await AsUserAsync(scene, "admin");
            await scene.NavigateAsync("/Admin/time/entries?Q=priya");
            await scene.PauseAsync(2500);
            await scene.NavigateAsync("/Admin/time/contact-center-stages");
            await scene.PauseAsync(700);
            await scene.NudgeAsync();
            await ShowAsync(scene, scene.Page.Locator("#state-0"), 1800);
            await scene.ClickAsync(scene.Page.Locator("#state-1"), pauseAfter: 800);
            await ShowAsync(scene, scene.Page.Locator("#state-2"), 1500);
            await CenterAsync(scene, scene.Page.Locator("#reason-0"));
            await ShowAsync(scene, scene.Page.Locator("#reason-0"), 2500);
        });
    }

    // ----- 07: hours by category -----

    private static async Task ReportAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "marcus");
        await scene.OpenAsync("/Admin/time/my");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await scene.NavigateAsync("/Admin/Reports/view/time-tracker-hours-by-category");
            await scene.PauseAsync(800);
            await scene.NudgeAsync();
            var table = scene.Page.Locator("table").First;
            await ShowAsync(scene, table.Locator("thead"), 2500);
            await ShowAsync(scene, table.Locator("tbody tr").First, 2000);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "This Week" }).First, pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(400);
            await scene.TypeAsync(scene.Page.Locator("#ReportFilter_Q"), "jamie", delay: 90);
            await scene.ClickAsync(scene.Page.Locator("#ReportFilter_ByDay"), pauseAfter: 600);
            await GoAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Show", Exact = true }));
        });

        await scene.StepAsync("rep-3", async () =>
        {
            await scene.Page.Locator("h2, h3, h4, h5").Filter(new() { HasTextString = "Hours by category" }).First.EvaluateAsync("e => e.scrollIntoView({ block: 'start' })");
            await scene.PauseAsync(600);
            await scene.NudgeAsync();
            await ShowAsync(scene, scene.Page.Locator("h2, h3, h4, h5").Filter(new() { HasTextString = "Hours by category" }).First, 2500);
            await ShowAsync(scene, scene.Page.Locator("table tbody tr").First, 2500);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Export CSV" }), 2500);
        });
    }
}

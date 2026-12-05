using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Contact Center Forecasting" video: planning groups, forecast events, making and adjusting a
/// forecast, using it for scheduling, and the sample recipe. Each clip builds on the one before; see the README.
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
        ("03-planning-group", PlanningGroupAsync),
        ("04-events", EventsAsync),
        ("05-forecast", ForecastAsync),
        ("06-adjust", AdjustAsync),
        ("07-coverage", CoverageAsync),
        ("08-sample", SampleAsync),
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

    private static async Task ShowAsync(Scene scene, ILocator locator, string caption = null, int pause = 1200)
    {
        await scene.HighlightAsync(locator, caption);
        await scene.PauseAsync(pause);
    }

    // Clicks a link or button that opens another page; the wait for the page to load is cut from the clip.
    private static async Task ClickLoadAsync(Scene scene, ILocator locator)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(locator, pauseAfter: 100);
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 60_000 });
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }, 150);
    }

    // Submits a form that comes back on the same address: the wait for the new page is cut from the clip.
    private static async Task SubmitAsync(Scene scene, ILocator button, string expected)
    {
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.GetByText(expected).First.WaitForAsync(new() { Timeout = 60_000 });
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }, 150);
    }

    // Opens the admin menu the way a person does: group, sub-group, item. The keys are the menu's own names
    // ("workforce", "forecasting", "planning_groups").
    private static async Task MenuAsync(Scene scene, params string[] path)
    {
        for (var i = 0; i < path.Length; i++)
        {
            var last = i == path.Length - 1;
            var locator = scene.Page.Locator((last ? "a." : "button.") + "oc-navigation-admin-" + string.Join('-', path.Take(i + 1))).First;

            Console.WriteLine($"menu {path[i]}: {await locator.CountAsync()} found, visible {await locator.IsVisibleAsync()}");

            if (last)
            {
                await ClickLoadAsync(scene, locator);
            }
            else
            {
                var next = scene.Page.Locator((i + 2 == path.Length ? "a." : "button.") + "oc-navigation-admin-" + string.Join('-', path.Take(i + 2))).First;

                if (!await next.IsVisibleAsync())
                {
                    await scene.ClickAsync(locator, pauseAfter: 500);
                }
            }
        }

        await scene.PauseAsync(400);
    }

    // Replaces what a number box holds, as a person does: select it, then type.
    private static async Task ReplaceAsync(Scene scene, ILocator box, string text)
    {
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, text);
    }

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id);

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.GetByText(title, new() { Exact = true }) }).First;

    private static ILocator Button(Scene scene, string text)
        => scene.Page.Locator("a.btn, button.btn, button[type=submit]").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    // 03-planning-group: the group Support voice.
    private static async Task PlanningGroupAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pg-1", async () =>
        {
            await MenuAsync(scene, "workforce", "forecasting", "planning_groups");
            await scene.PauseAsync(500);
            await ClickLoadAsync(scene, scene.Page.Locator("a.create, a.btn").Filter(new() { HasTextString = "Add Planning Group" }).First);
            await scene.TypeAsync(Field(scene, "Name"), "Support voice");
            await scene.ClickAsync(scene.Page.Locator("button[data-id='QueueIds']"), pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "Support" }).First, pauseAfter: 500);
            await scene.ClickAsync(Field(scene, "Name"), pauseAfter: 300);
        });

        await scene.StepAsync("pg-2", async () =>
        {
            await scene.SelectAsync(Field(scene, "Channel"), "Voice");
            await scene.SelectAsync(Field(scene, "TeamId"), "Customer Care");
            await ShowAsync(scene, scene.Page.GetByText("The active forecast becomes this team's coverage").First, pause: 1600);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("pg-3", async () =>
        {
            await scene.ScrollAsync(0, 380);
            await scene.PauseAsync(500);
            await ShowAsync(scene, Field(scene, "ServiceLevelPercent"), pause: 900);
            await ShowAsync(scene, Field(scene, "ServiceLevelSeconds"), pause: 900);
            await ShowAsync(scene, Field(scene, "AverageSpeedOfAnswerSeconds"), pause: 1200);
            await ShowAsync(scene, Field(scene, "MaxOccupancyPercent"), pause: 1000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("pg-4", async () =>
        {
            await scene.ScrollAsync(0, 380);
            await scene.PauseAsync(400);
            await ReplaceAsync(scene, Field(scene, "ShrinkagePercent"), "32");
            await ShowAsync(scene, Field(scene, "ShrinkagePercent"), pause: 800);
            await ShowAsync(scene, Field(scene, "Concurrency"), pause: 1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("pg-5", async () =>
        {
            await ShowAsync(scene, Field(scene, "PatienceSeconds"), pause: 1400);
            await ShowAsync(scene, Field(scene, "HistoryWeeks"), pause: 1200);
            await scene.ClearHighlightsAsync();
            await SubmitAsync(scene, Button(scene, "Save"), "The planning group was saved.");
            await scene.PauseAsync(600);
        });
    }

    // 04-events: New Year's Day.
    private static async Task EventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ev-1", async () =>
        {
            await MenuAsync(scene, "workforce", "forecasting", "forecast_events");
            await ClickLoadAsync(scene, scene.Page.Locator("a.create, a.btn").Filter(new() { HasTextString = "Add Event" }).First);
            await scene.TypeAsync(Field(scene, "Name"), "New Year's Day");
            await scene.SelectAsync(Field(scene, "Kind"), "Holiday");
            await scene.ClickAsync(Field(scene, "StartDate"), pauseAfter: 200);
            await scene.Page.Keyboard.TypeAsync("01012027", new() { Delay = 80 });
            await scene.ClickAsync(Field(scene, "EndDate"), pauseAfter: 200);
            await scene.Page.Keyboard.TypeAsync("01012027", new() { Delay = 80 });
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("ev-2", async () =>
        {
            await ReplaceAsync(scene, Field(scene, "ChangePercent"), "-70");
            await ShowAsync(scene, scene.Page.GetByText("-100 for no work at all").First, pause: 1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("ev-3", async () =>
        {
            await scene.ClickAsync(Field(scene, "RecursYearly"), pauseAfter: 500);
            await scene.ScrollAsync(0, 400);
            await scene.PauseAsync(500);
            await scene.ClickAsync(scene.Page.Locator("button[data-id='PlanningGroupIds']"), pauseAfter: 900);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(300);
            await ShowAsync(scene, scene.Page.GetByText("Choose none for every planning group").First, pause: 1400);
            await scene.ClearHighlightsAsync();
            await SubmitAsync(scene, Button(scene, "Save"), "The event was saved.");
            await scene.PauseAsync(600);
        });
    }

    // 05-forecast: a two-week forecast of Support voice.
    private static async Task ForecastAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("fc-1", async () =>
        {
            await MenuAsync(scene, "workforce", "forecasting", "forecasts");
            await ClickLoadAsync(scene, scene.Page.Locator("a.create, a.btn").Filter(new() { HasTextString = "Make a Forecast" }).First);
            await scene.SelectAsync(Field(scene, "PlanningGroupId"), "Support voice");
            await ShowAsync(scene, Field(scene, "FromDate"), pause: 1000);
            await ShowAsync(scene, Field(scene, "Weeks"), pause: 1000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("fc-2", async () =>
        {
            await scene.MoveToAsync(Field(scene, "Model"));
            await scene.PauseAsync(500);
            await ShowAsync(scene, Field(scene, "Model"), pause: 1400);
            await scene.ClearHighlightsAsync();
            await ClickLoadAsync(scene, Button(scene, "Make Forecast"));
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("fc-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Draft" }).First, pause: 900);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Card(scene, "Contacts"), pause: 800);
            await ShowAsync(scene, Card(scene, "Most agents at once"), pause: 1100);
            await ShowAsync(scene, Card(scene, "Agent hours"), pause: 900);
            await ShowAsync(scene, Card(scene, "Error on the last two weeks"), pause: 1400);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("fc-4", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("a[href*='?day=']").First, pause: 600);
            await scene.ClearHighlightsAsync();
            var wed = scene.Page.Locator("a[href*='?day=']").Filter(new() { HasTextString = "Wed" }).First;
            await ClickLoadAsync(scene, wed);
            await scene.PauseAsync(600);

            foreach (var heading in new[] { "Time", "Contacts", "Handle time", "Agents", "Scheduled", "Service level", "Occupancy" })
            {
                await ShowAsync(scene, scene.Page.Locator("li.list-group-item.fw-semibold span, li.list-group-item.fw-semibold div").Filter(new() { HasTextRegex = new Regex(@"^\s*" + Regex.Escape(heading) + @"\s*$") }).First, pause: 450);
            }

            await scene.ClearHighlightsAsync();
            await scene.ScrollAsync(0, 260);
            await scene.PauseAsync(800);
        });
    }

    // 06-adjust: ten percent more on the first Wednesday.
    private static async Task AdjustAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/forecasts");
        await ClickLoadAsyncQuiet(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("adj-1", async () =>
        {
            await scene.ScrollAsync(0, 900);
            await scene.PauseAsync(500);
            await ShowAsync(scene, Field(scene, "AdjustFrom"), pause: 800);
            await ShowAsync(scene, Field(scene, "AdjustTo"), pause: 800);
            await scene.ClearHighlightsAsync();
            await ReplaceAsync(scene, Field(scene, "AdjustPercent"), "10");
            await scene.TypeAsync(Field(scene, "AdjustNote"), "Billing mailing");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("adj-2", async () =>
        {
            await SubmitAsync(scene, Button(scene, "Adjust"), "The forecast was adjusted");
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.GetByText("The forecast was adjusted").First, pause: 900);
            await scene.ClearHighlightsAsync();
            await scene.ScrollAsync(0, 900);
            await scene.PauseAsync(700);
            await ShowAsync(scene, scene.Page.GetByText("Billing mailing").First, pause: 1200);
            await scene.ClearHighlightsAsync();
        });
    }

    // Opens the one forecast of the site, on its first Wednesday, before the capture starts.
    private static async Task ClickLoadAsyncQuiet(Scene scene)
    {
        await scene.Page.GotoAsync(BaseUrl + "/Admin/workforce/forecasts", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("a[href*='/Admin/workforce/forecasts/']").Filter(new() { HasTextString = "Support voice" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.Page.Locator("a[href*='?day=']").Filter(new() { HasTextString = "Wed" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    // 07-coverage: make it the team's coverage; the Coverage list; the planner.
    private static async Task CoverageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/forecasts");
        await scene.Page.Locator("a[href*='/Admin/workforce/forecasts/']").Filter(new() { HasTextString = "Support voice" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cov-1", async () =>
        {
            await scene.ScrollAsync(0, -600);
            await SubmitAsync(scene, Button(scene, "Make It the Team's Coverage"), "The forecast is active");
            await scene.PauseAsync(400);
            await ShowAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Active" }).First, pause: 1100);
            await ShowAsync(scene, scene.Page.GetByText("The forecast is active").First, pause: 1400);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("cov-2", async () =>
        {
            await MenuAsync(scene, "calendars", "coverage");
            await scene.PauseAsync(500);
            var row = scene.Page.GetByText("Forecast: Support voice").First;
            await ShowAsync(scene, row, pause: 1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("cov-3", async () =>
        {
            await MenuAsync(scene, "calendars", "shift_schedules");
            await scene.PauseAsync(500);
            await ClickLoadAsync(scene, scene.Page.Locator("a.btn, a").Filter(new() { HasTextRegex = new Regex("^\\s*Plan\\s*$") }).First);
            await scene.PauseAsync(600);
            await scene.ScrollAsync(0, 1000);
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.GetByText("Coverage", new() { Exact = true }).First, pause: 1200);
            await ShowAsync(scene, scene.Page.GetByText("Auto-Schedule").First, pause: 1400);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("cov-4", async () =>
        {
            await scene.PauseAsync(1500);
        });
    }

    // 08-sample: the sample recipe, run on camera.
    private static async Task SampleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rec-1", async () =>
        {
            await MenuAsync(scene, "tools", "recipes");
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "Workforce for Contact Center");
            await scene.PauseAsync(800);
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasText = "Workforce for Contact Center sample" }).First;
            await ShowAsync(scene, row, pause: 1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(row.Locator("button, a.btn").Filter(new() { HasTextRegex = new Regex("^\\s*Run\\s*$") }).First, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator(".modal-footer button").Filter(new() { HasTextRegex = new Regex("^\\s*Yes\\s*$") }).First, pauseAfter: 300);
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GetByText("has been run successfully").First.WaitForAsync(new() { Timeout = 120_000 });
            });
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("rec-2", async () =>
        {
            await MenuAsync(scene, "workforce", "forecasting", "forecast_events");
            await scene.PauseAsync(2200);
            await MenuAsync(scene, "workforce", "forecasting", "planning_groups");
            await scene.PauseAsync(2200);
        });
    }
}

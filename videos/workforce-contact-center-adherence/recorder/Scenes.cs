using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Contact Center Adherence" video: giving every agent a worker, the sign-in punches, the
/// real-time board, a worker's day, an exception, the rules, and the agent's own days in My Work. The clips build on
/// each other and are recorded in one run, in the working day of the team; see the README.
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5505";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    // The sign-in of the agent Jamie Chen, made by running setup with her user name (see the README).
    public static string WorkerStatePath { get; } = Environment.GetEnvironmentVariable("VIDEO_WORKER_STATE") ?? Path.Combine(Root, "worker-state.json");

    // The day before the recording, which the saved days and the day page use.
    public static string Yesterday { get; } = Environment.GetEnvironmentVariable("VIDEO_YESTERDAY") ?? DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agents", AgentsAsync),
        ("04-punches", PunchesAsync),
        ("05-board", BoardAsync),
        ("06-day", DayAsync),
        ("07-exception", ExceptionAsync),
        ("08-rules", RulesAsync),
        ("09-my-work", MyWorkAsync),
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
        }, 100);
    }

    // Opens the admin menu the way a person does: group, sub-group, item. The keys are the menu's own names.
    private static async Task MenuAsync(Scene scene, params string[] path)
    {
        for (var i = 0; i < path.Length; i++)
        {
            var last = i == path.Length - 1;
            var locator = scene.Page.Locator((last ? "a." : "button.") + "oc-navigation-admin-" + string.Join('-', path.Take(i + 1))).First;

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

    // Replaces what a number box holds, as a person does: click it, clear it, type.
    private static async Task ReplaceAsync(Scene scene, ILocator box, string text)
    {
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, text);

        // A number box that keeps the focus changes its value when the page is scrolled over it.
        await box.EvaluateAsync("e => e.blur()");
    }

    // Types a time or a date into a date or time box with the keyboard, as a person does.
    private static async Task KeysAsync(Scene scene, ILocator box, string keys)
    {
        await scene.ClickAsync(box, pauseAfter: 200);
        await scene.Page.Keyboard.TypeAsync(keys, new() { Delay = 40 });
        await scene.PauseAsync(300);
    }

    // Brings the element near the top of the screen: a short way with the wheel, as a person does; the long way
    // (this page has 48 rows of a day) is a cut, so the narration is not left waiting.
    private static async Task ScrollToAsync(Scene scene, ILocator locator, double top = 120)
    {
        var box = await locator.BoundingBoxAsync();

        if (box is null)
        {
            return;
        }

        var delta = box.Y - top;

        if (Math.Abs(delta) < 10)
        {
            return;
        }

        if (Math.Abs(delta) > 900)
        {
            await scene.OffCameraAsync(async () => await scene.Page.EvaluateAsync("d => window.scrollBy(0, d)", delta), 100);
        }
        else
        {
            await scene.ScrollAsync(0, delta, Math.Max(8, (int)(Math.Abs(delta) / 60)));
        }

        await scene.PauseAsync(300);
    }

    // Signs the scene's browser in as another user, between two steps (the cut is invisible).
    private static async Task SwitchUserAsync(Scene scene, string statePath)
    {
        using var document = System.Text.Json.JsonDocument.Parse(File.ReadAllText(statePath));
        var cookies = new List<Cookie>();

        foreach (var c in document.RootElement.GetProperty("cookies").EnumerateArray())
        {
            cookies.Add(new Cookie
            {
                Name = c.GetProperty("name").GetString(),
                Value = c.GetProperty("value").GetString(),
                Domain = c.GetProperty("domain").GetString(),
                Path = c.GetProperty("path").GetString(),
                HttpOnly = c.GetProperty("httpOnly").GetBoolean(),
                Secure = c.GetProperty("secure").GetBoolean(),
            });
        }

        await scene.Context.ClearCookiesAsync();
        await scene.Context.AddCookiesAsync(cookies);
    }

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id);

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.GetByText(title, new() { Exact = true }) }).Last;

    private static ILocator Button(Scene scene, string text)
        => scene.Page.Locator("a.btn, button.btn, button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*" + Regex.Escape(text) + @"\s*$") }).First;

    // The card of one agent on the board.
    private static ILocator AgentCard(Scene scene, string name)
        => scene.Page.Locator(".card").Filter(new() { HasTextString = name }).Last;

    // 03-agents: give every agent a worker.
    private static async Task AgentsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("agent-1", async () =>
        {
            await MenuAsync(scene, "workforce", "contact_center_agents");
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "No worker" }).First, pause: 1500);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item span.badge").Filter(new() { HasTextString = "No worker" }).First, pause: 1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("agent-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Staff Profile" }).First, pause: 800);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(scene.Page.Locator("#TeamId"), "Customer Care");
            await scene.PauseAsync(300);
            await SubmitAsync(scene, Button(scene, "Create 1 Worker"), "Created 1 worker");
            await scene.PauseAsync(200);
        });

        await scene.StepAsync("agent-3", async () =>
        {
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "daniel.kim" }).First;
            await ShowAsync(scene, row.Locator("span.badge").Last, pause: 900);
            await scene.ClearHighlightsAsync();
            await ClickLoadAsync(scene, row.GetByRole(AriaRole.Link, new() { Name = "Staff Profile" }));
        });
    }

    // 04-punches: clock agents in at sign-in.
    private static async Task PunchesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("punch-1", async () =>
        {
            await MenuAsync(scene, "workforce", "time_management", "time_clock_policies");
            await ShowAsync(scene, scene.Page.GetByText("Customer Care hourly").First, pause: 2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("punch-2", async () =>
        {
            await ClickLoadAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Customer Care hourly" }).First);
            await ScrollToAsync(scene, scene.Page.GetByText("Workers can punch from").First, 200);
            await ShowAsync(scene, scene.Page.Locator("label[for='source-ContactCenter']"), pause: 1800);
            await ShowAsync(scene, scene.Page.GetByText("Tick none to allow all").First, pause: 2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("punch-3", async () =>
        {
            await MenuAsync(scene, "workforce", "time_management", "timesheets");
            await ClickLoadAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Jamie Chen" }).First);
            await ShowAsync(scene, scene.Page.GetByText("Clocked in").First, pause: 2600);
            await scene.ClearHighlightsAsync();
        });
    }

    // 05-board: the real-time board.
    private static async Task BoardAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("board-1", async () =>
        {
            await MenuAsync(scene, "workforce", "adherence", "real_time");

            foreach (var name in new[] { "Priya Patel", "Sofia Garcia", "daniel.kim", "Jamie Chen" })
            {
                await ShowAsync(scene, AgentCard(scene, name), pause: 700);
            }

            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("board-2", async () =>
        {
            var jamie = AgentCard(scene, "Jamie Chen");

            foreach (var label in new[] { "Scheduled", "State", "Next" })
            {
                await ShowAsync(scene, jamie.GetByText(label, new() { Exact = true }).First, pause: 1000);
            }

            await ShowAsync(scene, jamie, pause: 1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("board-3", async () =>
        {
            await ShowAsync(scene, AgentCard(scene, "Jamie Chen").Locator(".badge").First, pause: 1800);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, AgentCard(scene, "Priya Patel"), pause: 2600);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("board-4", async () =>
        {
            await ShowAsync(scene, AgentCard(scene, "Sofia Garcia"), pause: 2000);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator("#adherence-updated"), pause: 1500);
            await scene.ClearHighlightsAsync();
            var team = scene.Page.Locator("#TeamId");
            await scene.SelectAsync(team, "Customer Care");
            await scene.PauseAsync(1500);
        });
    }

    // 06-day: a worker's day.
    private static async Task DayAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/adherence");
        await scene.StartCaptureAsync();

        await scene.StepAsync("day-1", async () =>
        {
            await ClickLoadAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Priya Patel" }).First);
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("#date").FillAsync(Yesterday);
                await scene.Page.WaitForURLAsync(url => url.Contains(Yesterday), new() { Timeout = 30_000 });
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 150);
            await ShowAsync(scene, scene.Page.GetByText("Adherence of Priya Patel").First, pause: 1500);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator("#date"), pause: 2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("day-2", async () =>
        {
            foreach (var title in new[] { "Adherence", "Conformance", "Scheduled", "Exceptions" })
            {
                await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { Has = scene.Page.GetByText(title, new() { Exact = true }) }).First, pause: 1600);
            }

            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("day-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("div[role=img]").First, pause: 2000);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Meeting" }).First, pause: 2200);
            await ShowAsync(scene, scene.Page.GetByText("Times are in").First, pause: 1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("day-4", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Not saved yet").First, pause: 2400);
            await ShowAsync(scene, Button(scene, "Save"), pause: 2400);
            await scene.ClearHighlightsAsync();
        });
    }

    // 07-exception: record an exception.
    private static async Task ExceptionAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/adherence");
        await scene.Page.GetByRole(AriaRole.Link, new() { Name = "Priya Patel" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.Page.Locator("#date").FillAsync(Yesterday);
        await scene.Page.WaitForURLAsync(url => url.Contains(Yesterday), new() { Timeout = 30_000 });
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();

        await scene.StepAsync("exc-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Meeting" }).First, pause: 2200);
            await scene.ClearHighlightsAsync();
            await ClickLoadAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Add Exception" }).First);
        });

        await scene.StepAsync("exc-2", async () =>
        {
            await KeysAsync(scene, Field(scene, "Start"), "0300PM");
            await KeysAsync(scene, Field(scene, "End"), "0330PM");
            await ShowAsync(scene, scene.Page.GetByText("In the worker's time zone").First, pause: 1500);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Field(scene, "Reason"), pause: 1000);
            await scene.ClearHighlightsAsync();
            await scene.TypeAsync(Field(scene, "Note"), "One-to-one coaching");
            await SubmitAsync(scene, Button(scene, "Add"), "The exception was recorded");
        });

        await scene.StepAsync("exc-3", async () =>
        {
            var toast = scene.Page.Locator(".oc-notify-toast-container .btn-close, .oc-notify-toast-container button");

            if (await toast.CountAsync() > 0)
            {
                await scene.ClickAsync(toast.First, pauseAfter: 300);
            }

            await SubmitAsync(scene, Button(scene, "Compute Again"), "The day was computed again");
            await scene.PauseAsync(300);
            await ShowAsync(scene, scene.Page.Locator("div[class*='bg-secondary']").First, pause: 1200);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item .badge").Filter(new() { HasTextString = "Exception" }).First, pause: 1200);
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { Has = scene.Page.GetByText("Exceptions", new() { Exact = true }) }).First, pause: 1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("exc-4", async () =>
        {
            await MenuAsync(scene, "workforce", "adherence", "exceptions");
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Priya Patel" }).First, pause: 2600);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Remove" }).First, pause: 1500);
            await scene.ClearHighlightsAsync();
        });
    }

    // 08-rules: set the rules.
    private static async Task RulesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rule-1", async () =>
        {
            await MenuAsync(scene, "workforce", "adherence", "rule_sets");
            await ShowAsync(scene, scene.Page.GetByText("a team without one uses the default rules").First, pause: 1800);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Add Rule Set" }).First, pause: 1200);
            await scene.ClearHighlightsAsync();
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Customer Care" }).First;
            await ClickLoadAsync(scene, row.GetByRole(AriaRole.Link, new() { Name = "Edit" }));
        });

        await scene.StepAsync("rule-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "Name"), pause: 1000);
            await ShowAsync(scene, scene.Page.GetByText("Their sub-teams use it too").First, pause: 1600);
            await scene.ClearHighlightsAsync();

            foreach (var title in new[] { "Work", "Break", "Meal" })
            {
                await ScrollToAsync(scene, Card(scene, title), 150);
                await scene.PauseAsync(900);
            }
        });

        await scene.StepAsync("rule-3", async () =>
        {
            await ScrollToAsync(scene, Card(scene, "Work"), 150);
            await ShowAsync(scene, Card(scene, "Work").GetByText("In adherence when").First, pause: 1200);

            foreach (var id in new[] { "rule-0-Available", "rule-0-Reserved", "rule-0-Busy", "rule-0-WrapUp" })
            {
                await ShowAsync(scene, scene.Page.Locator("label[for='" + id + "']"), pause: 600);
            }

            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Field(scene, "rule-0-reasons"), pause: 1200);
            await ShowAsync(scene, scene.Page.GetByText("Optional, comma-separated").First, pause: 1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("rule-4", async () =>
        {
            foreach (var id in new[] { "rule-0-start", "rule-0-end", "rule-0-min", "rule-0-alert" })
            {
                await ShowAsync(scene, Field(scene, id), pause: 1300);
            }

            await scene.ClearHighlightsAsync();
            await SubmitAsync(scene, Button(scene, "Save"), "The rule set was saved");
        });
    }

    // 09-my-work: the agent's own days, as Jamie Chen.
    private static async Task MyWorkAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, WorkerStatePath, Path.GetDirectoryName(directory), durations);
        await scene.OpenAsync("/Admin/my-work");
        await scene.StartCaptureAsync();

        await scene.StepAsync("mine-1", async () =>
        {
            var link = scene.Page.Locator("a[href$='/Admin/my-work/adherence']").First;

            if (!await link.IsVisibleAsync())
            {
                await scene.ClickAsync(scene.Page.Locator("button.oc-navigation-admin-my_work").First, pauseAfter: 900);
            }

            await ShowAsync(scene, link, pause: 1800);
            await scene.ClearHighlightsAsync();
            await ClickLoadAsync(scene, link);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("mine-2", async () =>
        {
            foreach (var heading in new[] { "Day", "Adherence", "Conformance", "Out of adherence" })
            {
                await ShowAsync(scene, scene.Page.Locator("th, .fw-semibold").Filter(new() { HasTextRegex = new Regex(@"^\s*" + Regex.Escape(heading) + @"\s*$") }).First, pause: 700);
            }

            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator("tbody tr, li.list-group-item").First, pause: 2600);
            await scene.ClearHighlightsAsync();
        });
    }
}

using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Contact Center Intraday and Capacity Plans" video: the day as it happens, reforecasting, the
/// meeting finder, offers (made as admin, taken as the worker Jamie Chen), and a capacity plan. The clips build on
/// each other and are recorded in one run, in the middle of the team's day; see the README.
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5505";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    // The sign-in of the worker Jamie Chen, made by running setup with her user name (see the README).
    public static string WorkerStatePath { get; } = Environment.GetEnvironmentVariable("VIDEO_WORKER_STATE") ?? Path.Combine(Root, "worker-state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-day", DayAsync),
        ("04-reforecast", ReforecastAsync),
        ("05-meeting", MeetingAsync),
        ("06-offer", OfferAsync),
        ("07-take", TakeAsync),
        ("08-capacity-edit", CapacityEditAsync),
        ("08-capacity-plan", CapacityPlanAsync),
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

    // A column heading of the day's table.
    private static ILocator Heading(Scene scene, string text)
        => scene.Page.Locator("li.fw-semibold span").Filter(new() { HasTextRegex = new Regex(@"^\s*" + Regex.Escape(text) + @"\s*$") }).First;

    // The row of the day's table that starts at this time.
    private static ILocator Row(Scene scene, string time)
        => scene.Page.Locator("li.list-group-item.d-flex").Filter(new() { HasTextRegex = new Regex(@"^\s*" + Regex.Escape(time) + @"\b") }).First;

    private static async Task OpenIntradayAsync(Scene scene)
    {
        await scene.Page.GotoAsync(BaseUrl + "/Admin/workforce/intraday", new() { WaitUntil = WaitUntilState.NetworkIdle });
    }

    // 03-day: the day as it happens.
    private static async Task DayAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("day-1", async () =>
        {
            await MenuAsync(scene, "workforce", "forecasting", "intraday");
            await ShowAsync(scene, Field(scene, "PlanningGroupId"), pause: 1100);
            await ShowAsync(scene, Field(scene, "Date"), pause: 1100);
            await ShowAsync(scene, scene.Page.GetByText("Forecast against actual work and agents").First, pause: 1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("day-2", async () =>
        {
            await ShowAsync(scene, Card(scene, "Work so far"), pause: 1500);
            await ShowAsync(scene, Card(scene, "Rest of the day"), pause: 1500);
            await ShowAsync(scene, Card(scene, "Most agents short"), pause: 1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("day-3", async () =>
        {
            await ScrollToAsync(scene, Heading(scene, "Time"), 150);

            foreach (var heading in new[] { "Time", "Contacts (forecast)", "Handle time", "Needed" })
            {
                await ShowAsync(scene, Heading(scene, heading), pause: 800);
            }

            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Row(scene, "9:00 AM"), pause: 2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("day-4", async () =>
        {
            await ShowAsync(scene, Heading(scene, "Scheduled"), pause: 900);
            await scene.ClearHighlightsAsync();
            await ScrollToAsync(scene, Row(scene, "5:00 PM"), 400);
            await ShowAsync(scene, Row(scene, "5:00 PM").Locator(".badge").First, pause: 1500);
            await scene.ClearHighlightsAsync();
            await ScrollToAsync(scene, Row(scene, "9:00 AM"), 300);
            await ShowAsync(scene, Heading(scene, "Available"), pause: 900);
            await ShowAsync(scene, Row(scene, "9:00 AM"), pause: 1000);
            await ShowAsync(scene, Heading(scene, "Service level"), pause: 1300);
            await scene.ClearHighlightsAsync();
        });
    }

    // 04-reforecast: scale the rest of the day.
    private static async Task ReforecastAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/intraday");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ref-1", async () =>
        {
            await ShowAsync(scene, Card(scene, "Against the forecast"), pause: 6500);
            await scene.ClearHighlightsAsync();
            await SubmitAsync(scene, Button(scene, "Reforecast the Rest of the Day"), "The rest of the day was scaled");
        });

        await scene.StepAsync("ref-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("The rest of the day was scaled").First, pause: 1600);
            await scene.ClearHighlightsAsync();
            await ScrollToAsync(scene, Row(scene, "2:00 PM"), 300);
            await ShowAsync(scene, Row(scene, "2:00 PM"), pause: 1800);
            await scene.ClearHighlightsAsync();
        });
    }

    // 05-meeting: the best times for a meeting.
    private static async Task MeetingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/intraday");
        await scene.StartCaptureAsync();

        await scene.StepAsync("meet-1", async () =>
        {
            await ScrollToAsync(scene, Card(scene, "Best Times for a Meeting or Training"), 120);
            await ShowAsync(scene, Field(scene, "People"), pause: 1000);
            await ShowAsync(scene, Field(scene, "Minutes"), pause: 1000);
            await scene.ClearHighlightsAsync();
            await ClickLoadAsync(scene, Button(scene, "Find"));
            await scene.PauseAsync(400);
        });

        await scene.StepAsync("meet-2", async () =>
        {
            await ScrollToAsync(scene, Card(scene, "Best Times for a Meeting or Training"), 120);
            await ShowAsync(scene, Card(scene, "Best Times for a Meeting or Training"), pause: 2600);
            await scene.ClearHighlightsAsync();
        });
    }

    // 06-offer: extra hours, 17:00 to 19:00.
    private static async Task OfferAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/intraday");
        await scene.StartCaptureAsync();

        await scene.StepAsync("off-1", async () =>
        {
            await ScrollToAsync(scene, Card(scene, "Offer Extra Hours or Time Off"), 120);
            await scene.SelectAsync(Field(scene, "Kind"), "Extra hours");
            await KeysAsync(scene, Field(scene, "Start"), "0500PM");
            await KeysAsync(scene, Field(scene, "End"), "0700PM");
            await ReplaceAsync(scene, Field(scene, "Places"), "2");
            await scene.TypeAsync(Field(scene, "Note"), "Busy afternoon");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("off-2", async () =>
        {
            await SubmitAsync(scene, Button(scene, "Offer"), "The offer is in the team's My Work");
            await scene.PauseAsync(300);
            await ShowAsync(scene, scene.Page.GetByText("The offer is in the team's My Work").First, pause: 1300);
            await scene.ClearHighlightsAsync();
            await ScrollToAsync(scene, Card(scene, "Offer Extra Hours or Time Off"), 120);
            await ShowAsync(scene, scene.Page.Locator("li, div").Filter(new() { HasTextString = "0 of 2 taken" }).Last, pause: 1800);
            await scene.ClearHighlightsAsync();
        });
    }

    // 07-take: the worker takes the offer, the dispatcher sees who took it.
    private static async Task TakeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, WorkerStatePath);
        await scene.OpenAsync("/Admin/my-work");
        await scene.StartCaptureAsync();

        await scene.StepAsync("take-1", async () =>
        {
            await MenuAsync(scene, "my_work", string.Empty);
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.Locator("div").Filter(new() { Has = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Take It" }) }).Filter(new() { HasTextString = "Busy afternoon" }).Last, pause: 2200);
            await scene.ClearHighlightsAsync();
            await SubmitAsync(scene, Button(scene, "Take It"), "Done: your shift is changed");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("take-2", async () =>
        {
            await MenuAsync(scene, "my_work", "schedule");
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.GetByText("09:00–19:00").First, pause: 2400);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("take-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SwitchUserAsync(scene, StatePath);
                await scene.Page.GotoAsync(BaseUrl + "/Admin/workforce/intraday", new() { WaitUntil = WaitUntilState.NetworkIdle });
            });
            await ScrollToAsync(scene, Card(scene, "Offer Extra Hours or Time Off"), 120);
            var row = scene.Page.Locator("li.d-flex").Filter(new() { HasTextString = "1 of 2 taken" }).First;
            await ShowAsync(scene, row.GetByText("1 of 2 taken").First, pause: 1300);
            await scene.ClearHighlightsAsync();
            await SubmitAsync(scene, row.GetByRole(AriaRole.Button, new() { Name = "Close" }), "The offer is closed");
            await scene.PauseAsync(200);
            await ShowAsync(scene, scene.Page.GetByText("The offer is closed").First, pause: 1000);
            await scene.ClearHighlightsAsync();
            await ScrollToAsync(scene, Card(scene, "Offer Extra Hours or Time Off"), 200);
            await ShowAsync(scene, scene.Page.Locator("li.d-flex").Filter(new() { HasTextString = "1 of 2 taken" }).First, pause: 1200);
            await scene.ClearHighlightsAsync();
        });
    }

    // 08-capacity-edit: the capacity plan Support voice 2027.
    private static async Task CapacityEditAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("cap-1", async () =>
        {
            await MenuAsync(scene, "workforce", "forecasting", "capacity_plans");
            await ClickLoadAsync(scene, scene.Page.Locator("a.create, a.btn").Filter(new() { HasTextString = "Add Capacity Plan" }).First);
            await scene.TypeAsync(Field(scene, "Name"), "Support voice 2027");
            await scene.SelectAsync(Field(scene, "PlanningGroupId"), "Support voice");
            await KeysAsync(scene, Field(scene, "StartDate"), "01042027");
            await ReplaceAsync(scene, Field(scene, "Weeks"), "52");
        });

        await scene.StepAsync("cap-2", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "WeeklyWorkloadHours"), 300);
            await ReplaceAsync(scene, Field(scene, "WeeklyWorkloadHours"), "600");
            await ShowAsync(scene, scene.Page.GetByText("Leave empty to use the average of the last four weeks").First, pause: 1800);
            await scene.ClearHighlightsAsync();
            await ReplaceAsync(scene, Field(scene, "GrowthPercentPerYear"), "8");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("cap-3", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "CurrentFte"), 300);
            await ReplaceAsync(scene, Field(scene, "CurrentFte"), "30");
            await ShowAsync(scene, scene.Page.GetByText("Leave empty to count the team's workers").First, pause: 1500);
            await ShowAsync(scene, Field(scene, "HoursPerFte"), pause: 1200);
            await scene.ClearHighlightsAsync();
            await ReplaceAsync(scene, Field(scene, "AttritionPercentPerMonth"), "2.5");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("cap-4", async () =>
        {
            await ScrollToAsync(scene, scene.Page.GetByText("Hiring Classes", new() { Exact = true }).First, 150);
            var table = scene.Page.Locator("table").Filter(new() { HasTextString = "Training weeks" }).First;
            var dates = table.Locator("input[type=date]");
            var sizes = table.Locator("input[aria-label='Agents']");
            await KeysAsync(scene, dates.Nth(0), "02012027");
            await ReplaceAsync(scene, sizes.Nth(0), "4");
            await KeysAsync(scene, dates.Nth(1), "07052027");
            await ReplaceAsync(scene, sizes.Nth(1), "5");

            foreach (var heading in new[] { "First day", "Agents", "Training weeks", "Ramp-up weeks" })
            {
                await ShowAsync(scene, table.Locator("th").Filter(new() { HasTextRegex = new Regex(@"^\s*" + Regex.Escape(heading) + @"\s*$") }).First, pause: 350);
            }

            await scene.ClearHighlightsAsync();
            await ClickLoadAsync(scene, Button(scene, "Save"));
        });
    }

    // 08-capacity-plan: the plan page.
    private static async Task CapacityPlanAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/capacity-plans");
        await scene.Page.Locator("a[href*='/Admin/workforce/capacity-plans/view/']").First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cap-5", async () =>
        {
            foreach (var title in new[] { "Work in the first week", "Agents needed", "Agents expected", "Weeks short" })
            {
                await ShowAsync(scene, Card(scene, title), pause: 1300);
            }

            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.GetByText("You're first short in the week of").First, pause: 2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("cap-6", async () =>
        {
            await scene.ScrollAsync(0, 500);
            await scene.PauseAsync(1200);

            foreach (var heading in new[] { "Week of", "Work (h)", "Needed", "Expected", "In training", "Over or short" })
            {
                await ShowAsync(scene, scene.Page.Locator("li.fw-semibold span, th").Filter(new() { HasTextRegex = new Regex(@"^\s*" + Regex.Escape(heading) + @"\s*$") }).First, pause: 450);
            }

            await scene.ClearHighlightsAsync();
            await scene.ScrollAsync(0, 700);
            await scene.PauseAsync(1500);
        });
    }
}

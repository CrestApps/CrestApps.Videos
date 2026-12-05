using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Shift Planning" video, one method per "clip" of storyboard.json. The clips build on each other (the
/// schedule made in 03-start is filled in 04-fill, auto-scheduled in 05-auto, and so on), so record them in this order,
/// from the snapshot made after the seed.
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-start", StartAsync),
        ("04-fill", FillAsync),
        ("05-auto", AutoAsync),
        ("06-coverage", CoverageAsync),
        ("07-publish", PublishAsync),
        ("08-changes", ChangesAsync),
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

    // Opens the dashboard, before the capture starts: the menu is closed there.
    private static async Task OpenDashboardAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
    }

    // Clicks Calendars (when its list is closed) and then the item.
    private static async Task GoToAsync(Scene scene, string item)
    {
        var link = scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(item) + "\\s*$") }).First;

        if (!await link.IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.GetByText("Calendars", new() { Exact = true }).First, pauseAfter: 700);
        }

        await scene.ClickAsync(link, pauseAfter: 200);
        await scene.PauseAsync(1200);
    }

    private static ILocator Hint(Scene scene, string text)
        => scene.Page.Locator(".hint, .form-text, span.text-muted, small").Filter(new() { HasTextString = text }).First;

    // Highlights something for a moment.
    private static async Task ShowAsync(Scene scene, ILocator locator, int milliseconds = 1800)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(locator);
        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    private static async Task SetAsync(Scene scene, ILocator field, string value)
    {
        await scene.ClickAsync(field, pauseAfter: 250);
        await field.FillAsync(value);
        await scene.PauseAsync(500);
    }

    // Picks an option of a native select by the text it starts with.
    private static async Task PickAsync(Scene scene, ILocator select, string startsWith, int pauseAfter = 700)
    {
        var label = await select.EvaluateAsync<string>("(s, t) => [...s.options].find(o => o.text.replace(/\\u00a0/g, ' ').trim().startsWith(t)).text", startsWith);
        await scene.SelectAsync(select, label, pauseAfter);
    }

    private static ILocator Row(Scene scene, string text)
        => scene.Page.Locator("li.item").Filter(new() { HasTextString = text }).First;

    private static async Task ActionsAsync(Scene scene, string text, string action)
    {
        var row = Row(scene, text);
        await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 700);
        await scene.ClickAsync(row.Locator(".dropdown-item").Filter(new() { HasTextString = action }).First, pauseAfter: 1000);
    }

    private static ILocator SaveButton(Scene scene) => scene.Page.Locator("button[type=submit]:has-text('Save')").First;

    private static async Task SaveAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        await scene.PauseAsync(1200);
    }

    // The board: a row for each worker, a cell for each day (the last cell is the Hours column).
    private static ILocator WorkerRow(Scene scene, string worker)
        => scene.Page.Locator("tbody tr").Filter(new() { Has = scene.Page.Locator("th", new() { HasTextString = worker }) }).First;

    private static ILocator Cell(Scene scene, string worker, int day) => WorkerRow(scene, worker).Locator("td").Nth(day);

    private static ILocator ShiftLink(Scene scene, string worker, int day)
        => Cell(scene, worker, day).Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*\\d\\d:\\d\\d") }).First;

    private static ILocator AddLink(Scene scene, string worker, int day)
        => Cell(scene, worker, day).Locator("a[aria-label^='Add a shift']").First;

    private static ILocator Coverage(Scene scene) => scene.Page.Locator("tfoot tr").Last;

    private static ILocator Bar(Scene scene) => scene.Page.Locator(".card-body").Filter(new() { Has = scene.Page.Locator("button:has-text('Auto-Schedule')") }).First;

    private static ILocator Message(Scene scene) => scene.Page.Locator(".alert, .notification, .message").Filter(new() { HasTextRegex = new Regex("\\w") }).First;

    private static async Task AddShiftAsync(Scene scene, string worker, int day)
    {
        await scene.MoveToAsync(Cell(scene, worker, day));
        await scene.PauseAsync(600);
        await scene.ClickAndWaitForNavigationAsync(AddLink(scene, worker, day));
        await scene.PauseAsync(800);
    }

    // The messages that stay (the blue ones) cover the buttons of the bar: close them, as a person would.
    private static async Task CloseToastsAsync(Scene scene)
    {
        foreach (var close in await scene.Page.Locator(".toast .btn-close").AllAsync())
        {
            if (await close.IsVisibleAsync())
            {
                await scene.ClickAsync(close, pauseAfter: 400);
            }
        }
    }

    private static ILocator ServiceDeskRow(Scene scene, string dates)
        => scene.Page.Locator("li.item").Filter(new() { HasTextString = dates }).Filter(new() { HasTextString = "Service Desk" }).First;

    private static async Task OpenBoardAsync(Scene scene, string dates)
    {
        await scene.OpenAsync("/Admin/workforce/schedules");
        var href = await ServiceDeskRow(scene, dates).Locator("a", new() { HasTextString = "Plan" }).First.GetAttributeAsync("href");
        await scene.OpenAsync(href);
        await CompactMenuAsync(scene);
        await scene.PauseAsync(800);
    }

    // Gives the board the room of the whole window (the menu shrinks to its icons).
    private static Task CompactMenuAsync(Scene scene)
        => scene.Page.EvaluateAsync("() => { if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");

    private static Task ExpandMenuAsync(Scene scene)
        => scene.Page.EvaluateAsync("() => { if (document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");

    private const string Planned = "12/7/2026";

    private static async Task StartAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("start-1", async () =>
        {
            await GoToAsync(scene, "Shift Schedules");
            await ShowAsync(scene, scene.Page.Locator("li.item").First, 1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:has-text('Start a Schedule')").First);
            await scene.PauseAsync(800);
            await PickAsync(scene, scene.Page.Locator("#TeamId"), "Service Desk");
            await ShowAsync(scene, scene.Page.Locator("#StartDate").Locator("xpath=.."), 1500);
            await ShowAsync(scene, scene.Page.Locator("#Weeks").Locator("xpath=.."), 1500);
            await ShowAsync(scene, scene.Page.Locator("#Name").Locator("xpath=.."), 1800);
        });

        await scene.StepAsync("start-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:has-text('Start')").First);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.Locator("text=Week 1 of 2").First, 1500);
            await ShowAsync(scene, scene.Page.Locator("th", new() { HasTextString = "Worker" }).First, 1500);
            await ShowAsync(scene, scene.Page.Locator("tbody tr").Filter(new() { HasTextString = "Open shifts" }).First, 1800);
        });

        await scene.StepAsync("start-3", async () =>
        {
            await ShowAsync(scene, Bar(scene), 2200);
            await ShowAsync(scene, scene.Page.Locator("th", new() { HasTextString = "Hours" }).First, 2000);
        });
    }

    private static async Task FillAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenBoardAsync(scene, Planned);
        await scene.StartCaptureAsync();

        await scene.StepAsync("fill-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:has-text('Apply Rotations')").First);
            await scene.PauseAsync(2500);
            await ShowAsync(scene, WorkerRow(scene, "Jamie Chen"), 1500);
        });

        await scene.StepAsync("fill-2", async () =>
        {
            await AddShiftAsync(scene, "Daniel Okafor", 0);
            await ShowAsync(scene, scene.Page.Locator("#WorkerId").Locator("xpath=.."), 1200);
            await PickAsync(scene, scene.Page.Locator("#TemplateId"), "Late");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name=applyTemplate]"));
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator("#Start").Locator("xpath=.."), 1500);
            await ShowAsync(scene, scene.Page.Locator("#Segments"), 1500);
        });

        await scene.StepAsync("fill-3", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#Notes"), "Cover the evening callbacks.");
            await scene.PauseAsync(500);
            await SaveAsync(scene);
            await ShowAsync(scene, ShiftLink(scene, "Daniel Okafor", 0), 1200);
            var open = scene.Page.Locator("tbody tr").Filter(new() { HasTextString = "Open shifts" }).First;
            await scene.MoveToAsync(open.Locator("td").Nth(4));
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(open.Locator("td").Nth(4).Locator("a[aria-label^='Add a shift']").First);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("#WorkerId").Locator("xpath=.."), 1200);
            await PickAsync(scene, scene.Page.Locator("#TemplateId"), "Late");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name=applyTemplate]"));
            await scene.PauseAsync(600);
            await SaveAsync(scene);
            await ShowAsync(scene, Bar(scene), 1500);
        });

        await scene.StepAsync("fill-5", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(ShiftLink(scene, "Daniel Okafor", 0));
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("a:has-text('Delete')").First, 2500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:has-text('Cancel')").First);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("fill-4", async () =>
        {
            var copy = scene.Page.Locator("form:has(button:has-text('Copy'))").First;
            await ShowAsync(scene, copy.Locator("select").First, 1800);
            await ShowAsync(scene, copy.Locator("button:has-text('Copy')").First, 1800);
        });
    }

    private static async Task AutoAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenBoardAsync(scene, Planned);
        await scene.StartCaptureAsync();

        await scene.StepAsync("auto-1", async () =>
        {
            var auto = scene.Page.Locator("button:has-text('Auto-Schedule')").First;
            await scene.MoveToAsync(auto);
            await scene.PauseAsync(1800);
            await scene.ClickAndWaitForNavigationAsync(auto);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("auto-2", async () =>
        {
            var daniel = WorkerRow(scene, "Daniel Okafor");
            await scene.MoveToAsync(Cell(scene, "Daniel Okafor", 0));
            await scene.HighlightAsync(daniel);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, WorkerRow(scene, "Jamie Chen"), 2000);
            await ShowAsync(scene, WorkerRow(scene, "Sofia Reyes"), 2000);
        });

        await scene.StepAsync("auto-3", async () =>
        {
            // The messages of the first run fade after a few seconds, so the run is repeated: it adds nothing more, and says so.
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:has-text('Auto-Schedule')").First);
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.Locator(".toast.message-success").First, 2200);
            await ShowAsync(scene, scene.Page.Locator(".toast.message-information").First, 1600);

            await ShowAsync(scene, Bar(scene), 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[aria-label='Next Week']").First);
            await scene.PauseAsync(2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[aria-label='Previous Week']").First);
            await scene.PauseAsync(1200);
        });
    }

    private static async Task CoverageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenBoardAsync(scene, Planned);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cov-1", async () =>
        {
            var row = Coverage(scene);
            await row.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            foreach (var i in Enumerable.Range(1, 7))
            {
                await scene.MoveToAsync(row.Locator("td").Nth(i - 1));
                await scene.PauseAsync(700);
            }

            await ShowAsync(scene, row, 1500);
        });

        await scene.StepAsync("cov-2", async () =>
        {
            var monday = Coverage(scene).Locator("td").Nth(0);
            await ShowAsync(scene, monday, 2600);
            foreach (var cell in await Coverage(scene).Locator("td").AllAsync())
            {
                if (await cell.Locator(".text-danger, .bg-danger, .badge-danger, .text-bg-danger").CountAsync() > 0)
                {
                    await ShowAsync(scene, cell, 1500);
                }
            }
        });

        await scene.StepAsync("cov-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(ShiftLink(scene, "Sofia Reyes", 0));
            await scene.PauseAsync(700);
            var segments = scene.Page.Locator("#Segments");
            await scene.ClickAsync(segments, pauseAfter: 300);
            await segments.FillAsync(string.Empty);
            await scene.TypeAsync(segments, "12:00-12:30 Meal");
            await scene.PauseAsync(500);
            await SaveAsync(scene);
            var row = Coverage(scene);
            await row.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, row, 2500);
        });
    }

    private static async Task PublishAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenBoardAsync(scene, Planned);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pub-1", async () =>
        {
            var publish = scene.Page.Locator("button:has-text('Publish')").First;
            await ShowAsync(scene, publish, 1500);
            await scene.ClickAndWaitForNavigationAsync(publish);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("pub-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".toast.message-success").First, 1800);

            await ShowAsync(scene, scene.Page.Locator("span:has-text('Published, version')").First, 1800);
            var calendar = scene.Page.Locator("a:has-text('Team Calendar')").First;
            var calendarPath = await calendar.GetAttributeAsync("href");
            await CloseToastsAsync(scene);
            await scene.ClickAsync(calendar, pauseAfter: 300);
            await scene.Page.WaitForURLAsync(new Regex("/Admin/calendar"), new() { WaitUntil = WaitUntilState.Load, Timeout = 20000 });
            await scene.NavigateAsync(calendarPath);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator("button[aria-label='Next Week']").First, pauseAfter: 1200);
            await scene.PauseAsync(2500);
            await scene.ScrollAsync(0, 450, steps: 8);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("pub-3", async () =>
        {
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await ExpandMenuAsync(scene);
            await GoToAsync(scene, "Open Shifts");
            await ShowAsync(scene, scene.Page.Locator("li.item").First, 2500);
        });
    }

    private static async Task ChangesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        // Off camera: a second schedule, for Install Crew A, one week, left empty. It is the draft that is deleted in chg-4.
        await scene.OpenAsync("/Admin/workforce/schedules/create");
        await PickAsync(scene, scene.Page.Locator("#TeamId"), "Install Crew A", 300);
        await scene.Page.Locator("#Weeks").FillAsync("1");
        await scene.Page.Locator("button[type=submit]:has-text('Start')").First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("chg-1", async () =>
        {
            await GoToAsync(scene, "Shift Schedules");
            await scene.ClickAndWaitForNavigationAsync(ServiceDeskRow(scene, Planned).Locator("a", new() { HasTextString = "Plan" }).First);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("button:has-text('Publish Changes')").First, 1200);
            await scene.ClickAndWaitForNavigationAsync(ShiftLink(scene, "Sofia Reyes", 2));
            await scene.PauseAsync(600);
            await SetAsync(scene, scene.Page.Locator("#Start"), "10:00");
            await SetAsync(scene, scene.Page.Locator("#End"), "18:00");
            await SaveAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:has-text('Publish Changes')").First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("span:has-text('Published, version 2')").First, 1500);
        });

        await scene.StepAsync("chg-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(ShiftLink(scene, "Jamie Chen", 3));
            await scene.PauseAsync(600);
            var reason = scene.Page.Locator("#published-reason");
            await reason.ScrollIntoViewIfNeededAsync();
            await scene.TypeAsync(reason, "Dentist appointment");
            await scene.ClickAsync(scene.Page.Locator("#published-worker-asked"), pauseAfter: 400);
            await SetAsync(scene, scene.Page.Locator("#published-start"), "09:00");
            await SetAsync(scene, scene.Page.Locator("input[name=end]").First, "15:00");
            await ShowAsync(scene, scene.Page.Locator("button:has-text('Give It to Them Now')").First, 1500);
            await ShowAsync(scene, scene.Page.Locator("button:has-text('Take It Off the Schedule Now')").First, 1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:has-text('Change the Hours Now')").First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("chg-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("nav[aria-label='Breadcrumb'] a").Nth(1));
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:has-text('Change Log')").First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("li.item").First, 2200);
            await ShowAsync(scene, scene.Page.Locator("li.item").Nth(1), 2200);
        });

        await scene.StepAsync("chg-4", async () =>
        {
            await GoToAsync(scene, "Shift Schedules");
            var published = ServiceDeskRow(scene, Planned);
            await ShowAsync(scene, published.Locator("a", new() { HasTextString = "Plan" }).First, 1500);
            await scene.ClickAsync(published.Locator("button.actions"), pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            var draft = Row(scene, "Install Crew A");
            await scene.ClickAsync(draft.Locator("button.actions"), pauseAfter: 700);
            await scene.ClickAsync(draft.Locator(".dropdown-item").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 1500);
            await scene.WaitForNavigationAsync(async () => await scene.Page.Locator(".modal.show button.btn-danger, .modal.show button:has-text('Ok')").First.ClickAsync());
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("chg-5", async () =>
        {
            await GoToAsync(scene, "Manage Calendars");
            var row = Row(scene, "Service Desk");
            await scene.ClickAsync(row.Locator("button.actions, .dropdown-toggle").First, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(row.Locator(".dropdown-item").Filter(new() { HasTextString = "Shift Schedules" }).First);
            await scene.PauseAsync(2000);
        });
    }
}

using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Dispatch video. The site is the one of seed.recipe.json (see the README), recorded in order:
/// each clip leaves the day's visits as the next one expects.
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
        ("03-before", BeforeAsync),
        ("04-schedule", ScheduleAsync),
        ("05-board", BoardAsync),
        ("06-optimize", OptimizeAsync),
        ("07-crews", CrewsAsync),
    ];

    // The start of the first visit scheduled in clip 04, so that clip 04's last step can ask for the same time.
    private static string s_firstStart = "09:00";

    // The ids of seed.recipe.json (they are the same on every site made from it).
    private const string JamieId = "j1t5bdv037qtdz7eekfzbcr9v4";
    private const string RepairTypeId = "fbac6a9ztp16a90dv1fqp3ffw6";
    private const string InstallTypeId = "apebahqgexv5sjwsh2k1brfcp5";
    private const string CambridgeId = "2hv1fdsjqsdcdda8g07r5c36p1";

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

    private static ILocator Button(Scene scene, string name) => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    private static ILocator Link(Scene scene, string name) => scene.Page.GetByRole(AriaRole.Link, new() { Name = name, Exact = true }).First;

    // A card of an editor: a fieldset with a legend.
    private static ILocator Card(Scene scene, string title) => scene.Page.Locator("fieldset.card").Filter(new() { Has = scene.Page.Locator("legend", new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }) }).First;

    private static async Task ShowAsync(Scene scene, ILocator locator, string caption = null, int pause = 1200)
    {
        await scene.HighlightAsync(locator, caption);
        await scene.PauseAsync(pause);
    }

    // Picks people in a bootstrap-select list, by clicking its button and then the names.
    private static async Task ChooseWhoAsync(Scene scene, params string[] names)
    {
        var toggle = scene.Page.Locator("button[data-id='assign-workers']");
        await scene.ClickAsync(toggle, pauseAfter: 500);

        foreach (var name in names)
        {
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasText = name }).First, pauseAfter: 400);
        }

        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(300);
    }

    private static async Task OpenWorkOrderAsync(Scene scene, string summary)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/work-orders/view/']").Filter(new() { HasText = summary }).First);
    }

    private static ILocator Row(Scene scene, string name) => scene.Page.Locator(".db-row").Filter(new() { Has = scene.Page.Locator(".db-name", new() { HasText = name }) }).First;

    private static ILocator WaitingCard(Scene scene, string summary) => scene.Page.Locator(".db-card").Filter(new() { HasText = summary }).First;

    private static async Task<string> TitleOfAsync(ILocator locator) => ((await locator.GetAttributeAsync("title")) ?? string.Empty).Replace("\r", string.Empty).Replace("\n", " · ");

    // 03-before: the Get Started checklist, the Technician capability, the shifts, who can do it and the place of a job.
    private static async Task BeforeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/dispatch/board");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pre-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Get Started"));
            await scene.PauseAsync(1500);
            await scene.ScrollAsync(0, 520, 30);
            await scene.PauseAsync(2500);
            await scene.ScrollAsync(0, -520, 30);
        });

        await scene.StepAsync("pre-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Technicians"));
            await scene.PauseAsync(800);
            await scene.NavigateAsync("/Admin/staff");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"a[href$='/Admin/staff/edit/{JamieId}']").First);
            await ShowAsync(scene, Card(scene, "Capabilities"), pause: 600);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Card(scene, "Capabilities").Locator("label", new() { HasText = "Technician" }).First, pauseAfter: 700);
            await scene.HighlightAsync(Card(scene, "Capabilities"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Card(scene, "Place of Work"));
            await scene.TypeAsync(scene.Page.Locator("input[name='StaffMember.HomeBase']"), "18 Quarry Lane, Somerville, MA 02143", delay: 40);
            await scene.PauseAsync(600);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Save"));
        });

        await scene.StepAsync("pre-3", async () =>
        {
            await scene.NavigateAsync("/Admin/workforce/schedules");
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Field Service, December"));
            await ShowAsync(scene, scene.Page.GetByText("Published, version 1").First, pause: 1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("pre-4", async () =>
        {
            await scene.NavigateAsync($"/Admin/work-orders/types/edit/{RepairTypeId}");
            await ShowAsync(scene, Card(scene, "Who Can Do It"), pause: 2500);
            await scene.ClearHighlightsAsync();
            await scene.NavigateAsync($"/Admin/geo/territories/edit/{CambridgeId}");
            await ShowAsync(scene, Card(scene, "Who Serves It"), pause: 2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("pre-5", async () =>
        {
            await scene.NavigateAsync("/Admin/work-orders");
            await OpenWorkOrderAsync(scene, "Radiator stays cold");
            await ShowAsync(scene, scene.Page.GetByText("Not on the map yet").First, pause: 1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Edit"));
            var map = scene.Page.Locator("#work-order-map");
            await map.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.ClickAsync(map, offsetX: 20, offsetY: -10, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Save"));
        });
    }

    // 04-schedule: one visit scheduled from its page, with its preferred technician and a refused assignment.
    private static async Task ScheduleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/work-orders");
        await scene.StartCaptureAsync();
        string visitUrl = null;

        await scene.StepAsync("sch-1", async () =>
        {
            await OpenWorkOrderAsync(scene, "No heat upstairs");
            await ShowAsync(scene, scene.Page.GetByText("Unscheduled", new() { Exact = true }).First, pause: 1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Schedule It"));
            visitUrl = scene.Page.Url;
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("sch-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Find Technicians"));
            var table = scene.Page.Locator("table").Filter(new() { HasText = "Earliest" }).First;
            var earliest = (await table.Locator("tbody tr").First.Locator("td").Nth(1).InnerTextAsync()).Trim();
            s_firstStart = earliest[..5];
            var score = table.Locator("tbody tr").First.Locator("td").Nth(3);
            await scene.MoveToAsync(score);

            // The browser's own tooltip is not part of a screencast: the same text is drawn as the caption.
            await scene.HighlightAsync(score, await score.GetAttributeAsync("title"));
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("sch-3", async () =>
        {
            await scene.ClearHighlightsAsync();
            var table = scene.Page.Locator("table").Filter(new() { HasText = "Earliest" }).First;
            var marcus = table.Locator("tbody tr").Filter(new() { HasText = "Marcus Hill" }).First;
            await ShowAsync(scene, marcus.Locator("td").Nth(4), pause: 1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("summary").Filter(new() { HasText = "ruled out" }).First, pauseAfter: 1500);
        });

        await scene.StepAsync("sch-3b", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/work-orders/view/']").First);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Edit"));
            await ShowAsync(scene, Card(scene, "Technicians"), pause: 1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("button[data-id='staff-picker-WorkOrder-PreferredWorkerIds']"), pauseAfter: 600);
            await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show input[type='search']").First, "Jamie", delay: 70);
            await scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasText = "Jamie Chen" }).First.WaitForAsync();
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasText = "Jamie Chen" }).First, pauseAfter: 600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Save"));
            await scene.NavigateAsync(new Uri(visitUrl).PathAndQuery);
        });

        await scene.StepAsync("sch-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Find Technicians"));
            var table = scene.Page.Locator("table").Filter(new() { HasText = "Earliest" }).First;
            var jamie = table.Locator("tbody tr").Filter(new() { HasText = "Jamie Chen" }).First;
            await ShowAsync(scene, jamie.GetByRole(AriaRole.Button, new() { Name = "Assign" }), pause: 1200);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.GetByText("Or choose who").First, pause: 1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(jamie.GetByRole(AriaRole.Button, new() { Name = "Assign" }));
        });

        await scene.StepAsync("sch-5", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasText = "When and Who" }).First, pause: 2500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/work-orders/view/']").First);
            await scene.PauseAsync(2500);
            await scene.NavigateAsync("/Admin/dispatch/visits");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/dispatch/visits/']").Filter(new() { HasText = "V-000008" }).First);
            await ChooseWhoAsync(scene, "Jamie Chen");
            var start = scene.Page.Locator("form[action$='/assign'] input[name='start']");
            var day = await scene.Page.Locator("form[action$='/assign'] input[name='day']").InputValueAsync();
            await start.FillAsync($"{day}T{s_firstStart}");
        });

        await scene.StepAsync("sch-6", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Assign"));
        });
    }

    // 05-board: the day on the board, the unscheduled visits, the map, dragging a visit and Find technician.
    private static async Task BoardAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/dispatch/board");
        await scene.PauseAsync(500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("brd-1", async () =>
        {
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Row(scene, "Dana Brooks").Locator(".db-open").First, pause: 1200);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Row(scene, "Dana Brooks").Locator(".db-timeoff").First, pause: 1200);
            await scene.ClearHighlightsAsync();
            var visit = Row(scene, "Marcus Hill").Locator(".db-visit").First;
            await scene.MoveToAsync(visit);
            await scene.HighlightAsync(visit, await TitleOfAsync(visit));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            var travel = Row(scene, "Marcus Hill").Locator(".db-travel").First;

            if (await travel.CountAsync() > 0)
            {
                await ShowAsync(scene, travel, pause: 1500);
                await scene.ClearHighlightsAsync();
            }

            var now = scene.Page.Locator(".db-now").First;

            if (await now.CountAsync() > 0)
            {
                await ShowAsync(scene, now, pause: 1200);
                await scene.ClearHighlightsAsync();
            }
        });

        await scene.StepAsync("brd-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".db-queue").First, pause: 1500);
            await scene.ClearHighlightsAsync();
            var map = scene.Page.Locator(".leaflet-container").First;
            await map.ScrollIntoViewIfNeededAsync();
            await scene.ScrollAsync(0, 260, 20);
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.Locator(".leaflet-marker-icon").Nth(2), pauseAfter: 1500);
        });

        await scene.StepAsync("brd-3", async () =>
        {
            await scene.ScrollAsync(0, -1200, 20);
            await scene.PauseAsync(600);
            var track = Row(scene, "Marcus Hill").Locator(".db-track").First;
            var box = await track.BoundingBoxAsync();
            await scene.DragToAsync(WaitingCard(scene, "Pilot light keeps going out"), track, offsetX: box.Width * (4.0 / 11.0 - 0.5));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("brd-4", async () =>
        {
            await scene.ClickAsync(WaitingCard(scene, "Noisy blower").GetByRole(AriaRole.Button, new() { Name = "Find technician" }), pauseAfter: 1800);
            await scene.ClickAsync(scene.Page.Locator("button, a, input[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Assign\s*$") }).First, pauseAfter: 1500);
        });

        await scene.StepAsync("brd-5", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByTitle("The Day After").First, pauseAfter: 1200);
            await scene.ClickAsync(Link(scene, "Today"), pauseAfter: 1000);
            await ShowAsync(scene, scene.Page.Locator("select").Filter(new() { HasText = "Every team" }).First, pause: 1200);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator("select").Filter(new() { HasText = "Technicians (Technician)" }).First, pause: 1200);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator(".badge, span").Filter(new() { HasTextRegex = new Regex("^Live$") }).First, pause: 1500);
        });
    }

    // 06-optimize: Optimize the Day, the proposed moves and applying them.
    private static async Task OptimizeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/dispatch/board");
        await scene.StartCaptureAsync();

        await scene.StepAsync("opt-1", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Fit in unscheduled").First, pause: 1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Button(scene, "Optimize the Day"), pauseAfter: 300);
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("A better day").First.WaitForAsync(new() { Timeout = 60000 }));
        });

        await scene.StepAsync("opt-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("A better day").First, pause: 1200);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.GetByText(new Regex("^Travel:")).First, pause: 1500);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.GetByText(new Regex("^Proposed by")).First, pause: 1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("opt-3", async () =>
        {
            var moves = scene.Page.Locator("label").Filter(new() { HasTextRegex = new Regex("→|->") });

            if (await moves.CountAsync() > 1)
            {
                await scene.ClickAsync(moves.Last, pauseAfter: 800);
            }

            await scene.ClickAsync(Button(scene, "Apply the chosen moves"), pauseAfter: 1800);
        });

        await scene.StepAsync("opt-4");
    }

    // 07-crews: a visit that needs two people, and the equipment it books.
    private static async Task CrewsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/work-orders/types/edit/{InstallTypeId}");
        await scene.StartCaptureAsync();
        var tomorrow = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

        await scene.StepAsync("crew-1", async () =>
        {
            await ShowAsync(scene, Card(scene, "Details"), pause: 2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("crew-2", async () =>
        {
            await scene.NavigateAsync("/Admin/dispatch/visits");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/dispatch/visits/']").Filter(new() { HasText = "V-000009" }).First);
            await ChooseWhoAsync(scene, "Jamie Chen");
            await scene.Page.Locator("form[action$='/assign'] input[name='start']").FillAsync($"{tomorrow}T08:00");
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Assign"));
            await scene.PauseAsync(1500);
            await ChooseWhoAsync(scene, "Jamie Chen", "Marcus Hill");
            await scene.Page.Locator("form[action$='/assign'] input[name='start']").FillAsync($"{tomorrow}T08:00");
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Assign"));
        });

        await scene.StepAsync("crew-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasText = "When and Who" }).First, pause: 2500);
        });

        await scene.ClearHighlightsAsync();
    }
}

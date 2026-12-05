using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Dispatch in the field" video. The site is the one of the README (the day of the dispatch board
/// video, with notices, history and the arrangement of its "Seed" section), recorded in order: each clip leaves the
/// day's visits as the next one expects.
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    // The tracking link of a visit that is already over, copied off camera before that visit was completed.
    private static string ExpiredLink => Environment.GetEnvironmentVariable("VIDEO_EXPIRED_LINK") ?? throw new InvalidOperationException("Set VIDEO_EXPIRED_LINK to the tracking link of a finished visit.");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-customers", CustomersAsync),
        ("04-at-risk", AtRiskAsync),
        ("05-visits", VisitsAsync),
        ("06-move", MoveAsync),
        ("07-kpis", KpisAsync),
        ("08-settings", SettingsAsync),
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

    private static ILocator Button(Scene scene, string name) => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    private static ILocator Link(Scene scene, string name) => scene.Page.GetByRole(AriaRole.Link, new() { Name = name, Exact = true }).First;

    // A card of an editor: a fieldset with a legend.
    private static ILocator Card(Scene scene, string title) => scene.Page.Locator("fieldset.card").Filter(new() { Has = scene.Page.Locator("legend", new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }) }).First;

    // A card of a visit's page: its title is the first line.
    private static ILocator VisitCard(Scene scene, string title) => scene.Page.Locator(".card").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\b") }).First;

    private static ILocator VisitLink(Scene scene, string number) => scene.Page.Locator("a[href*='/Admin/dispatch/visits/']").Filter(new() { HasText = number }).First;

    private static ILocator Row(Scene scene, string name) => scene.Page.Locator(".db-row").Filter(new() { Has = scene.Page.Locator(".db-name", new() { HasText = name }) }).First;

    private static async Task ShowAsync(Scene scene, ILocator locator, string caption = null, int pause = 1200)
    {
        await scene.HighlightAsync(locator, caption);
        await scene.PauseAsync(pause);
    }

    private static async Task<string> TitleOfAsync(ILocator locator) => ((await locator.GetAttributeAsync("title")) ?? string.Empty).Replace("\r", string.Empty).Replace("\n", " · ");

    // Opens a visit from the list, in a page of its own that is not recorded, and runs what is needed there.
    private static async Task OffCameraVisitAsync(Scene scene, string number, Func<IPage, Task> actions)
    {
        var page = await scene.Page.Context.NewPageAsync();

        try
        {
            await page.GotoAsync(BaseUrl + "/Admin/dispatch/visits?status=all&Q=" + number, new() { WaitUntil = WaitUntilState.NetworkIdle });
            await page.Locator("a[href*='/Admin/dispatch/visits/']").Filter(new() { HasText = number }).First.ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await actions(page);
        }
        finally
        {
            await page.CloseAsync();
        }
    }

    // Opens a visit's page without showing the way there: the clip jumps from the page before to the visit.
    private static async Task GoToVisitOffCameraAsync(Scene scene, string number)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.NavigateAsync("/Admin/dispatch/visits?status=all&Q=" + number);
            var href = await VisitLink(scene, number).GetAttributeAsync("href");
            await scene.NavigateAsync(href[href.IndexOf("/Admin/", StringComparison.Ordinal)..]);
        });
    }

    private static async Task MoveToStatusAsync(IPage page, string status, string note = null)
    {
        await page.Locator("form[action$='/status'] select").SelectOptionAsync(new SelectOptionValue { Label = status });

        if (note is not null)
        {
            await page.Locator("form[action$='/status'] input[name='note']").FillAsync(note);
        }

        await page.RunAndWaitForNavigationAsync(() => page.Locator("form[action$='/status'] button[type='submit']").ClickAsync(), new() { WaitUntil = WaitUntilState.NetworkIdle });
    }

    // 03-customers: the Customer Notices card, what the customer was told, and the tracking page.
    private static async Task CustomersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Settings/dispatch");
        await scene.StartCaptureAsync();

        await scene.StepAsync("cust-1", async () =>
        {
            await Card(scene, "Customer Notices").EvaluateAsync("e => e.scrollIntoView({ block: 'start' })");
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("label").Filter(new() { HasText = "Tell customers about their visit" }).First, pauseAfter: 800);
            await ShowAsync(scene, scene.Page.Locator("label").Filter(new() { HasText = "Tell customers about their visit" }).First, pause: 2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("cust-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("label").Filter(new() { HasText = "Send a link to follow the technician" }).First, pause: 1500);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator("input[name$='ReminderHour']").First, pause: 1200);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.GetByText("Words in braces are filled in").First, pause: 1500);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator("textarea[name$='ScheduledText']").First, pause: 1000);
            await ShowAsync(scene, scene.Page.Locator("textarea[name$='CanceledText']").First, pause: 1000);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Save"));
        });

        await scene.StepAsync("cust-3", async () =>
        {
            // The visit of No heat upstairs is given to Jamie Chen and sent on its way, away from the camera.
            await scene.OffCameraAsync(async () => await OffCameraVisitAsync(scene, "V-000001", async page =>
            {
                await page.RunAndWaitForNavigationAsync(() => page.GetByRole(AriaRole.Button, new() { Name = "Find Technicians", Exact = true }).First.ClickAsync(), new() { WaitUntil = WaitUntilState.NetworkIdle });
                var jamie = page.Locator("table").Filter(new() { HasText = "Earliest" }).First.Locator("tbody tr").Filter(new() { HasText = "Jamie Chen" }).First;
                await page.RunAndWaitForNavigationAsync(() => jamie.GetByRole(AriaRole.Button, new() { Name = "Assign" }).ClickAsync(), new() { WaitUntil = WaitUntilState.NetworkIdle });
                await MoveToStatusAsync(page, "En route");
            }));

            await scene.NavigateAsync("/Admin/dispatch/visits");
            await scene.ClickAndWaitForNavigationAsync(VisitLink(scene, "V-000001"));
            await scene.PauseAsync(800);
            await scene.Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasText = "Told the Customer" }).Last, pause: 2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("cust-4", async () =>
        {
            await scene.Page.EvaluateAsync("window.scrollTo(0, 0)");
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.GetByText("Customer's link").First, pause: 1000);
            await scene.ClearHighlightsAsync();
            var popup = await scene.Page.Context.RunAndWaitForPageAsync(async () => await scene.ClickAsync(Link(scene, "Open the tracking page"), pauseAfter: 300));
            await scene.SwitchToAsync(popup);
            await scene.PauseAsync(5500);
            await scene.NavigateAsync(new Uri(ExpiredLink).PathAndQuery);
            await scene.PauseAsync(2000);
        });
    }

    // 04-at-risk: a late visit on the board, and on its page.
    private static async Task AtRiskAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/dispatch/board");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("risk-1", async () =>
        {
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Row(scene, "Marcus Hill"), pause: 2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("risk-1b", async () =>
        {
            var late = Row(scene, "Marcus Hill").Locator(".db-visit.db-late").First;
            await scene.MoveToAsync(late);
            await scene.HighlightAsync(late, await TitleOfAsync(late));
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("risk-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Marcus Hill").Locator(".db-visit.db-late").First);
            await ShowAsync(scene, scene.Page.Locator(".badge.text-bg-danger").First, pause: 2500);
            await scene.ClearHighlightsAsync();
        });
    }

    // 05-visits: the list of visits, Make Their Visits and Add a Visit.
    private static async Task VisitsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/dispatch/board");
        await scene.StartCaptureAsync();

        await scene.StepAsync("lst-1", async () =>
        {
            await scene.NavigateAsync("/Admin/dispatch/visits");
            await scene.PauseAsync(1000);
            var search = scene.Page.Locator("input[type='search'], input[placeholder*='Search by visit']").First;
            await scene.TypeAsync(search, "heat", delay: 90);
            await scene.PauseAsync(1200);
            await scene.Page.Keyboard.PressAsync("Control+A");
            await scene.Page.Keyboard.PressAsync("Delete");
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator("select").Filter(new() { HasText = "Still to do" }).First, pause: 1200);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator("select").Filter(new() { HasText = "Every technician" }).First, pause: 1000);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.GetByText("Past the work order's resolution target").First, pause: 1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("lst-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("open work orders have no visit yet").First, pause: 1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Make Their Visits"));
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("lst-3", async () =>
        {
            await scene.NavigateAsync("/Admin/work-orders");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/work-orders/view/']").Filter(new() { HasText = "Radiator stays cold" }).First);
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasText = "Add a Visit" }).First, pause: 1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Add a Visit"));
            await scene.PauseAsync(1500);
        });
    }

    // 06-move: moving a visit along, Incomplete with its return visit, Unschedule and Pin, the History.
    private static async Task MoveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/dispatch/visits?status=all&Q=V-000001");
        await scene.StartCaptureAsync();
        var annualUrl = "/Admin/dispatch/visits";

        await scene.StepAsync("move-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(VisitLink(scene, "V-000001"));
            await ShowAsync(scene, VisitCard(scene, "Move It Along"), pause: 1500);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(scene.Page.Locator("form[action$='/status'] select"), "On site");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form[action$='/status'] button[type='submit']"));
            await scene.PauseAsync(1200);
        });

        // Annual furnace service is put on site away from the camera: the clip shows what comes after.
        await scene.OffCameraAsync(async () => await OffCameraVisitAsync(scene, "V-000003", page => MoveToStatusAsync(page, "On site")));

        await scene.StepAsync("move-2", async () =>
        {
            await GoToVisitOffCameraAsync(scene, "V-000003");
            annualUrl = new Uri(scene.Page.Url).PathAndQuery;
            await ShowAsync(scene, scene.Page.Locator("form[action$='/status'] select").First, pause: 900);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(scene.Page.Locator("form[action$='/status'] select"), "Incomplete");
            await scene.TypeAsync(scene.Page.Locator("form[action$='/status'] input[name='note']"), "Needs a new igniter, on order.", delay: 35);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form[action$='/status'] button[type='submit']"));
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "See the return visit"));
        });

        await scene.StepAsync("move-3", async () =>
        {
            await GoToVisitOffCameraAsync(scene, "V-000004");
            await ShowAsync(scene, scene.Page.Locator(".card").First, pause: 900);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Pin"));
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Unpin"));
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Unschedule"));
        });

        await scene.StepAsync("move-4", async () =>
        {
            await scene.OffCameraAsync(async () => await scene.NavigateAsync(annualUrl));
            await scene.Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
            await scene.PauseAsync(800);
            await ShowAsync(scene, VisitCard(scene, "History"), pause: 2000);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasText = "Other Visits for This Work Order" }).First, pause: 1500);
            await scene.ClearHighlightsAsync();
        });
    }

    // 07-kpis: the tiles and the range.
    private static async Task KpisAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/dispatch/board");
        await scene.StartCaptureAsync();

        await scene.StepAsync("kpi-1", async () =>
        {
            await scene.NavigateAsync("/Admin/dispatch/kpis");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasText = "First-time fix" }).Last, pause: 1000);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasText = "Jobs per technician a day" }).Last, pause: 1000);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasText = "Travel" }).Last, pause: 1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("kpi-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasText = "Answered in time" }).Last, pause: 1000);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasText = "Repeat work" }).Last, pause: 1000);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("input[type='date']").First, pauseAfter: 300);
            await scene.Page.Locator("input[type='date']").First.FillAsync(DateTime.Today.AddDays(-7).ToString("yyyy-MM-dd"));
            await scene.ClickAsync(scene.Page.Locator("input[type='number']").First, pauseAfter: 200);
            await scene.Page.Keyboard.PressAsync("Control+A");
            await scene.Page.Keyboard.TypeAsync("60", new() { Delay = 90 });
            await scene.ClickAsync(Button(scene, "Show"), pauseAfter: 2000);
        });

        await scene.StepAsync("kpi-3", async () =>
        {
            await scene.Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("Build your own charts and tables").First, pause: 2500);
            await scene.ClearHighlightsAsync();
        });
    }

    // 08-settings: the three cards of Settings, Dispatch.
    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Settings/dispatch");
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("label").Filter(new() { HasText = "Give each new work order an unscheduled visit" }).First, pause: 1000);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator("input[name$='ArrivalWindowMinutes']").First, pause: 900);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator("input[name$='BufferMinutes']").First, pause: 900);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator("input[name$='HorizonDays']").First, pause: 900);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator("select[name$='TechnicianCapabilities']").First, pause: 1000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("set-2", async () =>
        {
            await scene.Page.EvaluateAsync("window.scrollBy(0, 300)");
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.Locator("input[name$='TimeZoneId']").First, pause: 1500);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator("input[name$='AtRiskMinutes']").First, pause: 1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("set-3", async () =>
        {
            await Card(scene, "Choosing Technicians").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Card(scene, "Choosing Technicians"), pause: 2000);
            await scene.ClearHighlightsAsync();
            foreach (var name in new[] { "TravelWeight", "UrgencyWeight", "ProficiencyWeight", "PreferredWeight", "BalanceWeight" })
            {
                await ShowAsync(scene, scene.Page.Locator($"input[name$='{name}']").First, pause: 650);
                await scene.ClearHighlightsAsync();
            }
        });

        await scene.StepAsync("set-4", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("input[name$='OptimizerSeconds']").First, pause: 1500);
            await scene.ClearHighlightsAsync();
            await Card(scene, "Customer Notices").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Save"));
            await scene.PauseAsync(1000);
        });
    }
}

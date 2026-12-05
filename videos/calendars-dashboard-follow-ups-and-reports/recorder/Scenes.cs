using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. Every clip is recorded as Maria Lopez, a manager.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-widget", WidgetAsync),
        ("04-dashboard", DashboardAsync),
        ("05-followup", FollowUpAsync),
        ("06-reports", ReportsAsync),
    ];

    private static string MariaStatePath => Path.Combine(Root, "state-maria.json");

    // Signs Maria Lopez in once and keeps her sign-in (not recorded).
    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync();
        var login = await context.NewPageAsync();
        await login.GotoAsync(BaseUrl + "/Login");
        await login.Locator("#LoginForm_UserName").FillAsync("maria.lopez");
        await login.Locator("#LoginForm_Password").FillAsync(Password);
        await login.Locator("#LoginForm_Password").PressAsync("Enter");
        await login.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await context.StorageStateAsync(new BrowserContextStorageStateOptions { Path = MariaStatePath });
        await context.CloseAsync();
        Console.WriteLine("Signed in Maria Lopez");
    }

    private static Task<Scene> NewMariaSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, MariaStatePath, Path.GetDirectoryName(directory), durations);

    private static ILocator Id(Scene scene, string id) => scene.Page.Locator("#" + id);

    // The row of a radio: its button, label and hint.
    private static ILocator Radio(Scene scene, string id) => scene.Page.Locator("#" + id).Locator("xpath=ancestor::div[contains(@class,'form-check')][1]");

    private static ILocator Picker(Scene scene, string id) => scene.Page.Locator($"button[data-id='{id}']").First;

    private static ILocator PublishWidget(Scene scene) => scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Publish" }).First;

    private static async Task OpenAddWidgetAsync(Scene scene, string widget)
    {
        await scene.ClickAsync(scene.Page.Locator("a.dropdown-toggle, button.dropdown-toggle").Filter(new() { HasTextString = "Add Widget" }).First);
        await scene.PauseAsync(300);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex($"^\\s*{widget}\\s*$") }).First);
    }

    // ----- Clips -----

    private static async Task WidgetAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewMariaSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wid-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Manage Dashboard" }).First);
            await OpenAddWidgetAsync(scene, "Calendar");
            await scene.TypeAsync(Id(scene, "TitlePart_Title"), "My week", delay: 90);
            await Id(scene, "DashboardPart_Position").FillAsync("1");
            await Id(scene, "DashboardPart_Width").FillAsync("2");
            await Id(scene, "DashboardPart_Height").FillAsync("2");
            await scene.PauseAsync(400);
        });

        await scene.StepAsync("wid-2", async () =>
        {
            await ShowAsync(scene, Radio(scene, "CalendarWidgetPart_Source-mine"), "Calendars to show", 2400);
        });

        await scene.StepAsync("wid-3", async () =>
        {
            await scene.ClickAsync(Radio(scene, "CalendarWidgetPart_Source-type").Locator("label").First, pauseAfter: 700);
            await OpenListAsync(scene, Id(scene, "CalendarWidgetPart_CalendarType"), rows: 6, pauseAfter: 1600);
            await CloseListAsync(scene, Id(scene, "CalendarWidgetPart_CalendarType"));
            await scene.ClickAsync(Radio(scene, "CalendarWidgetPart_Source-calendars").Locator("label").First, pauseAfter: 700);
            await scene.ClickAsync(Picker(scene, "CalendarWidgetPart_CalendarIds"), pauseAfter: 1300);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await scene.ClickAsync(Radio(scene, "CalendarWidgetPart_Source-mine").Locator("label").First, pauseAfter: 700);
        });

        await scene.StepAsync("wid-4", async () =>
        {
            await scene.ScrollAsync(0, 400);
            await OpenListAsync(scene, Id(scene, "CalendarWidgetPart_View"), rows: 4, pauseAfter: 1800);
            await CloseListAsync(scene, Id(scene, "CalendarWidgetPart_View"));
            await scene.ClickAndWaitForNavigationAsync(PublishWidget(scene));
            await scene.PauseAsync(1200);
        });

        await scene.HoldAsync(2);
    }

    // The tile of a widget on the dashboard, by its title.
    private static ILocator Tile(Scene scene, string title) => scene.Page.Locator(".dashboard-wrapper").Filter(new() { Has = scene.Page.Locator("h5", new() { HasTextString = title }) }).First;

    private static ILocator ViewTab(ILocator tile, string name) => tile.GetByRole(AriaRole.Tab, new() { Name = name });

    // Adds the second Calendar widget, the meeting rooms, before the clip is recorded (no cursor).
    private static async Task AddRoomsWidgetAsync(Scene scene)
    {
        await scene.Page.GotoAsync(BaseUrl + "/Admin");

        if (await scene.Page.Locator("h5", new() { HasTextString = "Meeting rooms" }).CountAsync() > 0)
        {
            return;
        }

        await scene.Page.GotoAsync(BaseUrl + "/Admin/Contents/ContentTypes/CalendarWidget/Create?returnUrl=%2FAdmin%2Fdashboard%2Fmanage");
        await Id(scene, "TitlePart_Title").FillAsync("Meeting rooms");
        await Id(scene, "DashboardPart_Position").FillAsync("2");
        await Id(scene, "DashboardPart_Width").FillAsync("2");
        await Id(scene, "DashboardPart_Height").FillAsync("2");
        await scene.Page.Locator("label[for=CalendarWidgetPart_Source-type]").ClickAsync();
        await Id(scene, "CalendarWidgetPart_CalendarType").SelectOptionAsync("Room");
        await Id(scene, "CalendarWidgetPart_View").SelectOptionAsync("Day");
        await scene.Page.RunAndWaitForNavigationAsync(() => PublishWidget(scene).ClickAsync());
    }

    private static async Task DashboardAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewMariaSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await AddRoomsWidgetAsync(scene);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        var mine = Tile(scene, "My week");
        var rooms = Tile(scene, "Meeting rooms");

        await scene.StepAsync("use-1", async () =>
        {
            await scene.PauseAsync(1500);
            await scene.ClickAsync(ViewTab(mine, "Week view"), pauseAfter: 1600);
            await scene.ClickAsync(ViewTab(mine, "Agenda view"), pauseAfter: 1200);
            await scene.ClickAsync(mine.GetByRole(AriaRole.Button, new() { NameRegex = new System.Text.RegularExpressions.Regex("^Next") }).First, pauseAfter: 1500);
            await scene.ClickAsync(mine.GetByRole(AriaRole.Button, new() { NameRegex = new System.Text.RegularExpressions.Regex("^This|^Today") }).First, pauseAfter: 1200);
        });

        await scene.StepAsync("use-2", async () =>
        {
            await ShowAsync(scene, mine.Locator("div.small").Last, "Each calendar, with its color", 2500);
            await scene.ClickAndWaitForNavigationAsync(mine.GetByText("Customer lunch").First);
            await scene.PauseAsync(2500);
            await scene.Page.GoBackAsync();
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(mine.GetByRole(AriaRole.Link, new() { Name = "Open the calendar" }));
            await scene.PauseAsync(2500);
            await scene.NavigateAsync("/Admin");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("use-3", async () =>
        {
            await ShowAsync(scene, rooms, "Every meeting room, for the day", 4500);
        });

        await scene.StepAsync("use-4", async () =>
        {
            await ShowAsync(scene, rooms.GetByText("Busy").First, "Busy: no title", 3500);
        });

        await scene.HoldAsync(2);
    }

    // Opens a left-menu group when its links are hidden, then follows the link.
    private static async Task GoAsync(Scene scene, string group, string href)
    {
        var link = scene.Page.Locator($"nav a[href$='{href}']").First;

        if (!await link.IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.Locator("nav button").Filter(new() { HasTextString = group }).First, pauseAfter: 500);
        }

        await scene.ClickAndWaitForNavigationAsync(link);
    }

    // The point of a time on a day of the calendar, in the open window or on the page, scrolled into view.
    private static async Task<(double X, double Y)> SlotAsync(Scene scene, string scope, string dayName, string day, string label)
    {
        var area = scene.Page.Locator(scope.Length == 0 ? "body" : scope);
        var hour = area.GetByText(label, new() { Exact = true }).First;
        await hour.ScrollIntoViewIfNeededAsync();
        var header = area.GetByText(new System.Text.RegularExpressions.Regex($"^({dayName} {day}|{day} {dayName})$")).First;
        var hourBox = await hour.BoundingBoxAsync();
        var headerBox = await header.BoundingBoxAsync();
        return (headerBox.X + (headerBox.Width / 2), hourBox.Y + (hourBox.Height / 2) + 6);
    }

    private static async Task FollowUpAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewMariaSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("fol-1", async () =>
        {
            await GoAsync(scene, "Interaction Center", "/Admin/omnichannel/activities");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "Jamie Chen" }).First.Locator("a.btn").Filter(new() { HasTextString = "Complete" }).First);
            await scene.ScrollAsync(0, 700);
            await PickAsync(scene, Id(scene, "OmnichannelActivity_DispositionId"), "No Answer", pauseAfter: 1200);
            await scene.Page.Locator("input[id^='calendar-']").First.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("fol-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("label").Filter(new() { HasTextString = "Add to my calendar" }).First, pauseAfter: 1000);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Choose on my calendar" }).First, pauseAfter: 2200);
        });

        await scene.StepAsync("fol-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex(@"^\s*Week\s*$") }).First, pauseAfter: 1800);
            var (x, y) = await SlotAsync(scene, ".modal.show", "Mon", "7", "10am");
            await scene.MoveToAsync(x, y);
            await scene.PauseAsync(600);
            await scene.Page.Mouse.ClickAsync((float)x, (float)y);
            await scene.PauseAsync(1800);

            if (await scene.Page.Locator(".modal.show").CountAsync() > 0)
            {
                await scene.ClickAsync(scene.Page.Locator(".modal.show .btn-close, .modal.show button").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex(@"^\s*(Close|)\s*$") }).First, pauseAfter: 800);
            }

            await scene.Page.Locator("input[id^='calendar-']").First.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(2000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Complete" }).Last);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("fol-4", async () =>
        {
            await GoAsync(scene, "Calendars", "/Admin/calendar");
            await scene.ClickAsync(scene.Page.Locator(".calendar-fc-toolbar button").Nth(1), pauseAfter: 1500);
            await scene.ClickAsync(scene.Page.GetByText("Call Jamie").First, pauseAfter: 3000);
        });

        await scene.StepAsync("fol-5", async () =>
        {
            await scene.Page.Keyboard.PressAsync("Escape");
            var (x, y) = await SlotAsync(scene, "", "Mon", "7", "11am");
            var box = await scene.Page.GetByText("Call Jamie").First.BoundingBoxAsync();
            await scene.MoveToAsync(box.X + (box.Width / 2), box.Y + 4);
            await scene.Page.Mouse.DownAsync();
            await scene.MoveToAsync(x, y + 2, 40);
            await scene.PauseAsync(200);
            await scene.Page.Mouse.UpAsync();
            await scene.PauseAsync(2500);
            await GoAsync(scene, "Interaction Center", "/Admin/omnichannel/activities");
            await scene.HighlightAsync(scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "Jamie Chen" }).First, "The follow-up, at the new time");
            await scene.PauseAsync(3500);
            await scene.ClearHighlightsAsync();
        });

        await scene.HoldAsync(2);
    }

    private static async Task ReportsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewMariaSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin/reports/designs");
        await scene.Page.EvaluateAsync("() => { if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await scene.PauseAsync(500);
        await scene.StartCaptureAsync();

        ILocator DesignerField(string key) => scene.Page.Locator($".report-designer-field[data-field-key=\"{key}\"]");
        ILocator Shelf(string kind) => scene.Page.Locator($".report-designer-shelf-zone[data-shelf={kind}]");
        var modal = scene.Page.Locator(".modal.show");
        ILocator Card(string title) => modal.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-title", new() { HasTextRegex = new System.Text.RegularExpressions.Regex($@"^\s*{title}\s*$") }) }).First;

        await scene.StepAsync("rep-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "New Report" }).First);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add data set", Exact = true }).First, pauseAfter: 1500);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await scene.ClickAsync(modal.Locator(".nav-link").Filter(new() { HasTextString = "Calendars" }).First, pauseAfter: 1000);

            foreach (var title in new[] { "Calendars", "Calendar events" })
            {
                await scene.MoveToAsync(Card(title));
                await ShowAsync(scene, Card(title), title, 2800);
            }
        });

        await scene.StepAsync("rep-3", async () =>
        {
            await scene.ClickAsync(modal.Locator(".nav-link").Filter(new() { HasTextString = "Scheduling" }).First, pauseAfter: 1000);

            foreach (var title in new[] { "Appointments", "Appointment resources", "Appointment types", "Scheduling resources", "Waitlist" })
            {
                await scene.MoveToAsync(Card(title));
                await scene.PauseAsync(900);
            }

            await scene.ClickAsync(Card("Appointments").Locator(".card-footer button").First, pauseAfter: 1800);
            await scene.PauseAsync(800);
            await scene.DragToAsync(DesignerField("Appointments.Status"), Shelf("columns"));
            await scene.PauseAsync(1500);
            await scene.DragToAsync(DesignerField("$count"), Shelf("columns"), 120);
            await scene.PauseAsync(1500);
            await scene.SelectAsync(scene.Page.Locator(".report-designer-preview select").First, "This month", pauseAfter: 800);
            await scene.ClickAsync(scene.Page.Locator(".report-designer-preview button").Filter(new() { HasTextString = "Apply" }).First, pauseAfter: 2500);
            await ShowAsync(scene, scene.Page.Locator(".report-designer-preview table").First, "Appointments by status", 4500);
        });

        await scene.HoldAsync(2);
    }
}

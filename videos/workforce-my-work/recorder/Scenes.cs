using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "The My Work Portal" video, one method per "clip" of storyboard.json. The site is the one README.md
/// describes: the team Customer Support, three workers and a published schedule. Clips 03 to 07 are signed in as Jamie Chen, clip 08 as Marcus Hill.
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
        ("03-home", HomeAsync),
        ("04-schedule", ScheduleAsync),
        ("05-timeoff", TimeOffAsync),
        ("06-shifts", ShiftsAsync),
        ("07-settings", SettingsAsync),
        ("08-managers", ManagersAsync),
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

    private static Task<Scene> NewJamieAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => NewUserSceneAsync(browser, directory, durations, "jamie");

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

    // The multi-select of Bootstrap Select that belongs to a field.
    private static ILocator BsToggle(Scene scene, string id) => scene.Page.Locator($".bootstrap-select:has(#{id}) > button").First;

    private static ILocator BsOption(Scene scene, string id, string text)
        => scene.Page.Locator($".bootstrap-select:has(#{id}) a[role=option]").Filter(new() { HasTextString = text }).First;

    private static ILocator MenuLink(Scene scene, string href) => scene.Page.Locator($"#left-nav a[href='{href}']").First;

    // A card of the My Work home page: the heading says which.
    private static ILocator HCard(Scene scene, string heading)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator("h2").Filter(new() { HasTextString = heading }) }).First;

    // A card of a settings or form page: the legend says which.
    private static ILocator FCard(Scene scene, string title)
        => scene.Page.Locator("fieldset.card").Filter(new() { Has = scene.Page.Locator("legend").Filter(new() { HasTextString = title }) }).First;

    private static ILocator ShiftCard(Scene scene, string text)
        => scene.Page.Locator(".my-work-shift").Filter(new() { HasTextString = text }).First;

    // Shows the options of a select by making it a list for a moment: the browser's own popup is not captured.
    private static async Task ShowOptionsAsync(Scene scene, ILocator select, int size, int hold)
    {
        await select.EvaluateAsync($"e => {{ e.size = {size}; }}");
        await scene.PauseAsync(hold);
        await scene.NudgeAsync();
    }

    private static Task HideOptionsAsync(Scene scene, ILocator select) => select.EvaluateAsync("e => { e.size = 1; }");

    private static async Task OpenMenuAsync(Scene scene, string href)
    {
        await ShowAsync(scene, MenuLink(scene, href), 700);
        await GoAsync(scene, MenuLink(scene, href));
    }

    // ----- 03: the home page -----

    private static async Task HomeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewJamieAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/my-work");
        await scene.StartCaptureAsync();

        await scene.StepAsync("home-1", async () =>
        {
            await ShowAsync(scene, HCard(scene, "Next Shift"), 2200);
            await ShowAsync(scene, scene.Page.Locator("#next-shift-countdown"), 1800);
        });

        await scene.StepAsync("home-2", async () =>
        {
            await ShowAsync(scene, HCard(scene, "Today"), 2200);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "See my schedule" }).First, 1500);
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "You're clocked out" }).First, 2200);
        });

        await scene.StepAsync("home-3", async () =>
        {
            var notifications = HCard(scene, "Notifications");
            await CenterAsync(scene, notifications);
            await ShowAsync(scene, notifications.Locator("li").First, 1500);
            await ShowAsync(scene, MenuLink(scene, "/Admin/my-work"), 1500);
            await GoAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Mark All Read" }));
            await CenterAsync(scene, HCard(scene, "Notifications"));
            await ShowAsync(scene, MenuLink(scene, "/Admin/my-work"), 1500);
        });

        await scene.StepAsync("home-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#left-nav").GetByText("Staff", new() { Exact = true }).First, pauseAfter: 600);
            await GoAsync(scene, scene.Page.Locator("#left-nav a[href='/Admin/staff/me']").First);
            foreach (var href in new[] { "/Admin/my-work", "/Admin/my-work/schedule", "/Admin/time/my" })
            {
                await ShowAsync(scene, scene.Page.Locator($"#ta-main a[href='{href}']").First, 1000);
            }
        });
    }

    // ----- 04: schedule and availability -----

    private static async Task ScheduleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewJamieAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/my-work");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sched-1", async () =>
        {
            await OpenMenuAsync(scene, "/Admin/my-work/schedule");
            await ShowAsync(scene, scene.Page.GetByText("Your published shifts and approved time off").First, 1600);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Add to My Calendar" }).First, 1000);
            await scene.ScrollAsync(0, 500);
            await scene.PauseAsync(500);
            await ShowAsync(scene, ShiftCard(scene, "Break 11:00"), 2000);
        });

        await scene.StepAsync("sched-2", async () =>
        {
            await OpenMenuAsync(scene, "/Admin/my-work/availability");
            var box = scene.Page.Locator("#ta-main textarea").First;
            await scene.ClickAsync(box, pauseAfter: 300);
            await scene.Page.Keyboard.TypeAsync("Monday 09:00-17:00\nTuesday 08:00-12:00 preferred\nSaturday unavailable", new() { Delay = 45 });
            await scene.PauseAsync(400);
            await ShowAsync(scene, scene.Page.GetByText("Write a day and the hours you can work").First, 1800);
        });

        await scene.StepAsync("sched-3", async () =>
        {
            await GoAsync(scene, SaveButton(scene));
            await ShowAsync(scene, scene.Page.Locator("#ta-main textarea").First, 1500);
        });
    }

    // ----- 05: time off -----

    private static async Task TimeOffAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewJamieAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/my-work");
        await scene.StartCaptureAsync();

        await scene.StepAsync("off-1", async () =>
        {
            await OpenMenuAsync(scene, "/Admin/my-work/time-off");
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "available" }).Filter(new() { HasNot = scene.Page.Locator("form") }).First, 2500);
        });

        await scene.StepAsync("off-2", async () =>
        {
            var form = scene.Page.Locator("#ta-main form").First;
            await CenterAsync(scene, FCard(scene, "Ask For Time Off"));
            await scene.SelectAsync(scene.Page.Locator("#TypeId"), "Vacation", 400);
            await scene.Page.Locator("#StartDate").FillAsync("2026-12-21");
            await scene.Page.Locator("#EndDate").FillAsync("2026-12-22");
            await scene.PauseAsync(500);
            await scene.ClickAsync(scene.Page.Locator("#PartialDay"), pauseAfter: 1200);
            await scene.ClickAsync(scene.Page.Locator("#PartialDay"), pauseAfter: 400);
            await scene.TypeAsync(scene.Page.Locator("#Reason"), "Family visit", delay: 60);
            await scene.PauseAsync(300);
        });

        await scene.StepAsync("off-3", async () =>
        {
            await GoAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Check First" }));
            await CenterAsync(scene, scene.Page.Locator(".alert").First);
            await ShowAsync(scene, scene.Page.Locator(".alert").First, 3000);
        });

        await scene.StepAsync("off-4", async () =>
        {
            await GoAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Send Request" }));
            var requests = scene.Page.GetByText("My Requests").First;
            await CenterAsync(scene, requests);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Withdraw" }).First, 2500);
        });
    }

    // ----- 06: shifts -----

    private static async Task ShiftsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewJamieAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/my-work");
        await scene.StartCaptureAsync();

        await scene.StepAsync("shift-1", async () =>
        {
            await GoAsync(scene, MenuLink(scene, "/Admin/my-work/shifts"));
            var saturday = ShiftCard(scene, "Sat 12 Dec 09:00");
            await ShowAsync(scene, saturday, 900);
            await GoAsync(scene, saturday.GetByRole(AriaRole.Button, new() { Name = "Claim" }));
            await ShowAsync(scene, ShiftCard(scene, "Sat 12 Dec 09:00"), 1200);
            await ShowAsync(scene, ShiftCard(scene, "Mon 7 Dec 10:00"), 1800);
        });

        await scene.StepAsync("shift-2", async () =>
        {
            var offer = scene.Page.Locator(".card").Filter(new() { HasTextString = "offers you" }).Last;
            await CenterAsync(scene, offer);
            await ShowAsync(scene, offer, 1800);
            await ShowAsync(scene, offer.GetByRole(AriaRole.Button, new() { Name = "Accept" }), 1000);
            await ShowAsync(scene, offer.GetByRole(AriaRole.Button, new() { Name = "Turn Down" }), 1000);
        });

        await scene.StepAsync("shift-3", async () =>
        {
            var card = ShiftCard(scene, "Wed 9 Dec 09:00");
            await scene.ClickAsync(card.GetByRole(AriaRole.Button, new() { Name = "Trade" }), pauseAfter: 500);
            var give = card.Locator("select[name=targetWorkerId]");
            await ShowOptionsAsync(scene, give, 3, 1000);
            await give.SelectOptionAsync("Priya Patel");
            await scene.PauseAsync(300);
            await HideOptionsAsync(scene, give);
            var swap = card.Locator("select[name=swapFor]");
            await ShowOptionsAsync(scene, swap, 4, 900);
            await HideOptionsAsync(scene, swap);
            await scene.TypeAsync(card.Locator("input[type=text], textarea").First, "Can you take this one?", delay: 25);
            await GoAsync(scene, card.GetByRole(AriaRole.Button, new() { Name = "Offer" }));
        });

        await scene.StepAsync("shift-4", async () =>
        {
            var card = ShiftCard(scene, "Wed 9 Dec 09:00");
            await CenterAsync(scene, card);
            await ShowAsync(scene, card.GetByText("Offered to Priya Patel").First, 1500);
            await ShowAsync(scene, card.GetByRole(AriaRole.Button, new() { Name = "Take Back" }), 1500);
        });
    }

    // ----- 07: settings -----

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewJamieAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/my-work");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sets-1", async () =>
        {
            await GoAsync(scene, MenuLink(scene, "/Admin/my-work/settings"));
            await CenterAsync(scene, FCard(scene, "Channels"));
            await ShowAsync(scene, CheckRow(scene, "My Work notifications"), 900);
            await scene.ClickAsync(CheckRow(scene, "Push notifications").Locator("label"), pauseAfter: 500);
            await scene.ClickAsync(CheckRow(scene, "Email").Locator("label"), pauseAfter: 500);
            await ShowAsync(scene, FCard(scene, "Channels"), 1000);
        });

        await scene.StepAsync("sets-2", async () =>
        {
            await CenterAsync(scene, FCard(scene, "Topics"));
            await scene.ClickAsync(CheckRow(scene, "Something about my attendance").Locator("label"), pauseAfter: 600);
            await ShowAsync(scene, scene.Page.GetByText("Turned-off topics still show here").First, 1800);
        });

        await scene.StepAsync("sets-3", async () =>
        {
            await CenterAsync(scene, FCard(scene, "Reminders"));
            var reminder = scene.Page.Locator("#reminder-minutes");
            await ShowOptionsAsync(scene, reminder, 6, 1600);
            await scene.SelectAsync(reminder, "2 hours before", 400);
            await HideOptionsAsync(scene, reminder);
            await scene.Page.Locator("#quiet-start").FillAsync("22:00");
            await scene.Page.Locator("#quiet-end").FillAsync("07:00");
            await ShowAsync(scene, FCard(scene, "Quiet Hours"), 1300);
            await GoAsync(scene, SaveButton(scene));
        });

        await scene.StepAsync("sets-4", async () =>
        {
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(500);
            await scene.NudgeAsync();
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "Push Notifications on This Device" }).First, 2800);
            await ShowAsync(scene, scene.Page.Locator("#push-on"), 2200);
        });

        await scene.StepAsync("sets-5", async () =>
        {
            await scene.Page.Locator("#feed-url").EvaluateAsync("e => { e.style.filter = 'blur(6px)'; }");
            var calendar = scene.Page.Locator("#calendar");
            await CenterAsync(scene, calendar);
            await ShowAsync(scene, scene.Page.Locator("#feed-url"), 1800);
            await ShowAsync(scene, scene.Page.Locator("#feed-copy"), 1500);
            await ShowAsync(scene, scene.Page.GetByText("Replace this address").First, 1800);
        });
    }

    // ----- 08: managers -----

    private static async Task ManagersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "marcus");
        await scene.OpenAsync("/Admin/my-work");
        await scene.StartCaptureAsync();

        await scene.StepAsync("mgr-1", async () =>
        {
            await ShowAsync(scene, MenuLink(scene, "/Admin/my-work/approvals"), 1200);
            await ShowAsync(scene, MenuLink(scene, "/Admin/my-work/team"), 1200);
            await GoAsync(scene, MenuLink(scene, "/Admin/my-work/approvals"));
            await ShowAsync(scene, scene.Page.Locator("#ta-main h2").Filter(new() { HasTextString = "Time Off" }).First, 1200);
            await ShowAsync(scene, scene.Page.Locator(".my-work-time-off").First, 1800);
            await ShowAsync(scene, scene.Page.Locator("#ta-main h2").Filter(new() { HasTextString = "Open Shift Claims" }).First, 1200);
            await ShowAsync(scene, scene.Page.Locator(".my-work-shift").First, 1800);
        });

        await scene.StepAsync("mgr-2", async () =>
        {
            var row = scene.Page.Locator(".my-work-time-off").First;
            await CenterAsync(scene, row);
            await ShowAsync(scene, row.GetByRole(AriaRole.Button, new() { Name = "Approve" }), 1000);
            await ShowAsync(scene, row.GetByRole(AriaRole.Button, new() { Name = "Decline" }), 1000);
            await ShowAsync(scene, row.GetByRole(AriaRole.Link, new() { Name = "Details" }), 1000);
            await GoAsync(scene, row.GetByRole(AriaRole.Button, new() { Name = "Approve" }));
        });

        await scene.StepAsync("mgr-3", async () =>
        {
            await GoAsync(scene, MenuLink(scene, "/Admin/my-work/team"));
            await ShowAsync(scene, scene.Page.Locator("#ta-main").GetByText("Marcus Hill").First, 1500);
            await ShowAsync(scene, scene.Page.Locator("#ta-main .badge").Filter(new() { HasTextString = "Working" }).First, 1800);
        });
    }
}

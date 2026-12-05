using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Workforce: Workers and Teams video, one method per "clip" of storyboard.json. The site is seeded outside the capture
/// (teams, staff, a Day shift template, a published Service Desk schedule and an approved vacation day: see README.md).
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
        ("03-team", TeamAsync),
        ("04-person", PersonAsync),
        ("05-codes", CodesAsync),
        ("06-calendar", CalendarAsync),
        ("07-permissions", PermissionsAsync),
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

    // ----- Helpers -----

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Menu(Scene scene, string text) => scene.Page.Locator("#left-nav a, #left-nav button").Filter(new() { HasTextString = text }).First;

    private static ILocator Card(Scene scene, string title) => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-header, .card-title, h2, h3, h4, h5, legend").Filter(new() { HasTextString = title }) }).First;

    private static async Task ScrollToAsync(Scene scene, ILocator locator, double offset = 160)
    {
        var top = await locator.EvaluateAsync<double>("e => e.getBoundingClientRect().top");
        await scene.ScrollAsync(0, top - offset);
    }

    // A bootstrap-select box: open it, type to search, and choose.
    private static async Task PickAsync(Scene scene, string selectId, string search, string choose)
    {
        await scene.ClickAsync(scene.Page.Locator($"button[data-id='{selectId}']"), pauseAfter: 500);

        var box = scene.Page.Locator(".dropdown-menu.show input[type=search]").First;

        if (await box.CountAsync() > 0 && search.Length > 0)
        {
            await box.PressSequentiallyAsync(search, new() { Delay = 70 });
            await scene.PauseAsync(600);
        }

        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = choose }).First, pauseAfter: 500);
    }

    private static async Task FillAsync(Scene scene, string id, string text, int delay = 55)
    {
        var field = scene.Page.Locator("#" + id);
        await scene.ClickAsync(field, pauseAfter: 150);
        await field.PressSequentiallyAsync(text, new() { Delay = delay });
        await scene.PauseAsync(250);
    }

    private static async Task SaveAsync(Scene scene)
    {
        var save = scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last;
        await scene.ClickAndWaitForNavigationAsync(save);
        await scene.PauseAsync(600);
    }

    private static ILocator Hint(Scene scene, string text) => scene.Page.GetByText(text).First;

    // ----- Clips -----

    private static async Task ChooseAsync(Scene scene, ILocator select, string text, int pauseAfter = 800)
    {
        var value = await select.EvaluateAsync<string>("(e, t) => { const o = [...e.options].find(x => x.textContent.replace(/\u00a0/g, ' ').trim().includes(t)); return o ? o.value : null; }", text);
        await scene.SelectAsync(select, value, pauseAfter);
    }

    private static ILocator ItemRow(Scene scene, string name) => scene.Page.Locator(".list-group-item").Filter(new() { Has = scene.Page.Locator($"a:text-is('{name}')") }).First;

    // A number box takes the mouse wheel: leave it before scrolling so the value stays.
    private static async Task FillNumberAsync(Scene scene, string id, string text)
    {
        await FillAsync(scene, id, text);
        await scene.Page.EvaluateAsync("document.activeElement && document.activeElement.blur()");
    }

    private static ILocator CalendarEvent(Scene scene, string text) => scene.Page.Locator("main [role=listitem] [role=button]").Filter(new() { HasTextString = text }).First;

    private static ILocator EditLink(ILocator row) => row.Locator("a").Filter(new() { HasTextString = "Edit" }).First;

    private static ILocator CardOf(Scene scene, string title) => scene.Page.Locator("main .card").Filter(new() { Has = scene.Page.Locator(".card-header, .card-title, h2, h3, h4, h5, legend").Filter(new() { HasTextString = title }) }).First;

    private static async Task TeamAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("team-1", async () =>
        {
            await scene.NavigateAsync("/Admin/teams");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(EditLink(ItemRow(scene, "Seattle Depot")));
            await scene.PauseAsync(500);
            var address = CardOf(scene, "Address");
            await ScrollToAsync(scene, address, 140);
            await scene.HighlightAsync(address, "Address");
            await scene.PauseAsync(1600);
            await scene.ClearHighlightsAsync();
            var site = CardOf(scene, "Work Site");
            await ScrollToAsync(scene, site, 160);
            await scene.HighlightAsync(site, "Work Site");
            await scene.PauseAsync(2000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("team-2", async () =>
        {
            var clock = CardOf(scene, "Time Clock");
            await ScrollToAsync(scene, clock, 160);
            await scene.HighlightAsync(clock, "Time Clock");
            await scene.PauseAsync(3000);
            await scene.ClearHighlightsAsync();
            var shifts = CardOf(scene, "Shift Planning");
            await ScrollToAsync(scene, shifts, 160);
            await scene.HighlightAsync(scene.Page.Locator("#Team_OpenShiftClaimPolicy"), "Open shifts go to");
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(shifts, "Shift Planning");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("team-3", async () =>
        {
            var members = CardOf(scene, "Members");
            await ScrollToAsync(scene, members, 200);
            await scene.HighlightAsync(members, "Members");
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await SaveAsync(scene);
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(EditLink(ItemRow(scene, "Service Desk")));
            await scene.PauseAsync(500);
            members = CardOf(scene, "Members");
            await ScrollToAsync(scene, members, 200);
            await scene.HighlightAsync(members, "Members");
            await scene.PauseAsync(2000);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task PersonAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("per-1", async () =>
        {
            await scene.NavigateAsync("/Admin/staff");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(EditLink(ItemRow(scene, "jamie")));
            await scene.PauseAsync(400);
            await ScrollToAsync(scene, scene.Page.Locator("#StaffMember_ContractedHoursPerWeek"), 240);
            await FillNumberAsync(scene, "StaffMember_ContractedHoursPerWeek", "40");
            await ScrollToAsync(scene, scene.Page.Locator("#StaffMember_MinHoursPerWeek"), 260);
            await scene.HighlightAsync(CardOf(scene, "Workforce Shifts"), "Workforce Shifts");
            await scene.PauseAsync(900);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("per-2", async () =>
        {
            await FillNumberAsync(scene, "StaffMember_MinHoursPerWeek", "32");
            await FillNumberAsync(scene, "StaffMember_MaxHoursPerWeek", "40");
            await FillNumberAsync(scene, "StaffMember_MaxHoursPerDay", "8");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("per-3", async () =>
        {
            await ScrollToAsync(scene, scene.Page.Locator("#StaffMember_Availability"), 260);
            await scene.ClickAsync(scene.Page.Locator("#StaffMember_Availability"), pauseAfter: 200);
            await scene.Page.Locator("#StaffMember_Availability").PressSequentiallyAsync("Monday 09:00-17:00\nTuesday 09:00-17:00\nWednesday 09:00-13:00 preferred, 13:00-17:00\nThursday 09:00-17:00\nFriday 09:00-17:00\nSaturday unavailable\nSunday unavailable", new() { Delay = 12 });
            await scene.PauseAsync(800);
            await scene.HighlightAsync(scene.Page.Locator("#StaffMember_Availability ~ .form-text, #StaffMember_Availability + .hint, #StaffMember_Availability ~ small").First, "Availability hint");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("per-4", async () =>
        {
            await SaveAsync(scene);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("button[data-page-sections-tab]").Filter(new() { HasTextString = "Work" }).First, pauseAfter: 3000);
            await scene.HighlightAsync(scene.Page.Locator(".badge, .text-bg-success").Filter(new() { HasTextString = "Active" }).First, "Active");
            await scene.PauseAsync(2000);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task CodesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("code-1", async () =>
        {
            await scene.NavigateAsync("/Admin/workforce/activity-codes");
            await scene.PauseAsync(1500);
            await scene.ScrollAsync(0, 250);
            await scene.PauseAsync(1500);
            await scene.ScrollAsync(0, -250);
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("code-2", async () =>
        {
            await FillAsync(scene, "Name", "Toolbox talk");
            await FillAsync(scene, "Code", "TBT");
            await ChooseAsync(scene, scene.Page.Locator("#Kind"), "Meeting", 1200);
            await scene.Page.Locator("#Color").FillAsync("#7048e8");
            await scene.HighlightAsync(scene.Page.Locator("#Color"), "Color");
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("code-3", async () =>
        {
            var counts = CardOf(scene, "How It Counts");
            await ScrollToAsync(scene, counts, 160);
            await scene.HighlightAsync(scene.Page.Locator("label[for=IsPaid]"), "Paid");
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator("label[for=CountsAsWork]"), "Counts as work");
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator("label[for=CountsTowardCoverage]"), "Counts toward staffing");
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("#CountsTowardCoverage"), pauseAfter: 800);
            await SaveAsync(scene);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("code-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(EditLink(ItemRow(scene, "Toolbox talk")));
            await scene.PauseAsync(400);
            await scene.HighlightAsync(scene.Page.Locator("label[for=Enabled]"), "Enabled");
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a, button").Filter(new() { HasTextString = "Cancel" }).Last);
            await scene.PauseAsync(400);
            await scene.ClickAsync(ItemRow(scene, "Toolbox talk").Locator("button.actions"), pauseAfter: 800);
            await scene.ClickAsync(ItemRow(scene, "Toolbox talk").Locator("a.dropdown-item").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 1400);
            await ConfirmAsync(scene, "Cancel");
            await scene.PauseAsync(600);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task ConfirmAsync(Scene scene, string button)
        => await scene.ClickAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextString = button }).First, pauseAfter: 600);

    private static async Task CalendarAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/teams");
        await scene.StartCaptureAsync();

        await scene.StepAsync("cal-1", async () =>
        {
            await scene.ClickAsync(ItemRow(scene, "Service Desk").Locator("button.actions"), pauseAfter: 1800);
            await scene.WaitForNavigationAsync(async () =>
            {
                await scene.ClickAsync(ItemRow(scene, "Service Desk").Locator("a.dropdown-item").Filter(new() { HasTextString = "Calendar" }).First, pauseAfter: 600);
            });
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("cal-2", async () =>
        {
            await scene.PauseAsync(1200);
            var shift = CalendarEvent(scene, "Sofia Reyes");
            await ScrollToAsync(scene, shift, 320);
            await scene.PauseAsync(600);
            await scene.MoveToAsync(shift);
            await scene.PauseAsync(2200);
            var vacation = CalendarEvent(scene, "Vacation");
            await ScrollToAsync(scene, vacation, 320);
            await scene.PauseAsync(500);
            await scene.HighlightAsync(vacation, "Time off");
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("cal-3", async () =>
        {
            var list = scene.Page.Locator("main li").Filter(new() { Has = scene.Page.Locator("input[type=checkbox]") }).Filter(new() { HasTextString = "Service Desk" }).First;
            await ScrollToAsync(scene, list, 300);
            await scene.HighlightAsync(list, "Service Desk");
            await scene.PauseAsync(5000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("cal-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("main a").Filter(new() { HasTextString = "Manage Calendars" }).First);
            await scene.PauseAsync(2500);
            await scene.NavigateAsync("/Admin/calendar/events/choose");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Roles/Index");
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(EditLink(Row(scene, "Team manager")));
            await scene.MoveToAsync(900, 420);
            await scene.PauseAsync(800);
            var whole = scene.Page.GetByText("Manage the whole workforce", new() { Exact = true }).First;
            await ScrollToAsync(scene, whole, 300);
            await scene.HighlightAsync(whole, "Manage the whole workforce");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("perm-2", async () =>
        {
            await scene.HighlightAsync(scene.Page.GetByText("Manage workers", new() { Exact = true }).First, "Manage workers");
            await scene.PauseAsync(3000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("perm-3", async () =>
        {
            await scene.HighlightAsync(scene.Page.GetByText("Manage workforce teams", new() { Exact = true }).First, "Manage workforce teams");
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.GetByText("Manage activity codes", new() { Exact = true }).First, "Manage activity codes");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("perm-4", async () =>
        {
            await scene.NavigateAsync("/Admin/workforce/get-started");
            await scene.PauseAsync(1500);
            await scene.ScrollAsync(0, 300);
            await scene.PauseAsync(2000);
            await scene.ScrollAsync(0, 400);
            await scene.PauseAsync(2500);
        });
    }
}

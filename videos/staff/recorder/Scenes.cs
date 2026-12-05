using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Staff video, one method per "clip" of storyboard.json. The site is seeded outside the capture
/// (users, teams, skills and four staff members by recipe: see README.md).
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
        ("03-directory", DirectoryAsync),
        ("04-add", AddAsync),
        ("05-account", AccountAsync),
        ("06-profile", ProfileAsync),
        ("07-capabilities", CapabilitiesAsync),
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

    private static async Task DirectoryAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dir-1", async () =>
        {
            await scene.NavigateAsync("/Admin/staff");
            await scene.PauseAsync(1500);
            await scene.HighlightAsync(Row(scene, "Daniel Okafor"), "Daniel Okafor: 1005, Part time, No account");
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("dir-2", async () =>
        {
            var search = scene.Page.Locator("input[name=search]");
            await scene.TypeAsync(search, "agent", delay: 90);
            await scene.WaitForNavigationAsync(() => scene.Page.Keyboard.PressAsync("Enter"));
            await scene.PauseAsync(1500);
            await scene.NavigateAsync("/Admin/staff");
            await scene.PauseAsync(600);
            await scene.SelectAsync(scene.Page.Locator("select[name=teamId]"), "Install Crew A", pauseAfter: 1500);
            await scene.NavigateAsync("/Admin/staff");
            await scene.PauseAsync(600);
            await scene.HighlightAsync(scene.Page.Locator("button[data-id], .bootstrap-select").Nth(1), "Status and capability");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("dir-3", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator(".list-group").First, "Staff member");
            await scene.PauseAsync(3000);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/staff");
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await FillAsync(scene, "StaffMember_DisplayName", "Marcus Hill");
            await scene.HighlightAsync(scene.Page.Locator("button[data-id='user-picker-StaffMember-UserId']"), "User account");
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("add-2", async () =>
        {
            await FillAsync(scene, "StaffMember_Phone", "555-0103");
            await FillAsync(scene, "StaffMember_EmployeeNumber", "1003");
            await scene.HighlightAsync(Hint(scene, "Also their badge number at a kiosk or register."), "Also their badge number");
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("add-3", async () =>
        {
            await ScrollToAsync(scene, scene.Page.Locator("#StaffMember_JobTitle"), 200);
            await FillAsync(scene, "StaffMember_JobTitle", "Installer");
            await PickAsync(scene, "staff-picker-StaffMember-ManagerId", "Priya", "Priya Patel");
            await scene.HighlightAsync(Hint(scene, "The person they report to."), "Their manager");
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("add-4", async () =>
        {
            await scene.SelectAsync(scene.Page.Locator("#StaffMember_EmploymentType"), "Full time", pauseAfter: 1200);
            await scene.HighlightAsync(scene.Page.Locator("#StaffMember_Status"), "Status: Active");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("add-5", async () =>
        {
            await scene.Page.Locator("#StaffMember_HireDate").FillAsync("2026-03-02");
            await scene.HighlightAsync(scene.Page.Locator("#StaffMember_HireDate"), "Hire date");
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await ScrollToAsync(scene, scene.Page.Locator("#StaffMember_WorkLocation"), 260);
            await FillAsync(scene, "StaffMember_WorkLocation", "Seattle Depot");
            await SaveAsync(scene);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task AccountAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/staff/edit");
        await scene.StartCaptureAsync();

        await scene.StepAsync("acc-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button[data-id='user-picker-StaffMember-UserId']"), pauseAfter: 600);
            await scene.Page.Locator(".dropdown-menu.show input[type=search]").First.PressSequentiallyAsync("jamie", new() { Delay = 70 });
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = "jamie" }).First, pauseAfter: 800);
        });

        await scene.StepAsync("acc-2", async () =>
        {
            await scene.HighlightAsync(Hint(scene, "Their name and email will be taken from this user account when you save."), "Taken from the account");
            await scene.PauseAsync(3000);
            await scene.ClearHighlightsAsync();
            await FillAsync(scene, "StaffMember_EmployeeNumber", "1002");
            await ScrollToAsync(scene, scene.Page.Locator("#StaffMember_JobTitle"), 200);
            await FillAsync(scene, "StaffMember_JobTitle", "Service agent");
            await PickAsync(scene, "staff-picker-StaffMember-ManagerId", "Priya", "Priya Patel");
            await SaveAsync(scene);
        });

        await scene.StepAsync("acc-3", async () =>
        {
            await scene.NavigateAsync("/Admin/Users/Index");
            await scene.PauseAsync(1200);
            var jamie = scene.Page.Locator("text=jamie.chen@example.com").First.Locator("xpath=ancestor::li[1]");
            await scene.HighlightAsync(jamie, "jamie: Staff role");
            await scene.PauseAsync(3000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("acc-4", async () =>
        {
            var guest = scene.Page.Locator("text=guest.user@example.com").First.Locator("xpath=ancestor::li[1]");
            await scene.ClickAndWaitForNavigationAsync(guest.Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            await ScrollToAsync(scene, scene.Page.GetByText("They work for us").First, 240);
            await scene.HighlightAsync(scene.Page.GetByText("They work for us").First, "They work for us");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task ProfileAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/staff");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pro-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "jamie" }).First);
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(scene.Page.Locator("h1, h2, .staff-profile-header").First, "Header");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("pro-2", async () =>
        {
            await scene.HighlightAsync(scene.Page.GetByText("Reporting line").First, "Reporting line");
            await scene.PauseAsync(3500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Priya Patel" }).First);
            await scene.PauseAsync(2500);
            await scene.Page.GoBackAsync();
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("pro-3", async () =>
        {
            foreach (var section in new[] { "Teams", "Skills", "Work", "Employment history" })
            {
                await scene.ClickAsync(scene.Page.Locator("button[data-page-sections-tab]").Filter(new() { HasTextString = section }).First, pauseAfter: 1500);
            }
        });

        await scene.StepAsync("pro-4", async () =>
        {
            await scene.NavigateAsync("/Admin/staff/organization-chart");
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator("button[data-org-chart='zoom-in']"), pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator("button[data-org-chart='collapse']"), pauseAfter: 1000);
            await scene.ClickAsync(scene.Page.Locator("button[data-org-chart='expand']"), pauseAfter: 1000);
            await scene.SelectAsync(scene.Page.Locator("select[name=teamId]"), "Service Desk", pauseAfter: 3500);
            await scene.NavigateAsync("/Admin/staff/organization-chart");
            await scene.PauseAsync(1500);
        });
    }

    private static async Task CapabilitiesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/staff");
        await scene.StartCaptureAsync();

        await scene.StepAsync("cap-1", async () =>
        {
            await scene.NavigateAsync("/Admin/staff/capabilities");
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(Row(scene, "Bookable"), "Bookable: Built in");
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("cap-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await FillAsync(scene, "Name", "Inspector");
            await FillAsync(scene, "DisplayName", "Inspector");
            await FillAsync(scene, "Description", "Signs off finished installations.", delay: 40);
            await SaveAsync(scene);
        });

        await scene.StepAsync("cap-3", async () =>
        {
            await scene.NavigateAsync("/Admin/staff");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Marcus Hill").Locator("a.btn-primary").First);
            await scene.Page.Locator("#staff-capability-Inspector").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.Locator("#staff-capability-Inspector"), pauseAfter: 1000);
            await SaveAsync(scene);
            await scene.NavigateAsync("/Admin/staff?capability=Inspector");
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("cap-4", async () =>
        {
            await scene.NavigateAsync("/Admin/staff/capabilities");
            await scene.ClickAsync(Row(scene, "Inspector").Locator("button.actions"), pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(Row(scene, "Bookable").Locator("button.actions"), pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Bookable").Locator("a.btn-primary").First);
            await scene.HighlightAsync(scene.Page.Locator("#Enabled"), "Offered");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await scene.NavigateAsync("/Admin/Settings/staff");
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(scene.Page.GetByText("Offer only staff where people are assigned work").First, "People Pickers");
            await scene.PauseAsync(2000);
            await scene.ClickAsync(scene.Page.Locator("#ISite_StaffSettings_LimitPickersToStaff"), pauseAfter: 1200);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("set-1b", async () =>
        {
            await scene.HighlightAsync(scene.Page.GetByText("Show where each person works").First, "Staff Editor");
            await scene.PauseAsync(3000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("set-2", async () =>
        {
            await scene.NavigateAsync("/Admin/Roles/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Team manager").Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(1000);
            var manage = scene.Page.GetByText("Manage staff", new() { Exact = true }).First;
            await ScrollToAsync(scene, manage, 240);
            await scene.HighlightAsync(manage, "Manage staff");
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();
    }
}

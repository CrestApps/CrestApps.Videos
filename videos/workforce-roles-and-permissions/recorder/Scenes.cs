using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Workforce Roles and Permissions" video, one method per "clip" of storyboard.json. The site is the one README.md
/// describes: the user marcus.hill, the team Customer Support with Marcus Hill as manager and no custom roles. Signed in as admin.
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
        ("03-workers", WorkersAsync),
        ("04-managers", ManagersAsync),
        ("05-payroll", PayrollAsync),
        ("06-tracker", TrackerAsync),
        ("07-users", UsersAsync),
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

    private static ILocator PermRow(Scene scene, string label)
        => scene.Page.Locator("tr:visible").Filter(new() { HasTextString = label }).First;

    private static ILocator PermBox(Scene scene, string label) => PermRow(scene, label).Locator("input[name^='Checkbox.']").First;

    // Types in the search box of the permissions.
    private static async Task SearchAsync(Scene scene, string text)
    {
        var box = scene.Page.Locator("#search-box");
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.PressAsync("Control+A");
        await scene.Page.Keyboard.TypeAsync(text, new() { Delay = 50 });
        await scene.PauseAsync(450);
    }

    private static async Task TickAsync(Scene scene, string label, int hold = 300)
    {
        await scene.ClickAsync(PermBox(scene, label), pauseAfter: hold);
    }

    private static async Task EditRoleAsync(Scene scene, string role)
    {
        await GoAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Edit" }).And(scene.Page.Locator($"a[href*='/Admin/Roles/Edit/{Uri.EscapeDataString(role)}']")).First);
    }

    private static async Task AddRoleAsync(Scene scene, string name)
    {
        await GoAsync(scene, scene.Page.Locator("a[href='/Admin/Roles/Create']").First);
        await scene.TypeAsync(scene.Page.Locator("#RoleName"), name, delay: 55);
        await GoAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create", Exact = true }));
        await EditRoleAsync(scene, name);
    }

    // ----- 03: what every worker has -----

    private static async Task WorkersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Roles/Index");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wkr-1", async () =>
        {
            await EditRoleAsync(scene, "Authenticated");
            await SearchAsync(scene, "my work");
            await ShowAsync(scene, PermRow(scene, "Use the My Work portal"), 2200);
        });

        await scene.StepAsync("wkr-2", async () =>
        {
            await SearchAsync(scene, "time off");
            await ShowAsync(scene, PermRow(scene, "Request time off"), 1800);
            await SearchAsync(scene, "clock");
            await ShowAsync(scene, PermRow(scene, "Clock in and out"), 1800);
        });

        await scene.StepAsync("wkr-3", async () =>
        {
            await scene.MoveToAsync(PermBox(scene, "Clock in and out"));
            await ShowAsync(scene, PermRow(scene, "Clock in and out"), 2500);
            await GoAsync(scene, scene.Page.Locator("a, button").Filter(new() { HasTextString = "Cancel" }).First);
        });
    }

    // ----- 04: a role for team managers -----

    private static async Task ManagersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Roles/Index");
        await scene.StartCaptureAsync();

        await scene.StepAsync("mgr-1", async () =>
        {
            await AddRoleAsync(scene, "Team Manager");
            await SearchAsync(scene, "timesheets");
            await TickAsync(scene, "Approve timesheets");
            await SearchAsync(scene, "punches");
            await TickAsync(scene, "Edit punches");
        });

        await scene.StepAsync("mgr-2", async () =>
        {
            await SearchAsync(scene, "time off");
            await TickAsync(scene, "Approve time off");
            await SearchAsync(scene, "shift");
            await TickAsync(scene, "Approve shift trades");
            await TickAsync(scene, "Manage open shifts");
            await SearchAsync(scene, "schedules");
            await TickAsync(scene, "Publish team schedules");
            await ShowAsync(scene, PermRow(scene, "Plan team schedules"), 1500);
        });

        await scene.StepAsync("mgr-3", async () =>
        {
            await SearchAsync(scene, "labor");
            await TickAsync(scene, "Override labor rules");
            await SearchAsync(scene, "predictability");
            await TickAsync(scene, "Approve predictability pay");
            await SearchAsync(scene, "adherence");
            await TickAsync(scene, "View adherence");
            await GoAsync(scene, SaveButton(scene));
        });

        await scene.StepAsync("mgr-4", async () =>
        {
            await scene.NavigateAsync("/Admin/teams");
            await GoAsync(scene, scene.Page.Locator("a[href*='/Admin/teams/edit/']").Filter(new() { HasTextString = "Edit" }).First);
            await ShowAsync(scene, scene.Page.Locator("#ta-main").GetByText("Marcus Hill").First, 2500);
        });
    }

    // ----- 05: payroll and planners -----

    private static async Task PayrollAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Roles/Index");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pay-1", async () =>
        {
            await AddRoleAsync(scene, "Payroll");
            await SearchAsync(scene, "payroll");
            await TickAsync(scene, "Lock timesheets for payroll");
            await TickAsync(scene, "Export payroll data");
        });

        await scene.StepAsync("pay-1b", async () =>
        {
            await SearchAsync(scene, "pay setup");
            await TickAsync(scene, "Manage pay setup");
            await SearchAsync(scene, "time clock");
            await TickAsync(scene, "Manage time clock policies");
            await GoAsync(scene, SaveButton(scene));
        });

        await scene.StepAsync("pay-2", async () =>
        {
            await AddRoleAsync(scene, "Workforce Planner");
            await SearchAsync(scene, "labor");
            await TickAsync(scene, "Manage labor rules");
            await SearchAsync(scene, "forecasts");
            await TickAsync(scene, "Manage forecasts");
        });

        await scene.StepAsync("pay-3", async () =>
        {
            await SearchAsync(scene, "adherence");
            await TickAsync(scene, "Manage adherence rules and exceptions");
            await ShowAsync(scene, PermRow(scene, "View adherence"), 1800);
            await GoAsync(scene, SaveButton(scene));
        });
    }

    // ----- 06: Time Tracker -----

    private static async Task TrackerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Roles/Index");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tt-1", async () =>
        {
            await EditRoleAsync(scene, "Team Manager");
            await SearchAsync(scene, "time");
            var own = PermRow(scene, "Track one's own time");
            await CenterAsync(scene, own);
            await ShowAsync(scene, own, 1500);
            var view = PermRow(scene, "View anyone's time and the time report");
            await ShowAsync(scene, view, 1200);
            await TickAsync(scene, "View anyone's time and the time report");
        });

        await scene.StepAsync("tt-2", async () =>
        {
            await ShowAsync(scene, PermRow(scene, "Edit anyone's time"), 1600);
            await ShowAsync(scene, PermRow(scene, "Manage time stages and categories"), 1600);
            await GoAsync(scene, SaveButton(scene));
        });
    }

    // ----- 07: give people their roles -----

    private static async Task UsersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Users/Index");
        await scene.StartCaptureAsync();

        await scene.StepAsync("usr-1", async () =>
        {
            var row = scene.Page.Locator("li, tr").Filter(new() { HasTextString = "marcus.hill" }).Last;
            await GoAsync(scene, row.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            var role = CheckRow(scene, "Team Manager");
            await CenterAsync(scene, role);
            await scene.ClickAsync(role.Locator("input[type=checkbox]").First, pauseAfter: 600);
            await ShowAsync(scene, role, 1200);
            await GoAsync(scene, SaveButton(scene));
        });

        await scene.StepAsync("usr-2", async () =>
        {
            await scene.NavigateAsync("/Admin/Roles/Index");
            await EditRoleAsync(scene, "Workforce Planner");
            await SearchAsync(scene, "whole");
            await ShowAsync(scene, PermRow(scene, "Manage the whole workforce"), 2500);
        });
    }
}

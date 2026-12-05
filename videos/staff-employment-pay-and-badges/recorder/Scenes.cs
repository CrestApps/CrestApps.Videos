using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Staff: Leave, Leavers, Pay and Badges video, one method per "clip" of storyboard.json. The site is seeded outside the capture
/// (teams, staff members and the features by recipe: see README.md).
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
        ("03-details", DetailsAsync),
        ("04-leaving", LeavingAsync),
        ("05-pay", PayAsync),
        ("06-badge", BadgeAsync),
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

    private static ILocator EditLink(Scene scene, string name) => Row(scene, name).Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First;

    private static async Task OpenEditorAsync(Scene scene, string name)
    {
        await scene.ClickAndWaitForNavigationAsync(EditLink(scene, name));
        await scene.PauseAsync(800);
    }

    private static async Task DetailsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/staff");
        await scene.StartCaptureAsync();

        await scene.StepAsync("det-1", async () =>
        {
            await OpenEditorAsync(scene, "Elena Rossi");
            await FillAsync(scene, "StaffMember_ExternalId", "HR-20417");
            await scene.HighlightAsync(scene.Page.Locator("#StaffMember_ExternalId"), "HR or payroll id");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("det-2", async () =>
        {
            await ScrollToAsync(scene, scene.Page.Locator("#StaffMember_SeniorityDate"), 220);
            await scene.Page.Locator("#StaffMember_SeniorityDate").FillAsync("2023-09-02");
            await scene.HighlightAsync(Hint(scene, "When seniority counts from"), "Seniority date");
            await scene.PauseAsync(3500);
            await scene.ClearHighlightsAsync();
            await ScrollToAsync(scene, scene.Page.Locator("#StaffMember_DateOfBirth"), 260);
            await scene.Page.Locator("#StaffMember_DateOfBirth").FillAsync("1990-04-12");
            await scene.HighlightAsync(Hint(scene, "Sensitive. Only used for the rules about young"), "Date of birth");
            await scene.PauseAsync(3000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("det-3", async () =>
        {
            await ScrollToAsync(scene, scene.Page.Locator("#StaffMember_HomeBase"), 260);
            await FillAsync(scene, "StaffMember_HomeBase", "12 Cedar Lane, Tacoma");
            await scene.HighlightAsync(Hint(scene, "Where a field worker starts and ends the day"), "Home base");
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator("#StaffMember_TimeZoneId"), "Time zone");
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await SaveAsync(scene);
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task LeavingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/staff");
        await scene.StartCaptureAsync();

        await scene.StepAsync("leave-1", async () =>
        {
            await OpenEditorAsync(scene, "Tom Becker");
            await ScrollToAsync(scene, scene.Page.Locator("#StaffMember_Status"), 260);
            await scene.PauseAsync(800);
            await scene.SelectAsync(scene.Page.Locator("#StaffMember_Status"), "On leave", pauseAfter: 1200);
            await scene.HighlightAsync(Hint(scene, "Only active people are scheduled"), "Only active people are offered");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("leave-2", async () =>
        {
            await scene.Page.Locator("#StaffMember_TerminationDate").FillAsync("2027-01-31");
            await scene.HighlightAsync(Hint(scene, "They are terminated the day after"), "Last day worked");
            await scene.PauseAsync(2800);
            await scene.ClearHighlightsAsync();
            await SaveAsync(scene);
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("leave-3", async () =>
        {
            await scene.NavigateAsync("/Admin/staff");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Rosa Diaz" }).First);
            await scene.PauseAsync(1500);
            await scene.HighlightAsync(scene.Page.GetByText("Terminated", new() { Exact = true }).First, "Terminated");
            await scene.PauseAsync(3500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("leave-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button[data-page-sections-tab]").Filter(new() { HasTextString = "Employment history" }).First, pauseAfter: 2500);
            await scene.NavigateAsync("/Admin/staff");
            await scene.PauseAsync(1000);
            await scene.HighlightAsync(Row(scene, "Tom Becker"), "On leave");
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(scene.Page.Locator("select[name=status]"), "Terminated", pauseAfter: 2500);
            await scene.NavigateAsync("/Admin/staff");
            await scene.PauseAsync(600);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("leave-5", async () =>
        {
            await scene.ClickAsync(Row(scene, "Rosa Diaz").Locator("button.actions"), pauseAfter: 1500);
            await scene.ClickAsync(Row(scene, "Rosa Diaz").Locator("a.dropdown-item").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 2800);
            await scene.ClickAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextString = "Cancel" }).First, pauseAfter: 1000);
            await scene.ClickAsync(Row(scene, "Priya Patel").Locator("button.actions"), pauseAfter: 1200);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Priya Patel").Locator("a.dropdown-item").Filter(new() { HasTextString = "Add Someone Reporting to Them" }).First);
            await scene.PauseAsync(1200);
            await ScrollToAsync(scene, scene.Page.Locator("button[data-id='staff-picker-StaffMember-ManagerId']"), 300);
            await scene.HighlightAsync(scene.Page.Locator("button[data-id='staff-picker-StaffMember-ManagerId']"), "Manager is already Priya Patel");
            await scene.PauseAsync(1800);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task PayAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/staff");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pay-1", async () =>
        {
            await OpenEditorAsync(scene, "Elena Rossi");
            var confirm = scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Confirm Your Password" }).First;
            await ScrollToAsync(scene, confirm, 260);
            await scene.HighlightAsync(scene.Page.GetByText("Pay is private").First, "Pay is private");
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(confirm);
            await scene.PauseAsync(800);
            await scene.TypeAsync(scene.Page.Locator("input[data-account-password]"), Password, delay: 55);
            await scene.PauseAsync(300);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Confirm" }).First);
            await scene.PauseAsync(1200);
            await ScrollToAsync(scene, scene.Page.Locator("[data-staff-pay-section=rates]"), 330);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("pay-2", async () =>
        {
            var rates = scene.Page.Locator("[data-staff-pay-rows=rates]");
            await scene.HighlightAsync(scene.Page.Locator("[data-staff-pay-section=rates]").Locator("..").Locator("select").First, "Pay type");
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await scene.Page.Locator("input[name$='.HourlyRate']").First.FillAsync("42.00");
            await scene.Page.Locator("[data-staff-pay-rows=rates] input[type=date]").First.FillAsync("2024-09-02");
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator("button[data-staff-pay-add=rates]"), pauseAfter: 800);
            await scene.Page.Keyboard.TypeAsync("45.00", new() { Delay = 70 });
            await scene.Page.Locator("[data-staff-pay-rows=rates] input[type=date]").First.FillAsync("2027-01-01");
            await scene.HighlightAsync(Hint(scene, "The rate and the day it starts"), "A raise is a new rate");
            await scene.PauseAsync(3500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("pay-3", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("[data-staff-pay-rows=rates]").Locator("input[placeholder='All work']").First, "For work");
            await scene.PauseAsync(2500);
            await scene.HighlightAsync(Hint(scene, "A rate for one kind of work wins"), "A rate for one kind of work wins");
            await scene.PauseAsync(3500);
            await scene.ClearHighlightsAsync();
            var basis = scene.Page.Locator("select").Filter(new() { Has = scene.Page.Locator("option[value=Salary]") }).First;
            await scene.SelectAsync(basis, "Salary", pauseAfter: 1000);
            await scene.HighlightAsync(scene.Page.GetByText("Yearly amount", new() { Exact = true }).First, "Yearly amount");
            await scene.PauseAsync(3500);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(basis, "Hourly", pauseAfter: 1500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("pay-3b", async () =>
        {
            await ScrollToAsync(scene, scene.Page.Locator("input[placeholder='38.20']"), 300);
            await scene.ClickAsync(scene.Page.Locator("input[placeholder='38.20']"), pauseAfter: 200);
            await scene.Page.Keyboard.TypeAsync("58.00", new() { Delay = 70 });
            await scene.HighlightAsync(Hint(scene, "Pay, taxes and benefits for an hour"), "Cost of an hour");
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Hint(scene, "The percent of the orders they sell"), "Commission on sales");
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await SaveAsync(scene);
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("pay-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button[data-page-sections-tab]").Filter(new() { HasTextString = "Pay" }).First, pauseAfter: 1200);
            await scene.HighlightAsync(scene.Page.Locator(".tab-pane.active .card").First, "Pay");
            await scene.PauseAsync(5000);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task BadgeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/staff");
        await scene.StartCaptureAsync();

        await scene.StepAsync("badge-1", async () =>
        {
            await OpenEditorAsync(scene, "Marcus Hill");
            await scene.HighlightAsync(Hint(scene, "Also their badge number at a kiosk or register."), "Badge number");
            await scene.PauseAsync(2300);
            await scene.ClearHighlightsAsync();
            await ScrollToAsync(scene, scene.Page.Locator("#StaffMember_Pin"), 320);
            await scene.HighlightAsync(Hint(scene, "No PIN yet."), "No PIN yet");
            await scene.PauseAsync(2300);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("badge-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#StaffMember_Pin"), pauseAfter: 200);
            await scene.Page.Keyboard.TypeAsync("4821", new() { Delay = 120 });
            await scene.PauseAsync(1500);
            await SaveAsync(scene);
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("badge-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Edit Staff Member" }).First);
            await scene.PauseAsync(800);
            await ScrollToAsync(scene, scene.Page.Locator("#StaffMember_Pin"), 320);
            await scene.HighlightAsync(Hint(scene, "A PIN is set."), "A PIN is set");
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.GetByText("Remove the PIN").First, "Remove the PIN");
            await scene.PauseAsync(1800);
        });

        await scene.ClearHighlightsAsync();
    }
}

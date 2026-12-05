using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Time-Off Requests and Approvals" video, one method per "clip" of storyboard.json. The clips
/// build on each other (the request of 03-request is approved in 04-decide, the allotment of 06-allotments puts the next
/// request on the waitlist), so record them in this order, from the snapshot made after the seed.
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
        ("03-request", RequestAsync),
        ("04-decide", DecideAsync),
        ("05-shifts", ShiftsAsync),
        ("06-allotments", AllotmentsAsync),
        ("07-blackout", BlackoutAsync),
        ("08-permissions", PermissionsAsync),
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

    // Clicks the menus (the ones that are closed) and then the item.
    private static async Task GoToAsync(Scene scene, string item, params string[] menus)
    {
        var link = scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(item) + "\\s*$") }).First;

        foreach (var menu in menus)
        {
            if (await link.IsVisibleAsync())
            {
                break;
            }

            await scene.ClickAsync(scene.Page.GetByText(menu, new() { Exact = true }).First, pauseAfter: 700);
        }

        await scene.ClickAndWaitForNavigationAsync(link);
        await scene.PauseAsync(1200);
    }

    private static Task GoToTimeOffAsync(Scene scene, string item) => GoToAsync(scene, item, "Workforce", "Time Management");

    private static async Task ShowAsync(Scene scene, ILocator locator, int milliseconds = 1800)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(locator);
        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    // The field with its label and hint: the parent of the input.
    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id).Locator("xpath=..");

    private static async Task SetAsync(Scene scene, ILocator field, string value)
    {
        await scene.ClickAsync(field, pauseAfter: 250);
        await field.FillAsync(value);
        await scene.PauseAsync(500);
    }

    // Picks an option of a native select by the text it starts with (a headless browser draws no open list).
    private static async Task PickAsync(Scene scene, ILocator select, string startsWith, int pauseAfter = 800)
    {
        var label = await select.EvaluateAsync<string>("(s, t) => [...s.options].find(o => o.text.replace(/\\u00a0/g, ' ').trim().startsWith(t)).text", startsWith);
        await scene.SelectAsync(select, label, pauseAfter);
    }

    // The list of a bootstrap-select, picked by the id of its select.
    private static async Task OpenPickerAsync(Scene scene, string selectId)
    {
        await scene.ClickAsync(scene.Page.Locator($"button[data-id='{selectId}']"), pauseAfter: 700);
    }

    private static async Task TickAsync(Scene scene, string selectId, string text)
    {
        await scene.ClickAsync(scene.Page.Locator($"div.bootstrap-select:has(button[data-id='{selectId}']) .dropdown-item").Filter(new() { HasTextString = text }).First, pauseAfter: 500);
    }

    private static async Task ClosePickerAsync(Scene scene)
    {
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(500);
    }

    private static ILocator Row(Scene scene, string name)
        => scene.Page.Locator("li.item").Filter(new() { HasTextString = name }).First;

    private static async Task ActionsAsync(Scene scene, string name, string action)
    {
        var row = Row(scene, name);
        await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 700);
        await scene.ClickAsync(row.Locator(".dropdown-item").Filter(new() { HasTextString = action }).First, pauseAfter: 1500);
    }

    private static async Task SaveAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:has-text('Save')").First);
        await scene.PauseAsync(1200);
    }

    private static async Task AddAsync(Scene scene, string text)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = text }).First);
        await scene.PauseAsync(1000);
    }

    // The delete confirmation of a list row: shown for a moment and canceled.
    private static async Task ShowDeleteAsync(Scene scene, string name)
    {
        await scene.ClickAsync(Row(scene, name).Locator("button.actions"), pauseAfter: 700);
        await scene.ClickAsync(Row(scene, name).Locator(".dropdown-item").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 1200);
        var modal = scene.Page.Locator(".modal.show").First;
        await ShowAsync(scene, modal.Locator(".modal-body"), 3500);
        await scene.ClickAsync(modal.Locator("button").Filter(new() { HasTextString = "Cancel" }).First, pauseAfter: 900);
    }

    private static ILocator Heading(Scene scene, string text)
        => scene.Page.Locator("h1, h2, h3, h4, h5, .card-header, legend").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator ButtonNamed(Scene scene, string text)
        => scene.Page.Locator("button, a.btn").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator ToggleOf(Scene scene, string selectName)
        => scene.Page.Locator($"div.bootstrap-select:has(select[name='{selectName}']) button.dropdown-toggle").First;

    // Opens a filter of the request list for a moment and closes it again.
    private static async Task PeekFilterAsync(Scene scene, string selectName)
    {
        await scene.ClickAsync(ToggleOf(scene, selectName), pauseAfter: 1800);
        await scene.ClickAsync(ToggleOf(scene, selectName), pauseAfter: 500);
    }

    private static async Task ChooseFilterAsync(Scene scene, string selectName, string text)
    {
        await scene.ClickAsync(ToggleOf(scene, selectName), pauseAfter: 700);
        var item = scene.Page.Locator($"div.bootstrap-select:has(select[name='{selectName}']) .dropdown-item").Filter(new() { HasTextString = text }).First;
        await scene.MoveToAsync(item);
        await scene.WaitForNavigationAsync(async () => await item.ClickAsync());
        await scene.PauseAsync(1000);
    }

    // The first and last day of week 2 of the published schedule that the seed leaves (Monday 14 to Sunday 20 December 2026).
    private const string Thursday = "2026-12-17";

    private const string Friday = "2026-12-18";

    private static async Task RequestAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("req-1", async () =>
        {
            await GoToTimeOffAsync(scene, "Time-Off Requests");
            foreach (var name in new[] { "Sofia Reyes", "Elena Rossi", "Daniel Okafor" })
            {
                await ShowAsync(scene, Row(scene, name), 900);
            }

            await AddAsync(scene, "Request Time Off");
            await PickAsync(scene, scene.Page.Locator("#WorkerId"), "Jamie Chen");
            await PickAsync(scene, scene.Page.Locator("#TypeId"), "Vacation");
            await SetAsync(scene, scene.Page.Locator("#StartDate"), Thursday);
            await SetAsync(scene, scene.Page.Locator("#EndDate"), Friday);
        });

        await scene.StepAsync("req-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#PartialDay"), pauseAfter: 1800);
            await scene.ClickAsync(scene.Page.Locator("#PartialDay"), pauseAfter: 800);
            await SetAsync(scene, scene.Page.Locator("#Reason"), "Family trip.");
            await ShowAsync(scene, Field(scene, "Reason"), 2200);
        });

        await scene.StepAsync("req-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name='check']").First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Heading(scene, "What This Request Would Do"), 1500);
            await ShowAsync(scene, scene.Page.GetByText("Waits for a manager").First, 1800);
            await ShowAsync(scene, scene.Page.Locator("table").Last, 2500);
            await ShowAsync(scene, scene.Page.GetByText("Balance under").First, 2500);
            await ShowAsync(scene, scene.Page.GetByText("It overlaps").First, 2500);
        });

        await scene.StepAsync("req-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex("^\\s*Submit\\s*$") }).First);
            await scene.PauseAsync(2500);
        });
    }

    private static async Task DecideAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("dec-1", async () =>
        {
            await GoToTimeOffAsync(scene, "Time-Off Requests");
            await ShowAsync(scene, Row(scene, "Jamie Chen"), 1800);
            await PeekFilterAsync(scene, "teamId");
            await PeekFilterAsync(scene, "status");
            await scene.ClickAsync(Row(scene, "Sofia Reyes").Locator("input[type=checkbox]"), pauseAfter: 600);
            await scene.ClickAsync(Row(scene, "Elena Rossi").Locator("input[type=checkbox]"), pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator("#bulk-action-menu-button"), pauseAfter: 1200);
            var approve = scene.Page.Locator(".dropdown-menu.show .dropdown-item, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex("^\\s*Approve\\s*$") }).First;
            await scene.ClickAsync(approve, pauseAfter: 1500);
            var modal = scene.Page.Locator(".modal.show").First;
            await ShowAsync(scene, modal.Locator(".modal-body"), 1500);
            await scene.MoveToAsync(modal.Locator("button").Filter(new() { HasTextString = "Ok" }).First);
            await scene.PauseAsync(400);
            await scene.WaitForNavigationAsync(async () => await modal.Locator("button").Filter(new() { HasTextString = "Ok" }).First.ClickAsync());
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("dec-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Jamie Chen").Locator("a:has-text('View')").First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".ta-content").First.GetByText("Family trip").First, 2500);
            await ShowAsync(scene, Heading(scene, "Days"), 1500);
            await ShowAsync(scene, scene.Page.GetByText("available on the first day").First, 2500);
            await ShowAsync(scene, Heading(scene, "Shifts on these days"), 2000);
            await ShowAsync(scene, Heading(scene, "Others off then"), 2500);
        });

        await scene.StepAsync("dec-3", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("input[name='note']"), "Enjoy the break.");
            foreach (var name in new[] { "Approve", "Decline", "Withdraw" })
            {
                await ShowAsync(scene, ButtonNamed(scene, name), 900);
            }

            await scene.ClickAndWaitForNavigationAsync(ButtonNamed(scene, "Approve"));
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("dec-4", async () =>
        {
            await ShowAsync(scene, Heading(scene, "Plans changed?"), 1800);
            await ShowAsync(scene, ButtonNamed(scene, "Cancel the Time Off"), 3500);
        });
    }

    private static async Task ShiftsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("shift-1", async () =>
        {
            await GoToAsync(scene, "Teams", "Content");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Service Desk").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(800);
            var legend = scene.Page.Locator("legend", new() { HasTextString = "Shift Planning" }).First;
            await legend.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await ShowAsync(scene, Field(scene, "Team_TimeOffShiftHandling"), 3500);
            await scene.ClickAndWaitForNavigationAsync(ButtonNamed(scene, "Cancel"));
            await scene.PauseAsync(800);
            await GoToTimeOffAsync(scene, "Time-Off Requests");
            await ChooseFilterAsync(scene, "status", "Approved");
            await ShowAsync(scene, Row(scene, "Jamie Chen"), 2200);
            await ShowAsync(scene, Row(scene, "Sofia Reyes"), 2200);
        });

        await scene.StepAsync("shift-2", async () =>
        {
            await GoToAsync(scene, "Teams", "Content");
            await ActionsAsync(scene, "Service Desk", "Calendar");
            await scene.PauseAsync(1500);
            var next = scene.Page.Locator("button[aria-label='Next Week']").First;

            for (var i = 0; i < 4 && !await scene.Page.GetByText("14 Mon", new() { Exact = true }).IsVisibleAsync(); i++)
            {
                await scene.ClickAsync(next, pauseAfter: 1200);
            }

            await scene.PauseAsync(2500);
        });
    }

    private static async Task AllotmentsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("allot-1", async () =>
        {
            await GoToTimeOffAsync(scene, "Time-Off Allotments");
            await AddAsync(scene, "Add Allotment");
            await SetAsync(scene, scene.Page.Locator("#Name"), "Service Desk time off");
            await PickAsync(scene, scene.Page.Locator("#TeamId"), "Service Desk");
            await ShowAsync(scene, Field(scene, "TeamId"), 2000);
            await ShowAsync(scene, Field(scene, "TypeIds"), 2500);
            await ShowAsync(scene, Field(scene, "Enabled"), 1500);
        });

        await scene.StepAsync("allot-2", async () =>
        {
            for (var day = 0; day < 7; day++)
            {
                await SetAsync(scene, scene.Page.Locator("#Slots_" + day), day < 5 ? "1" : "0");
            }

            await ShowAsync(scene, Field(scene, "Dates"), 2500);
        });

        await scene.StepAsync("allot-3", async () =>
        {
            await ShowAsync(scene, Field(scene, "AutoApprove"), 2200);
            await ShowAsync(scene, Field(scene, "WhenFull"), 2500);
            await SaveAsync(scene);
            await ShowAsync(scene, Row(scene, "Service Desk time off"), 2500);
        });

        await scene.StepAsync("allot-4", async () =>
        {
            await GoToTimeOffAsync(scene, "Time-Off Requests");
            await AddAsync(scene, "Request Time Off");
            await PickAsync(scene, scene.Page.Locator("#WorkerId"), "Sofia Reyes");
            await PickAsync(scene, scene.Page.Locator("#TypeId"), "Vacation");
            await SetAsync(scene, scene.Page.Locator("#StartDate"), Thursday);
            await SetAsync(scene, scene.Page.Locator("#EndDate"), Thursday);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name='check']").First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.GetByText("Waitlisted").First, 2200);
            await ShowAsync(scene, scene.Page.GetByText("Full", new() { Exact = true }).First, 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex("^\\s*Submit\\s*$") }).First);
            await scene.PauseAsync(2500);
        });
    }

    private static async Task BlackoutAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("black-1", async () =>
        {
            await GoToTimeOffAsync(scene, "Blackout Dates");
            await AddAsync(scene, "Add Blackout Dates");
            await SetAsync(scene, scene.Page.Locator("#Name"), "Year-end rush");
            await SetAsync(scene, scene.Page.Locator("#StartDate"), "2026-12-21");
            await SetAsync(scene, scene.Page.Locator("#EndDate"), "2026-12-31");
            await ShowAsync(scene, Field(scene, "StartDate"), 1800);
        });

        await scene.StepAsync("black-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "TeamId"), 2200);
            await ShowAsync(scene, Field(scene, "TypeIds"), 2500);
            await SetAsync(scene, scene.Page.Locator("#Message"), "No time off during the year-end rush.");
            await SaveAsync(scene);
            await ShowAsync(scene, Row(scene, "Year-end rush"), 2500);
        });

        await scene.StepAsync("black-3", async () =>
        {
            await ShowDeleteAsync(scene, "Year-end rush");
            await GoToTimeOffAsync(scene, "Time-Off Allotments");
            await ShowDeleteAsync(scene, "Service Desk time off");
        });
    }

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await GoToAsync(scene, "Roles", "Access Control");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Team manager").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(1500);
            foreach (var name in new[] { "Approve time off", "Adjust time-off balances", "Manage time-off policies" })
            {
                await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = name }).First, 2500);
            }
        });
    }
}

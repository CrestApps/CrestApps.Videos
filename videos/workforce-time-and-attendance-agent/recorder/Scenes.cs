using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Time and Attendance Agent" video, all as admin. 03-agent runs on the seeded site; 04 to 06 run in
/// order on one copy of the site with the agent ticked (live answers from the model); 07-permissions unticks the
/// permission off camera and ticks it on camera.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agent", AgentAsync),
        ("04-timesheets", TimesheetsAsync),
        ("05-punches", PunchesAsync),
        ("06-attendance", AttendanceAsync),
        ("07-permissions", PermissionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator ToolRow(Scene scene, string title) => scene.Page.Locator("div.tool-item").Filter(new() { HasTextString = title }).First;

    // Picks an option of a filter drop-down (a bootstrap-select) of a list page; the page posts back.
    private static async Task PickFilterAsync(Scene scene, string name, string text)
    {
        var button = scene.Page.Locator($"select[name='{name}'] ~ button").First;
        await scene.ClickAsync(button, pauseAfter: 600);
        var option = scene.Page.Locator($"select[name='{name}'] ~ .dropdown-menu a").Filter(new() { HasTextRegex = Exact(text) }).First;
        await scene.ClickAndWaitForNavigationAsync(option);
        await scene.PauseAsync(1000);
    }

    // Opens the list page behind the panel off camera, with the chat ready.
    private static async Task OpenListWithChatAsync(Scene scene, string item, string[] menus, bool newChat)
    {
        await GoToCutAsync(scene, item, menus);
        await scene.PauseAsync(1000);
        await BlurToolResultsAsync(scene);
        await OpenWidgetAsync(scene, newChat);
    }

    // ---- 03-agent --------------------------------------------------------------------------------------------------

    private static async Task AgentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ag-1", async () =>
        {
            await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "Workforce assistant").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(500);
            await TabAsync(scene, "Capabilities");
            await scene.PauseAsync(800);
            var search = scene.Page.Locator("input[placeholder^='Search agents']").First;
            await search.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "attendance", 90);
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 3600, AgentBox(scene, "Time and Attendance Agent"));
        });

        await scene.StepAsync("ag-2", async () =>
        {
            await ShowManyAsync(scene, 8500, AgentBox(scene, "Time and Attendance Agent"));
        });

        await scene.StepAsync("ag-3", async () =>
        {
            // The tools of the Workforce group, one by one.
            var tools = scene.Page.Locator("input[placeholder^='Search tools']").First;
            await tools.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(tools, pauseAfter: 300);
            await scene.TypeAsync(tools, "timesheet", 80);
            await scene.PauseAsync(900);
            await scene.Page.GetByRole(AriaRole.Heading, new() { Name = "Workforce", Exact = true }).First.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 900, ToolRow(scene, "List timesheets"));
            await ShowManyAsync(scene, 900, ToolRow(scene, "Get timesheet"));
            await ShowManyAsync(scene, 900, ToolRow(scene, "Decide timesheet"));
            await ShowManyAsync(scene, 900, ToolRow(scene, "Save timesheet punch"));
            await tools.FillAsync("");
            await scene.Page.EvaluateAsync("() => document.querySelector(\"input[placeholder^='Search tools']\").dispatchEvent(new Event('input', { bubbles: true }))");
            await scene.PauseAsync(400);

            // Back up: tick the agent (its search is cleared, so every agent is listed).
            var agentSearch = scene.Page.Locator("input[placeholder^='Search agents']").First;
            await agentSearch.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await agentSearch.FillAsync("");
            await scene.Page.EvaluateAsync("() => document.querySelector(\"input[placeholder^='Search agents']\").dispatchEvent(new Event('input', { bubbles: true }))");
            await AgentBox(scene, "Time and Attendance Agent").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await scene.ClickAsync(AgentBox(scene, "Time and Attendance Agent").Locator("input[type=checkbox]").First, pauseAfter: 900);
            var note = scene.Page.GetByText("hidden because").First;
            await note.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 3000, note);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Save") }).Last);
            await scene.PauseAsync(1500);
        });
    }

    // ---- 04-timesheets ---------------------------------------------------------------------------------------------

    private static async Task TimesheetsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ts-1", async () =>
        {
            await OpenListWithChatAsync(scene, "Timesheets", ["Workforce", "Time Management"], newChat: true);
            await AskAndWaitAsync(scene, "ts-1", "Which timesheets of this pay period are still open?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("ts-2", async () =>
        {
            await AskAndWaitAsync(scene, "ts-2", "Show me Jamie Chen's timesheet.");
            await scene.PauseAsync(2400);
        });

        await scene.StepAsync("ts-3", async () =>
        {
            await AskAndWaitAsync(scene, "ts-3", "Approve Priya Patel's timesheet. Send Sofia Garcia's back: she needs to explain why she left at 1 pm on Wednesday.");
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 3200, ListRow(scene, "Priya Patel"), ListRow(scene, "Sofia Garcia"));
        });

        await scene.StepAsync("ts-4", async () =>
        {
            await AskAndWaitAsync(scene, "ts-4", "The Warehouse team has no timesheets for this pay period yet. Prepare them.");
            await CloseWidgetAsync(scene);
            await PickFilterAsync(scene, "teamId", "Warehouse");
            await ShowManyAsync(scene, 3400, ListRow(scene, "Lena Novak"), ListRow(scene, "Ravi Shah"));
        });
    }

    // ---- 05-punches ------------------------------------------------------------------------------------------------

    private static async Task PunchesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("fix-1", async () =>
        {
            await GoToCutAsync(scene, "Timesheets", "Workforce", "Time Management");
            await scene.PauseAsync(800);
            await ClickCutAsync(scene, ListRow(scene, "Daniel Kim").Locator("a").Filter(new() { HasTextRegex = Exact("Open") }).First);
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskUntilApprovalAsync(scene, "fix-1", "Daniel Kim forgot to clock out on Tuesday. Add a clock-out at 17:00, reason: left without clocking out.");
        });

        await scene.StepAsync("fix-2", async () =>
        {
            await ApproveAndWaitAsync(scene, "fix-1");
            await scene.PauseAsync(1200);
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            var tuesday = scene.Page.Locator("tr").Filter(new() { HasTextString = "Tue 15 Dec" }).First;
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 3600, tuesday);
        });

        await scene.StepAsync("fix-3", async () =>
        {
            await AskAndWaitAsync(scene, "fix-3a", "Add the punch Jamie Chen asked for.");
            await AskAndWaitAsync(scene, "fix-3b", "Add 8 Holiday hours to Daniel Kim's timesheet for Friday, note: floating holiday.");
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(500);
            var friday = scene.Page.Locator("tr").Filter(new() { HasTextString = "Fri 18 Dec" }).First;
            await ShowManyAsync(scene, 3600, friday);
        });

        await scene.StepAsync("fix-4", async () =>
        {
            await CloseWidgetAsync(scene);
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(900);
            await ShowManyAsync(scene, 3200, scene.Page.Locator("tr").Filter(new() { HasTextString = "Tue 15 Dec" }).First, scene.Page.Locator("tr").Filter(new() { HasTextString = "Mon 14 Dec" }).First);
            await ShowManyAsync(scene, 3600, scene.Page.Locator("tr").Filter(new() { HasTextString = "Fri 18 Dec" }).First);
            await scene.PauseAsync(1500);
        });
    }

    // ---- 06-attendance ---------------------------------------------------------------------------------------------

    private static async Task AttendanceAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("att-1", async () =>
        {
            await OpenListWithChatAsync(scene, "Attendance", ["Workforce", "Time Management"], newChat: true);
            await AskAndWaitAsync(scene, "att-1", "Which attendance exceptions are open this week?");
            await scene.PauseAsync(2400);
        });

        await scene.StepAsync("att-2", async () =>
        {
            await AskAndWaitAsync(scene, "att-2", "Excuse Jamie Chen's late start on Tuesday, note: the bus broke down. Confirm Daniel Kim's late start.");
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await CloseWidgetAsync(scene);
            await PickFilterAsync(scene, "status", "All");
            await ShowManyAsync(scene, 3400, ListRow(scene, "Jamie Chen"), ListRow(scene, "Daniel Kim"));
        });

        await scene.StepAsync("att-3", async () =>
        {
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "att-3", "What is Daniel Kim's time clock setup?");
            await scene.PauseAsync(2800);
        });
    }

    // ---- 07-permissions --------------------------------------------------------------------------------------------

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);

        // Off camera: the role does not have the agent yet.
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + "/Admin/Roles/Index");
            await ListRow(scene, "Team manager").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await SearchPermissionsAsync(scene, "Access AI agent");
            var box = PermissionRow(scene, "Access AI agent - Time and Attendance Agent").Locator("input[type=checkbox]").First;

            if (await box.IsCheckedAsync())
            {
                await box.UncheckAsync();
                await scene.Page.Locator("button[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Save") }).Last.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }

            await scene.Page.GotoAsync(BaseUrl + "/Admin");
        });

        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "Team manager").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "Access AI agent");
            var row = PermissionRow(scene, "Access AI agent - Time and Attendance Agent");
            await ShowManyAsync(scene, 2600, row);
            await scene.ClickAsync(row.Locator("input[type=checkbox]").First, pauseAfter: 2000);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await SearchPermissionsAsync(scene, "timesheets");
            await ShowManyAsync(scene, 4000, PermissionRow(scene, "Approve timesheets"));
            await SearchPermissionsAsync(scene, "punches");
            await ShowManyAsync(scene, 4000, PermissionRow(scene, "Edit punches"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Save") }).Last);
            await scene.PauseAsync(1500);
        });
    }
}

using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "My Work Agent" video. 03-agent runs on the seeded site (admin); 04 to 06 run in order on one copy
/// of the site with the agent ticked (jamie.chen, live answers from the model); 07-permissions untick the permission
/// off camera and tick it on camera.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agent", AgentAsync),
        ("04-ask", AskClipAsync),
        ("05-open", OpenClipAsync),
        ("06-clock", ClockAsync),
        ("07-permissions", PermissionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator Card(Scene scene, string text) => scene.Page.Locator("div.card").Filter(new() { HasTextString = text }).First;

    // Asks, and when the assistant asks in words to confirm first, answers Yes.
    private static async Task AskConfirmAsync(Scene scene, string step, string text)
    {
        await AskAndWaitAsync(scene, step, text);
        var all = await Widget(scene).InnerTextAsync();
        var reply = all[(all.LastIndexOf("ASSISTANT", StringComparison.OrdinalIgnoreCase) + 1)..];

        if (reply.Contains("confirm", StringComparison.OrdinalIgnoreCase) || reply.Contains("would you like", StringComparison.OrdinalIgnoreCase) || reply.Contains("shall I", StringComparison.OrdinalIgnoreCase) || reply.Contains("do you want", StringComparison.OrdinalIgnoreCase))
        {
            await scene.PauseAsync(1200);
            await AskAndWaitAsync(scene, step + "b", "Yes.");
        }
    }

    // ---- 03-agent (admin) -----------------------------------------------------------------------------------------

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
            await ClickCutAsync(scene, ListRow(scene, "Staff assistant").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(500);
            await TabAsync(scene, "Capabilities");
            await scene.PauseAsync(800);
            await AgentBox(scene, "Workforce Requests Agent").ScrollIntoViewIfNeededAsync();
            await ScrollByAsync(scene, 220);
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 4400, AgentBox(scene, "Time and Attendance Agent"), AgentBox(scene, "Workforce Requests Agent"), AgentBox(scene, "Workforce Scheduling Agent"));
            await ShowManyAsync(scene, 2600, AgentBox(scene, "My Work Agent"));
        });

        await scene.StepAsync("ag-2", async () =>
        {
            await AgentBox(scene, "My Work Agent").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 6500, AgentBox(scene, "My Work Agent"));
        });

        await scene.StepAsync("ag-3", async () =>
        {
            var box = AgentBox(scene, "My Work Agent").Locator("input[type=checkbox]").First;
            await scene.ClickAsync(box, pauseAfter: 1000);
            var note = scene.Page.GetByText("hidden because").First;
            await note.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 3400, note);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Save") }).Last);
            await scene.PauseAsync(1500);
        });
    }

    // ---- 04-ask (jamie.chen) --------------------------------------------------------------------------------------

    private static async Task AskClipAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "jamie.chen");
        await scene.OpenAsync("/Admin/my-work");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ask-1", async () =>
        {
            await GoToCutAsync(scene, "Schedule", "My Work");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "ask-1", "When do I work this week?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("ask-2", async () =>
        {
            await AskAndWaitAsync(scene, "ask-2", "How much vacation do I have left?");
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("ask-3", async () =>
        {
            await AskConfirmAsync(scene, "ask-3", "Please book next Friday off as vacation.");
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("ask-4", async () =>
        {
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Time Off", "My Work");
            await scene.PauseAsync(800);
            var heading = scene.Page.GetByText("My Requests", new() { Exact = true }).First;
            await heading.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            var row = scene.Page.Locator("li, tr, .list-group-item, div.card").Filter(new() { HasTextString = "Withdraw" }).Filter(new() { HasTextString = "Pending" }).Last;
            await ShowManyAsync(scene, 4200, row);
        });
    }

    // ---- 05-open (jamie.chen) -------------------------------------------------------------------------------------

    private static async Task OpenClipAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "jamie.chen");
        await scene.OpenAsync("/Admin/my-work");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("open-1", async () =>
        {
            await GoToCutAsync(scene, "Shifts", "My Work");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "open-1", "Are there any open shifts I can pick up?");
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("open-2", async () =>
        {
            await AskAndWaitAsync(scene, "open-2", "Claim the one on Saturday.");
            await scene.PauseAsync(1200);
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            var claimed = scene.Page.GetByText("You claimed it").First;
            await claimed.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 4200, claimed);
        });
    }

    // ---- 06-clock (jamie.chen) ------------------------------------------------------------------------------------

    private static async Task ClockAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "jamie.chen");
        await scene.OpenAsync("/Admin/my-work");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("clk-1", async () =>
        {
            await ShowManyAsync(scene, 2200, Card(scene, "Time clock"));
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "clk-1", "Am I clocked in?");
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("clk-2", async () =>
        {
            await AskAndWaitAsync(scene, "clk-2", "Clock me in.");
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 3200, Card(scene, "Time clock"));
        });

        await scene.StepAsync("clk-3", async () =>
        {
            await AskAndWaitAsync(scene, "clk-3a", "Start my meal.");
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await ShowManyAsync(scene, 2200, Card(scene, "Time clock"));
            await AskAndWaitAsync(scene, "clk-3b", "End my meal and clock me out.");
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await ShowManyAsync(scene, 3000, Card(scene, "Time clock"));
        });
    }

    // ---- 07-permissions (admin) -----------------------------------------------------------------------------------

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);

        // Off camera: the role does not have the agent yet.
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + "/Admin/Roles/Index");
            await ListRow(scene, "Staff").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await SearchPermissionsAsync(scene, "Access AI agent");
            await PermissionRow(scene, "Access AI agent - My Work Agent").Locator("input[type=checkbox]").First.UncheckAsync();
            await scene.Page.Locator("button[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Save") }).Last.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.Page.GotoAsync(BaseUrl + "/Admin");
        });

        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "Staff").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "Access AI agent");
            var row = PermissionRow(scene, "Access AI agent - My Work Agent");
            await ShowManyAsync(scene, 2400, row);
            await scene.ClickAsync(row.Locator("input[type=checkbox]").First, pauseAfter: 1800);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await SearchPermissionsAsync(scene, "my work");
            await ShowManyAsync(scene, 3000, PermissionRow(scene, "Use the My Work portal"));
            await SearchPermissionsAsync(scene, "time off");
            await ShowManyAsync(scene, 2600, PermissionRow(scene, "Request time off"));
            await SearchPermissionsAsync(scene, "clock");
            await ShowManyAsync(scene, 2600, PermissionRow(scene, "Clock in and out"));
            await SearchPermissionsAsync(scene, "own time");
            await ShowManyAsync(scene, 3400, PermissionRow(scene, "Track one's own time"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Save") }).Last);
            await scene.PauseAsync(1500);
        });
    }
}

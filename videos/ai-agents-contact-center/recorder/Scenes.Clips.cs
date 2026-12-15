using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task EditProfileAsync(Scene scene, string name)
    {
        await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
        await scene.PauseAsync(300);
        await ClickCutAsync(scene, ListRow(scene, name).Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
        await scene.PauseAsync(400);
        await TabAsync(scene, "Capabilities");
        await scene.PauseAsync(300);
    }

    private static async Task TickAgentAsync(Scene scene, string agent)
    {
        await AgentBox(scene, agent).ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(AgentBox(scene, agent).Locator("input[type=checkbox]"), pauseAfter: 600);
    }

    // ---- 03-agents --------------------------------------------------------------------------------------------

    private static async Task AgentsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ag-1", async () =>
        {
            await EditProfileAsync(scene, "Contoso contact center assistant");
            await AgentBox(scene, "Contact Center Setup Agent").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2200, AgentBox(scene, "Contact Center Setup Agent"), AgentBox(scene, "Contact Center Supervisor Agent"), AgentBox(scene, "Contact Center Workspace Agent"));
            await TickAgentAsync(scene, "Contact Center Setup Agent");
            await TickAgentAsync(scene, "Contact Center Supervisor Agent");
            await TickAgentAsync(scene, "Contact Center Workspace Agent");
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("ag-2", async () =>
        {
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "Supervisor").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "Access AI agent - Contact");
            await ShowManyAsync(scene, 2600, PermissionRow(scene, "Access AI agent - Contact Center Supervisor Agent"), PermissionRow(scene, "Access AI agent - Contact Center Setup Agent"));
        });
    }

    // ---- 04-setup ---------------------------------------------------------------------------------------------

    private static async Task SetupAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await GoToCutAsync(scene, "Queues", "Interaction Center", "Management");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "set-1", "Create a queue called Billing.");
            await ExpandFirstCardAsync(scene);
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ShowManyAsync(scene, 2600, ListRow(scene, "Billing"));
        });

        await scene.StepAsync("set-2", async () =>
        {
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "set-2", "Is the business hours calendar Support hours open right now?");
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("set-3", async () =>
        {
            await AskAndWaitAsync(scene, "set-3", "Which queues may the agent priya.patel work? Add the Billing queue to them.");
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Agent Entitlements", "Interaction Center", "Management");
            await ShowManyAsync(scene, 2800, ListRow(scene, "priya.patel"));
        });

        await scene.StepAsync("set-4", async () =>
        {
            await ShowManyAsync(
                scene,
                1600,
                scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = Exact("Inbound Entry Points") }).First,
                scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = Exact("Voice Media") }).First,
                scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = Exact("Interval Statistics") }).First);
        });
    }

    // ---- 05-supervisor ----------------------------------------------------------------------------------------

    private static async Task SupervisorAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sup-1", async () =>
        {
            await GoToCutAsync(scene, "Live Dashboard", "Interaction Center");
            await scene.PauseAsync(1200);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "sup-1", "How is the contact center doing right now?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("sup-2", async () =>
        {
            await AskAndWaitAsync(scene, "sup-2", "What state is each agent in?");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("sup-3", async () =>
        {
            await AskAndWaitAsync(scene, "sup-3", "Are there callback requests or shared voicemails waiting?");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("sup-4", async () =>
        {
            await CloseWidgetAsync(scene);
            await scene.PauseAsync(3500);
        });
    }

    // ---- 06-workspace -----------------------------------------------------------------------------------------

    private static async Task WorkspaceAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("wsp-1", async () =>
        {
            await GoToCutAsync(scene, "My Workspace", "Interaction Center");
            await scene.PauseAsync(1200);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "wsp-1", "What is my agent state?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("wsp-2", async () =>
        {
            await AskAndWaitAsync(scene, "wsp-2", "Sign me in to the Support queue and set me to Available.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await scene.PauseAsync(3000);
        });
    }
}

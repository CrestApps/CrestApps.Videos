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
            await EditProfileAsync(scene, "Contoso CRM assistant");
            await AgentBox(scene, "CRM Agent").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2200, AgentBox(scene, "CRM Agent"), AgentBox(scene, "Customer Service Agent"), AgentBox(scene, "Omnichannel Setup Agent"));
            await TickAgentAsync(scene, "CRM Agent");
            await TickAgentAsync(scene, "Customer Service Agent");
            await TickAgentAsync(scene, "Omnichannel Setup Agent");
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("ag-2", async () =>
        {
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "Sales agent").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "Access AI agent");
            await ShowManyAsync(scene, 2600, PermissionRow(scene, "Access AI agent - CRM Agent"), PermissionRow(scene, "Access AI agent - Omnichannel Setup Agent"));
        });
    }

    // ---- 04-crm -----------------------------------------------------------------------------------------------

    private static async Task CrmAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("crm-1", async () =>
        {
            await GoToCutAsync(scene, "Activities", "Interaction Center");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "crm-1", "Which activities are due today, Monday 14 December 2026?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("crm-2", async () =>
        {
            await AskAndWaitAsync(scene, "crm-2", "The call to Jamie Chen is done. Complete that activity with the disposition Reached and the note: renewed for one year.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await scene.PauseAsync(2800);
        });

        await scene.StepAsync("crm-3", async () =>
        {
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "crm-3", "Convert the lead Marcus Hill into a contact.");
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Contacts", "Interaction Center");
            await ShowManyAsync(scene, 2600, ListRow(scene, "Marcus Hill"));
        });

        await scene.StepAsync("crm-4", async () =>
        {
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "crm-4", "Priya Patel asked not to be called anymore. Record her opt-out from calls, then check whether we may still call her.");
            await scene.PauseAsync(2200);
        });
    }

    // ---- 05-setup ---------------------------------------------------------------------------------------------

    private static async Task SetupAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await GoToCutAsync(scene, "Dispositions", "Interaction Center", "Management");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "set-1", "Which campaigns and which dispositions do we have?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("set-2", async () =>
        {
            await AskAndWaitAsync(scene, "set-2", "Add a disposition called Wrong Number.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ShowManyAsync(scene, 2600, ListRow(scene, "Wrong Number"));
        });

        await scene.StepAsync("set-3", async () =>
        {
            await GoToCutAsync(scene, "Subject Flows", "Interaction Center", "Management");
            await scene.PauseAsync(2200);
            await GoToCutAsync(scene, "Cadences", "Interaction Center", "Management");
            await scene.PauseAsync(2200);
        });
    }

    // ---- 06-service -------------------------------------------------------------------------------------------

    private static async Task ServiceAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("svc-1", async () =>
        {
            await GoToCutAsync(scene, "Tickets", "Service Desk");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "svc-1", "Show me the tickets on the Support desk.");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("svc-2", async () =>
        {
            await AskAndWaitAsync(scene, "svc-2", "Create a ticket on the Support desk for Jamie Chen, jamie.chen@example.com: the invoice shows the wrong address. Priority High.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ShowManyAsync(scene, 2600, scene.Page.GetByText("Jamie Chen").First);
        });

        await scene.StepAsync("svc-3", async () =>
        {
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "svc-3", "How much time is left on the service level of each of those tickets?");
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("svc-4", async () =>
        {
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Inbox", "Messaging");
            await scene.PauseAsync(1000);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "svc-4", "Which conversations are open in the inbox?");
            await scene.PauseAsync(2200);
        });
    }
}

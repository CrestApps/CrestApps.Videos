using System.Text.RegularExpressions;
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

    // ---- 03-agents --------------------------------------------------------------------------------------------

    private static async Task AgentsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ag-1", async () =>
        {
            await EditProfileAsync(scene, "Contoso back office assistant");

            foreach (var agent in new[] { "Customer Agent", "Account Agent", "Invoicing Agent", "Transactions Agent", "Subscriptions Agent" })
            {
                await AgentBox(scene, agent).ScrollIntoViewIfNeededAsync();
                await scene.ClickAsync(AgentBox(scene, agent).Locator("input[type=checkbox]"), pauseAfter: 600);
            }
        });

        await scene.StepAsync("ag-2", async () =>
        {
            await AgentBox(scene, "Invoicing Agent").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2400, AgentBox(scene, "Invoicing Agent"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1000);
        });
    }

    // ---- 04-customers -----------------------------------------------------------------------------------------

    private static async Task CustomersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cus-1", async () =>
        {
            await GoToCutAsync(scene, "Customers", "Commerce");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "cus-1", "Show me the customer Jamie Chen.");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("cus-2", async () =>
        {
            await AskAndWaitAsync(scene, "cus-2", "Add a shipping address for Jamie Chen: 25 Lake Road, Springfield, IL 62704, United States.");
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Customers", "Commerce");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "jamie.chen@example.com").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(800);
            var address = scene.Page.GetByText("25 Lake Road").First;
            await address.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2600, address);
        });

        await scene.StepAsync("cus-3", async () =>
        {
            await ScrollByAsync(scene, -2000);
            await scene.PauseAsync(2500);
        });
    }

    // ---- 05-accounts ------------------------------------------------------------------------------------------

    private static async Task AccountsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("acc-1", async () =>
        {
            await GoToCutAsync(scene, "Accounts", "Accounts");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "acc-1", "Tell me about the account Fabrikam Supply: members, locations and buying terms.");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("acc-2", async () =>
        {
            await AskUntilApprovalAsync(scene, "acc-2", "Add the user priya.patel as a member of Fabrikam Supply. Keep the members it already has.");
            await ApproveAndWaitAsync(scene, "acc-2");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ClickCutAsync(scene, ListRow(scene, "Fabrikam Supply").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(800);
            await TabAsync(scene, "Members");
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 2800, scene.Page.Locator("#AccountMembersPart_Members_0__User"), scene.Page.Locator("#AccountMembersPart_Members_1__User"));
        });

        await scene.StepAsync("acc-3", async () =>
        {
            await TabAsync(scene, "Locations");
            await scene.PauseAsync(1800);
            await TabAsync(scene, "Business");
            await scene.PauseAsync(2400);
        });
    }

    // ---- 06-invoices ------------------------------------------------------------------------------------------

    private static async Task InvoicesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("inv-1", async () =>
        {
            await GoToCutAsync(scene, "Invoices", "Commerce");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "inv-1", "How much do customers owe on open invoices, and which invoices are overdue?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("inv-2", async () =>
        {
            await AskAndWaitAsync(scene, "inv-2", "Draft an invoice for Fabrikam Supply: 10 hours of consulting at 90.00 USD per hour. Do not issue it.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ShowManyAsync(scene, 2600, ListRow(scene, "Draft invoice"));
        });

        await scene.StepAsync("inv-3", async () =>
        {
            await ClickCutAsync(scene, ListRow(scene, "Draft invoice").Locator("a").Filter(new() { HasTextRegex = Exact("View") }).First);
            await scene.PauseAsync(3500);
        });
    }

    // ---- 07-balances ------------------------------------------------------------------------------------------

    private static async Task BalancesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("trn-1", async () =>
        {
            await GoToCutAsync(scene, "Transactions", "Commerce");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "trn-1", "What do customers still owe us on transactions?");
            await AskAndWaitAsync(scene, "trn-1b", "Add this internal note to the transaction of order 261214-4P8TFK: promised to pay on Friday.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ClickCutAsync(scene, ListRow(scene, "261214-4P8TFK").Locator("a").Filter(new() { HasTextRegex = Exact("Manage") }).First);
            await scene.PauseAsync(800);
            var note = scene.Page.GetByText("promised to pay on Friday").First;
            await note.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2600, note);
        });

        await scene.StepAsync("trn-2", async () =>
        {
            await ScrollByAsync(scene, 500);
            await scene.PauseAsync(1500);
            await ScrollByAsync(scene, 500);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("sub-1", async () =>
        {
            await GoToCutAsync(scene, "Agreements", "Subscriptions");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "sub-1", "Which subscriptions are active?");
            await scene.PauseAsync(1500);
        });
    }

    // ---- 08-permissions ---------------------------------------------------------------------------------------

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "Bookkeeper").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "Access AI agent");
            await ShowManyAsync(scene, 2400, PermissionRow(scene, "Access AI agent - Invoicing Agent"), PermissionRow(scene, "Access AI agent - Transactions Agent"));
            await scene.ClickAsync(PermissionRow(scene, "Access AI agent - Invoicing Agent").Locator("input[type=checkbox]:not([disabled])"), pauseAfter: 800);
            await scene.ClickAsync(PermissionRow(scene, "Access AI agent - Transactions Agent").Locator("input[type=checkbox]:not([disabled])"), pauseAfter: 1000);
            await SearchPermissionsAsync(scene, "invoice");
            await ShowManyAsync(scene, 2800, PermissionRow(scene, "View invoices"), PermissionRow(scene, "Create invoices and change drafts"));
        });
    }
}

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

    private static ILocator JamieOrder(Scene scene) => ListRow(scene, "$128");

    // ---- 03-agents --------------------------------------------------------------------------------------------

    private static async Task AgentsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ag-1", async () =>
        {
            await EditProfileAsync(scene, "Contoso store assistant");
            await AgentBox(scene, "Fulfillment Agent").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(400);

            foreach (var agent in new[] { "Fulfillment Agent", "Orders Agent", "Payments Agent" })
            {
                await AgentBox(scene, agent).ScrollIntoViewIfNeededAsync();
                await scene.ClickAsync(AgentBox(scene, agent).Locator("input[type=checkbox]"), pauseAfter: 600);
            }

            await AgentBox(scene, "Bookings Agent").ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(AgentBox(scene, "Bookings Agent").Locator("input[type=checkbox]"), pauseAfter: 600);
        });

        await scene.StepAsync("ag-2", async () =>
        {
            await AgentBox(scene, "Orders Agent").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2400, AgentBox(scene, "Orders Agent"), AgentBox(scene, "Payments Agent"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1000);
        });
    }

    // ---- 04-orders --------------------------------------------------------------------------------------------

    private static async Task OrdersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ord-1", async () =>
        {
            await GoToCutAsync(scene, "Orders", "Commerce");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "ord-1", "Which orders are paid but not shipped yet?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("ord-2", async () =>
        {
            await AskAndWaitAsync(scene, "ord-2", "Why hasn't the order of jamie.chen@example.com shipped?");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("ord-3", async () =>
        {
            await AskAndWaitAsync(scene, "ord-3", "Create a draft order for Priya Patel, priya.patel@example.com: 2 Steel Water Bottle.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ShowManyAsync(scene, 2600, ListRow(scene, "Priya Patel"));
        });
    }

    // ---- 05-fulfillment ---------------------------------------------------------------------------------------

    private static async Task FulfillmentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ful-1", async () =>
        {
            await GoToCutAsync(scene, "Orders", "Commerce");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "ful-1", "What does the order of jamie.chen@example.com still have to ship?");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("ful-2", async () =>
        {
            await AskUntilApprovalAsync(scene, "ful-2", "Ship everything on that order in one shipment with the carrier Contoso Freight, tracking number CF123456.");
            await ApproveAndWaitAsync(scene, "ful-2");
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Orders", "Commerce");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, JamieOrder(scene).Locator("a").Filter(new() { HasTextRegex = Exact("View") }).First);
            await scene.PauseAsync(1200);
            await scene.Page.GetByText("CF123456").First.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2600, scene.Page.GetByText("CF123456").First);
        });

        await scene.StepAsync("ful-3", async () =>
        {
            await scene.PauseAsync(3500);
        });
    }

    // ---- 06-payments ------------------------------------------------------------------------------------------

    private static async Task PaymentsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pay-1", async () =>
        {
            await GoToCutAsync(scene, "Orders", "Commerce");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "pay-1", "Preview a full refund of the order of marcus.hill@example.com. Do not refund anything.");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("pay-2", async () =>
        {
            await AskUntilApprovalAsync(scene, "pay-2", "Issue a 50 USD gift card for Jamie Chen, jamie.chen@example.com. Do not email it.");
            await ApproveAndWaitAsync(scene, "pay-2");
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Gift Cards", "Commerce");
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("pay-3", async () =>
        {
            await ClickCutAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);

            // The gift card's full code is kept unreadable.
            await scene.Page.AddStyleTagAsync(new() { Content = ".code-masked { filter: blur(7px); }" });
            await scene.Page.EvaluateAsync("() => setInterval(() => document.querySelectorAll('body *').forEach(e => { if (e.children.length === 0 && /^[A-Z0-9]{4}(-[A-Z0-9]{4}){3}$/.test(e.textContent.trim())) { e.classList.add('code-masked'); } }), 100)");
            await scene.PauseAsync(3500);
        });
    }

    // ---- 07-bookings ------------------------------------------------------------------------------------------

    private static async Task BookingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("book-1", async () =>
        {
            await GoToCutAsync(scene, "Bookings", "Commerce");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "book-1", "Which bookings are coming up?");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("book-2", async () =>
        {
            await AskAndWaitAsync(scene, "book-2", "Which dates does the Alpine Lakes Tour have, and how many places are left on each?");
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
            await ClickCutAsync(scene, ListRow(scene, "Store clerk").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "Access AI agent");
            await ShowManyAsync(scene, 2400, PermissionRow(scene, "Access AI agent - Orders Agent"), PermissionRow(scene, "Access AI agent - Payments Agent"), PermissionRow(scene, "Access AI agent - Fulfillment Agent"), PermissionRow(scene, "Access AI agent - Bookings Agent"));
            await scene.ClickAsync(PermissionRow(scene, "Access AI agent - Orders Agent").Locator("input[type=checkbox]:not([disabled])"), pauseAfter: 1000);
            await SearchPermissionsAsync(scene, "refund");
            await scene.PauseAsync(2000);
        });
    }
}

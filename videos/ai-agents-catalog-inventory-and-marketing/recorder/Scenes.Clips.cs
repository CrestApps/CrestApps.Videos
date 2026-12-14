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
            await EditProfileAsync(scene, "Contoso store assistant");
            await AgentBox(scene, "Catalog Agent").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 2200, AgentBox(scene, "Catalog Agent"), AgentBox(scene, "Inventory Agent"), AgentBox(scene, "Marketing Agent"));
        });

        await scene.StepAsync("ag-2", async () =>
        {
            foreach (var agent in new[] { "Catalog Agent", "Inventory Agent", "Marketing Agent" })
            {
                await scene.ClickAsync(AgentBox(scene, agent).Locator("input[type=checkbox]"), pauseAfter: 500);
            }

            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1000);
        });
    }

    // ---- 04-catalog -------------------------------------------------------------------------------------------

    private static async Task CatalogAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cat-1", async () =>
        {
            await GoToCutAsync(scene, "Products", "Commerce");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "cat-1", "List our products with their prices.");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("cat-2", async () =>
        {
            await AskAndWaitAsync(scene, "cat-2", "Put Trail Runner Shoe on sale for 59.00 from now until 31 December 2026, and publish it.");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("cat-3", async () =>
        {
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Products", "Commerce");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Trail Runner Shoe" }).First);
            await scene.PauseAsync(800);
            var sale = scene.Page.Locator("#ProductPart_SalePrice");
            await sale.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2600, Field(scene, "ProductPart_SalePrice"), Field(scene, "ProductPart_SaleEnds"));
        });
    }

    // ---- 05-stock ---------------------------------------------------------------------------------------------

    private static async Task StockAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("inv-1", async () =>
        {
            await GoToCutAsync(scene, "Inventory", "Commerce");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "inv-1", "How many Steel Water Bottle do we have in stock?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("inv-2", async () =>
        {
            await AskAndWaitAsync(scene, "inv-2", "40 Steel Water Bottle arrived today. Receive them into stock, reason: delivery from the supplier.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ShowManyAsync(scene, 2600, scene.Page.GetByText("Steel Water Bottle").First);
        });

        await scene.StepAsync("inv-3", async () =>
        {
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "inv-3", "Which purchase orders are open?");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("inv-4", async () =>
        {
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Purchase Orders", "Commerce");
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 2800, scene.Page.GetByText("Northwind Supply").First);
        });
    }

    // ---- 06-coupon --------------------------------------------------------------------------------------------

    private static async Task CouponAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("mkt-1", async () =>
        {
            await GoToCutAsync(scene, "Coupons", "Commerce");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskUntilApprovalAsync(scene, "mkt-1", "Create a coupon with the code SPRING10: 10 percent off the whole order, valid until 30 June 2027.");
        });

        await scene.StepAsync("mkt-2", async () =>
        {
            await ApproveAndWaitAsync(scene, "mkt-2");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ShowManyAsync(scene, 2400, scene.Page.GetByText("SPRING10").First);
        });

        await scene.StepAsync("mkt-3", async () =>
        {
            await ClickCutAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            await scene.PauseAsync(800);
            await ScrollByAsync(scene, 600, 8);
            await scene.PauseAsync(1200);
        });
    }

    // ---- 07-shop ----------------------------------------------------------------------------------------------

    private static async Task ShopAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("shop-1", async () =>
        {
            await EditProfileAsync(scene, "Contoso website assistant");
            await AgentBox(scene, "Shop Agent").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(400);
            await ShowManyAsync(scene, 2600, AgentBox(scene, "Shop Agent"));
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "Anonymous").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "Access AI agent");
            await scene.ClickAsync(PermissionRow(scene, "Access AI agent - Shop Agent").Locator("input[type=checkbox]:not([disabled])"), pauseAfter: 1200);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("shop-2", async () =>
        {
            await GoToCutAsync(scene, "Contoso website assistant", "Artificial Intelligence");
            await scene.PauseAsync(1200);
            await AskFullPageAsync(scene, "shop-2", "Hi! I need a water bottle under 25 dollars. Do you have one in stock? If so, give me a link to buy one.");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("shop-3", async () =>
        {
            await scene.PauseAsync(2500);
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
            await ShowManyAsync(scene, 2200, PermissionRow(scene, "Access AI agent - Catalog Agent"), PermissionRow(scene, "Access AI agent - Inventory Agent"), PermissionRow(scene, "Access AI agent - Marketing Agent"));
            await scene.ClickAsync(PermissionRow(scene, "Access AI agent - Inventory Agent").Locator("input[type=checkbox]:not([disabled])"), pauseAfter: 1000);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await SearchPermissionsAsync(scene, "inventory");
            await ShowManyAsync(scene, 2400, PermissionRow(scene, "Manage inventory"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1000);
        });
    }
}

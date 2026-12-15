using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static readonly string[] s_platformAgents = ["Data Connectors Agent", "Webhooks Agent", "Parent Tenants Agent", "Admin Inbox Agent"];

    private static async Task TickAgentsAsync(Scene scene, string[] names)
    {
        var search = scene.Page.Locator("input[placeholder^='Search agents']").First;

        foreach (var name in names)
        {
            await search.FillAsync("");
            await scene.TypeAsync(search, name, 60);
            await scene.PauseAsync(350);
            var box = AgentBox(scene, name).Locator("input[type=checkbox]");
            await box.ScrollIntoViewIfNeededAsync();

            if (!await box.IsCheckedAsync())
            {
                await scene.ClickAsync(box, pauseAfter: 450);
            }
        }
    }

    private static async Task OpenChatOnAsync(Scene scene, string item, params string[] menus)
    {
        await GoToCutAsync(scene, item, menus);
        await scene.PauseAsync(800);
        await BlurToolResultsAsync(scene);
        await OpenWidgetAsync(scene, newChat: true);
    }

    // Clicks a row's action: directly when the row shows it, otherwise through its Actions menu.
    private static async Task RowActionAsync(Scene scene, ILocator row, string text)
    {
        var link = row.Locator("a, button").Filter(new() { HasTextRegex = Exact(text) }).First;

        if (!await link.IsVisibleAsync())
        {
            await scene.ClickAsync(row.Locator("button").Filter(new() { HasTextRegex = Exact("Actions") }).First, pauseAfter: 500);
        }

        await ClickCutAsync(scene, link);
    }

    // The chat panel is closed and opened again on another page by loading the page off camera.
    private static async Task OffCameraGoAsync(Scene scene, string path)
    {
        await scene.OffCameraAsync(() => scene.Page.GotoAsync(BaseUrl + path));
    }

    // ---- 03-agents --------------------------------------------------------------------------------------------

    private static async Task AgentsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ag-1", async () =>
        {
            await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "Admin Assistant").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(500);
            await TabAsync(scene, "Capabilities");
            await scene.Page.Locator("input[placeholder^='Search agents']").First.ScrollIntoViewIfNeededAsync();
            await TickAgentsAsync(scene, s_platformAgents);
            await scene.PauseAsync(600);
            var search = scene.Page.Locator("input[placeholder^='Search agents']").First;
            await search.FillAsync("");
            await scene.Page.EvaluateAsync("() => document.querySelector(\"input[placeholder^='Search agents']\").dispatchEvent(new Event('input', { bubbles: true }))");
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("ag-2", async () =>
        {
            await ClickCutAsync(scene, ListRow(scene, "Admin Assistant").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(500);
            await TabAsync(scene, "Capabilities");
            var search = scene.Page.Locator("input[placeholder^='Search agents']").First;
            await search.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "tenant", 90);
            await scene.PauseAsync(2800);
            await search.FillAsync("");
            await scene.PauseAsync(600);
        });
    }

    // ---- 04-data ----------------------------------------------------------------------------------------------

    private static async Task DataAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("dc-1", async () =>
        {
            await GoToCutAsync(scene, "Connections", "Tools", "Data Connectors");
            await scene.PauseAsync(1800);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "dc-1", "Create a media files connection named Demo files that reads the demo-data folder of the media library.");
            await AskAndWaitAsync(scene, "dc-1b", "Test that connection.");
            await ReloadAsync(scene);
            await ShowManyAsync(scene, 2400, ListRow(scene, "Demo files"));
        });

        await scene.StepAsync("dc-2", async () =>
        {
            await AskAndWaitAsync(scene, "dc-2", "Create a data set named Customers from customers.csv in Demo files, and show me a preview.");
            await GoToCutAsync(scene, "Data Sets", "Tools", "Data Connectors");
            await scene.PauseAsync(1200);
            await RowActionAsync(scene, ListRow(scene, "Customers"), "Preview");
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("dc-3", async () =>
        {
            await scene.PauseAsync(3000);
        });
    }

    // ---- 05-webhooks ------------------------------------------------------------------------------------------

    private static async Task WebhooksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("wh-1", async () =>
        {
            await OpenChatOnAsync(scene, "Content Items", "Content");
            await AskAndWaitAsync(scene, "wh-1", "Add a webhook named Quality tool that sends the AI conversation ended event to https://quality.example.com/hooks/ai.");
            await scene.PauseAsync(1600);
        });

        await scene.StepAsync("wh-2", async () =>
        {
            await GoToCutAsync(scene, "Webhooks", "Settings");
            await scene.PauseAsync(1800);
            await AskAndWaitAsync(scene, "wh-2", "Send the Quality tool webhook a test ping.");
            await scene.PauseAsync(1600);
        });

        await scene.StepAsync("wh-3", async () =>
        {
            await AskAndWaitAsync(scene, "wh-3", "Why isn't the Quality tool receiver getting events? Look at its recent deliveries.");
            await RowActionAsync(scene, ListRow(scene, "Quality tool"), "Deliveries");
            await scene.PauseAsync(3200);
        });
    }

    // ---- 06-tenants -------------------------------------------------------------------------------------------

    private static async Task TenantsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pt-1", async () =>
        {
            await OpenChatOnAsync(scene, "Content Items", "Content");
            await AskAndWaitAsync(scene, "pt-1", "Show me the tenant hierarchy.");
            await GoToCutAsync(scene, "Tenant Hierarchy", "Multi-Tenancy");
            await scene.PauseAsync(2800);
        });

        await scene.StepAsync("pt-2", async () =>
        {
            var make = scene.Page.GetByText("Make a Parent Tenant").First;

            if (await make.CountAsync() > 0)
            {
                await ShowManyAsync(scene, 2800, make);
            }
            else
            {
                await scene.PauseAsync(2800);
            }
        });

        await scene.StepAsync("pt-3", async () =>
        {
            await scene.PauseAsync(3000);
        });
    }

    // ---- 07-inbox ---------------------------------------------------------------------------------------------

    private static async Task InboxAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("in-1", async () =>
        {
            await OpenChatOnAsync(scene, "Content Items", "Content");
            await AskAndWaitAsync(scene, "in-1", "Where do I set up webhooks? Give me the link.");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("in-2", async () =>
        {
            await AskAndWaitAsync(scene, "in-2", "Who changed content on the site on 15 December 2026?");
            await GoToCutAsync(scene, "Audit Trail", "Tools");
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("in-3", async () =>
        {
            await AskAndWaitAsync(scene, "in-3", "Show me the details of that event.");
            await scene.PauseAsync(1200);
            var details = scene.Page.GetByText("View Details").First;

            if (await details.CountAsync() > 0)
            {
                await ClickCutAsync(scene, details);
                await scene.PauseAsync(3200);
            }
        });

        await scene.StepAsync("in-4", async () =>
        {
            await scene.PauseAsync(3000);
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
            await ClickCutAsync(scene, ListRow(scene, "Editor").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "Access AI agent");
            await ShowManyAsync(scene, 2400, PermissionRow(scene, "Access AI agent - Webhooks Agent"), PermissionRow(scene, "Access AI agent - Data Connectors Agent"));
            await scene.PauseAsync(1500);
        });
    }
}

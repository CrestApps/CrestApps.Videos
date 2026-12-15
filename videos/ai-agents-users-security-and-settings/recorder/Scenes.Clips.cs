using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static readonly string[] s_firstAgents = ["User Access Agent", "Security Agent", "Site Configuration Agent", "Admin Design Agent"];
    private static readonly string[] s_moreAgents = ["Tenant Agent", "Deployment Agent", "Workflow Agent"];

    private static async Task ShowSiteAsync(Scene scene, string path, int milliseconds)
    {
        await scene.OffCameraAsync(() => scene.Page.GotoAsync(BaseUrl + path));
        await scene.PauseAsync(milliseconds);
    }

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
            await TickAgentsAsync(scene, s_firstAgents);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("ag-2", async () =>
        {
            await TickAgentsAsync(scene, s_moreAgents);
            var search = scene.Page.Locator("input[placeholder^='Search agents']").First;
            await search.FillAsync("");
            await scene.Page.EvaluateAsync("() => document.querySelector(\"input[placeholder^='Search agents']\").dispatchEvent(new Event('input', { bubbles: true }))");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1000);
        });
    }

    // ---- 04-users ---------------------------------------------------------------------------------------------

    private static async Task UsersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("usr-1", async () =>
        {
            await OpenChatOnAsync(scene, "Users", "Access Control");
            await AskAndWaitAsync(scene, "usr-1", "Why can't marcus publish articles?");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("usr-2", async () =>
        {
            await AskAndWaitAsync(scene, "usr-2", "Give marcus the Author role as well.");
            await ReloadAsync(scene);
            await ShowManyAsync(scene, 2600, ListRow(scene, "marcus"));
        });

        await scene.StepAsync("usr-3", async () =>
        {
            await scene.PauseAsync(3200);
        });
    }

    // ---- 05-security ------------------------------------------------------------------------------------------

    private static async Task SecurityAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sec-1", async () =>
        {
            await OpenChatOnAsync(scene, "Content Items", "Content");
            await AskAndWaitAsync(scene, "sec-1", "Which rate-limit policies are there, and which are on?");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("sec-2", async () =>
        {
            await AskAndWaitAsync(scene, "sec-2", "Turn on the Public API policy.");
            await scene.OffCameraAsync(() => Task.Delay(4000));
            await GoToCutAsync(scene, "Rate Limits", "Tools");
            await scene.PauseAsync(2800);
        });

        await scene.StepAsync("sec-3", async () =>
        {
            await scene.PauseAsync(3000);
        });
    }

    // ---- 06-settings ------------------------------------------------------------------------------------------

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cfg-1", async () =>
        {
            await OpenChatOnAsync(scene, "Content Items", "Content");
            await AskAndWaitAsync(scene, "cfg-1", "Rename the site to Contoso Store.");
            await GoToCutAsync(scene, "General", "Settings");
            await scene.PauseAsync(2800);
        });

        await scene.StepAsync("cfg-2", async () =>
        {
            await AskAndWaitAsync(scene, "cfg-2", "Turn on the Publish Later feature.");
            await GoToCutAsync(scene, "Features", "Tools");
            await scene.PauseAsync(700);
            var search = scene.Page.Locator("input[type=search], input[placeholder*='Search'], #search-box").First;
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "Publish Later", 80);
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("cfg-3", async () =>
        {
            await scene.PauseAsync(3000);
        });
    }

    // ---- 07-design --------------------------------------------------------------------------------------------

    private static async Task DesignAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("des-1", async () =>
        {
            await OpenChatOnAsync(scene, "Content Items", "Content");
            await AskAndWaitAsync(scene, "des-1", "Add an admin color scheme named Contoso from our brand colors #0B5FFF and #FFB000. Don't make it the default.");
            await GoToCutAsync(scene, "Themes", "Design");
            await scene.PauseAsync(800);
            await ClickCutAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Schemes", Exact = true }).First);
            await scene.PauseAsync(2800);
        });

        await scene.StepAsync("des-2", async () =>
        {
            await AskDenyAsync(scene, "des-2", "Now make Contoso the default scheme for everyone.");
            await scene.PauseAsync(2400);
        });
    }

    private static async Task AskDenyAsync(Scene scene, string step, string text)
    {
        await AskAsync(scene, text);
        await WaitForAnswerAsync(scene, step, untilApproval: true);
        var deny = Widget(scene).Locator("button").Filter(new() { HasTextString = "Deny" }).First;

        if (await deny.CountAsync() > 0)
        {
            Console.WriteLine($"  APPROVAL CARD {step} (deny)");
            await ShowManyAsync(scene, 1800, Widget(scene).GetByText("to do this?").First);
            await scene.ClickAsync(deny, pauseAfter: 600);
            await WaitForAnswerAsync(scene, step + "-denied");
        }
    }

    // ---- 08-tenants -------------------------------------------------------------------------------------------

    private static async Task TenantsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ten-1", async () =>
        {
            await OpenChatOnAsync(scene, "Content Items", "Content");
            await AskAndWaitAsync(scene, "ten-1", "Create a tenant named ContosoOutlet, display name Contoso Outlet, with the URL prefix outlet and the Blank recipe. Don't set it up yet.");
            await GoToCutAsync(scene, "Tenants", "Multi-Tenancy");
            await scene.PauseAsync(2800);
        });

        await scene.StepAsync("ten-2", async () =>
        {
            await scene.PauseAsync(3200);
        });
    }

    // ---- 09-workflows -----------------------------------------------------------------------------------------

    private static async Task WorkflowsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await OpenChatOnAsync(scene, "Content Items", "Content");
            await AskAndWaitAsync(scene, "dep-1", "Create a deployment plan named Content export that exports all the site's content.");
            await GoToCutAsync(scene, "Plans", "Tools", "Deployments");
            await scene.PauseAsync(2800);
        });

        await scene.StepAsync("wf-1", async () =>
        {
            await scene.OffCameraAsync(() => scene.Page.GotoAsync(BaseUrl + "/Admin/Contents/ContentItems"));
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "wf-1", "What does the Announce published events workflow do?");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("wf-2", async () =>
        {
            await AskAndWaitAsync(scene, "wf-2", "Turn that workflow off.");
            await GoToCutAsync(scene, "Workflows", "Design");
            await scene.PauseAsync(2800);
        });
    }

    // ---- 10-permissions ---------------------------------------------------------------------------------------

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
            await ShowManyAsync(scene, 2400, PermissionRow(scene, "Access AI agent - Workflow Agent"), PermissionRow(scene, "Access AI agent - User Access Agent"));
            await scene.PauseAsync(1500);
        });
    }
}

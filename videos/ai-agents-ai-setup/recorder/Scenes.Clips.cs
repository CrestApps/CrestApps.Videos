using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string Assistant = "Contoso admin assistant";

    private static readonly string[] s_aiAgents = ["AI Profiles Agent", "AI Models Agent", "AI Integrations Agent", "AI Operations Agent", "AI Knowledge Agent"];

    // Model, deployment and connection names are never shown: they are blurred wherever they are text.
    private static async Task BlurNamesAsync(Scene scene)
    {
        await scene.Page.AddStyleTagAsync(new() { Content = ".blur-name { filter: blur(6px); } #AIDeployment_ModelName, #AIDeployment_ConnectionName, [data-id='AIDeployment_ConnectionName'] { filter: blur(6px); }" });
        await scene.Page.EvaluateAsync(@"() => {
            const re = /(gpt-4o|gpt-4\.1-mini|text-embedding-3-small|CrestAppsDev)/g;
            const run = () => {
                const walker = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT);
                const nodes = [];
                while (walker.nextNode()) {
                    const n = walker.currentNode;
                    re.lastIndex = 0;
                    if (re.test(n.nodeValue) && n.parentElement && !n.parentElement.closest('script,style,textarea,.blur-name,#AiAdminWidget_Prompt')) { nodes.push(n); }
                }
                nodes.forEach(n => {
                    const holder = document.createElement('span');
                    holder.innerHTML = n.nodeValue.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(re, '<span class=""blur-name"">$1</span>');
                    n.replaceWith(...holder.childNodes);
                });
            };
            setInterval(run, 250);
        }");
    }

    private static async Task EditAssistantAsync(Scene scene)
    {
        await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
        await scene.PauseAsync(600);
        await ClickCutAsync(scene, ListRow(scene, Assistant).Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
        await scene.PauseAsync(500);
        await TabAsync(scene, "Capabilities");
    }

    // ---- 03-agents --------------------------------------------------------------------------------------------

    private static async Task AgentsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ag-1", async () =>
        {
            await EditAssistantAsync(scene);
            var search = scene.Page.Locator("input[placeholder^='Search agents']").First;
            await search.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "AI ", 80);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("ag-2", async () =>
        {
            await ShowManyAsync(scene, 2600, AgentBox(scene, "AI Profiles Agent"));
            await ShowManyAsync(scene, 2600, AgentBox(scene, "AI Models Agent"));
        });

        await scene.StepAsync("ag-3", async () =>
        {
            await ShowManyAsync(scene, 4200, AgentBox(scene, "AI Integrations Agent"), AgentBox(scene, "AI Operations Agent"), AgentBox(scene, "AI Knowledge Agent"));
        });

        await scene.StepAsync("ag-4", async () =>
        {
            foreach (var agent in s_aiAgents)
            {
                var box = AgentBox(scene, agent).Locator("input[type=checkbox]");
                await box.ScrollIntoViewIfNeededAsync();

                if (!await box.IsCheckedAsync())
                {
                    await scene.ClickAsync(box, pauseAfter: 500);
                }
            }

            var search = scene.Page.Locator("input[placeholder^='Search agents']").First;
            await search.FillAsync("");
            await scene.Page.EvaluateAsync("() => document.querySelector(\"input[placeholder^='Search agents']\").dispatchEvent(new Event('input', { bubbles: true }))");
            await scene.PauseAsync(600);
            var note = scene.Page.GetByText("tools are hidden").First;

            if (await note.CountAsync() > 0)
            {
                await ShowManyAsync(scene, 2800, note);
            }

            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1000);
        });
    }

    // ---- 04-profiles ------------------------------------------------------------------------------------------

    private static async Task ProfilesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("prf-1", async () =>
        {
            await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.PauseAsync(800);
            await BlurToolResultsAsync(scene);
            await BlurNamesAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAsync(scene, "Create a chat profile named Returns helper. It answers questions about Contoso returns in two sentences or fewer. Give it the Search Content Items tool.");
        });

        await scene.StepAsync("prf-2", async () =>
        {
            await WaitForAnswerAsync(scene, "prf-2", untilApproval: true);
            await ApproveAndWaitAsync(scene, "prf-2");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("prf-3", async () =>
        {
            await AskAndWaitAsync(scene, "prf-3", "Run a diagnosis of the chat profile Returns helper that you just created: are its deployments, model and tools all fine?");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("prf-4", async () =>
        {
            await ReloadAsync(scene);
            await ShowManyAsync(scene, 1800, ListRow(scene, "Returns helper"));
            await ClickCutAsync(scene, ListRow(scene, "Returns helper").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(500);
            await TabAsync(scene, "Capabilities");
            var tool = scene.Page.GetByText("Search Content Items").First;
            await tool.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2400, tool);
            await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.PauseAsync(500);
            await scene.ClickAsync(ListRow(scene, "Returns helper").Locator("button.dropdown-toggle, a.dropdown-toggle").First, pauseAfter: 500);
            await ClickCutAsync(scene, scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = Exact("Versions") }).First);
            await scene.PauseAsync(1600);
        });

        await scene.StepAsync("prf-5", async () =>
        {
            await scene.PauseAsync(3200);
        });
    }

    // ---- 05-models --------------------------------------------------------------------------------------------

    private static async Task ModelsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("mdl-1", async () =>
        {
            await GoToCutAsync(scene, "Deployments", "Artificial Intelligence");
            await scene.PauseAsync(600);
            await BlurToolResultsAsync(scene);
            await BlurNamesAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "mdl-1", "Which AI deployments does the site have, and which one is the default for chat?");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("mdl-2", async () =>
        {
            await AskAndWaitAsync(scene, "mdl-2", "Set the price of the Contoso chat deployment to 0.40 US dollars per 1,000,000 input tokens and 1.60 US dollars per 1,000,000 output tokens.");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("mdl-3", async () =>
        {
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ClickCutAsync(scene, ListRow(scene, "Contoso chat").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(300);
            var pricing = scene.Page.GetByText("Pricing", new() { Exact = true }).First;
            await pricing.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 3600, pricing.Locator("xpath=ancestor::*[contains(@class,'card')][1]"));
        });
    }

    // ---- 06-integrations --------------------------------------------------------------------------------------

    private static async Task IntegrationsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("int-1", async () =>
        {
            await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.PauseAsync(600);
            await BlurToolResultsAsync(scene);
            await BlurNamesAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAsync(scene, "Add an MCP connection named Contoso docs with the endpoint https://mcp.example.com/sse.");
            await WaitForAnswerAsync(scene, "int-1", untilApproval: true);
            await ShowManyAsync(scene, 2200, Widget(scene).GetByText("to do this?").First);
        });

        await scene.StepAsync("int-2", async () =>
        {
            await ApproveAndWaitAsync(scene, "int-2");
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("int-3", async () =>
        {
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "MCP Hosts", "Model Context Protocol", "Artificial Intelligence");
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 1800, ListRow(scene, "Contoso docs"));
            await ClickCutAsync(scene, ListRow(scene, "Contoso docs").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(3200);
        });
    }

    // ---- 07-operations ----------------------------------------------------------------------------------------

    private static async Task OperationsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ops-1", async () =>
        {
            await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.PauseAsync(600);
            await BlurToolResultsAsync(scene);
            await BlurNamesAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "ops-1", "What were my latest conversations with the assistant about?");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("ops-2", async () =>
        {
            await AskAndWaitAsync(scene, "ops-2", "How many chats were there in the last 7 days, from 8 to 15 December 2026, and how many messages on average?");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("ops-3", async () =>
        {
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "AI Chat Session Analytics", "Reports", "Artificial Intelligence Reports");
            await scene.PauseAsync(3600);
        });

        await scene.StepAsync("ops-4", async () =>
        {
            await scene.PauseAsync(3600);
        });
    }

    // ---- 09-permissions ---------------------------------------------------------------------------------------

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "AI managers").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "Access AI agent");
            await ShowManyAsync(scene, 2400, PermissionRow(scene, "Access AI agent - AI Profiles Agent"), PermissionRow(scene, "Access AI agent - AI Models Agent"), PermissionRow(scene, "Access AI agent - AI Integrations Agent"), PermissionRow(scene, "Access AI agent - AI Operations Agent"), PermissionRow(scene, "Access AI agent - AI Knowledge Agent"));
            await scene.ClickAsync(PermissionRow(scene, "Access AI agent - AI Profiles Agent").Locator("input[type=checkbox]:not([disabled])").First, pauseAfter: 600);
            await scene.ClickAsync(PermissionRow(scene, "Access AI agent - AI Models Agent").Locator("input[type=checkbox]:not([disabled])").First, pauseAfter: 600);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await SearchPermissionsAsync(scene, "Manage AI");
            await scene.ClickAsync(PermissionRow(scene, "Manage AI profiles").Locator("input[type=checkbox]:not([disabled])").First, pauseAfter: 600);
            await scene.ClickAsync(PermissionRow(scene, "Manage AI deployments").Locator("input[type=checkbox]:not([disabled])").First, pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1200);
        });
    }
}

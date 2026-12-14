using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static string Tomorrow => DateTime.Today.AddDays(1).ToString("dddd d MMMM yyyy", System.Globalization.CultureInfo.InvariantCulture);

    private static ILocator ListRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Widget(Scene scene) => scene.Page.Locator("#AiAdminWidget_Container");

    private static ILocator Prompt(Scene scene) => scene.Page.Locator("#AiAdminWidget_Prompt");

    // ---- The chat -------------------------------------------------------------------------------------------

    // The raw result of a tool card is code: it is shown, but kept unreadable.
    private static async Task BlurToolResultsAsync(Scene scene)
        => await scene.Page.AddStyleTagAsync(new() { Content = ".ai-chat-agui-tool pre { filter: blur(5px); }" });

    private static async Task OpenWidgetAsync(Scene scene, bool newChat)
    {
        if (!await Prompt(scene).IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_Toggle"), pauseAfter: 1200);
        }

        if (newChat)
        {
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_NewChat"), pauseAfter: 600);
        }
    }

    private static async Task CloseWidgetAsync(Scene scene)
    {
        if (await Prompt(scene).IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_Close"), pauseAfter: 700);
        }
    }

    private static async Task AskAsync(Scene scene, string text)
    {
        await scene.TypeAsync(Prompt(scene), text, delay: 16);
        await scene.PauseAsync(300);
        await scene.Page.Keyboard.PressAsync("Enter");
    }

    // Waits (off camera) until the answer to the last question is complete: the text of the panel has not changed for
    // a few seconds. The answer is printed. An approval card stops the wait early.
    private static async Task WaitForAnswerAsync(Scene scene, string step, bool untilApproval = false)
    {
        await scene.OffCameraAsync(async () =>
        {
            await Task.Delay(4000);
            var last = "";
            var still = 0;

            for (var i = 0; i < 150; i++)
            {
                var text = await Widget(scene).InnerTextAsync();

                if (untilApproval && await Widget(scene).Locator("button").Filter(new() { HasTextString = "Allow" }).CountAsync() > 0)
                {
                    break;
                }

                still = text == last ? still + 1 : 0;
                last = text;

                // A tool that is still working shows "Running" on its card: the answer is not complete yet.
                var reply = text[(text.LastIndexOf("ASSISTANT", StringComparison.OrdinalIgnoreCase) + 1)..];

                if (still >= 5 && text.Contains("ASSISTANT", StringComparison.OrdinalIgnoreCase) && !reply.Contains("Running", StringComparison.Ordinal))
                {
                    break;
                }

                await Task.Delay(1000);
            }

            var answer = last[(last.LastIndexOf("ASSISTANT", StringComparison.OrdinalIgnoreCase) + 1)..].Replace("\r", " ").Replace("\n", " ");
            Console.WriteLine($"  ANSWER {step}: {answer}");
        });
    }

    // Asks, and when the assistant asks "Allow this action?" first, shows the card and clicks Allow.
    private static async Task AskAndWaitAsync(Scene scene, string step, string text)
    {
        await AskAsync(scene, text);
        await WaitForAnswerAsync(scene, step, untilApproval: true);
        var allow = Widget(scene).Locator("button").Filter(new() { HasTextString = "Allow" }).First;

        if (await allow.CountAsync() > 0)
        {
            Console.WriteLine($"  APPROVAL CARD {step}");
            await ShowManyAsync(scene, 1800, Widget(scene).GetByText("Allow this action?").First);
            await scene.ClickAsync(allow, pauseAfter: 600);
            await WaitForAnswerAsync(scene, step + "-after");
        }
    }

    private static async Task ReloadAsync(Scene scene)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
            await Task.Delay(1500);
        });
    }

    private static async Task ExpandFirstCardAsync(Scene scene)
    {
        var card = Widget(scene).Locator(".ai-chat-agui-tool").First;

        if (await card.CountAsync() == 0)
        {
            return;
        }

        await ShowManyAsync(scene, 1500, card);
        var summary = card.Locator("summary").First;
        await scene.ClickAsync(summary, pauseAfter: 2200);
        await scene.ClickAsync(summary, pauseAfter: 500);
    }

    // ---- 03-agents --------------------------------------------------------------------------------------------

    private static ILocator AgentBox(Scene scene, string name)
        => scene.Page.Locator($"div[data-agent-name='{name}']").First;

    private static ILocator SearchAgents(Scene scene) => scene.Page.Locator("input[placeholder='Search agents...']");

    private static async Task SearchAgentAsync(Scene scene, string search)
    {
        var box = SearchAgents(scene);
        await box.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync("");
        await scene.TypeAsync(box, search, 30);
        await scene.PauseAsync(350);
    }

    private static async Task AgentsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ag-1", async () =>
        {
            await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.PauseAsync(200);
            await ClickCutAsync(scene, ListRow(scene, "Field service assistant").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(300);
            await TabAsync(scene, "Capabilities");
            await SearchAgentAsync(scene, "work orders");
            await ShowManyAsync(scene, 900, AgentBox(scene, "Work Orders Agent"));
            await SearchAgentAsync(scene, "dispatch");
            await ShowManyAsync(scene, 900, AgentBox(scene, "Dispatch Agent"));
            await SearchAgentAsync(scene, "field service");
            await ShowManyAsync(scene, 1200, AgentBox(scene, "Field Service Setup Agent"));
        });

        await scene.StepAsync("ag-2", async () =>
        {
            await SearchAgentAsync(scene, "work orders");
            await ShowManyAsync(scene, 5000, AgentBox(scene, "Work Orders Agent"));
        });

        await scene.StepAsync("ag-3", async () =>
        {
            await SearchAgentAsync(scene, "dispatch");
            await ShowManyAsync(scene, 4500, AgentBox(scene, "Dispatch Agent"));
        });

        await scene.StepAsync("ag-4", async () =>
        {
            await scene.ClickAsync(AgentBox(scene, "Dispatch Agent").Locator("input[type=checkbox]"), pauseAfter: 400);
            await SearchAgentAsync(scene, "work orders");
            await scene.ClickAsync(AgentBox(scene, "Work Orders Agent").Locator("input[type=checkbox]"), pauseAfter: 400);
            await SearchAgentAsync(scene, "");
            var note = scene.Page.Locator(".tool-agent-note");
            await note.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2200, note);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });
    }

    // ---- 04-work-orders ---------------------------------------------------------------------------------------

    private static async Task WorkOrdersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("wo-1", async () =>
        {
            await GoToCutAsync(scene, "Work Orders", "Field Service");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "wo-1", "Which work orders are open?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("wo-2", async () =>
        {
            await AskAndWaitAsync(scene, "wo-2", "Create a work order of the type No heat for the contact Priya Patel, phone 555-0142, at 12 Alder Street, Cambridge, MA 02139. The summary is: No heat upstairs. Create it now, without asking me to confirm.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await ShowManyAsync(scene, 2500, scene.Page.GetByText("WO-000005").First);
        });

        await scene.StepAsync("wo-3", async () =>
        {
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "wo-3", "Put work order WO-000005 on hold, with the sub-status Waiting on parts, and add the note: igniter ordered.");
            await CloseWidgetAsync(scene);
            await ClickCutAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("WO-000005") }).First);
            await scene.PauseAsync(1200);
            var note = scene.Page.GetByText("igniter ordered").First;
            await note.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2500, note);
        });

        await scene.StepAsync("wo-4", async () =>
        {
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "wo-4", "Complete WO-000001.");
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("wo-5", async () =>
        {
            await AskAndWaitAsync(scene, "wo-5", "Record a reading of 1250 on the Run hours meter of the Training boiler.");
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Assets", "Assets");
            await scene.PauseAsync(800);
            await ClickCutAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("Training boiler") }).First);
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 3000, scene.Page.GetByText("1250").First);
        });
    }

    // ---- 05-dispatch ------------------------------------------------------------------------------------------

    private static async Task DispatchAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("dp-1", async () =>
        {
            await GoToCutAsync(scene, "Dispatch Board", "Field Service");
            await scene.PauseAsync(1000);
            await ClickCutAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("The Day After") }).First);
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "dp-1", $"What does tomorrow, {Tomorrow}, look like on the dispatch board? Every technician.");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("dp-2", async () =>
        {
            await AskAndWaitAsync(scene, "dp-2", $"Who can take visit V-000003 tomorrow, {Tomorrow}?");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("dp-3", async () =>
        {
            await AskAndWaitAsync(scene, "dp-3", $"Give V-000003 to Ana Field tomorrow, {Tomorrow}, at 10:00.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await ShowManyAsync(scene, 2500, scene.Page.Locator("a").Filter(new() { HasTextString = "V-000003" }).First);
            await OpenWidgetAsync(scene, newChat: false);
        });

        await scene.StepAsync("dp-4", async () =>
        {
            await AskAndWaitAsync(scene, "dp-4", $"Can you propose a better day for tomorrow, {Tomorrow}? Don't apply anything yet.");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("dp-5", async () =>
        {
            await AskAndWaitAsync(scene, "dp-5", "Pin V-000002, and mark V-000001 as on site.");
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Visits", "Field Service");
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 2500, scene.Page.Locator("main").First);
        });

        await scene.StepAsync("dp-6", async () =>
        {
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "dp-6", $"How did field service do this month? Use the dates {DateTime.Today:yyyy-MM}-01 to {DateTime.Today:yyyy-MM-dd}.");
            await scene.PauseAsync(1500);
        });
    }

    // ---- 06-permissions ---------------------------------------------------------------------------------------

    private static ILocator PermissionRow(Scene scene, string name)
        => scene.Page.Locator("tr").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(name) + "\\s") }).First;

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(1000);
            await ClickCutAsync(scene, ListRow(scene, "Dispatcher").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(800);
            var search = scene.Page.Locator("#search-box");
            await scene.ClickAsync(search, pauseAfter: 200);
            await scene.TypeAsync(search, "Access AI agent", 50);
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.Locator("[id='Checkbox.AccessAIAgent_work-orders-agent']"), pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator("[id='Checkbox.AccessAIAgent_dispatch-agent']"), pauseAfter: 900);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            var search = scene.Page.Locator("#search-box");
            await search.FillAsync("");
            await scene.TypeAsync(search, "work orders", 60);
            await scene.PauseAsync(700);
            await ShowManyAsync(scene, 2200, PermissionRow(scene, "View work orders"));
            await ShowManyAsync(scene, 2500, PermissionRow(scene, "Manage work orders"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1500);
        });
    }
}

using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
        private static ILocator ListRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Widget(Scene scene) => scene.Page.Locator("#AiAdminWidget_Container");

    private static ILocator Prompt(Scene scene) => scene.Page.Locator("#AiAdminWidget_Prompt");

    // ---- The chat -------------------------------------------------------------------------------------------

    // The raw result of a tool card is code: it is shown, but kept unreadable.
    private static async Task BlurToolResultsAsync(Scene scene)
    {
        await scene.Page.AddStyleTagAsync(new() { Content = ".ai-chat-agui-tool pre, .ai-chat-agui-tool td.blurred, #AiAdminWidget_Container code { filter: blur(5px); }" });

        // The values of an approval card that are code (a list of schedules) or an id are kept unreadable.
        await scene.Page.EvaluateAsync("() => setInterval(() => document.querySelectorAll('.ai-chat-agui-tool td').forEach(td => { const t = td.textContent.trim(); if (/^[\\[{]/.test(t) || /^[0-9a-z]{20,}$/.test(t)) { td.classList.add('blurred'); } }), 200)");
    }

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
            var approval = 0;

            for (var i = 0; i < 150; i++)
            {
                var text = await Widget(scene).InnerTextAsync();

                if (untilApproval && await Widget(scene).Locator("button").Filter(new() { HasTextString = "Allow" }).CountAsync() > 0)
                {
                    approval++;

                    if (approval >= 2)
                    {
                        break;
                    }

                    await Task.Delay(1000);
                    continue;
                }

                approval = 0;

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

        for (var round = 0; round < 4; round++)
        {
            await WaitForAnswerAsync(scene, round == 0 ? step : $"{step}-{round}", untilApproval: true);
            var allow = Widget(scene).Locator("button").Filter(new() { HasTextString = "Allow" }).First;

            if (await allow.CountAsync() == 0)
            {
                break;
            }

            Console.WriteLine($"  APPROVAL CARD {step} #{round + 1}");
            await ShowManyAsync(scene, 1800, Widget(scene).GetByText("to do this?").First);
            await scene.ClickAsync(allow, pauseAfter: 600);
            await scene.OffCameraAsync(async () => await Task.Delay(2500));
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

    // ---- 03-capabilities --------------------------------------------------------------------------------------

    private static ILocator AgentBox(Scene scene, string name)
        => scene.Page.Locator($"div[data-agent-name='{name}']").First;

    private static ILocator ToolItem(Scene scene, string title)
        => scene.Page.Locator($".tool-item[data-tool-name='{title}']").First;

    private static ILocator ToolGroupBox(Scene scene, string name)
        => scene.Page.Locator($".tool-group[data-group-name='{name}']").First;

    private static async Task SearchAgentAsync(Scene scene, string search)
    {
        var box = scene.Page.Locator("input[placeholder='Search agents...']");
        await box.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync("");
        await scene.TypeAsync(box, search, 30);
        await scene.PauseAsync(350);
    }

    private static async Task SearchToolsAsync(Scene scene, string search)
    {
        var box = scene.Page.Locator("input.tool-search-input").First;
        await box.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync("");
        await scene.TypeAsync(box, search, 30);
        await scene.PauseAsync(400);
    }

    private static async Task CapabilitiesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cap-1", async () =>
        {
            await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.PauseAsync(300);
            await ClickCutAsync(scene, ListRow(scene, "Field service assistant").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(400);
            await TabAsync(scene, "Capabilities");
            await SearchAgentAsync(scene, "field service");
            await ShowManyAsync(scene, 5500, AgentBox(scene, "Field Service Setup Agent"));
        });

        await scene.StepAsync("cap-2", async () =>
        {
            await SearchToolsAsync(scene, "setting");
            await ShowManyAsync(scene, 1500, ToolItem(scene, "List work order settings"));
            await ShowManyAsync(scene, 1500, ToolItem(scene, "Get work order setting"));
            await ShowManyAsync(scene, 1500, ToolItem(scene, "Save work order setting"));
            await ShowManyAsync(scene, 1800, ToolItem(scene, "Delete work order setting"));
        });

        await scene.StepAsync("cap-3", async () =>
        {
            await SearchToolsAsync(scene, "agreement");
            await ShowManyAsync(scene, 1300, ToolItem(scene, "Get service agreement"));
            await ShowManyAsync(scene, 1300, ToolItem(scene, "Save service agreement"));
            await ShowManyAsync(scene, 1300, ToolItem(scene, "Run service agreement"));
            await ShowManyAsync(scene, 1300, ToolItem(scene, "Delete service agreement"));
            await SearchToolsAsync(scene, "asset");
            await ShowManyAsync(scene, 1300, ToolItem(scene, "List assets"));
            await ShowManyAsync(scene, 1300, ToolItem(scene, "Get asset"));
            await ShowManyAsync(scene, 1300, ToolItem(scene, "Record asset meter reading"));
        });

        await scene.StepAsync("cap-4", async () =>
        {
            await SearchToolsAsync(scene, "");
            var geo = ToolGroupBox(scene, "Geo");
            await geo.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 3500, geo);
            await ShowManyAsync(scene, 1500, geo.GetByText("Select All in Geo").First);
            await scene.ClickAsync(ToolItem(scene, "Find Service Territory").Locator("input[type=checkbox]"), pauseAfter: 500);
            await SearchAgentAsync(scene, "field service");
            await scene.ClickAsync(AgentBox(scene, "Field Service Setup Agent").Locator("input[type=checkbox]"), pauseAfter: 400);
            await SearchAgentAsync(scene, "");
            var note = scene.Page.Locator(".tool-agent-note");
            await note.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 1800, note);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });
    }

    // ---- 04-settings ------------------------------------------------------------------------------------------

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await GoToCutAsync(scene, "Work Order Types", "Field Service");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "set-1", "Use your agent to list the field service work order types.");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("set-2", async () =>
        {
            await AskAndWaitAsync(scene, "set-2", "Add a checklist called Heat pump check with three yes or no questions: Filter clean? Outdoor unit clear? Thermostat responds? Create it now, without asking me to confirm.");
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Checklists", "Field Service");
            await scene.PauseAsync(1000);
            await ClickCutAsync(scene, ListRow(scene, "Heat pump check").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("set-3", async () =>
        {
            await GoToCutAsync(scene, "Work Order Types", "Field Service");
            await scene.PauseAsync(600);
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "set-3", "Add a work order type Heat pump service, 90 minutes, with the Heat pump check checklist and the Standard service level. Create it now, without asking me to confirm.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await ClickCutAsync(scene, ListRow(scene, "Heat pump service").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("set-4", async () =>
        {
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "set-4", "Delete the checklist named Boiler safety check.");
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("set-5", async () =>
        {
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Sub-Statuses", "Field Service");
            await scene.PauseAsync(2500);
            await GoToCutAsync(scene, "Service Levels", "Content");
            await scene.PauseAsync(3000);
        });
    }

    // ---- 05-agreements ----------------------------------------------------------------------------------------

    private static async Task AgreementsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sa-1", async () =>
        {
            await GoToCutAsync(scene, "Service Agreements", "Field Service");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "sa-1", $"Create a draft service agreement Boiler care plan with the account Fabrikam Apartments, starting {DateTime.Today:yyyy-MM-dd} for one year: a Boiler service visit every six months, made 14 days ahead, included in the price.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await ShowManyAsync(scene, 2500, scene.Page.GetByText("Boiler care plan").First);
            await OpenWidgetAsync(scene, newChat: false);
        });

        await scene.StepAsync("sa-2", async () =>
        {
            await AskAndWaitAsync(scene, "sa-2", "Make Boiler care plan active, then make the work orders that are due now.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await ShowManyAsync(scene, 2500, scene.Page.GetByText("Boiler care plan").First);
            await OpenWidgetAsync(scene, newChat: false);
        });

        await scene.StepAsync("sa-3", async () =>
        {
            await AskAndWaitAsync(scene, "sa-3", "Show me the Boiler care plan agreement, with its schedule and the work orders it made, in plain words, without ids or codes.");
            await scene.PauseAsync(2000);
        });
    }

    // ---- 06-territories ---------------------------------------------------------------------------------------

    private static async Task TerritoriesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ter-1", async () =>
        {
            await GoToCutAsync(scene, "Territories", "Field Service");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "ter-1", "Which territory covers postal code 02139?");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("ter-2", async () =>
        {
            await AskAndWaitAsync(scene, "ter-2", "Add a territory Somerville under Boston with the postal codes 02143, 02144 and 02145. Create it now, without asking me to confirm.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await ShowManyAsync(scene, 2500, ListRow(scene, "Somerville"));
        });

        await scene.StepAsync("ter-3", async () =>
        {
            await ClickCutAsync(scene, ListRow(scene, "Somerville").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(2500);
            var who = scene.Page.GetByText("Who Serves It").First;
            await who.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2500, who);
        });
    }

    // ---- 07-permissions ---------------------------------------------------------------------------------------

    private static ILocator PermissionRow(Scene scene, string name)
        => scene.Page.Locator("tr").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(name) + "\\s") }).First;

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rec-1", async () =>
        {
            await GoToCutAsync(scene, "Asset Types", "Assets");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "rec-1", "List the asset types of the field service module, with their categories.");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("rec-2", async () =>
        {
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(800);
            await ClickCutAsync(scene, ListRow(scene, "Service manager").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            var search = scene.Page.Locator("#search-box");
            await scene.ClickAsync(search, pauseAfter: 200);
            await scene.TypeAsync(search, "Access AI agent", 50);
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.Locator("[id='Checkbox.AccessAIAgent_field-service-setup-agent']"), pauseAfter: 900);
            await search.FillAsync("");
            await scene.TypeAsync(search, "manage", 60);
            await scene.PauseAsync(700);
            await ShowManyAsync(scene, 1800, PermissionRow(scene, "Manage work order types, checklists and service levels"));
            await ShowManyAsync(scene, 1800, PermissionRow(scene, "Manage agreements with accounts"));
            await ShowManyAsync(scene, 1800, PermissionRow(scene, "Manage service territories"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1200);
        });
    }
}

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

            for (var i = 0; i < 120; i++)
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

    private static async Task ReloadAsync(Scene scene)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
            await Task.Delay(1500);
        });
    }

    private static async Task OpenStaffDirectoryAsync(Scene scene)
    {
        await GoToCutAsync(scene, "All Staff", "Staff");
        await scene.PauseAsync(1000);
    }

    // ---- 03-agents --------------------------------------------------------------------------------------------

    private static ILocator AgentBox(Scene scene, string name)
        => scene.Page.Locator($"div[data-agent-name='{name}']").First;

    private static ILocator SearchAgents(Scene scene) => scene.Page.Locator("input[placeholder='Search agents...']");

    private static ILocator ToolGroup(Scene scene, string name)
        => scene.Page.Locator(".tool-group").Filter(new() { Has = scene.Page.Locator("h5").Filter(new() { HasTextRegex = Exact(name) }) }).First;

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

        await scene.StepAsync("cap-1", async () =>
        {
            await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.PauseAsync(500);
            await ClickCutAsync(scene, ListRow(scene, "Staff assistant").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(800);
            await TabAsync(scene, "Capabilities");
            await SearchAgentAsync(scene, "staff");
            await ShowManyAsync(scene, 1500, AgentBox(scene, "Staff Agent"));
            await SearchAgentAsync(scene, "skills");
            await ShowManyAsync(scene, 1500, AgentBox(scene, "Skills Agent"));
        });

        await scene.StepAsync("cap-2", async () =>
        {
            var staff = ToolGroup(scene, "Staff");
            await staff.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 5000, staff);
            await ShowManyAsync(scene, 2500, ToolGroup(scene, "Teams"));
            await ShowManyAsync(scene, 3500, ToolGroup(scene, "Skills"));
        });

        await scene.StepAsync("cap-3", async () =>
        {
            await SearchAgentAsync(scene, "staff");
            await scene.ClickAsync(AgentBox(scene, "Staff Agent").Locator("input[type=checkbox]"), pauseAfter: 400);
            await SearchAgentAsync(scene, "skills");
            await scene.ClickAsync(AgentBox(scene, "Skills Agent").Locator("input[type=checkbox]"), pauseAfter: 400);
            await SearchAgentAsync(scene, "");
            var note = scene.Page.Locator(".tool-agent-note");
            await note.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 1800, note);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });
    }

    // ---- 04-staff ---------------------------------------------------------------------------------------------

    private static async Task StaffAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("staff-1", async () =>
        {
            await OpenStaffDirectoryAsync(scene);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAsync(scene, "Show me Sofia Reyes's staff record.");
            await WaitForAnswerAsync(scene, "staff-1");
            var card = Widget(scene).Locator(".ai-chat-agui-tool").First;
            await ShowManyAsync(scene, 1500, card);
            var summary = card.Locator("summary").First;
            await scene.ClickAsync(summary, pauseAfter: 2200);
            await scene.ClickAsync(summary, pauseAfter: 500);
        });

        await scene.StepAsync("staff-2", async () =>
        {
            await AskAsync(scene, $"Add a staff member: Lee Park, Installer, employee number 1007, full time, hired {DateTime.Today:yyyy-MM-dd}, e-mail lee.park@example.com, reporting to Priya Patel (look her up first), member of Install Crew A.");
            await WaitForAnswerAsync(scene, "staff-2");
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await ShowManyAsync(scene, 2500, ListRow(scene, "Lee Park"));
        });

        await scene.StepAsync("staff-3", async () =>
        {
            await AskAsync(scene, "Who reports to Priya Patel?");
            await WaitForAnswerAsync(scene, "staff-3");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("staff-4", async () =>
        {
            await AskAsync(scene, $"End the employment of Elena Rossi, employee number 1006, as of {DateTime.Today.AddDays(-1):yyyy-MM-dd}.");
            await WaitForAnswerAsync(scene, "staff-4-card", untilApproval: true);
            var allow = Widget(scene).Locator("button").Filter(new() { HasTextString = "Allow" }).First;
            await ShowManyAsync(scene, 1500, Widget(scene).GetByText("Allow this action?").First);
            await scene.ClickAsync(allow, pauseAfter: 600);
            await WaitForAnswerAsync(scene, "staff-4");
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await ShowManyAsync(scene, 2000, ListRow(scene, "Elena Rossi"));
        });

        await scene.StepAsync("staff-5", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_NewChat"), pauseAfter: 500);
            await AskAsync(scene, "Add a staff capability called Inspector, for staff who check finished installs.");
            await WaitForAnswerAsync(scene, "staff-5");
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Capabilities", "Staff");
            await scene.PauseAsync(1000);
            await ShowManyAsync(scene, 2500, ListRow(scene, "Inspector"));
        });
    }

    // ---- 05-teams ---------------------------------------------------------------------------------------------

    private static async Task TeamsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("team-1", async () =>
        {
            await GoToCutAsync(scene, "Teams", "Content");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAsync(scene, "Who is in Seattle Depot today?");
            await WaitForAnswerAsync(scene, "team-1");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("team-2", async () =>
        {
            await AskAsync(scene, "Create a crew called Install Crew B under Seattle Depot.");
            await WaitForAnswerAsync(scene, "team-2");
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await ShowManyAsync(scene, 3000, scene.Page.GetByText("Install Crew B").First);
        });
    }

    // ---- 06-skills --------------------------------------------------------------------------------------------

    private static async Task SkillsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("skill-1", async () =>
        {
            await GoToCutAsync(scene, "Skills", "Content");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAsync(scene, "Who speaks Spanish at level 3 or above?");
            await WaitForAnswerAsync(scene, "skill-1");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("skill-2", async () =>
        {
            await AskAsync(scene, "Give the user jamie the skill Boiler servicing at level 2.");
            await WaitForAnswerAsync(scene, "skill-2");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("skill-3", async () =>
        {
            await AskAsync(scene, "Which certificates expire in the next 60 days?");
            await WaitForAnswerAsync(scene, "skill-3");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("skill-4", async () =>
        {
            await AskAsync(scene, $"Record a Gas safety certificate for the user jamie, number GS-4471, issued {DateTime.Today:yyyy-MM-dd}, and mark it as checked.");
            await WaitForAnswerAsync(scene, "skill-4");
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Certificates", "Content");
            await scene.PauseAsync(1000);
            await ShowManyAsync(scene, 3000, ListRow(scene, "GS-4471"));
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

        await scene.StepAsync("perm-1", async () =>
        {
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(1000);
            await ClickCutAsync(scene, ListRow(scene, "HR assistant").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(800);
            var search = scene.Page.Locator("#search-box");
            await scene.ClickAsync(search, pauseAfter: 200);
            await scene.TypeAsync(search, "AI agent - S", 60);
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.Locator("[id='Checkbox.AccessAIAgent_staff-agent']"), pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator("[id='Checkbox.AccessAIAgent_skills-agent']"), pauseAfter: 900);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            var search = scene.Page.Locator("#search-box");
            await search.FillAsync("");
            await scene.TypeAsync(search, "staff", 60);
            await scene.PauseAsync(700);
            await ShowManyAsync(scene, 2200, PermissionRow(scene, "View staff"));
            await ShowManyAsync(scene, 2500, PermissionRow(scene, "Manage staff"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1500);
        });
    }
}

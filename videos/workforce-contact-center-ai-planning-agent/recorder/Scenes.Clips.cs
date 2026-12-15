using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task TickAgentAsync(Scene scene, string agent)
    {
        await AgentBox(scene, agent).ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(AgentBox(scene, agent).Locator("input[type=checkbox]"), pauseAfter: 600);
    }

    private static string StageName => Environment.GetEnvironmentVariable("STAGE_NAME") ?? "On a call";

    // ---- 03-agent ---------------------------------------------------------------------------------------------

    private static async Task AgentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("agent-1", async () =>
        {
            await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.PauseAsync(400);
            await ClickCutAsync(scene, ListRow(scene, "Workforce assistant").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(400);
            await TabAsync(scene, "Capabilities");
            await scene.PauseAsync(300);
            var search = scene.Page.Locator("input[placeholder='Search agents...']").First;
            await scene.ClickAsync(search, pauseAfter: 200);
            await scene.TypeAsync(search, "planning", 60);
            await scene.PauseAsync(900);
            await ShowManyAsync(scene, 5200, AgentBox(scene, "Workforce Planning Agent"));
        });

        await scene.StepAsync("agent-2", async () =>
        {
            var tools = Heading(scene, "Workforce");
            await tools.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);

            foreach (var name in new[] { "Get forecast", "Get intraday status", "List forecasts", "Get capacity plan projection", "Reforecast intraday", "Post intraday offer", "Close intraday offer", "Get adherence day", "List adherence exceptions", "Add adherence exception" })
            {
                var item = scene.Page.GetByText(name, new() { Exact = true }).First;

                if (await item.CountAsync() > 0)
                {
                    await item.ScrollIntoViewIfNeededAsync();
                    await scene.HighlightAsync(item, padding: 3);
                    await scene.PauseAsync(name is "Get forecast" or "Get intraday status" ? 1100 : 600);
                    await scene.ClearHighlightsAsync();
                }
            }
        });

        await scene.StepAsync("agent-3", async () =>
        {
            await AgentBox(scene, "Workforce Planning Agent").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(300);
            await TickAgentAsync(scene, "Workforce Planning Agent");
            var note = scene.Page.GetByText("hidden because an agent").First;

            if (await note.CountAsync() > 0)
            {
                await ShowManyAsync(scene, 2600, note);
            }

            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1500);
        });
    }

    // ---- 04-forecasts -----------------------------------------------------------------------------------------

    private static async Task ForecastsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("fc-1", async () =>
        {
            await GoToCutAsync(scene, "Forecasts", "Workforce", "Forecasting");
            await scene.PauseAsync(600);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "fc-1", "What is the forecast for Support voice tomorrow?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("fc-2", async () =>
        {
            await AskAndWaitAsync(scene, "fc-2a", "Which forecasts does Support voice have?");
            await scene.PauseAsync(2400);
            await AskAndWaitAsync(scene, "fc-2b", "Show me the intervals of the active one for tomorrow morning.");
            await scene.PauseAsync(2400);
        });

        await scene.StepAsync("fc-3", async () =>
        {
            await AskAndWaitAsync(scene, "fc-3", "When does the capacity plan Support voice 2027 run short?");
            await scene.PauseAsync(2400);
        });

        await scene.StepAsync("fc-4", async () =>
        {
            await AskAndWaitAsync(scene, "fc-4", "What is the service goal of the Support voice planning group?");
            await scene.PauseAsync(2800);
        });
    }

    // ---- 05-day -----------------------------------------------------------------------------------------------

    private static async Task DayAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("day-1", async () =>
        {
            await GoToCutAsync(scene, "Intraday", "Workforce", "Forecasting");
            await scene.PauseAsync(900);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "day-1", "How is today going for Support voice?");
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("day-2", async () =>
        {
            await AskAndWaitAsync(scene, "day-2", "Reforecast the rest of today.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await scene.PauseAsync(2800);
        });

        await scene.StepAsync("day-3", async () =>
        {
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "day-3", "Offer extra hours today from 17:00 to 19:00 for 2 people, with the note: Busy afternoon.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            var offer = scene.Page.Locator("li.d-flex").Filter(new() { HasTextString = "Extra hours 5:00 PM" }).First;
            await offer.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 3200, offer);
        });

        await scene.StepAsync("day-4", async () =>
        {
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "day-4", "Close that offer.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            var offer = scene.Page.Locator("li.d-flex").Filter(new() { HasTextString = "Extra hours 5:00 PM" }).First;
            await offer.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 3200, offer);
        });
    }

    // ---- 06-adherence -----------------------------------------------------------------------------------------

    private static async Task AdherenceAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("adh-1", async () =>
        {
            await GoToCutAsync(scene, "Real-Time", "Workforce", "Adherence");
            await scene.PauseAsync(1200);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "adh-1", "Who is out of adherence right now?");
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("adh-2", async () =>
        {
            await AskAndWaitAsync(scene, "adh-2", "How was Priya Patel's adherence yesterday?");
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("adh-3", async () =>
        {
            await AskAndWaitAsync(scene, "adh-3", "Record a coaching exception for Priya Patel yesterday from 14:00 to 14:30, note: coaching with Marcus, and compute her day again.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ClickCutAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("Priya Patel") }).First);
            await scene.PauseAsync(900);
            var day = scene.Page.Locator("input[type=date]").First;
            await scene.ClickAsync(day, pauseAfter: 300);
            await day.FillAsync(Yesterday);
            await scene.OffCameraAsync(() => scene.WaitForNavigationAsync(() => scene.Page.Locator("button[type=submit]:visible").First.ClickAsync()), 150);
            await scene.PauseAsync(3200);
        });

        await scene.StepAsync("adh-4", async () =>
        {
            await GoToCutAsync(scene, "Real-Time", "Workforce", "Adherence");
            await scene.PauseAsync(800);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "adh-4", "Which adherence exceptions does Customer Care have this week?");
            await scene.PauseAsync(2800);
        });
    }

    private static string Yesterday => Environment.GetEnvironmentVariable("YESTERDAY") ?? "2026-12-14";

    // ---- 07-setup ---------------------------------------------------------------------------------------------

    private static async Task SetupAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("stage-1", async () =>
        {
            await GoToCutAsync(scene, "Contact Center Stages", "Time Tracker");
            await scene.PauseAsync(900);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "stage-1", "Which Time Tracker stage is each agent state kept in?");
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("stage-2", async () =>
        {
            await AskAndWaitAsync(scene, "stage-2", $"Keep Wrap-up in the stage {StageName}.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            var row = scene.Page.Locator("label.ocat-label").Filter(new() { HasTextRegex = Exact("Wrap-up") }).First;
            await row.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 3200, row.Locator("xpath=ancestor::div[contains(@class,'card-body')][1]"));
        });

        await scene.StepAsync("stage-3", async () =>
        {
            await GoToCutAsync(scene, "Contact Center Agents", "Workforce");
            await scene.PauseAsync(900);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "stage-3", "Create workers for the agents that have none, in the Customer Care team.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await scene.PauseAsync(3200);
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
            await scene.PauseAsync(700);
            await ClickCutAsync(scene, scene.Page.Locator("a[href*='Roles/Edit/Planner']").Last);
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "Access AI agent");
            var row = PermissionRow(scene, "Access AI agent - Workforce Planning Agent");
            await ShowManyAsync(scene, 1800, row);
            await scene.ClickAsync(row.Locator("input[type=checkbox]").First, pauseAfter: 1500);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await SearchPermissionsAsync(scene, "forecasts");
            await ShowManyAsync(scene, 2000, PermissionRow(scene, "Manage forecasts"));
            await SearchPermissionsAsync(scene, "adherence");
            await ShowManyAsync(scene, 2600, PermissionRow(scene, "View adherence"), PermissionRow(scene, "Manage adherence rules and exceptions"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1500);
        });
    }
}

using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string W1 = "Monday, December 21, 2026";
    private const string W3 = "Monday, January 4, 2027";
    private const string Sat1 = "Saturday, December 26, 2026";

    private static ILocator ScheduleRow(Scene scene, string text) => scene.Page.Locator("li.item").Filter(new() { HasTextString = text }).First;

    private static async Task TickAgentAsync(Scene scene, string agent)
    {
        await AgentBox(scene, agent).ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(AgentBox(scene, agent).Locator("input[type=checkbox]"), pauseAfter: 600);
    }

    private static async Task GoToSchedulesAsync(Scene scene) => await GoToCutAsync(scene, "Shift Schedules", "Calendars");

    // ---- 03-agent ---------------------------------------------------------------------------------------------

    private static async Task AgentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tools-1", async () =>
        {
            await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.PauseAsync(400);
            await ClickCutAsync(scene, ListRow(scene, "Workforce assistant").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(400);
            await TabAsync(scene, "Capabilities");
            await scene.PauseAsync(300);
            var search = scene.Page.Locator("input[placeholder='Search agents...']").First;
            await scene.ClickAsync(search, pauseAfter: 200);
            await scene.TypeAsync(search, "workforce", 60);
            await scene.PauseAsync(900);
            await ShowManyAsync(scene, 1200, AgentBox(scene, "Workforce Requests Agent"));
            await ShowManyAsync(scene, 4200, AgentBox(scene, "Workforce Scheduling Agent"));
        });

        await scene.StepAsync("tools-2", async () =>
        {
            var tools = Heading(scene, "Workforce");
            await tools.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            foreach (var name in new[] { "List shift schedules", "Create shift schedule", "Fill shift schedule", "Publish shift schedule", "Find cover", "Post open shift" })
            {
                var item = scene.Page.GetByText(name, new() { Exact = true }).First;

                if (await item.CountAsync() > 0)
                {
                    await item.ScrollIntoViewIfNeededAsync();
                    await scene.HighlightAsync(item, padding: 3);
                    await scene.PauseAsync(650);
                    await scene.ClearHighlightsAsync();
                }
            }

            await AgentBox(scene, "Workforce Scheduling Agent").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(300);
            await TickAgentAsync(scene, "Workforce Scheduling Agent");
            var note = scene.Page.GetByText("hidden because an agent").First;

            if (await note.CountAsync() > 0)
            {
                await ShowManyAsync(scene, 2600, note);
            }

            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1500);
        });
    }

    // ---- 04-draft ---------------------------------------------------------------------------------------------

    private static async Task DraftAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("draft-1", async () =>
        {
            await GoToSchedulesAsync(scene);
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "draft-1a", "List every shift template and every coverage requirement, for all teams.");
            await AskAndWaitAsync(scene, "draft-1b", "Which schedules does Service Desk have?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("draft-2", async () =>
        {
            await AskAndWaitAsync(scene, "draft-2", $"Start a one-week schedule for Service Desk from {W3}. Give Jamie Chen a shift every weekday from the Day template.");
            await scene.PauseAsync(1200);
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await ShowManyAsync(scene, 2400, ScheduleRow(scene, "Draft"));
            await OpenWidgetAsync(scene, newChat: false);
        });

        await scene.StepAsync("draft-3", async () =>
        {
            await AskAndWaitAsync(scene, "draft-3", "Fill the rest of that draft with the auto-scheduler against the coverage.");
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("draft-4", async () =>
        {
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ClickCutAsync(scene, ScheduleRow(scene, "Draft").Locator("a").Filter(new() { HasTextRegex = Exact("Plan") }).First);
            await scene.PauseAsync(1200);
            var badge = scene.Page.Locator(".badge").Filter(new() { HasTextRegex = new Regex("Draft") }).First;
            await ShowManyAsync(scene, 2200, badge);
            var coverage = scene.Page.GetByText("Coverage", new() { Exact = true }).First;

            if (await coverage.CountAsync() > 0)
            {
                await ShowManyAsync(scene, 2600, coverage.Locator("xpath=ancestor::tr[1]"));
            }
        });
    }

    // ---- 05-publish -------------------------------------------------------------------------------------------

    private static async Task PublishAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await GoToSchedulesAsync(scene);
        await ClickCutAsync(scene, ScheduleRow(scene, "Draft").Locator("a").Filter(new() { HasTextRegex = Exact("Plan") }).First);
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pub-1", async () =>
        {
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "pub-1", "Does the draft for January 4, 2027 break any labor rules?");
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("pub-2", async () =>
        {
            await AskUntilApprovalAsync(scene, "pub-2", "Publish the draft schedule for January 4, 2027.");
            await ShowManyAsync(scene, 1500, Widget(scene).Locator("button").Filter(new() { HasTextString = "Deny" }).First);
            await ApproveAndWaitAsync(scene, "pub-2");
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("pub-3", async () =>
        {
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            var badge = scene.Page.Locator(".badge").Filter(new() { HasTextRegex = new Regex("Published") }).First;
            await ShowManyAsync(scene, 2200, badge);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("Team Calendar") }).First);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextRegex = Exact("Week") }).First, pauseAfter: 900);
            var next = scene.Page.Locator("xpath=//button[normalize-space()='Today']/preceding::button[1]");

            for (var i = 0; i < 3; i++)
            {
                await scene.ClickAsync(next, pauseAfter: 900);
            }

            await scene.PauseAsync(3000);
        });
    }

    // ---- 06-cover ---------------------------------------------------------------------------------------------

    private static async Task CoverAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cover-1", async () =>
        {
            await GoToSchedulesAsync(scene);
            await scene.PauseAsync(800);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "cover-1", $"Jamie Chen can't work on {W1}. Who can cover his shift?");
            await scene.PauseAsync(2400);
        });

        await scene.StepAsync("cover-2", async () =>
        {
            await AskAndWaitAsync(scene, "cover-2", "Give the shift to Sofia Reyes. Jamie asked for it; the reason is a family emergency.");
            await scene.PauseAsync(2400);
        });

        await scene.StepAsync("cover-3", async () =>
        {
            await CloseWidgetAsync(scene);
            var row = ScheduleRow(scene, "12/21/2026");
            await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextString = "Change Log" }).First);
            await scene.PauseAsync(1000);
            await ShowManyAsync(scene, 3600, ScheduleRow(scene, "Reassigned"));
        });

        await scene.StepAsync("cover-4", async () =>
        {
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "cover-4", $"Who is working on {W1} at 13:00?");
            await scene.PauseAsync(2600);
        });
    }

    // ---- 07-open ----------------------------------------------------------------------------------------------

    private static async Task OpenAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("open-1", async () =>
        {
            await GoToCutAsync(scene, "Open Shifts", "Calendars");
            await scene.PauseAsync(800);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "open-1", $"Post an open shift for Service Desk on {Sat1} from 10:00 to 14:00, with the note: Saturday phone line.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ShowManyAsync(scene, 2800, ScheduleRow(scene, "Sat 26 Dec"));
        });

        await scene.StepAsync("open-2", async () =>
        {
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "open-2", "Who can take it? Give it to Daniel Okafor.");
            await scene.PauseAsync(1500);
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            var filter = scene.Page.Locator("select").Filter(new() { Has = scene.Page.Locator("option", new() { HasTextString = "Filled" }) }).First;
            await scene.MoveToAsync(filter);
            await scene.PauseAsync(300);
            await scene.WaitForNavigationAsync(async () => await filter.SelectOptionAsync(new SelectOptionValue { Label = "Filled" }));
            await scene.PauseAsync(1200);
            await ClickCutAsync(scene, ScheduleRow(scene, "Sat 26 Dec").Locator("a").Filter(new() { HasTextRegex = Exact("View") }).First);
            await scene.PauseAsync(2600);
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
            await ClickCutAsync(scene, scene.Page.Locator("a[href*='Roles/Edit/Shift']").Last);
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "Access AI agent");
            var row = PermissionRow(scene, "Access AI agent - Workforce Scheduling Agent");
            await ShowManyAsync(scene, 1800, row);
            await scene.ClickAsync(row.Locator("input[type=checkbox]").First, pauseAfter: 1500);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await SearchPermissionsAsync(scene, "team schedules");
            await ShowManyAsync(scene, 2400, PermissionRow(scene, "Plan team schedules"), PermissionRow(scene, "Publish team schedules"));
            await SearchPermissionsAsync(scene, "open shifts");
            await ShowManyAsync(scene, 2000, PermissionRow(scene, "Manage open shifts"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1500);
        });
    }
}

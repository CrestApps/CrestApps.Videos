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

    private static async Task TickAgentAsync(Scene scene, string agent)
    {
        await AgentBox(scene, agent).ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(AgentBox(scene, agent).Locator("input[type=checkbox]"), pauseAfter: 600);
    }

    // ---- 03-agents --------------------------------------------------------------------------------------------

    private static async Task AgentsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ag-1", async () =>
        {
            await EditProfileAsync(scene, "Contoso staff assistant");
            await AgentBox(scene, "Calendar Agent").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2200, AgentBox(scene, "Calendar Agent"), AgentBox(scene, "Calendar Setup Agent"));
            await TickAgentAsync(scene, "Calendar Agent");
            await TickAgentAsync(scene, "Calendar Setup Agent");
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("ag-2", async () =>
        {
            await EditProfileAsync(scene, "Contoso website assistant");
            await TickAgentAsync(scene, "Visitor Help Agent");
            await ShowManyAsync(scene, 2200, AgentBox(scene, "Visitor Help Agent"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("ag-3", async () =>
        {
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "Anonymous").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "Access AI agent");
            await scene.ClickAsync(PermissionRow(scene, "Access AI agent - Visitor Help Agent").Locator("input[type=checkbox]:not([disabled])"), pauseAfter: 1400);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });
    }

    // ---- 04-meetings ------------------------------------------------------------------------------------------

    private static async Task MeetingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cal-1", async () =>
        {
            await GoToCutAsync(scene, "Calendar", "Calendars");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "cal-1", "What is on my calendar tomorrow, Tuesday 15 December 2026?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("cal-2", async () =>
        {
            await AskAndWaitAsync(scene, "cal-2", "When are Priya Patel and I both free for 30 minutes between 12:00 and 17:00 on Tuesday 15 December 2026? Use the offset -05:00.");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("cal-3", async () =>
        {
            await AskAndWaitAsync(scene, "cal-3", "Book 14:00 to 14:30 on Tuesday 15 December 2026 as Quarterly review and invite Priya Patel. Use the offset -05:00.");
            await CloseWidgetAsync(scene);
            await scene.OpenAsync("/Admin/calendar?date=2026-12-15");
            await scene.PauseAsync(1500);
            var meeting = scene.Page.GetByText("Quarterly").First;
            await meeting.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2600, meeting);
        });

        await scene.StepAsync("cal-4", async () =>
        {
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "cal-4", "Move Quarterly review to 15:00.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await scene.PauseAsync(1500);
            var moved = scene.Page.GetByText("Quarterly").First;
            await moved.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2800, moved);
        });
    }

    // ---- 05-appointments --------------------------------------------------------------------------------------

    private static async Task AppointmentsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("apt-1", async () =>
        {
            await GoToCutAsync(scene, "Appointments", "Calendars");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "apt-1", "Which appointments are booked this week, 14 to 20 December 2026?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("apt-1b", async () =>
        {
            await AskUntilApprovalAsync(scene, "apt-1b", "Jamie Chen confirmed her Consultation. Mark it confirmed.");
            await ApproveAndWaitAsync(scene, "apt-1b");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ShowManyAsync(scene, 2600, ListRow(scene, "Jamie Chen"));
        });

        await scene.StepAsync("apt-2", async () =>
        {
            await GoToCutAsync(scene, "Waitlist", "Calendars");
            await scene.PauseAsync(2000);
            await GoToCutAsync(scene, "Appointments", "Calendars");
            await scene.PauseAsync(1500);
        });
    }

    // ---- 06-setup ---------------------------------------------------------------------------------------------

    private static async Task SetupAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await GoToCutAsync(scene, "Manage Calendars", "Calendars");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskUntilApprovalAsync(scene, "set-1", "Create a General calendar called Showroom and share it with the Editor role, read only.");
            await ApproveAndWaitAsync(scene, "set-1");
            await AllowAnotherAsync(scene, "set-1b");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ShowManyAsync(scene, 2600, ListRow(scene, "Showroom"));
        });

        await scene.StepAsync("set-2", async () =>
        {
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "set-2", "Create an appointment type called Product demo that lasts 45 minutes.");
            await CloseWidgetAsync(scene);
            await GoToCutAsync(scene, "Appointment Types", "Calendars");
            await ShowManyAsync(scene, 2600, ListRow(scene, "Product demo"));
        });

        await scene.StepAsync("set-3", async () =>
        {
            await GoToCutAsync(scene, "Scheduling Resources", "Calendars");
            await scene.PauseAsync(3000);
        });
    }

    // After the first Allow, the assistant may ask again for the next step (save, then share): click Allow if a card shows.
    private static async Task AllowAnotherAsync(Scene scene, string step)
    {
        var allow = scene.Page.Locator("#AiAdminWidget_Container button").Filter(new() { HasTextRegex = Exact("Allow") });

        if (await allow.CountAsync() > 0 && await allow.Last.IsVisibleAsync())
        {
            await ApproveAndWaitAsync(scene, step);
        }
    }

    // ---- 07-visitors ------------------------------------------------------------------------------------------

    private static async Task VisitorsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("vis-1", async () =>
        {
            await GoToCutAsync(scene, "Contoso website assistant", "Artificial Intelligence");
            await scene.PauseAsync(1200);
            await AskFullPageAsync(scene, "vis-1", "I would like to book a Consultation on Thursday afternoon, 17 December 2026. What times are open?");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("vis-2", async () =>
        {
            await AskFullPageAsync(scene, "vis-2", "The first one, please. My name is Marcus Hill, marcus.hill@example.com, 555-0127.");
            await scene.PauseAsync(1500);
            await GoToCutAsync(scene, "Appointments", "Calendars");
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 2600, ListRow(scene, "Marcus Hill"));
        });
    }
}

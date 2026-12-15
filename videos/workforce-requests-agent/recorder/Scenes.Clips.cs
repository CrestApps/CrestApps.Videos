using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator ItemRow(Scene scene, string text) => scene.Page.Locator("li.item").Filter(new() { HasTextString = text }).First;

    private static async Task TickAgentAsync(Scene scene, string agent)
    {
        await AgentBox(scene, agent).ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(AgentBox(scene, agent).Locator("input[type=checkbox]"), pauseAfter: 600);
    }

    // Workforce, Time Management, then the item (each menu is opened when it is closed).
    private static async Task GoToTimeAsync(Scene scene, string item)
    {
        var link = scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(item) + "\\s*$") }).First;

        if (!await link.IsVisibleAsync())
        {
            var management = scene.Page.Locator("#left-nav").GetByText("Time Management", new() { Exact = true }).First;

            if (!await management.IsVisibleAsync())
            {
                await scene.ClickAsync(scene.Page.Locator("#left-nav").GetByText("Workforce", new() { Exact = true }).First, pauseAfter: 700);
            }

            await scene.ClickAsync(management, pauseAfter: 700);
        }

        await scene.ClickAndWaitForNavigationAsync(link);
        await scene.PauseAsync(1000);
    }

    private static async Task FilterStatusAsync(Scene scene, string status)
    {
        var filter = scene.Page.Locator("select").Filter(new() { Has = scene.Page.Locator("option", new() { HasTextString = status }) }).First;
        await scene.MoveToAsync(filter);
        await scene.PauseAsync(300);
        await scene.WaitForNavigationAsync(async () => await filter.SelectOptionAsync(new SelectOptionValue { Label = status }));
        await scene.PauseAsync(1500);
    }

    private static async Task GoToWorkerTimeOffAsync(Scene scene, string worker)
    {
        await GoToCutAsync(scene, "All Staff", "Staff");
        await scene.PauseAsync(700);
        var row = ItemRow(scene, worker);
        await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 700);
        await ClickCutAsync(scene, row.Locator("a").Filter(new() { HasTextRegex = Exact("Time Off") }).First);
        await scene.PauseAsync(900);
    }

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
            await scene.TypeAsync(search, "requests", 60);
            await scene.PauseAsync(900);
            await ShowManyAsync(scene, 5200, AgentBox(scene, "Workforce Requests Agent"));
        });

        await scene.StepAsync("tools-2", async () =>
        {
            var tools = Heading(scene, "Workforce");
            await tools.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            foreach (var name in new[] { "List time-off requests", "Decide time-off request", "Get worker time off", "Adjust time-off balance", "Assign time-off policy", "List shift trades" })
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

            await AgentBox(scene, "Workforce Requests Agent").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(300);
            await TickAgentAsync(scene, "Workforce Requests Agent");
            var note = scene.Page.GetByText("hidden because an agent").First;

            if (await note.CountAsync() > 0)
            {
                await ShowManyAsync(scene, 2600, note);
            }

            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1500);
        });
    }

    // ---- 04-requests ------------------------------------------------------------------------------------------

    private static async Task RequestsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("req-1", async () =>
        {
            await GoToTimeAsync(scene, "Time-Off Requests");
            await scene.PauseAsync(600);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "req-1", "What time-off requests are waiting for me?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("req-2", async () =>
        {
            await AskAndWaitAsync(scene, "req-2", "How much vacation does Jamie Chen have?");
            await scene.PauseAsync(2400);
        });

        await scene.StepAsync("req-3", async () =>
        {
            await AskAndWaitAsync(scene, "req-3", "Approve Jamie Chen's request. Decline Daniel Okafor's with the note: Week 2 is short-staffed, please choose other days.");
            await scene.PauseAsync(1200);
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await FilterStatusAsync(scene, "Approved");
            await ShowManyAsync(scene, 1800, ItemRow(scene, "Jamie Chen"));
            await FilterStatusAsync(scene, "Declined");
            await ShowManyAsync(scene, 2200, ItemRow(scene, "Daniel Okafor"));
        });

        await scene.StepAsync("req-4", async () =>
        {
            await FilterStatusAsync(scene, "Approved");
            await ClickCutAsync(scene, ItemRow(scene, "Jamie Chen").Locator("a").Filter(new() { HasTextRegex = Exact("View") }).First);
            await scene.PauseAsync(1000);
            var card = scene.Page.GetByText("Shifts on these days").First;

            if (await card.CountAsync() > 0)
            {
                await ShowManyAsync(scene, 2600, card.Locator("xpath=ancestor::*[contains(@class,'card')][1]"));
            }

            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "req-4", "Who can cover Jamie Chen's shift on Thursday, December 31?");
            await scene.PauseAsync(2600);
        });
    }

    // ---- 05-balances ------------------------------------------------------------------------------------------

    private static async Task BalancesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("bal-1", async () =>
        {
            await GoToWorkerTimeOffAsync(scene, "Sofia Reyes");
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "bal-1", "Show me Sofia Reyes's time-off balances.");
            await scene.PauseAsync(2400);
        });

        await scene.StepAsync("bal-2", async () =>
        {
            await AskAndWaitAsync(scene, "bal-2", "Add 8 hours to Sofia Reyes's Vacation balance as an adjustment, note: worked the holiday.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await ShowManyAsync(scene, 2800, scene.Page.GetByText("worked the holiday").First);
        });

        await scene.StepAsync("bal-3", async () =>
        {
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "bal-3", "Which time-off policies are there? Give Sofia Reyes the Floating holiday policy from today, December 15, 2026.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await BlurToolResultsAsync(scene);
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(800);
            var policies = scene.Page.GetByText("Policies of their own").First;

            if (await policies.CountAsync() > 0)
            {
                await scene.HighlightAsync(policies.Locator("xpath=ancestor::*[contains(@class,'card')][1]"), padding: 3);
                await scene.PauseAsync(3200);
                await scene.ClearHighlightsAsync();
            }
        });
    }

    // ---- 06-trades --------------------------------------------------------------------------------------------

    private static async Task TradesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("trade-1", async () =>
        {
            await GoToCutAsync(scene, "Shift Trades", "Calendars");
            await scene.PauseAsync(1000);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "trade-1", "Jamie Chen called: he wants to give his shift on Monday, December 21 to Sofia Reyes. Offer it for him.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ShowManyAsync(scene, 2800, ItemRow(scene, "Jamie Chen"));
        });

        await scene.StepAsync("trade-2", async () =>
        {
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "trade-2", "Sofia agreed by phone. Accept the trade for her, then approve it.");
            await CloseWidgetAsync(scene);
            await ReloadAsync(scene);
            await ClickCutAsync(scene, ItemRow(scene, "Jamie Chen").Locator("a").Filter(new() { HasTextRegex = Exact("View") }).First);
            await scene.PauseAsync(3000);
        });
    }

    // ---- 07-permissions ---------------------------------------------------------------------------------------

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(700);
            await ClickCutAsync(scene, scene.Page.Locator("a[href*='Roles/Edit/Team']").Last);
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "Access AI agent");
            var row = PermissionRow(scene, "Access AI agent - Workforce Requests Agent");
            await ShowManyAsync(scene, 1800, row);
            await scene.ClickAsync(row.Locator("input[type=checkbox]").First, pauseAfter: 1500);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await SearchPermissionsAsync(scene, "approve time off");
            await ShowManyAsync(scene, 1800, PermissionRow(scene, "Approve time off"));
            await SearchPermissionsAsync(scene, "time-off");
            await ShowManyAsync(scene, 2600, PermissionRow(scene, "Adjust time-off balances"), PermissionRow(scene, "Manage time-off policies"));
            await SearchPermissionsAsync(scene, "shift trades");
            await ShowManyAsync(scene, 2000, PermissionRow(scene, "Approve shift trades"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1500);
        });
    }
}

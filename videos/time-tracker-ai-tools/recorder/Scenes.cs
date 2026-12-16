using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Time Tracker AI tools" video. They run in order on one copy of the site (restore seeded), with live
/// answers from the model: 04-clock leaves Sofia clocked out, 05-manage fixes and deletes some of her entries.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-tools", ToolsAsync),
        ("04-clock", ClockAsync),
        ("05-manage", ManageAsync),
        ("06-permissions", PermissionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator ToolRow(Scene scene, string title) => scene.Page.Locator("div.tool-item").Filter(new() { HasTextString = title }).First;

    // The page behind the panel: opens it off camera, with the tool results blurred and the panel ready.
    private static async Task OpenPageWithChatAsync(Scene scene, string path, bool newChat)
    {
        await scene.OffCameraAsync(() => scene.Page.GotoAsync(BaseUrl + path));
        await scene.PauseAsync(600);
        await BlurToolResultsAsync(scene);
        await OpenWidgetAsync(scene, newChat);
    }

    // ---- 03-tools (admin) ---------------------------------------------------------------------------------------

    private static async Task ToolsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tools-1", async () =>
        {
            await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "Time assistant").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(500);
            await TabAsync(scene, "Capabilities");
            var search = scene.Page.Locator("input[placeholder^='Search tools']").First;
            await search.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "time", 90);
            await scene.PauseAsync(1200);
            await scene.Page.GetByRole(AriaRole.Heading, new() { Name = "Time Tracker", Exact = true }).First.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("tools-2", async () =>
        {
            await ShowManyAsync(scene, 3200, ToolRow(scene, "My time status"));
            await ShowManyAsync(scene, 3200, ToolRow(scene, "Clock my time"));
        });

        await scene.StepAsync("tools-3", async () =>
        {
            foreach (var title in new[] { "List time entries", "Get time totals", "Save time entry", "Delete time entry" })
            {
                await ShowManyAsync(scene, 1300, ToolRow(scene, title));
            }

            var all = scene.Page.GetByText("Select All in Time Tracker", new() { Exact = true }).First;
            await all.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(all, pauseAfter: 1100);
            var search = scene.Page.Locator("input[placeholder^='Search tools']").First;
            await search.FillAsync("");
            await scene.Page.EvaluateAsync("() => document.querySelector(\"input[placeholder^='Search tools']\").dispatchEvent(new Event('input', { bubbles: true }))");
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Save") }).Last);
            await scene.PauseAsync(1200);
        });
    }

    // ---- 04-clock (sofia.garcia) --------------------------------------------------------------------------------

    private static async Task ClockAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "sofia.garcia");
        await scene.OpenAsync("/Admin/time/my");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("clock-1", async () =>
        {
            await ShowManyAsync(scene, 1800, scene.Page.Locator("div.card").Filter(new() { HasTextString = "Now" }).First);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "clock-1", "Am I clocked in?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1400);
        });

        await scene.StepAsync("clock-2", async () =>
        {
            await AskAndWaitAsync(scene, "clock-2", "Clock me in to Work.");
            await ReloadAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 2600, scene.Page.Locator("div.card").Filter(new() { HasTextString = "Now" }).First);
        });

        await scene.StepAsync("clock-3", async () =>
        {
            await AskAndWaitAsync(scene, "clock-3a", "Switch me to Lunch.");
            await ReloadAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await ShowManyAsync(scene, 2200, scene.Page.Locator("div.card").Filter(new() { HasTextString = "Now" }).First);
            await AskAndWaitAsync(scene, "clock-3b", "Clock me out.");
            await ReloadAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await ShowManyAsync(scene, 2200, scene.Page.Locator("div.card").Filter(new() { HasTextString = "Now" }).First);
            await ShowManyAsync(scene, 2600, scene.Page.Locator("div.card").Filter(new() { HasTextString = "This week" }).Last);
        });
    }

    // ---- 05-manage (marcus.hill) --------------------------------------------------------------------------------

    private static async Task ManageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "marcus.hill");
        await scene.OpenAsync("/Admin/time/entries");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("mgr-1", async () =>
        {
            var search = scene.Page.Locator("input[placeholder^='Search by user']").First;
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "sofia", 90);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.PauseAsync(1500);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "mgr-1", "How many hours did Sofia Garcia work this week?");
            await scene.PauseAsync(1600);
        });

        await scene.StepAsync("mgr-2", async () =>
        {
            await AskAndWaitAsync(scene, "mgr-2", "Show me Sofia Garcia's time entries of yesterday.");
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("mgr-3", async () =>
        {
            await AskAndWaitAsync(scene, "mgr-3", "Her last entry yesterday should end at 17:00.");

            // The assistant asks why when it is not said: answer.
            var text = await Widget(scene).InnerTextAsync();
            var reply = text[(text.LastIndexOf("ASSISTANT", StringComparison.OrdinalIgnoreCase) + 1)..];

            if (reply.Contains("reason", StringComparison.OrdinalIgnoreCase) && !reply.Contains("17:00", StringComparison.Ordinal))
            {
                await AskAndWaitAsync(scene, "mgr-3b", "She forgot to clock out.");
            }

            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("mgr-4", async () =>
        {
            await ReloadAsync(scene);
            await CloseWidgetAsync(scene);
            var row = scene.Page.Locator("li").Filter(new() { HasTextString = "Tue 15 Dec" }).Filter(new() { HasTextString = "Changed" }).First;
            await ShowManyAsync(scene, 2000, row);
            var badge = row.Locator(".badge").Filter(new() { HasTextString = "Changed" }).First;
            await scene.MoveToAsync(badge);
            await scene.PauseAsync(2400);
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            var reason = scene.Page.Locator("span.ocat-label").Filter(new() { HasTextString = "Changed before" }).First.Locator("xpath=ancestor::*[contains(@class,'ocat-card')][1]");
            await reason.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 3000, reason);
            await scene.OffCameraAsync(() => scene.Page.GotoAsync(BaseUrl + "/Admin/time/entries?search=sofia"));
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 2400, scene.Page.Locator("a, button").Filter(new() { HasTextRegex = Exact("Add Time") }).First);
        });

        await scene.StepAsync("mgr-5", async () =>
        {
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: false);
            await AskUntilApprovalAsync(scene, "mgr-5", "Delete Sofia Garcia's Training entry of Monday morning. It was a test.");
            await ApproveAndWaitAsync(scene, "mgr-5");
            await scene.PauseAsync(1600);
            await ReloadAsync(scene);
            await scene.PauseAsync(1600);
        });
    }

    // ---- 06-permissions (admin) ---------------------------------------------------------------------------------

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "Time staff").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "Access AI tool");
            await ShowManyAsync(scene, 2800, PermissionRow(scene, "Access AI tool - getMyTimeStatus"), PermissionRow(scene, "Access AI tool - clockMyTime"));
            await SearchPermissionsAsync(scene, "Query AI profile");
            await ShowManyAsync(scene, 2600, PermissionRow(scene, "Query AI profile - Time assistant"));
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await SearchPermissionsAsync(scene, "time");
            await ShowManyAsync(scene, 4200, PermissionRow(scene, "Track one's own time"), PermissionRow(scene, "View anyone's time and the time report"), PermissionRow(scene, "Edit anyone's time"), PermissionRow(scene, "Manage time stages and categories"));
        });
    }
}

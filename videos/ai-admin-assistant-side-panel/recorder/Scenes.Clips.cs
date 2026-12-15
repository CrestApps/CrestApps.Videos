using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string SaleTitle = "Spring sale";

    private static ILocator Edge(Scene scene) => scene.Page.Locator(".ai-chat-widget-offcanvas-resizer");

    private static async Task EditSaleAsync(Scene scene)
    {
        await GoToCutAsync(scene, "Content Items", "Content");
        await scene.PauseAsync(700);
        var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = SaleTitle }).First;
        await ClickCutAsync(scene, row.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
        await scene.PauseAsync(900);
    }

    private static async Task DragEdgeAsync(Scene scene, int pixels)
    {
        var (x, y) = await scene.CenterOfAsync(Edge(scene));
        await scene.DragAsync(Edge(scene), x - pixels, y);
        await scene.PauseAsync(700);
    }

    // ---- 03-settings ------------------------------------------------------------------------------------------

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await GoToCutAsync(scene, "Artificial Intelligence", "Settings");
            await scene.PauseAsync(900);
            var profile = scene.Page.Locator("#ISite_AIChatAdminWidgetSettings_ProfileId");
            await profile.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2400, Field(scene, "ISite_AIChatAdminWidgetSettings_ProfileId"));
        });

        await scene.StepAsync("set-2", async () =>
        {
            var mode = scene.Page.Locator("#ISite_AIChatAdminWidgetSettings_DisplayMode");
            await mode.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 3200, Field(scene, "ISite_AIChatAdminWidgetSettings_DisplayMode"));
        });

        await scene.StepAsync("set-3", async () =>
        {
            await scene.SelectAsync(scene.Page.Locator("#ISite_AIChatAdminWidgetSettings_DisplayMode"), "Offcanvas", pauseAfter: 900);
            await ShowManyAsync(scene, 2200, Field(scene, "ISite_AIChatAdminWidgetSettings_DisplayMode"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1200);
        });
    }

    // ---- 04-panel ---------------------------------------------------------------------------------------------

    private static async Task PanelAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pan-1", async () =>
        {
            await EditSaleAsync(scene);
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_Toggle"), pauseAfter: 1800);
        });

        await scene.StepAsync("pan-2", async () =>
        {
            await ScrollByAsync(scene, 240);
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 2600, scene.Page.Locator("button[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Publish") }).First);
        });

        await scene.StepAsync("pan-3", async () =>
        {
            await DragEdgeAsync(scene, 200);
            await scene.PauseAsync(900);
            await scene.ClickAsync(Edge(scene), pauseAfter: 400);
            for (var i = 0; i < 3; i++)
            {
                await scene.Page.Keyboard.PressAsync("ArrowLeft");
                await scene.PauseAsync(450);
            }

            await scene.Page.Keyboard.PressAsync("ArrowRight");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("pan-4", async () =>
        {
            await ShowManyAsync(scene, 1800, scene.Page.Locator("#AiAdminWidget_RestoreSize"));
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_RestoreSize"), pauseAfter: 1600);
        });

        await scene.StepAsync("pan-5", async () =>
        {
            await DragEdgeAsync(scene, 150);
            await GoToCutAsync(scene, "Content Items", "Content");
            await scene.PauseAsync(2200);
            await CloseWidgetAsync(scene);
            await scene.PauseAsync(1200);
        });
    }

    // ---- 05-work ----------------------------------------------------------------------------------------------

    private static async Task WorkAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("wrk-1", async () =>
        {
            await EditSaleAsync(scene);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAsync(scene, "What is this page about?");
        });

        await scene.StepAsync("wrk-2", async () =>
        {
            await WaitForAnswerAsync(scene, "wrk-2");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("wrk-3", async () =>
        {
            await AskAndWaitAsync(scene, "wrk-3", "Suggest three shorter titles for it, under six words each.");
            await scene.PauseAsync(1200);
            var title = scene.Page.Locator("input[id$='TitlePart_Title'], input[name='TitlePart.Title']").First;
            await SetAsync(scene, title, "Spring sale on garden tools");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Publish") }).First);
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("wrk-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_NewChat"), pauseAfter: 1400);
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_ShowHistory"), pauseAfter: 1400);
            await scene.ClickAsync(scene.Page.Locator(".chat-session-history-item").Filter(new() { HasTextString = "page" }).First, pauseAfter: 2400);
        });
    }
}

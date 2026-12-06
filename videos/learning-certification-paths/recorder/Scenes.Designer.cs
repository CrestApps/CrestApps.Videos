using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string WorkflowName = "Certification automation";

    private static ILocator Node(Scene scene, string title)
        => scene.Page.Locator(".wfd-node").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title), RegexOptions.Multiline) }).First;

    private static ILocator Panel(Scene scene) => scene.Page.Locator(".wfd-activity-panel").First;

    private static ILocator Category(Scene scene, string title)
        => scene.Page.Locator(".wfd-toolbox-category").Filter(new() { Has = scene.Page.Locator(".wfd-toolbox-category-title").Filter(new() { HasTextString = title }) }).First;

    private static ILocator ToolboxCard(Scene scene, string title)
        => scene.Page.Locator(".wfd-toolbox-card").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\b") }).First;

    private static async Task ShowToolboxAsync(Scene scene, string kind, string category)
    {
        await scene.ClickAsync(scene.Page.Locator(".wfd-toolbox-filters label, .wfd-toolbox-filters button").Filter(new() { HasTextRegex = new Regex("^\\s*" + kind + "\\s*$") }).First, pauseAfter: 700);
        await scene.ClickAsync(Category(scene, category).Locator(".wfd-toolbox-category-title"), pauseAfter: 900);
    }

    private static async Task OpenWorkflowAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(RowOf(scene, WorkflowName).Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Edit\\s*$") }).First);
        await scene.Page.Locator(".wfd-toolbox-category").First.WaitForAsync();
        await scene.PauseAsync(1200);
    }

    // The designer saves a draft by itself; waits until it says so.
    private static async Task SavedAsync(Scene scene)
    {
        await scene.Page.GetByText("Saved", new() { Exact = true }).First.WaitForAsync(new() { Timeout = 20000 });
    }

    private static async Task AddNextAsync(Scene scene, string fromNode, string outcome, string title)
    {
        var button = Node(scene, fromNode).Locator("button").Filter(new() { HasTextString = outcome }).First;
        await scene.ClickAsync(button, pauseAfter: 900);
        var search = scene.Page.Locator("input[placeholder*='Search activities']").Last;
        await scene.TypeAsync(search, title, delay: 35);
        await scene.PauseAsync(600);
        var option = scene.Page.Locator("[role=option]").Filter(new() { HasTextString = title }).First;

        try { await option.WaitForAsync(new() { Timeout = 6000 }); }
        catch (TimeoutException)
        {
            File.WriteAllText(Path.Combine(Root, "dbg-menu.txt"), string.Join("\n", await scene.Page.Locator("[role=option]").AllInnerTextsAsync()));
            await scene.Page.ScreenshotAsync(new() { Path = Path.Combine(Root, "dbg-menu.png") });
            throw;
        }

        await scene.ClickAsync(option, pauseAfter: 1500);
    }

}

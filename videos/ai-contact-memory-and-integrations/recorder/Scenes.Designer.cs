using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// Helpers for the workflow designer (a palette of activities on the left, a canvas, a drawer below the canvas) and the
/// admin pages around it.
/// </summary>
public static partial class Scenes
{
    private static ILocator Drawer(Scene scene) => scene.Page.Locator(".wfd-activity-panel");

    private static ILocator Nodes(Scene scene) => scene.Page.Locator(".wfd-node");

    private static ILocator Node(Scene scene, string text) => scene.Page.Locator(".wfd-node").Filter(new() { HasTextString = text }).First;

    // Gives the canvas room: the left menu is compact, and the Variables panel on the right is folded.
    private static async Task PrepareDesignerAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await Task.Delay(400);
        var toggle = scene.Page.Locator(".wfd-panel-toggle").First;

        if (await toggle.CountAsync() > 0 && await scene.Page.Locator(".wfd-panel-body").First.IsVisibleAsync())
        {
            await toggle.ClickAsync();
            await Task.Delay(500);
        }
    }


    // Opens a workflow's designer before the capture starts: the menu is compact, the Variables panel is folded and the
    // activity panel below the canvas is tall enough for a form.
    private static async Task OpenDesignerAsync(Scene scene, string workflowName)
    {
        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.Page.EvaluateAsync("() => localStorage.setItem('orchardcore:workflows-designer:activity-panel-height', '400')");
        var href = await scene.Page.Locator("a[href*='/Admin/Workflows/Types/Edit/']").Filter(new() { HasTextString = workflowName }).First.GetAttributeAsync("href");
        await scene.OpenAsync(href.Replace(BaseUrl, string.Empty));
        await PrepareDesignerAsync(scene);
        await Task.Delay(600);
    }

    private static async Task CompactMenuAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await Task.Delay(400);
    }

    // Types into the palette's search box, then drags the first card onto the canvas at (x, y) of the page.
    private static async Task DropActivityAsync(Scene scene, string search, double x, double y)
    {
        var box = scene.Page.Locator("#wfd-toolbox-search");
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, search, delay: 22);
        await Task.Delay(300);
        var card = scene.Page.Locator(".wfd-toolbox-card").First;
        await scene.DragAsync(card, x, y);
        await Task.Delay(700);
    }

    private static async Task ApplyAsync(Scene scene)
    {
        await scene.ClickAsync(Drawer(scene).GetByRole(AriaRole.Button, new() { Name = "Apply", Exact = true }), pauseAfter: 700);
    }

    private static async Task CloseDrawerAsync(Scene scene)
    {
        await scene.ClickAsync(Drawer(scene).Locator("button[title='Close the activity panel']"), pauseAfter: 500);
    }

    private static async Task OpenNodeEditorAsync(Scene scene, ILocator node)
    {
        await scene.ClickAsync(node.Locator(".wfd-node-edit"), pauseAfter: 900);
    }

    private static async Task ConnectAsync(Scene scene, ILocator port, ILocator target)
    {
        await scene.DragToAsync(port, target);
        await Task.Delay(500);
    }

    private static ILocator Port(ILocator node, string label) => node.Locator(".wfd-port").Filter(new() { HasTextString = label }).First;

    // Opens the page of a workflow from the list, by its name.
    private static async Task EditWorkflowAsync(Scene scene, string name)
    {
        var row = scene.Page.Locator("tr, li, .list-group-item, .card").Filter(new() { HasTextString = name }).Last;
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"a[href*='/Admin/Workflows/Types/Edit/']").Filter(new() { HasTextString = name }).First);
        await scene.PauseAsync(600);
    }

    private static async Task<string> ProfileIdAsync(IPage page, string baseUrl)
    {
        await page.GotoAsync(baseUrl + "/Admin/ai/profiles");
        var href = await page.Locator("a[href*='/Admin/ai/profile/edit/']").First.GetAttributeAsync("href");

        return href[(href.LastIndexOf('/') + 1)..];
    }

    private static async Task SaveFormAsync(Scene scene)
    {
        var save = scene.Page.Locator("button:has-text('Save')").Last;
        await scene.Page.EvaluateAsync("() => window.scrollTo(0, document.body.scrollHeight)");
        await scene.ClickAsync(save, pauseAfter: 600);
    }
}

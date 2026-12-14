using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // ---- The workflow editor ----------------------------------------------------------------------------------

    private static ILocator Toolbox(Scene scene) => scene.Page.Locator("#wfd-toolbox-search");

    // A card of the Activities list.
    private static ILocator Card(Scene scene, string title) => scene.Page.Locator($"button[aria-label='Add {title}']").First;

    private static ILocator NodeSettings(Scene scene, string title) => scene.Page.Locator($"button[aria-label='Open the settings of {title}']").First;

    private static ILocator ActivityPanel(Scene scene) => scene.Page.Locator("button[aria-label='Close the activity panel']").First;

    private static async Task SearchActivitiesAsync(Scene scene, string text)
    {
        var box = Toolbox(scene);
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync(string.Empty);

        if (text.Length > 0)
        {
            await scene.TypeAsync(box, text, 25);
        }

        await scene.PauseAsync(600);
    }

    private static async Task ApplyAsync(Scene scene)
        => await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Apply", Exact = true }), pauseAfter: 900);

    // Scrolls the activity panel (it is short) so the field is in its middle.
    private static async Task CenterAsync(Scene scene, ILocator field)
    {
        await field.EvaluateAsync("e => e.scrollIntoView({ block: 'center', behavior: 'smooth' })");
        await scene.PauseAsync(900);
    }

    // Opens a picker of the panel (a selectpicker) and chooses the entries.
    private static async Task ChooseInPanelAsync(Scene scene, params string[] entries)
    {
        await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle:visible").Last, pauseAfter: 700);

        foreach (var entry in entries)
        {
            var item = scene.Page.Locator(".dropdown-menu.show li").Filter(new() { HasTextRegex = Exact(entry) }).First;
            await scene.ClickAsync(item, pauseAfter: 500);
        }

        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(400);
    }

    // ---- 03-work-order-events ---------------------------------------------------------------------------------

    private static async Task WorkOrderEventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("wf-1", async () =>
        {
            await GoToCutAsync(scene, "Workflows", "Design");
            await scene.PauseAsync(500);
            await ClickCutAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("Create Workflow") }).First);
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Thank the customer", 30);
            await scene.PauseAsync(500);
            await ClickCutAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Create and open" }).First);
            await Toolbox(scene).WaitForAsync();
            await scene.PauseAsync(700);
            await SearchActivitiesAsync(scene, "Work Order");
            await ShowManyAsync(scene, 380, scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Work Orders\\s*\\d") }).First);
            await ShowManyAsync(scene, 380, Card(scene, "Work Order Created"));
            await ShowManyAsync(scene, 380, Card(scene, "Work Order Status Changed"));
            await ShowManyAsync(scene, 380, Card(scene, "Work Order Completed"));
            await ShowManyAsync(scene, 380, Card(scene, "Work Order Service Level Warning"));
        });

        await scene.StepAsync("wf-2", async () =>
        {
            await scene.ClickAsync(Card(scene, "Work Order Completed"), pauseAfter: 1200);
            await CenterAsync(scene, scene.Page.Locator("button.dropdown-toggle:visible").Last);
            await ShowManyAsync(scene, 1000, scene.Page.GetByText("Work order types", new() { Exact = true }).First);
            await ChooseInPanelAsync(scene, "No heat");
            await ShowManyAsync(scene, 1200, scene.Page.Locator("button.dropdown-toggle:visible").Last);
            await ApplyAsync(scene);
        });

        await scene.StepAsync("wf-3", async () =>
        {
            await ShowManyAsync(scene, 2600, Card(scene, "Work Order Status Changed"));
            await ShowManyAsync(scene, 2600, Card(scene, "Work Order Service Level Warning"));
            await ShowManyAsync(scene, 1800, Card(scene, "Work Order Service Level Breached"));
        });

        await scene.StepAsync("wf-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button[aria-label^='Outcome Done']").First, pauseAfter: 600);
            var quick = scene.Page.Locator("input[id^='wfd-quick-add']");
            await scene.TypeAsync(quick, "Notify", 60);
            await scene.PauseAsync(300);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.PauseAsync(800);
            await scene.TypeAsync(scene.Page.Locator("#NotifyTask_Message"), "Thank you, your work order is complete.", 14);
            await ApplyAsync(scene);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Fit to content" }), pauseAfter: 500);
            await ShowManyAsync(scene, 700, scene.Page.Locator(".wfd-node").First, scene.Page.Locator(".wfd-node").Last);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true }), pauseAfter: 900);
        });

        await scene.StepAsync("wf-5", async () =>
        {
            await SearchActivitiesAsync(scene, "Service Agreement");
            await ShowManyAsync(scene, 8000, Card(scene, "Service Agreement Expiring"));
        });
    }

    // ---- 04-visit-events --------------------------------------------------------------------------------------

    private static async Task VisitEventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        // The clip starts in the editor of the workflow "Visit follow-up".
        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.WaitForNavigationAsync(async () => await scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Visit follow-up" }).Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First.ClickAsync());
        await Toolbox(scene).WaitForAsync();
        await scene.PauseAsync(1500);
        await scene.Page.GetByRole(AriaRole.Button, new() { Name = "Fit to content" }).ClickAsync();
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("vis-1", async () =>
        {
            await SearchActivitiesAsync(scene, "Visit");
            await ShowManyAsync(scene, 1800, Card(scene, "Visit Assigned"));
            await ShowManyAsync(scene, 900, Card(scene, "Visit Status Changed"));
            await ShowManyAsync(scene, 900, Card(scene, "Visit At Risk"));
        });

        await scene.StepAsync("vis-2", async () =>
        {
            await scene.ClickAsync(NodeSettings(scene, "Visit Status Changed"), pauseAfter: 1200);
            await CenterAsync(scene, scene.Page.Locator("button.dropdown-toggle:visible").Last);
            await ShowManyAsync(scene, 1800, scene.Page.GetByText("Statuses", new() { Exact = true }).First, scene.Page.Locator("button.dropdown-toggle:visible").Last);
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle:visible").Last, pauseAfter: 1000);
            await scene.Page.Locator(".dropdown-menu.show").Last.EvaluateAsync("e => e.scrollTo({ top: 400, behavior: 'smooth' })");
            await scene.PauseAsync(1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(ActivityPanel(scene), pauseAfter: 600);
        });

        await scene.StepAsync("vis-3", async () =>
        {
            await ShowManyAsync(scene, 2000, Card(scene, "Visit At Risk"));
            await scene.ClickAsync(NodeSettings(scene, "Visit At Risk"), pauseAfter: 1200);
            await ShowManyAsync(scene, 1400, scene.Page.Locator(".wfd-node").Nth(2));
            await scene.ClickAsync(ActivityPanel(scene), pauseAfter: 400);
        });

        await scene.StepAsync("vis-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("#left-nav a[href$='/Admin/work-orders']").First.EvaluateAsync("e => e.click()");
                await scene.Page.Locator("a").Filter(new() { HasTextString = "No heat upstairs" }).First.WaitForAsync();
                await scene.Page.Locator("a").Filter(new() { HasTextString = "No heat upstairs" }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            });

            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Complete", Exact = true }).Or(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Complete", Exact = true })).First, pauseAfter: 1200);
            await scene.PauseAsync(2200);
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(BaseUrl + "/Admin/Workflows/Instances"));
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 3500, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Thank the customer" }).First);
        });
    }

    // ---- 05-ai-tools ------------------------------------------------------------------------------------------

    private static ILocator ToolItem(Scene scene, string title)
        => scene.Page.Locator($".tool-item[data-tool-name='{title}']").First;

    private static async Task OpenProfileToolsAsync(Scene scene)
    {
        await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
        await scene.PauseAsync(400);
        await ClickCutAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Field service assistant" }).Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
        await scene.PauseAsync(400);
        await TabAsync(scene, "Capabilities");
    }

    private static async Task AiToolsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ai-1", async () =>
        {
            await OpenProfileToolsAsync(scene);
            var group = scene.Page.Locator(".tool-group[data-group-name='Field Service']").First;
            await group.EvaluateAsync("e => e.scrollIntoView({ block: 'start' })");
            await scene.PauseAsync(900);
            await ScrollByAsync(scene, -90, 3);
            await ShowManyAsync(scene, 3500, group.Locator("label").Filter(new() { HasTextString = "Select All in Field Service" }).First);
        });

        await scene.StepAsync("ai-2", async () =>
        {
            await ShowManyAsync(scene, 1700, ToolItem(scene, "Create a work order"));
            await ShowManyAsync(scene, 1700, ToolItem(scene, "Work order status"));
            await ShowManyAsync(scene, 1700, ToolItem(scene, "Summarize a work order"));
        });

        await scene.StepAsync("ai-3", async () =>
        {
            await ShowManyAsync(scene, 1900, ToolItem(scene, "Find a technician"));
            await ShowManyAsync(scene, 2300, ToolItem(scene, "Optimize and explain a day"));
            await ShowManyAsync(scene, 1700, ToolItem(scene, "Reschedule a visit"));
        });

        await scene.StepAsync("ai-4", async () =>
        {
            await ShowManyAsync(scene, 3500, ToolItem(scene, "Where is my technician"));
        });

        await scene.StepAsync("ai-5", async () =>
        {
            foreach (var title in new[] { "Work order status", "Find a technician", "Where is my technician" })
            {
                await scene.ClickAsync(ToolItem(scene, title).Locator("input[type=checkbox]"), pauseAfter: 600);
            }

            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("ai-6", async () =>
        {
            await OpenProfileToolsAsync(scene);
            var group = scene.Page.Locator(".tool-group[data-group-name='Field Service']").First;
            await group.EvaluateAsync("e => e.scrollIntoView({ block: 'start' })");
            await scene.PauseAsync(700);
            await ScrollByAsync(scene, 500, 10);
            await scene.PauseAsync(400);
            await ScrollByAsync(scene, 500, 10);
            await scene.PauseAsync(300);
            await scene.Page.Locator("input[placeholder='Search agents...']").EvaluateAsync("e => e.scrollIntoView({ block: 'center', behavior: 'smooth' })");
            await scene.PauseAsync(900);
            await ShowManyAsync(scene, 2500, scene.Page.Locator("div[data-agent-name='Work Orders Agent']").First, scene.Page.Locator("div[data-agent-name='Dispatch Agent']").First, scene.Page.Locator("div[data-agent-name='Field Service Setup Agent']").First);
        });
    }
}

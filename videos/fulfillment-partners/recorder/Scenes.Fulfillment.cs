using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator Message(Scene scene, string text)
        => scene.Page.GetByText(text).First;

    private static ILocator Visible(Scene scene, string selector, string text)
        => scene.Page.Locator(selector).Filter(new() { HasTextString = text }).Locator("visible=true").First;

    // ----- 03-enable -----

    private static async Task EnableAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        // The Features page is slow the first time: it is opened once before the capture.
        await scene.OpenAsync("/Admin/Features");
        await scene.PauseAsync(800);
        await scene.Page.GotoAsync(BaseUrl + "/Admin", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("on-1", async () =>
        {
            var tools = SideLink(scene, "Tools");
            if (await tools.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(tools, pauseAfter: 700);
            }

            // The page of all the features is slow to open: that wait is cut.
            var features = SideLinkLast(scene, "Features");
            await scene.MoveToAsync(features);
            await scene.PauseAsync(500);
            await scene.OffCameraAsync(async () => await scene.WaitForNavigationAsync(async () => await features.ClickAsync()), 300);
            await scene.PauseAsync(600);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "Fulfillment", delay: 70);
            await scene.PauseAsync(1200);
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "CrestApps.OrchardCore.Fulfillment" }).First;
            await ShowAsync(scene, row, 3200);
            var enable = row.Locator("a, button").Filter(new() { HasTextRegex = new Regex("^\\s*Enable\\s*$") }).First;
            await scene.MoveToAsync(enable);
            await scene.PauseAsync(700);
            // The site restarts while the feature turns on: that wait is cut.
            await scene.OffCameraAsync(async () => await scene.WaitForNavigationAsync(async () => await enable.ClickAsync()), 300);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "CrestApps.OrchardCore.Fulfillment" }).First, 2200);
        });

        await scene.StepAsync("on-2", async () =>
        {
            var search = scene.Page.Locator("#search-box");
            await scene.ClickAsync(search, pauseAfter: 300);
            await search.FillAsync("");
            await scene.TypeAsync(search, "Shipping", delay: 70);
            await scene.PauseAsync(1500);
            var shipping = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "CrestApps.OrchardCore.Shipping" }).First;
            await ShowAsync(scene, shipping, 3200);
        });
    }

    // ----- 04-settings -----

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await MenuAsync(scene, "Settings", "Commerce", "Fulfillment Partners");
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("A fulfillment partner is an outside company").First, 3400);
        });

        await scene.StepAsync("set-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("No fulfillment partner is turned on yet").First, 3600);
        });

        await scene.StepAsync("set-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("main form, main .card, main").First, 3800);
        });

        await scene.StepAsync("set-4", async () =>
        {
            var box = Id(scene, "ISite_FulfillmentSettings_SendAutomatically");
            await ToLocatorAsync(scene, box);
            await ShowAsync(scene, scene.Page.GetByText("Each paid order is sent to the partner that makes its products").First, 3000);
            if (!await box.IsCheckedAsync())
            {
                await scene.ClickAsync(box, pauseAfter: 900);
            }
        });

        await scene.StepAsync("set-5", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save" }).Last);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.Locator(".message-success, .alert-success, .toast").First, 2200);
        });
    }

    // ----- 06-requests -----

    private static async Task RequestsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await MenuAsync(scene, "Commerce", "Fulfillment Requests");
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("Nothing here!").First, 3200);
        });

        await scene.StepAsync("list-2", async () =>
        {
            var search = scene.Page.GetByPlaceholder("Search by order number");
            await scene.TypeAsync(search, "1001", delay: 90);
            await scene.PauseAsync(1200);
            await search.FillAsync("");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Grid" }));
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("table thead, .list-group-header").First, 3000);
        });

        await scene.StepAsync("list-3", async () =>
        {
            var host = scene.Page.Locator(".bootstrap-select").Filter(new() { Has = scene.Page.Locator("select[name='Options.Status']") }).First;
            await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 3500);
            var option = host.Locator(".dropdown-menu a").Filter(new() { HasTextString = "Needs attention" }).First;
            await scene.MoveToAsync(option);
            await scene.PauseAsync(600);
            await scene.WaitForNavigationAsync(async () => await scene.ClickAsync(option, pauseAfter: 0));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("list-4", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Nothing here!").First, 3500);
        });
    }

    // ----- 07-permissions -----

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        // The role editor is slow the first time: it is opened once before the capture.
        await scene.OpenAsync("/Admin/Roles/Edit/Warehouse");
        await scene.PauseAsync(1500);
        await scene.Page.GotoAsync(BaseUrl + "/Admin", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await MenuAsync(scene, "Access Control", "Roles");
            await scene.PauseAsync(600);
            var warehouse = scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Warehouse\\s*$") }).First;
            await scene.MoveToAsync(warehouse);
            await scene.PauseAsync(500);
            // The role editor is slow to open: that wait is cut.
            await scene.OffCameraAsync(async () => await scene.WaitForNavigationAsync(async () => await warehouse.ClickAsync()), 300);
            await scene.PauseAsync(800);
            var box = scene.Page.Locator("#search-box");
            await ToLocatorAsync(scene, box);
            await scene.TypeAsync(box, "fulfillment", delay: 80);
            await scene.PauseAsync(1500);
            var row = scene.Page.Locator("tr").Filter(new() { HasTextString = "Manage fulfillment partners and their credentials" }).Locator("visible=true").First;
            await ShowAsync(scene, row, 3000);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            var box = scene.Page.Locator("#search-box");
            await box.FillAsync("");
            await scene.TypeAsync(box, "Ship orders", delay: 80);
            await scene.PauseAsync(1500);
            var row = scene.Page.Locator("tr").Filter(new() { HasTextString = "Ship orders and update their shipments" }).Locator("visible=true").First;
            await ShowAsync(scene, row, 2400);
            await scene.ClickAsync(row.Locator("input[type=checkbox]").First, pauseAfter: 1200);
            await ShowAsync(scene, row, 1500);
        });

        await scene.StepAsync("perm-3", async () =>
        {
            await scene.NavigateAsync("/notifications/preferences");
            await scene.PauseAsync(1500);
            var row = scene.Page.Locator("tr").Filter(new() { HasTextString = "Fulfillment needing attention" }).First;
            await ShowAsync(scene, row, 4000);
        });
    }

    // ----- 08-more -----

    private static async Task MoreAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("more-1", async () =>
        {
            // The profile is opened off camera: its tools are what the step is about.
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GotoAsync(BaseUrl + "/Admin/ai/profiles", new() { WaitUntil = WaitUntilState.NetworkIdle });
                await RowOf(scene, "Store Assistant").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Edit\\s*$") }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await scene.Page.Locator(".nav-tabs a, .nav-tabs button, [role=tab]").Filter(new() { HasTextString = "Capabilities" }).First.ClickAsync();
                await Task.Delay(800);
            }, 300);
            var heading = scene.Page.Locator("h5").Filter(new() { HasTextRegex = new Regex("^\\s*Fulfillment Partners\\s*$") }).First;
            await ToLocatorAsync(scene, heading);
            await ShowAsync(scene, heading, 1200);
            await ShowAsync(scene, scene.Page.Locator(".tool-item").Filter(new() { HasTextString = "List Fulfillment Requests" }).First, 2600);
            await ShowAsync(scene, scene.Page.Locator(".tool-item").Filter(new() { HasTextString = "Send Order To Fulfillment Partners" }).First, 3200);
        });

        await scene.StepAsync("more-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GotoAsync(BaseUrl + "/Admin/DeploymentPlan/Index", new() { WaitUntil = WaitUntilState.NetworkIdle });
                await scene.Page.Locator("a").Filter(new() { HasTextString = "Store settings" }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 400);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Step" }).First, pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator("#search-box").Last, "Fulfillment", delay: 70);
            await scene.PauseAsync(900);
            var card = scene.Page.Locator(".modal.show .card, .modal.show .col").Filter(new() { HasTextString = "Fulfillment settings" }).Last;
            await ShowAsync(scene, scene.Page.GetByText("Whether paid orders are sent to the fulfillment partners by themselves.").First, 3400);
        });

        await scene.StepAsync("more-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator(".modal.show").GetByRole(AriaRole.Button, new() { Name = "Cancel" }).First.ClickAsync();
            }, 300);
            await MenuAsync(scene, "Tools", "Background Tasks");
            await scene.PauseAsync(800);
            var search = scene.Page.Locator("input[name='Options.Search']");
            await scene.TypeAsync(search, "fulfillment", delay: 60);
            await scene.WaitForNavigationAsync(async () => await search.PressAsync("Enter"));
            await scene.PauseAsync(800);
            await ShowAsync(scene, RowOf(scene, "Send orders to fulfillment partners"), 3600);
        });
    }
}

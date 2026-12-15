using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static Task ClearAsync(Scene scene) => scene.ClearHighlightsAsync();

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator("li.list-group-item, tr").Filter(new() { HasTextString = text, Visible = true }).First;

    private static async Task ShowAsync(Scene scene, ILocator locator, string caption, int pause = 2400)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(locator, caption);
        await scene.PauseAsync(pause);
        await ClearAsync(scene);
    }

    // Opens the menu one level at a time, as a person does, and goes to the page of the last item.
    private static async Task MenuAsync(Scene scene, params string[] path)
    {
        ILocator Item(string name) => scene.Page.Locator("#left-nav a, #left-nav button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(name) + "\\s*$"), Visible = true }).First;

        for (var i = 0; i < path.Length; i++)
        {
            if (i == path.Length - 1)
            {
                await scene.ClickAndWaitForNavigationAsync(Item(path[i]));
            }
            else if (!await scene.Page.Locator("#left-nav a, #left-nav button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(path[i + 1]) + "\\s*$"), Visible = true }).First.IsVisibleAsync())
            {
                await scene.ClickAsync(Item(path[i]), pauseAfter: 500);
            }
        }
    }

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await MenuAsync(scene, "Settings", "Webhooks");
            await scene.PauseAsync(1500);
            var add = scene.Page.GetByRole(AriaRole.Link, new() { Name = "Add Webhook" }).First;
            await ShowAsync(scene, add, "Add Webhook", 1800);
            await scene.ClickAndWaitForNavigationAsync(add);
        });

        await scene.StepAsync("add-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#Name"), pauseAfter: 300);
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Warehouse", 70);
            await scene.ClickAsync(scene.Page.Locator("#Url"), pauseAfter: 300);
            await scene.TypeAsync(scene.Page.Locator("#Url"), "https://hooks.example.com/store", 35);
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator("#IsEnabled").Locator("xpath=ancestor::*[contains(@class,'form-check') or contains(@class,'form-switch')][1]"), "On, until you turn it off", 2600);
        });

        await scene.StepAsync("add-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#AllEvents").Locator("xpath=ancestor::*[contains(@class,'form-check') or contains(@class,'form-switch')][1]"), "Every event, those added later too", 3000);

            foreach (var id in new[] { "order-paid", "order-canceled", "shipment-shipped" })
            {
                await scene.ClickAsync(scene.Page.Locator($"label[for='event-{id}']"), pauseAfter: 700);
            }

            await ShowAsync(scene, scene.Page.Locator("label[for='event-order-paid']").Locator("xpath=.."), "The name the receiver reads", 2800);
        });

        await scene.StepAsync("add-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Save(scene.Page));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("#webhook-secret"), "The signing secret", 3800);
        });
    }

    private static async Task DeliveriesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.Dialog += (_, dialog) => _ = dialog.AcceptAsync();

        await scene.OpenAsync("/Admin/orders");
        await scene.StartCaptureAsync();

        await scene.StepAsync("del-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Jamie Chen").GetByRole(AriaRole.Link, new() { NameRegex = new Regex("^\\d{6}-") }).First);
            var why = scene.Page.GetByLabel("Why");
            await scene.ClickAsync(why, pauseAfter: 300);
            await scene.TypeAsync(why, "Customer changed their mind", 55);
            await scene.PauseAsync(500);
            var cancel = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Cancel Order", Exact = true });
            await ShowAsync(scene, cancel, "Cancel Order", 1500);
            await scene.ClickAsync(cancel, pauseAfter: 3000);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("del-2", async () =>
        {
            await scene.NavigateAsync("/Admin/webhooks");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Warehouse").GetByRole(AriaRole.Link, new() { Name = "Deliveries" }).First);
            await scene.PauseAsync(1500);
            var row = Row(scene, "order.canceled");
            await ShowAsync(scene, row.Locator(".badge").Filter(new() { HasTextRegex = new Regex("Pending|Delivered|Failed") }).First, "Its status", 2000);
            await ShowAsync(scene, row.Locator(".badge").Filter(new() { HasTextString = "attempt" }).First, "How many times it was tried", 2200);
            await ShowAsync(scene, row, "Newest first", 2400);
        });

        await scene.StepAsync("del-3", async () =>
        {
            var row = Row(scene, "order.canceled");
            await ShowAsync(scene, row.Locator("xpath=.//*[contains(text(),'network')]").First, "What the receiver said, or why it was not reached", 3600);
            var filter = scene.Page.Locator("button.dropdown-toggle.btn-sm").First;
            await scene.ClickAsync(filter, pauseAfter: 1400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = "Failed" }).First);
            await scene.PauseAsync(1800);
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle.btn-sm").First, pauseAfter: 1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = "Any status" }).First);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("del-4", async () =>
        {
            var test = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Send a Test Event" });
            await ShowAsync(scene, test, "Send a Test Event", 2200);
            await scene.ClickAsync(test, pauseAfter: 400);
            await scene.Page.WaitForURLAsync(_ => true);
            await scene.PauseAsync(3600);
        });

        await scene.StepAsync("del-5", async () =>
        {
            var again = Row(scene, "order.canceled").GetByRole(AriaRole.Button, new() { Name = "Send Again" }).First;
            await ShowAsync(scene, again, "Send Again", 2200);
            await scene.ClickAsync(again, pauseAfter: 400);
            await scene.PauseAsync(4200);
        });
    }

    private static async Task SecretAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.Dialog += (_, dialog) => _ = dialog.AcceptAsync();

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sec-1", async () =>
        {
            await MenuAsync(scene, "Settings", "Webhooks");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Warehouse", Exact = true }).First);
            var secret = scene.Page.Locator("#webhook-secret");
            await ShowAsync(scene, secret, "The signing secret", 2200);
            var newSecret = scene.Page.GetByRole(AriaRole.Button, new() { Name = "New Secret" });
            await ShowAsync(scene, newSecret, "New Secret", 1800);
            await scene.ClickAsync(newSecret, pauseAfter: 1500);

            if (await scene.Page.Locator("#modalOkButton").CountAsync() > 0)
            {
                await scene.ClickAsync(scene.Page.Locator("#modalOkButton"), pauseAfter: 800);
            }

            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("#webhook-secret"), "A new secret", 3000);
        });

        await scene.StepAsync("sec-2", async () =>
        {
            var on = scene.Page.Locator("#IsEnabled");
            await scene.ClickAsync(scene.Page.Locator("label[for='IsEnabled']"), pauseAfter: 1200);
            await ShowAsync(scene, on.Locator("xpath=ancestor::*[contains(@class,'form-check') or contains(@class,'form-switch')][1]"), "Off: nothing is sent", 2600);
            await scene.ClickAndWaitForNavigationAsync(Save(scene.Page));
            await scene.PauseAsync(1200);
            await scene.NavigateAsync("/Admin/webhooks");
            await ShowAsync(scene, Row(scene, "Warehouse").Locator(".badge").Filter(new() { HasTextRegex = new Regex("^\\s*Off\\s*$") }).First, "Off", 3200);
        });

        await scene.StepAsync("sec-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Warehouse", Exact = true }).First);
            var delete = scene.Page.GetByRole(AriaRole.Link, new() { Name = "Delete", Exact = true });
            await ShowAsync(scene, delete, "Delete", 2800);
            await scene.ClickAsync(delete, pauseAfter: 1200);

            if (await scene.Page.Locator("#modalOkButton").CountAsync() > 0)
            {
                await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#modalOkButton"));
            }

            await scene.PauseAsync(3000);
        });
    }

    private static async Task AccessAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("acc-1", async () =>
        {
            await MenuAsync(scene, "Tools", "Features");
            var search = scene.Page.Locator("#search-box");
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "webhooks", 70);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextRegex = new Regex("^\\s*(Select\\s*)?Webhooks\\s+Webhooks\\s+CrestApps\\.OrchardCore\\.Webhooks"), Visible = true }).First, "Webhooks", 2800);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextRegex = new Regex("^\\s*(Select\\s*)?Commerce Webhooks"), Visible = true }).First, "Commerce Webhooks", 2800);
        });

        await scene.StepAsync("acc-2", async () =>
        {
            await MenuAsync(scene, "Access Control", "Roles");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='Roles/Edit/Store']").Last);
            var search = scene.Page.Locator("#search-box");
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "webhooks", 70);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.GetByText("Manage webhooks").First, "Manage webhooks", 4200);
        });

        await scene.StepAsync("acc-3", async () =>
        {
            await MenuAsync(scene, "Tools", "Deployments", "Plans");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Manage Steps" }).First);
            await scene.PauseAsync(1200);
            var add = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Step" }).First;
            await scene.ClickAsync(add, pauseAfter: 1500);
            await ShowAsync(scene, scene.Page.Locator(".deployment-step-item").Filter(new() { HasTextString = "Webhook subscriptions", Visible = true }).First, "Webhook subscriptions", 4200);
        });
    }
}

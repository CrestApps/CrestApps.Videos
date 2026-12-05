using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "AI Webhooks" video, one method per clip of storyboard.json.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-add", AddAsync),
        ("04-events", EventsAsync),
        ("05-deliveries", DeliveriesAsync),
        ("06-manage", ManageAsync),
    ];

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Wrapper(ILocator inner) => inner.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]");

    private static ILocator WebhooksMenu(Scene scene) => scene.Page.Locator("#left-nav a[href$='/Admin/webhooks']").First;

    private static ILocator EventBox(Scene scene, string label)
        => scene.Page.Locator(".form-check").Filter(new() { HasTextString = label }).First;

    private static ILocator Btn(Scene scene, string text)
        => scene.Page.Locator("a.btn, button.btn").Filter(new() { HasTextString = text, Visible = true }).First;

    private static ILocator SaveBtn(Scene scene) => scene.Page.Locator("button.save, button[type=submit]").Filter(new() { HasTextString = "Save" }).Last;

    private static async Task OpenSettingsWebhooksAsync(Scene scene)
    {
        await scene.ClickAsync(NavButton(scene, "Settings"), pauseAfter: 500);
        await scene.ClickAndWaitForNavigationAsync(WebhooksMenu(scene));
        await scene.PauseAsync(1200);
    }

    private static async Task OpenCapabilitiesAsync(Scene scene)
    {
        var tab = scene.Page.Locator("a[href='#tab-capabilities']").First;
        await scene.ClickAsync(tab, pauseAfter: 300);

        if (!await scene.Page.Locator("#tab-capabilities").IsVisibleAsync())
        {
            await tab.ClickAsync();
        }

        await scene.PauseAsync(600);
    }

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Features");
        await scene.Page.Locator("#search-box").FillAsync("AI Webhooks");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("[id='btn-enable-CrestApps_OrchardCore_AI_Webhooks']"));
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1500);
            await OpenSettingsWebhooksAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Add Webhook"));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("add-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#webhook-form input[type=text]").First, "Contoso quality tool", delay: 70);
            await scene.TypeAsync(scene.Page.Locator("#webhook-form input[type=url]").First, "https://quality.example.com/hooks/ai", delay: 45);
            await ShowAsync(scene, scene.Page.Locator("#webhook-form .form-switch").First.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"), "On", 2400);
        });

        await scene.StepAsync("add-3", async () =>
        {
            var every = EventBox(scene, "Every event, those added later too");
            await ScrollToAsync(every, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, every, "Every event", 2200);
            await ShowAsync(scene, scene.Page.Locator("div.fw-semibold").Filter(new() { HasTextString = "AI" }).First, "The AI group", 1800);
            await scene.ClickAsync(EventBox(scene, "AI conversation ended").Locator("input"), pauseAfter: 700);
            await scene.ClickAsync(EventBox(scene, "AI conversation scored").Locator("input"), pauseAfter: 1200);
        });

        await scene.StepAsync("add-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator(".alert").First, "Saved", 2200);
            await ShowAsync(scene, Wrapper(scene.Page.Locator("#webhook-secret")), "Signing secret", 2600);
        });
    }

    private static async Task EventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/webhooks");
        await scene.ClickAndWaitForNavigationAsync(Row(scene, "Contoso quality tool").Locator("a", new() { HasTextString = "Edit" }).First);
        await ScrollToAsync(EventBox(scene, "Every event, those added later too"), "start");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ev-1", async () =>
        {
            await ShowAsync(scene, EventBox(scene, "AI conversation started"), "Started", 2000);
            await ShowAsync(scene, EventBox(scene, "AI conversation ended"), "Ended", 2000);
        });

        await scene.StepAsync("ev-2", async () =>
        {
            await ShowAsync(scene, EventBox(scene, "AI conversation analyzed"), "Analyzed", 2200);
            await ShowAsync(scene, EventBox(scene, "AI conversation scored"), "Scored", 2200);
        });

        await scene.StepAsync("ev-3", async () =>
        {
            await ShowAsync(scene, EventBox(scene, "AI call handed to a person or transferred"), "Handed to a person", 2800);
        });

        await scene.StepAsync("ev-4", async () =>
        {
            await ShowAsync(scene, EventBox(scene, "AI alert triggered"), "Alert triggered", 2000);
            await ShowAsync(scene, EventBox(scene, "AI alert resolved"), "Alert resolved", 2000);
        });

        await scene.StepAsync("ev-5", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("div.mb-2").Filter(new() { Has = scene.Page.Locator("div.fw-semibold", new() { HasTextString = "AI" }) }).First, "The AI events", 4500);
        });
    }

    private static async Task DeliveriesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Features");
        await scene.StartCaptureAsync();

        await scene.StepAsync("del-1", async () =>
        {
            await OpenSettingsWebhooksAsync(scene);
            var quality = Row(scene, "Contoso quality tool");
            var help = Row(scene, "Contoso help desk");
            await ShowAsync(scene, quality.Locator(".badge", new() { HasTextString = "On" }).First, "On", 1800);
            await ShowAsync(scene, help.Locator(".badge", new() { HasTextString = "Off" }).First, "Off", 1800);
            await ShowAsync(scene, quality.Locator(".badge:has(.fa-bolt)").First, "How many events", 1800);
            await ShowAsync(scene, help.Locator(".badge:has(.fa-bolt)").First, "Every event", 1800);
            await scene.ClickAndWaitForNavigationAsync(quality.Locator("a", new() { HasTextString = "Deliveries" }).First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("del-2", async () =>
        {
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { Has = scene.Page.Locator("button", new() { HasTextString = "Send Again" }) }).First;
            await ShowAsync(scene, row, "One message", 2400);
            await ShowAsync(scene, row.Locator(".badge:has(.fa-calendar)").First, "Raised", 1800);
            await ShowAsync(scene, row.Locator(".badge:has(.fa-rotate)").First, "Attempts", 1800);
            var filter = scene.Page.Locator(".filter button.dropdown-toggle").First;
            await scene.ClickAsync(filter, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "Failed" }).First);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator(".filter button.dropdown-toggle").First, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "Any status" }).First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("del-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Send a Test Event"));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator(".alert").First, "The receiver did not take it", 2800);
        });

        await scene.StepAsync("del-4", async () =>
        {
            var again = scene.Page.Locator("button", new() { HasTextString = "Send Again" }).First;
            await ShowAsync(scene, again, "Send Again", 2200);
            await scene.ClickAndWaitForNavigationAsync(again);
            await scene.PauseAsync(2000);
        });
    }

    private static async Task ManageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Features");
        await scene.StartCaptureAsync();

        await scene.StepAsync("man-1", async () =>
        {
            await OpenSettingsWebhooksAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Contoso quality tool").Locator("a", new() { HasTextString = "Edit" }).First);
            var secret = scene.Page.Locator("#webhook-secret");
            await ScrollToAsync(secret, "center");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "New Secret"));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator(".alert").First, "A new secret", 2600);
            await ShowAsync(scene, Wrapper(scene.Page.Locator("#webhook-secret")), "Signing secret", 2200);
        });

        await scene.StepAsync("man-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(WebhooksMenu(scene));
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Contoso help desk").Locator("a", new() { HasTextString = "Edit" }).First);
            await ShowAsync(scene, scene.Page.Locator("#webhook-form .form-switch").First.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"), "On is off", 2200);
            await scene.ClickAsync(Btn(scene, "Delete"), pauseAfter: 1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show .btn-danger, .modal.show a.btn-primary, .modal.show button.btn-primary").Filter(new() { Visible = true }).Last);
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("man-3", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Tools"), pauseAfter: 400);
            await scene.ClickAsync(scene.Page.Locator("#left-nav button.oc-navigation-admin-tools-deployments").First, pauseAfter: 400);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/DeploymentPlan/Index"));
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Move webhooks"));
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add Step" }).First, pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator(".modal.show #search-box"), "Webhook", delay: 90);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show a").Filter(new() { HasTextString = "Add", Visible = true }).First);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Create" }).Last);
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("man-4", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Access Control"), pauseAfter: 400);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Roles/Index"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/Roles/Edit/AI%20integrations']").First);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "webhooks", delay: 100);
            var row = scene.Page.Locator("tr").Filter(new() { Has = scene.Page.Locator("[id='Checkbox.ManageCommerceWebhooks']") }).First;
            await ShowAsync(scene, row, "Manage webhooks", 2200);
            await scene.ClickAsync(scene.Page.Locator("[id='Checkbox.ManageCommerceWebhooks']"), pauseAfter: 1800);
        });

        await scene.StepAsync("man-5", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Artificial Intelligence"), pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/ai/profiles"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn[href*='/Admin/ai/profile/edit/']").First);
            await OpenCapabilitiesAsync(scene);

            var tools = scene.Page.Locator("input[placeholder='Search tools...']:visible").First;
            await ScrollToAsync(tools, "center");
            await scene.PauseAsync(700);
            await scene.TypeAsync(tools, "webhook", delay: 90);
            await scene.PauseAsync(2000);
            await scene.Page.Locator("input[placeholder='Search tools...']:visible").First.FillAsync("");
            await scene.PauseAsync(300);

            var agents = scene.Page.Locator("input[placeholder='Search agents...']:visible").First;
            await ScrollToAsync(agents, "center");
            await scene.PauseAsync(700);
            await scene.TypeAsync(agents, "webhook", delay: 90);
            var agent = scene.Page.Locator("input[name^='AIProfile.Agents'][type=checkbox]").Filter(new() { Visible = true }).First;
            await ShowAsync(scene, agent.Locator("xpath=ancestor::div[1]"), "Webhooks Agent", 2600);
            await scene.ClickAsync(agent, pauseAfter: 800);
            var note = scene.Page.GetByText("tools are hidden because an agent you ticked already has them.").First;
            await ScrollToAsync(note, "center");
            await ShowAsync(scene, note, "Its tools are hidden", 1800);
        });
    }
}

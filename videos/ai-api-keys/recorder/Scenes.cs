using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "AI API Keys" video, one method per clip of storyboard.json.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-server", ServerAsync),
        ("04-browser", BrowserAsync),
        ("05-manage", ManageAsync),
    ];

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Wrapper(ILocator inner) => inner.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]");

    private static ILocator Check(Scene scene, string id) => scene.Page.Locator($"[id='{id}']").Locator("xpath=ancestor::div[contains(@class,'form-check')][1]");

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("legend").Filter(new() { HasTextString = title }).First;

    private static ILocator AddKey(Scene scene) => scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Add API Key" }).First;

    // A selectpicker: click its button, then the option.
    private static async Task PickOptionAsync(Scene scene, string selectId, string text)
    {
        await scene.ClickAsync(scene.Page.Locator($"button[data-id='{selectId}']"), pauseAfter: 600);
        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = text }).First, pauseAfter: 700);
        await scene.ClickAsync(Card(scene, "Access").Or(Card(scene, "Profiles")).First, pauseAfter: 300);
    }

    private static async Task ServerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Features");
        await scene.Page.Locator("#search-box").FillAsync("AI Chat WebAPI");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("srv-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("[id='btn-enable-CrestApps_OrchardCore_AI_Chat_Api']"));
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(NavButton(scene, "Artificial Intelligence"), pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/ai/api-keys"));
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(AddKey(scene));
        });

        await scene.StepAsync("srv-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#AIApiKey_Name"), "Contoso CRM", delay: 80);
            await ShowAsync(scene, Check(scene, "kind-server"), "Server key", 2200);
            await ShowAsync(scene, Check(scene, "kind-browser"), "Browser key", 2200);
            await scene.ClickAsync(scene.Page.Locator("label[for='kind-server']"), pauseAfter: 800);
        });

        await scene.StepAsync("srv-3", async () =>
        {
            await ScrollToAsync(Card(scene, "Access"), "start");
            await scene.PauseAsync(900);

            foreach (var id in new[] { "profiles", "conversations", "tests", "calls", "numbers", "knowledge", "contacts", "chat", "recordings" })
            {
                await ShowAsync(scene, Check(scene, "scope-" + id), "ai." + id, 1500);
            }

            await scene.ClickAsync(scene.Page.Locator("[id='scope-calls']"), pauseAfter: 800);
        });

        await scene.StepAsync("srv-4", async () =>
        {
            var roles = scene.Page.Locator("button[data-id='AIApiKey_Roles']");
            await ScrollToAsync(roles, "center");
            await scene.PauseAsync(700);
            await scene.ClickAsync(roles, pauseAfter: 800);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "AI integrations" }).First, pauseAfter: 800);
            await scene.ClickAsync(Card(scene, "Access"), pauseAfter: 900);
        });

        await scene.StepAsync("srv-5", async () =>
        {
            await ScrollToAsync(Card(scene, "Availability"), "start");
            await scene.PauseAsync(900);
            await ShowAsync(scene, Wrapper(scene.Page.Locator("#AIApiKey_Expires")), "Expires", 2200);
            await ShowAsync(scene, Wrapper(scene.Page.Locator("#AIApiKey_Enabled")), "Enabled", 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("srv-6", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".alert-warning").First, "Shown only once", 2400);
            await ShowAsync(scene, scene.Page.Locator("#api-key"), "The key", 2200);
            await scene.ClickAsync(scene.Page.Locator("#copy-api-key"), pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Done" }).First);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task BrowserAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/ai/api-keys");
        await scene.StartCaptureAsync();

        await scene.StepAsync("brw-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(AddKey(scene));
            await scene.TypeAsync(scene.Page.Locator("#AIApiKey_Name"), "Contoso website chat", delay: 70);
            await scene.ClickAsync(scene.Page.Locator("label[for='kind-browser']"), pauseAfter: 1200);
            await ScrollToAsync(Card(scene, "Access"), "start");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("brw-2", async () =>
        {
            var origins = scene.Page.Locator("#AIApiKey_AllowedOrigins");
            await ShowAsync(scene, Wrapper(origins), "Web sites", 1600);
            await scene.TypeAsync(origins, "https://www.example.com", delay: 70);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("brw-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button[data-id='AIApiKey_AllowedProfileIds']"), pauseAfter: 800);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "Contoso website assistant" }).First, pauseAfter: 800);
            await scene.ClickAsync(Card(scene, "Access"), pauseAfter: 800);
            await ScrollToAsync(Card(scene, "Availability"), "end");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Done" }).First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("brw-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Contoso website chat").Locator("a", new() { HasTextString = "Edit" }).First);
            await ShowAsync(scene, Wrapper(scene.Page.Locator("#api-key, input[name='AIApiKey.Key']").First), "The public key", 2400);
            await scene.PauseAsync(1000);
        });
    }

    private static async Task ManageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Roles/Index");
        await scene.StartCaptureAsync();

        await scene.StepAsync("mng-1", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Artificial Intelligence"), pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/ai/api-keys"));
            var row = Row(scene, "Build pipeline");
            await ShowAsync(scene, row.Locator("a").First, "A name", 1600);
            await ShowAsync(scene, row.GetByText("cak_").First, "The first characters of the key", 1800);
            await ShowAsync(scene, row.GetByText("Never used").First, "Never used", 1800);
        });

        await scene.StepAsync("mng-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Server key" }).First, "Server key", 1700);
            await ShowAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Browser key" }).First, "Browser key", 1700);
            await ShowAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Areas: 1" }).First, "Areas", 1700);
            await ShowAsync(scene, Row(scene, "Build pipeline").Locator(".badge:has(.fa-clock)").First, "The end date", 1900);
            await ShowAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Disabled" }).First, "Disabled", 1700);
        });

        await scene.StepAsync("mng-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Contoso CRM").Locator("a", new() { HasTextString = "Edit" }).First);
            await scene.ClickAsync(scene.Page.Locator("label[for='AIApiKey_Enabled']"), pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("mng-4", async () =>
        {
            var row = Row(scene, "Old reporting script");
            await scene.ClickAsync(row.Locator("button.dropdown-toggle, a.dropdown-toggle").First, pauseAfter: 700);
            await scene.ClickAsync(row.Locator(".dropdown-menu a").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show .btn-danger, .modal.show a.btn-primary, .modal.show button.btn-primary").Filter(new() { Visible = true }).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("mng-5", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Access Control"), pauseAfter: 400);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Roles/Index"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/Roles/Edit/AI']").First);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "API keys", delay: 90);
            var box = scene.Page.Locator("[id='Checkbox.ManageAIApiKeys']");
            await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { Has = box }).First, "Manage AI API keys", 1800);
            await scene.ClickAsync(box, pauseAfter: 1500);
        });

        await scene.StepAsync("mng-6", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Artificial Intelligence"), pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/ai/profiles"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn[href*='/Admin/ai/profile/edit/']").First);
            var tab = scene.Page.Locator("a[href='#tab-capabilities']").First;
            await scene.ClickAsync(tab, pauseAfter: 400);
            var search = scene.Page.Locator("input[placeholder='Search tools...']").Filter(new() { Visible = true }).First;
            await ScrollToAsync(search, "center");
            await scene.PauseAsync(700);
            await scene.TypeAsync(search, "API key", delay: 90);
            await scene.PauseAsync(900);

            foreach (var title in new[] { "List AI API Keys", "Save AI API Key", "Delete AI API Keys" })
            {
                var item = scene.Page.GetByText(title, new() { Exact = true }).First;
                await ShowAsync(scene, item.Locator("xpath=ancestor::div[1]"), title, 2600);
            }
        });
    }
}

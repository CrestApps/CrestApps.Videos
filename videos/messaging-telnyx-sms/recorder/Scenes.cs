using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json, recorded in order on one site: 03-tab turns the
/// Telnyx SMS feature on, 04-webhook saves the settings, and 05-default and 06-deploy use them.
/// </summary>
public static partial class Scenes
{
    private const string ApiKey = "demo-key-not-real";
    private const string PublicKey = "ZGVtby1wdWJsaWMta2V5LW5vdC1yZWFs";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-tab", TabAsync),
        ("04-webhook", WebhookAsync),
        ("05-default", DefaultAsync),
        ("06-deploy", DeployAsync),
    ];

    // Nothing to prepare: the admin sign-in is saved by setup.
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    // Opens the menu groups that are closed, then the link.
    private static async Task GoMenuAsync(Scene scene, string[] groups, string href)
    {
        foreach (var group in groups)
        {
            var button = NavButton(scene, group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 500);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"#left-nav a[href$='{href}']").First);
        await scene.PauseAsync(700);
    }

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("legend").Filter(new() { HasTextString = title }).First;

    private static ILocator Block(ILocator inner)
        => inner.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]");

    private static ILocator Setting(Scene scene, string name) => scene.Page.Locator($"[id='ISite_TelnyxSmsSettings_{name}']");

    private static ILocator SaveBtn(Scene scene) => scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last;

    private static async Task OpenTelnyxTabAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator("a[href='#tab-telnyx']").First, pauseAfter: 900);
    }

    private static async Task TabAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tab-0", async () =>
        {
            await GoMenuAsync(scene, ["Tools"], "/Admin/Features");
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "Telnyx", delay: 110);
            await scene.PauseAsync(700);
            var enable = scene.Page.Locator("[id='btn-enable-CrestApps_OrchardCore_Telnyx_Sms']").First;
            await ShowAsync(scene, scene.Page.Locator(".list-group-item, li").Filter(new() { Has = enable }).Last, "Telnyx SMS", 1800);
            await scene.ClickAsync(enable, pauseAfter: 600);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("tab-1", async () =>
        {
            await GoMenuAsync(scene, ["Settings", "Communication"], "/Admin/Settings/sms");
            await OpenTelnyxTabAsync(scene);
            await ShowAsync(scene, Card(scene, "Provider"), "Provider", 1500);
            await scene.ClickAsync(scene.Page.Locator("label[for=ISite_TelnyxSmsSettings_IsEnabled]").First, pauseAfter: 1000);
            await ShowAsync(scene, Block(Setting(scene, "IsEnabled")), "Enable the Telnyx SMS provider", 1800);
        });

        await scene.StepAsync("tab-2", async () =>
        {
            var guide = scene.Page.Locator(".alert-info").Filter(new() { HasTextString = "Where to find these values in Telnyx" }).First;
            await ShowAsync(scene, guide, "Where to find these values in Telnyx", 3000);
            await ShowAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Open API Keys" }).First, "Opens the Telnyx portal", 1800);
            await ShowAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Open Programmable Messaging" }).First, "Opens the Telnyx portal", 1800);
            await ShowAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Open Public Key" }).First, "Opens the Telnyx portal", 1800);
        });

        await scene.StepAsync("tab-3", async () =>
        {
            await ShowAsync(scene, Block(Setting(scene, "ApiKey")), "API key", 1500);
            await scene.TypeAsync(Setting(scene, "ApiKey"), ApiKey, delay: 70);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("tab-4", async () =>
        {
            await ShowAsync(scene, Block(Setting(scene, "MessagingProfileId")), "Messaging profile id", 3200);
        });

        await scene.HoldAsync(2);
    }

    private static async Task WebhookAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin/Settings/sms");
        await scene.Page.Locator("a[href='#tab-telnyx']").First.ClickAsync();
        await scene.Page.Locator("label[for=ISite_TelnyxSmsSettings_IsEnabled]").First.ClickAsync();
        await Setting(scene, "ApiKey").FillAsync(ApiKey);
        await scene.PauseAsync(500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("web-1", async () =>
        {
            await ScrollToAsync(Card(scene, "Webhook"), "start");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Card(scene, "Webhook"), "Webhook", 1200);
            await ShowAsync(scene, scene.Page.Locator(".ocat-wrapper").Filter(new() { HasTextString = "Webhook URL" }).First, "Webhook URL", 3800);
        });

        await scene.StepAsync("web-key", async () =>
        {
            await ShowAsync(scene, Block(Setting(scene, "WebhookPublicKey")), "Public Key", 1500);
            await scene.TypeAsync(Setting(scene, "WebhookPublicKey"), PublicKey, delay: 45);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("web-2", async () =>
        {
            await ScrollToAsync(Card(scene, "Advanced"), "start");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Block(Setting(scene, "ApiBaseUrl")), "API base URL", 2600);
            await scene.ClickAsync(SaveBtn(scene), pauseAfter: 400);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle));
            await scene.PauseAsync(1000);
            await OpenTelnyxTabAsync(scene);
            await ShowAsync(scene, Block(Setting(scene, "ApiKey")), "Stored: the box is empty again", 3000);
        });

        await scene.HoldAsync(2);
    }

    private static async Task DefaultAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin/Settings/sms");
        await scene.StartCaptureAsync();

        await scene.StepAsync("def-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("a[href='#tab-providers']").First, pauseAfter: 800);
            var select = scene.Page.Locator("#ISite_SmsSettings_DefaultProvider");
            await OpenListAsync(scene, select, rows: 4, pauseAfter: 1800);
            await CloseListAsync(scene, select);
            await PickAsync(scene, select, "Telnyx", pauseAfter: 900);
            await ShowAsync(scene, Block(select), "Default SMS provider", 1500);
            await scene.ClickAsync(SaveBtn(scene), pauseAfter: 400);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("def-2", async () =>
        {
            await GoMenuAsync(scene, ["Interaction Center", "Management"], "/Admin/omnichannel/channel-endpoints");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(800);
            var provider = scene.Page.Locator("#OmnichannelChannelEndpoint_ProviderName");
            await ScrollToAsync(provider, "center");
            await scene.PauseAsync(900);
            await OpenListAsync(scene, provider, rows: 4, pauseAfter: 2200);
            await CloseListAsync(scene, provider);
            await PickAsync(scene, provider, "Telnyx", pauseAfter: 1000);
            await ShowAsync(scene, Block(provider), "Provider", 1500);
        });

        await scene.HoldAsync(2);
    }

    private static async Task DeployAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dpl-1", async () =>
        {
            await GoMenuAsync(scene, ["Tools", "Deployments"], "/Admin/DeploymentPlan/Index");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Copy phone settings" }).First);
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add Step" }).First, pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "Telnyx", delay: 110);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("dpl-2", async () =>
        {
            var sms = scene.Page.Locator(".deployment-step-item:visible").Filter(new() { HasTextString = "Telnyx SMS Settings" }).First;
            await ShowAsync(scene, scene.Page.Locator(".deployment-step-item:visible").Filter(new() { HasTextString = "Telnyx Settings" }).First, "Telnyx Settings: calls", 1800);
            await ShowAsync(scene, sms, "Telnyx SMS Settings", 3000);
            await scene.ClickAndWaitForNavigationAsync(sms.Locator("a.btn"));
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.create").First);
            await scene.PauseAsync(1500);
        });

        await scene.HoldAsync(2);
    }
}

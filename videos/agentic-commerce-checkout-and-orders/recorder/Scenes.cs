using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "AI agents: checkout, payment and orders" video, one method per "clip" of storyboard.json. The clips
/// build on each other (the embedding origins of 06-embedded are saved for 07-link, 08-stop removes the platform), so
/// record them in this order, from the snapshot made after the seed.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-checkouts", CheckoutsAsync),
        ("04-pay", PayAsync),
        ("05-orders", OrdersAsync),
        ("06-embedded", EmbeddedAsync),
        ("07-link", LinkAsync),
        ("08-stop", StopAsync),
    ];

    // Where the off-camera script leaves the hand-off link of the open checkout (never committed).
    private static string ContinueFile { get; } = Environment.GetEnvironmentVariable("VIDEO_CONTINUE_FILE") ?? "C:/cavideo/r4/L4/continue-url.txt";

    /// <summary>
    /// Adds the platform Tailspin Shopper; with VIDEO_STAGE=shipment, ships the order of Priya Patel (not recorded).
    /// </summary>
    public static async Task PrepareAsync(IBrowser browser)
    {
        var page = await Seed.NewPageAsync(browser);

        if (Environment.GetEnvironmentVariable("VIDEO_STAGE") == "shipment")
        {
            await page.GotoAsync(BaseUrl + "/Admin/orders");
            var order = await page.Locator("li.item").Filter(new() { HasTextString = "Priya Patel" }).Locator("a[href*='/Admin/orders/']").First.GetAttributeAsync("href");
            await Seed.SubmitAsync(page, order, new() { ["Shipment.Carrier"] = "UPS", ["Shipment.TrackingNumber"] = "1Z999AA10123456784", ["Shipment.Ship"] = "true" }, "css:form[action*='/shipments'] button[type=submit]");
            await page.Context.CloseAsync();

            return;
        }

        await page.GotoAsync(BaseUrl + "/Admin/commerce/ai-agents/Create", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.Locator("#AgentPlatform_Name").FillAsync("Tailspin Shopper");
        await page.Locator("#AgentPlatform_Description").FillAsync("Tailspin's shopping agent (UCP).");
        await page.Locator("#protocol-ucp").CheckAsync();
        await page.Locator("#AgentPlatform_TestMode").CheckAsync();
        await page.Locator("#AgentPlatform_ProfileUrl").FillAsync("https://shopper.tailspin.example.com/.well-known/ucp");
        await page.RunAndWaitForNavigationAsync(() => page.Locator("button.btn-primary[type=submit]:not([formaction])").First.ClickAsync());
        Console.WriteLine("Created Tailspin Shopper: " + page.Url);
        await page.Context.CloseAsync();
    }

    private static async Task GoToAgenticSettingsAsync(Scene scene)
        => await GoToAsync(scene, "Agentic Commerce", "Settings", "Commerce");

    // Opens a filter of the order list and picks an option; the list reloads.
    private static async Task PickFilterAsync(Scene scene, string selectName, string option)
    {
        var filter = scene.Page.Locator($"div.bootstrap-select:has(select[name='{selectName}'])");
        await scene.ClickAsync(filter.Locator("button.dropdown-toggle"), pauseAfter: 800);
        await scene.WaitForNavigationAsync(() => scene.ClickAsync(filter.Locator(".dropdown-item").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(option) + "\\s*$") }).First, pauseAfter: 400));
        await scene.PauseAsync(700);
    }

    private static async Task CheckoutsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("co-1", async () =>
        {
            await GoToAgenticSettingsAsync(scene);
            await ShowAsync(scene, Heading(scene, "Agent Checkouts"), 1200);
            await ShowAsync(scene, Field(scene, "ISite_AgenticCommerceSettings_CheckoutLifetimeHours"), 2500);
        });

        await scene.StepAsync("co-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "ISite_AgenticCommerceSettings_MaxOpenCheckoutsPerPlatform"), 3000);
        });

        await scene.StepAsync("co-3", async () =>
        {
            await ShowAsync(scene, Field(scene, "ISite_AgenticCommerceSettings_AllowUnregisteredUcpPlatforms"), 3500);
        });
    }

    private static async Task PayAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Settings/agentic-commerce");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pay-1", async () =>
        {
            await Heading(scene, "How Agents Pay").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await SetAsync(scene, scene.Page.Locator("#ISite_AgenticCommerceSettings_StripeBusinessProfileId"), "profile_demo123");
            await ShowAsync(scene, Field(scene, "ISite_AgenticCommerceSettings_StripeBusinessProfileId"), 1500);
        });

        await scene.StepAsync("pay-2", async () =>
        {
            await TickAsync(scene, "ISite_AgenticCommerceSettings_EnableGooglePay");
            await SetAsync(scene, scene.Page.Locator("#ISite_AgenticCommerceSettings_GooglePayMerchantId"), "BCR2DN4T000000");
            await SetAsync(scene, scene.Page.Locator("#ISite_AgenticCommerceSettings_GooglePayMerchantName"), "Contoso");
            await ShowAsync(scene, Field(scene, "ISite_AgenticCommerceSettings_GooglePayTestEnvironment"), 2500);
        });

        await scene.StepAsync("pay-3", async () =>
        {
            await Heading(scene, "3-D Secure by Agents").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Heading(scene, "3-D Secure by Agents").Locator("xpath=following::p[1]"), 2500);
        });

        await scene.StepAsync("pay-4", async () =>
        {
            await ShowAsync(scene, Field(scene, "ISite_AgenticCommerceSettings_EnableDelegatedAuthentication"), 1500);

            foreach (var id in new[] { "AcquirerBin", "AcquirerCountry", "AcquirerMerchantId", "AuthenticationMerchantName", "ThreeDSecureRequestorId" })
            {
                await ShowAsync(scene, Field(scene, "ISite_AgenticCommerceSettings_" + id), 1300);
            }
        });

        await scene.StepAsync("pay-5", async () =>
        {
            // Leaves the page without saving, so the sample values are not kept.
            await GoToAsync(scene, "AI Agents", "Commerce");
            await EditPlatformAsync(scene, "Northwind Assistant");
            await Heading(scene, "Payments and Order Updates").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Field(scene, "AgentPlatform_AllowedPaymentHandlers"), 3000);
        });
    }

    private static async Task OrdersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ord-1", async () =>
        {
            await GoToAsync(scene, "Orders", "Commerce");
            await PickFilterAsync(scene, "Options.Channel", "AI agents");
            await ShowAsync(scene, Row(scene, "Jamie Chen"), 1500);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Jamie Chen").Locator("a").Filter(new() { HasTextString = "View" }).First);
            await scene.PauseAsync(1500);
            await scene.ScrollAsync(0, 500);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("ord-2", async () =>
        {
            await GoToAsync(scene, "Orders", "Commerce");
            await PickFilterAsync(scene, "Options.Channel", "AI agents");

            // The open checkout is listed as an order that awaits payment, without a customer yet.
            await PickFilterAsync(scene, "Options.Status", "Awaiting payment");
            await ShowAsync(scene, Row(scene, "Awaiting payment"), 2500);
        });

        await scene.StepAsync("ord-3", async () =>
        {
            await PickFilterAsync(scene, "Options.Status", "Paid");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Priya Patel").Locator("a").Filter(new() { HasTextString = "View" }).First);
            await scene.PauseAsync(1000);
            await Heading(scene, "Shipments").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("ord-4", async () =>
        {
            // The buyer's browser: no sign-in, the hand-off link of the open checkout.
            await scene.Context.ClearCookiesAsync();
            await scene.NavigateAsync(new Uri(File.ReadAllText(ContinueFile).Trim()).PathAndQuery);
            await scene.PauseAsync(2500);
        });
    }

    private static async Task EmbeddedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("emb-1", async () =>
        {
            await GoToAsync(scene, "AI Agents", "Commerce");
            await ShowAsync(scene, Row(scene, "Tailspin Shopper"), 2000);
            await EditPlatformAsync(scene, "Tailspin Shopper");
        });

        await scene.StepAsync("emb-2", async () =>
        {
            await Heading(scene, "Embedded Checkout").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await SetAsync(scene, scene.Page.Locator("#AgentPlatform_EmbeddedCheckoutOrigins"), "https://shopper.tailspin.example.com");
            await ShowAsync(scene, Field(scene, "AgentPlatform_EmbeddedCheckoutOrigins"), 1500);
            await SaveAsync(scene);
        });

        await scene.StepAsync("emb-3", async () =>
        {
            await GoToAgenticSettingsAsync(scene);
            await TickAsync(scene, "ISite_AgenticCommerceSettings_AllowEmbeddedCheckout");
            await ShowAsync(scene, Field(scene, "ISite_AgenticCommerceSettings_AllowEmbeddedCheckout"), 1500);
            await SaveAsync(scene);
        });
    }

    private static async Task LinkAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/commerce/ai-agents");
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("link-1", async () =>
        {
            await EditPlatformAsync(scene, "Tailspin Shopper");
            await Heading(scene, "How It Signs In").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await ShowAsync(scene, Heading(scene, "How It Signs In").Locator("xpath=ancestor::div[contains(@class,'card')][1]"), 3500);
        });

        await scene.StepAsync("link-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#AgentPlatform_OAuthClientId"), "tailspin-shopper");
            await ShowAsync(scene, Field(scene, "AgentPlatform_OAuthClientId"), 2000);
            await SaveAsync(scene);
        });
    }

    private static async Task StopAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/commerce/ai-agents");
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("stop-1", async () =>
        {
            await EditPlatformAsync(scene, "Tailspin Shopper");
            await TickAsync(scene, "AgentPlatform_Enabled", false);
            await ShowAsync(scene, Field(scene, "AgentPlatform_Enabled"), 1000);
            await SaveAsync(scene);
            await ShowAsync(scene, Row(scene, "Tailspin Shopper").Locator(".badge, span").Filter(new() { HasTextString = "Disabled" }).First, 2500);
        });

        await scene.StepAsync("stop-2", async () =>
        {
            await scene.ClickAsync(Row(scene, "Tailspin Shopper").Locator("a").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 1200);
            var modal = scene.Page.Locator(".modal.show").First;
            await ShowAsync(scene, modal.Locator(".modal-body"), 2500);
            await scene.WaitForNavigationAsync(() => scene.ClickAsync(modal.Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*(Ok|OK|Yes)\\s*$") }).First, pauseAfter: 400));
            await scene.PauseAsync(2500);
        });
    }
}

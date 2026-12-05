using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task OpenDashboardAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
    }

    // Clicks the menus (the ones that are closed) and then the item.
    private static async Task GoToAsync(Scene scene, string item, params string[] menus)
    {
        var link = scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(item) + "\\s*$") }).First;

        for (var i = 0; i < menus.Length; i++)
        {
            if (await link.IsVisibleAsync())
            {
                break;
            }

            // Settings has a Commerce menu of its own, after the top one; a menu that is already open stays open.
            var texts = scene.Page.Locator("#left-nav button[aria-expanded]:visible").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(menus[i]) + "\\s*$") });
            var toggle = i == 0 ? texts.First : texts.Last;

            if (await toggle.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(toggle, pauseAfter: 350);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(link);
        await scene.PauseAsync(500);
    }

    private static async Task SetAsync(Scene scene, ILocator field, string value)
    {
        await field.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(field, pauseAfter: 150);
        await field.FillAsync("");
        await scene.TypeAsync(field, value, 28);
        await scene.PauseAsync(350);
    }

    private static async Task TickAsync(Scene scene, string id, bool on = true)
    {
        var box = scene.Page.Locator("#" + id);
        await box.ScrollIntoViewIfNeededAsync();

        if (await box.IsCheckedAsync() != on)
        {
            await scene.ClickAsync(box, pauseAfter: 700);
        }
    }

    // The field with its label and hint: the parent of the input.
    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id).Locator("xpath=..");

    private static async Task ShowAsync(Scene scene, ILocator locator, int milliseconds = 1800)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(locator);
        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    private static async Task SaveAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:has-text('Save')").First);
        await scene.PauseAsync(800);
    }

    private static ILocator Heading(Scene scene, string text)
        => scene.Page.Locator("h1, h2, h3, h4, h5, .card-header, legend").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator Row(Scene scene, string name) => scene.Page.Locator("li.item").Filter(new() { HasTextString = name }).First;

    // Opens a platform of the list with its Edit link (in the row, or in its actions menu).
    private static async Task EditPlatformAsync(Scene scene, string name)
    {
        var row = Row(scene, name);
        var edit = row.Locator("a").Filter(new() { HasTextString = "Edit" }).First;

        if (!await edit.IsVisibleAsync())
        {
            await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 700);
        }

        await scene.ClickAndWaitForNavigationAsync(edit);
        await scene.PauseAsync(600);
    }

    private static async Task BeforeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pre-1", async () =>
        {
            await GoToAsync(scene, "General", "Settings");
            await SetAsync(scene, scene.Page.Locator("#ISite_BaseUrl"), "https://shop.contoso.example.com");
            await SaveAsync(scene);
        });

        await scene.StepAsync("pre-2", async () =>
        {
            await GoToAsync(scene, "Store", "Settings", "Commerce");
            await Heading(scene, "Website and Policies").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await SetAsync(scene, scene.Page.Locator("#ISite_StoreProfileSettings_TermsOfService"), "/terms");
            await SetAsync(scene, scene.Page.Locator("#ISite_StoreProfileSettings_PrivacyPolicy"), "/privacy");

            foreach (var id in new[] { "Website", "ReturnPolicy", "ShippingPolicy", "Faq", "Contact", "About" })
            {
                await ShowAsync(scene, Field(scene, "ISite_StoreProfileSettings_" + id), 250);
            }

            await SaveAsync(scene);
            await Heading(scene, "Website and Policies").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("pre-3", async () =>
        {
            await GoToAsync(scene, "Stripe", "Settings", "Payments");
            await scene.PauseAsync(700);
            await GoToAsync(scene, "Product Feeds", "Settings", "Commerce");
            await TickAsync(scene, "ISite_ProductFeedSettings_ShowToAgentsByDefault");
            await TickAsync(scene, "ISite_ProductFeedSettings_AgentCheckoutByDefault");
            await ShowAsync(scene, Field(scene, "ISite_ProductFeedSettings_ShowToAgentsByDefault"), 800);
            await ShowAsync(scene, Field(scene, "ISite_ProductFeedSettings_AgentCheckoutByDefault"), 800);
            await SaveAsync(scene);
        });
    }

    private static async Task PlatformAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("plat-1", async () =>
        {
            await GoToAsync(scene, "AI Agents", "Commerce");
            await ShowAsync(scene, Row(scene, "Test agent platform"), 600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Add Platform" }).First);
            await scene.PauseAsync(500);
            await SetAsync(scene, scene.Page.Locator("#AgentPlatform_Name"), "Northwind Assistant");
            await scene.ClickAsync(scene.Page.Locator("#AgentPlatform_Description"), pauseAfter: 150);
            await scene.Page.Locator("#AgentPlatform_Description").FillAsync("Northwind's shopping assistant. Contact: partners@example.com");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("plat-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "protocol-ucp"), 1600);
            await ShowAsync(scene, Field(scene, "protocol-acp"), 1600);
            await TickAsync(scene, "protocol-acp");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("plat-3", async () =>
        {
            await ShowAsync(scene, Field(scene, "AgentPlatform_Enabled"), 2000);
            await TickAsync(scene, "AgentPlatform_TestMode");
            await ShowAsync(scene, Field(scene, "AgentPlatform_TestMode"), 2200);
        });

        await scene.StepAsync("plat-4", async () =>
        {
            await Heading(scene, "How It Signs In").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await SetAsync(scene, scene.Page.Locator("#AgentPlatform_AllowedIpRanges"), "203.0.113.0/24");
            await ShowAsync(scene, Field(scene, "AgentPlatform_AllowedIpRanges"), 1500);
            await SaveAsync(scene);
        });
    }

    private static async Task KeysAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/commerce/ai-agents");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("key-1", async () =>
        {
            await EditPlatformAsync(scene, "Northwind Assistant");
            await Heading(scene, "How It Signs In").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1200);
            var newKey = scene.Page.Locator("button").Filter(new() { HasTextString = "New API Key" }).First;

            // The page asks nothing before it makes the key, although the button carries a message for a dialog.
            await scene.WaitForNavigationAsync(() => scene.ClickAsync(newKey, pauseAfter: 400));
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("key-2", async () =>
        {
            var message = scene.Page.Locator(".toast, .alert").Filter(new() { HasTextString = "agk_" }).First;
            await ShowAsync(scene, message, 3200);

            // The key goes to a file off camera, for the test order.
            var text = await message.InnerTextAsync();
            var match = Regex.Match(text, "agk_[A-Za-z0-9_\\-]+");

            if (match.Success)
            {
                File.WriteAllText(KeyFile, match.Value);
            }

            await Heading(scene, "How It Signs In").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator("label, div").Filter(new() { HasTextRegex = new Regex("^\\s*API key") }).Last, 2800);
        });

        await scene.StepAsync("key-3", async () =>
        {
            await Heading(scene, "Payments and Order Updates").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await ShowAsync(scene, Field(scene, "AgentPlatform_AllowedPaymentHandlers"), 1500);
            await SetAsync(scene, scene.Page.Locator("#AgentPlatform_WebhookUrl"), "https://northwind-assistant.example.com/webhooks/orders");
            await ShowAsync(scene, Field(scene, "AgentPlatform_WebhookUrl"), 1500);
            await SaveAsync(scene);
            await EditPlatformAsync(scene, "Northwind Assistant");
            await Heading(scene, "Payments and Order Updates").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("key-4", async () =>
        {
            var newSecret = scene.Page.Locator("button").Filter(new() { HasTextString = "New Secret" }).First;
            await scene.WaitForNavigationAsync(() => scene.ClickAsync(newSecret, pauseAfter: 300));
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator(".toast, .alert").Filter(new() { HasTextString = "whsec_" }).First, 3200);
            await Heading(scene, "Payments and Order Updates").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1800);
        });
    }

    private static async Task TestAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("test-1", async () =>
        {
            await GoToAsync(scene, "AI Agents", "Commerce");
            await ShowAsync(scene, Row(scene, "Northwind Assistant").Locator(".badge, span").Filter(new() { HasTextString = "Test mode" }).First, 900);
            await ShowAsync(scene, Row(scene, "Test agent platform").Locator(".badge, span").Filter(new() { HasTextString = "Test mode" }).First, 900);
            await GoToAsync(scene, "Features", "Tools");
            await SetAsync(scene, scene.Page.Locator("input[type=search], #search-box").First, "Test payments");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("test-2", async () =>
        {
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("test-3", async () =>
        {
            await GoToAsync(scene, "Orders", "Commerce");
            await scene.ClickAsync(scene.Page.Locator("div.bootstrap-select button.dropdown-toggle").Filter(new() { HasTextString = "Every channel" }).First, pauseAfter: 900);
            await scene.WaitForNavigationAsync(() => scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = "AI agents" }).First, pauseAfter: 400));
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.item a").Filter(new() { HasTextString = "View" }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("test-4", async () =>
        {
            await GoToAsync(scene, "AI Agents", "Commerce");
            await EditPlatformAsync(scene, "Northwind Assistant");
            await TickAsync(scene, "AgentPlatform_TestMode", false);
            await ShowAsync(scene, Field(scene, "AgentPlatform_TestMode"), 500);
            await SaveAsync(scene);
            await scene.PauseAsync(800);
        });
    }
}

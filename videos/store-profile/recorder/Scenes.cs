using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Store profile video, one method per "clip" of storyboard.json. The store's name, contacts and address, a
/// paid order of Jamie Chen and a bank transfer receipt are seeded outside the capture; see README.md.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-store", StoreAsync),
        ("04-contact", ContactAsync),
        ("05-policies", PoliciesAsync),
        ("06-address", AddressAsync),
        ("07-used", UsedAsync),
    ];

    private const string StorePath = "/Admin/Settings/store-profile";

    private static ILocator ByName(Scene scene, string id) => scene.Page.Locator("#ISite_StoreProfileSettings_" + id);

    // The block of a form field: its label, the box and its hint.
    private static ILocator BlockOf(Scene scene, string id)
        => ByName(scene, id).Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]");

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("fieldset.ocat-card").Filter(new() { Has = scene.Page.Locator("legend", new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }) }).First;

    private static async Task ToAsync(Scene scene, ILocator target, int pause = 500)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(pause);
    }

    // Opens Settings and its Commerce group in the admin menu, then clicks the page.
    private static async Task SettingsPathAsync(Scene scene, string href)
    {
        var nav = scene.Page.Locator("#left-nav");

        foreach (var group in new[] { "Settings", "Commerce" })
        {
            var button = nav.Locator("button.nav-group-label, button.item-label").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(group)}\s*$") }).Last;

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 500);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(nav.Locator($"a[href$='{href}']").First);
    }

    private static async Task TypeInAsync(Scene scene, string id, string value)
    {
        await scene.TypeAsync(ByName(scene, id), value, delay: 70);
    }

    private static async Task StoreAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sto-1", async () =>
        {
            await SettingsPathAsync(scene, StorePath);
            await scene.PauseAsync(800);
            await ShowAsync(scene, Card(scene, "The Store").Locator("p").First, "Who the store is", 2400);
            await ShowAsync(scene, BlockOf(scene, "Name"), "Name", 3200);
        });

        await scene.StepAsync("sto-2", async () =>
        {
            await ToAsync(scene, BlockOf(scene, "LogoUrl"));
            await scene.HighlightAsync(BlockOf(scene, "LogoUrl"), "Logo");
            await TypeInAsync(scene, "LogoUrl", "/media/contoso-logo.png");
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(BlockOf(scene, "TaxId"), "Tax ID");
            await TypeInAsync(scene, "TaxId", "12-3456789");
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
        });
    }

    private static async Task ContactAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(StorePath);
        await scene.StartCaptureAsync();

        await scene.StepAsync("con-1", async () =>
        {
            var card = Card(scene, "How Customers Reach the Store");
            await ToAsync(scene, card, 900);
            await ShowAsync(scene, BlockOf(scene, "Email"), "Email", 2400);
            await ShowAsync(scene, BlockOf(scene, "Phone"), "Phone", 3600);
        });

        await scene.StepAsync("con-2", async () =>
        {
            await ShowAsync(scene, Card(scene, "How Customers Reach the Store"), "Seen on receipts, invoices and order emails", 5000);
        });
    }

    private static async Task PoliciesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(StorePath);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pol-1", async () =>
        {
            var card = Card(scene, "Website and Policies");
            await ToAsync(scene, card, 900);
            await ShowAsync(scene, card.Locator("p").First, "Links the store's pages", 2400);
            await ShowAsync(scene, BlockOf(scene, "Website"), "Website", 3200);
        });

        await scene.StepAsync("pol-2", async () =>
        {
            foreach (var (id, label, value) in new[] { ("TermsOfService", "Terms of service", "/terms"), ("PrivacyPolicy", "Privacy policy", "/privacy"), ("ReturnPolicy", "Return policy", "/returns"), ("ShippingPolicy", "Shipping policy", "/shipping") })
            {
                await ToAsync(scene, BlockOf(scene, id), 300);
                await scene.HighlightAsync(BlockOf(scene, id), label);
                await TypeInAsync(scene, id, value);
                await scene.PauseAsync(700);
                await scene.ClearHighlightsAsync();
            }
        });

        await scene.StepAsync("pol-3", async () =>
        {
            foreach (var (id, label, value) in new[] { ("Faq", "Frequently asked questions", "/faq"), ("Contact", "Contact page", "/contact"), ("About", "About page", "/about") })
            {
                await ToAsync(scene, BlockOf(scene, id), 300);
                await scene.HighlightAsync(BlockOf(scene, id), label);
                await TypeInAsync(scene, id, value);
                await scene.PauseAsync(900);
                await scene.ClearHighlightsAsync();
            }

            await scene.PauseAsync(1500);
        });
    }

    private static async Task AddressAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(StorePath);

        // What the earlier cards held is typed off the camera, so that the one Save keeps the whole page.
        await ByName(scene, "LogoUrl").FillAsync("/media/contoso-logo.png");
        await ByName(scene, "TaxId").FillAsync("12-3456789");
        await ByName(scene, "TermsOfService").FillAsync("/terms");
        await ByName(scene, "PrivacyPolicy").FillAsync("/privacy");
        await ByName(scene, "ReturnPolicy").FillAsync("/returns");
        await ByName(scene, "ShippingPolicy").FillAsync("/shipping");
        await ByName(scene, "Faq").FillAsync("/faq");
        await ByName(scene, "Contact").FillAsync("/contact");
        await ByName(scene, "About").FillAsync("/about");
        await scene.StartCaptureAsync();

        await scene.StepAsync("adr-1", async () =>
        {
            var card = Card(scene, "Address");
            await ToAsync(scene, card, 900);
            await ShowAsync(scene, card.Locator(".address-editor").First, "Where the store is", 5200);
        });

        await scene.StepAsync("adr-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(3500);
        });
    }

    private static async Task UsedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("use-1", async () =>
        {
            var nav = scene.Page.Locator("#left-nav");
            var commerce = nav.Locator("button.nav-group-label, button.item-label").Filter(new() { HasTextRegex = new Regex(@"^\s*Commerce\s*$") }).First;

            if (await commerce.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(commerce, pauseAfter: 500);
            }

            await scene.ClickAndWaitForNavigationAsync(nav.Locator("a[href$='/Admin/transactions']").First);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item.item a").First);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "View receipt"));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("body").GetByText("Contoso Outdoor").First, "The name from the store profile", 2600);
            await ShowAsync(scene, scene.Page.Locator("body").GetByText("100 Main Street").First, "The address", 2600);
        });

        await scene.StepAsync("use-2", async () =>
        {
            await SettingsPathAsync(scene, "/Admin/Settings/shipping");
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("a.nav-link").Filter(new() { HasTextRegex = new Regex(@"^\s*Sending Parcels\s*$") }).First, pauseAfter: 1000);
            await ShowAsync(scene, scene.Page.Locator("#tab-sending-parcels").First, "The address parcels ship from", 3000);
            await SettingsPathAsync(scene, "/Admin/Settings/tax-origin");
            await scene.PauseAsync(3200);
        });
    }
}

using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Agentic Commerce setup video, one method per "clip" of storyboard.json.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("04-before", BeforeAsync),
        ("05-platform", PlatformAsync),
        ("06-keys", KeysAsync),
        ("07-test", TestAsync),
    ];

    // Where the clip of the keys leaves the platform's API key, for the off-camera test order (never committed).
    private static string KeyFile { get; } = Environment.GetEnvironmentVariable("VIDEO_KEY_FILE") ?? "C:/cavideo/r4/L4/agent-key.txt";

    // The made-up catalog of the Contoso demo store: title, SKU, price, picture, description.
    private static readonly (string Title, string Sku, string Price, string Picture, string Description)[] s_catalog =
    [
        ("Trail Runner Shoe", "SHOE-100", "89", "trail-runner-shoe", "<p>A light, grippy shoe for wet and dry trails.</p>"),
        ("Canvas Day Pack", "PACK-200", "54", "canvas-day-pack", "<p>A 20 liter day pack in waxed canvas with a padded back.</p>"),
        ("Steel Water Bottle", "BOTTLE-300", "19", "steel-water-bottle", "<p>Keeps drinks cold for a day and hot for twelve hours.</p>"),
    ];

    /// <summary>
    /// Adds the demo store: three products and a shipping zone with one flat rate (not recorded).
    /// </summary>
    public static async Task PrepareAsync(IBrowser browser)
    {
        var page = await Seed.NewPageAsync(browser);

        // Stage "store": the store's name, which the first clip leaves as it is.
        if (Environment.GetEnvironmentVariable("VIDEO_STAGE") == "store")
        {
            await Seed.SubmitAsync(page, "/Admin/Settings/store-profile", new() { ["ISite.StoreProfileSettings.Name"] = "Contoso" }, "css:button.btn-primary[type=submit]");
            await page.Context.CloseAsync();

            return;
        }

        // Stage "clearip": a request from this machine is refused while Allowed IP addresses holds only 203.0.113.0/24.
        if (Environment.GetEnvironmentVariable("VIDEO_STAGE") == "clearip")
        {
            await page.GotoAsync(BaseUrl + "/Admin/commerce/ai-agents");
            var edit = await page.Locator("li.item").Filter(new() { HasTextString = "Northwind Assistant" }).Locator("a[href*='/ai-agents/edit/']").First.GetAttributeAsync("href");
            await Seed.SubmitAsync(page, edit, new() { ["AgentPlatform.AllowedIpRanges"] = "" }, "css:button.btn-primary[type=submit]:not([formaction])");
            await page.Context.CloseAsync();

            return;
        }

        await page.GotoAsync(BaseUrl + "/Admin/shipping/zones");

        if (await page.Locator("a[href*='/zones/edit/']").CountAsync() == 0)
        {
            await Seed.SubmitAsync(page, "/Admin/shipping/zones/create", new() { ["ShippingZone.Name"] = "Everywhere", ["ShippingZone.RestOfWorld"] = "true" }, "css:button.btn-primary[type=submit]");
            await page.GotoAsync(BaseUrl + "/Admin/shipping/zones");
        }

        var zone = (await page.Locator("a[href*='/zones/edit/']").First.GetAttributeAsync("href")).Split('/').Last();
        await page.GotoAsync(BaseUrl + $"/Admin/shipping/zones/edit/{zone}");

        if (!(await page.Locator("body").InnerTextAsync()).Contains("Standard shipping"))
        {
            await Seed.SubmitAsync(page, $"/Admin/shipping/zones/{zone}/methods/create/Flat", new() { ["ShippingMethod.Name"] = "Standard shipping", ["ShippingMethod.Amount"] = "6" }, "css:button.btn-primary[type=submit]");
        }

        foreach (var product in s_catalog)
        {
            await Seed.CreateAsync(page, "Product", new()
            {
                ["TitlePart.Title"] = product.Title,
                ["ProductPart.Price"] = product.Price,
                ["ProductPart.Sku"] = product.Sku,
                ["HtmlBodyPart.Html"] = product.Description,
                ["Product.Images.Paths"] = Seed.Pictures($"products/{product.Picture}.jpg"),
            });
            Console.WriteLine($"Created {product.Title}");
        }

        await page.Context.CloseAsync();
    }
}

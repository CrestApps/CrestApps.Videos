using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task DumpAsync(IPage page, string what)
    {
        Console.WriteLine($"--- {what}: {page.Url}");
        foreach (var e in await page.Locator("main input:not([type=hidden]), main select, main textarea, main button, main a.btn").AllAsync())
        {
            var tag = await e.EvaluateAsync<string>("e => e.tagName + ' #' + e.id + ' [' + (e.getAttribute('name')||'') + '] ' + (e.type||'') + ' ' + (e.textContent||'').trim().slice(0,40) + ' ' + (e.getAttribute('href')||'')");
            Console.WriteLine("   " + tag.Replace("\n", " "));
        }
    }

    // Starts an asset of a type from the type list's row button, names it and gives it an owner.
    private static async Task NewAssetAsync(IPage page, string type, string name, string serial, string ownerKind, string ownerSearch, string ownerName, bool address)
    {
        await page.GotoAsync(BaseUrl + "/Admin/assets/types");
        var row = page.Locator(".list-group-item.item").Filter(new() { HasTextString = type }).First;
        await row.Locator("a:has-text('Add Asset')").First.ClickAsync();
        await page.Locator("#Asset_Name").FillAsync(name);
        if (serial is not null)
        {
            await page.Locator("#Asset_SerialNumber").FillAsync(serial);
        }

        if (ownerKind is not null)
        {
            await page.Locator("#Asset_OwnerKind").SelectOptionAsync(new SelectOptionValue { Label = ownerKind });
            await Task.Delay(500);
            var picker = ownerKind == "An account" ? "asset-owner-account" : "asset-owner-contact";
            await PickQuietAsync(page, picker, ownerSearch, ownerName);
        }

        if (address)
        {
            await page.Locator("#Asset_AddressLine1").FillAsync("40 Maple Avenue");
            await page.Locator("#Asset_City").FillAsync("Cambridge");
            await page.Locator("#Asset_Region").FillAsync("MA");
            await page.Locator("#Asset_PostalCode").FillAsync("02139");
            await page.Locator("#Asset_Country").FillAsync("US");
        }

        await page.Locator("main button:has-text('Save')").Last.ClickAsync();
        await page.WaitForURLAsync("**/assets/view/**");
    }

    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1920, Height = 1080 } });
        var page = await context.NewPageAsync();
        var step = Environment.GetEnvironmentVariable("VIDEO_PREPARE") ?? "";

        if (step == "van")
        {
            await NewAssetAsync(page, "Service van", "Van 1", null, null, null, null, false);
            Console.WriteLine("van " + page.Url);
        }
        else if (step == "boilers")
        {
            for (var i = 1; i <= 11; i++)
            {
                await NewAssetAsync(page, "Boiler", "Fabrikam boiler " + i, null, "An account", "Fabrikam", "Fabrikam Apartments", true);
                Console.WriteLine("boiler " + i);
            }
        }
        else if (step == "workorders")
        {
            foreach (var summary in new[] { "No heat upstairs", "Replace the igniter" })
            {
                await page.GotoAsync(BaseUrl + "/Admin/work-orders");
                var link = page.Locator(".dropdown-menu a").Filter(new() { HasTextString = "Furnace repair" }).First;
                await page.GotoAsync(BaseUrl + await link.GetAttributeAsync("href"));
                await page.Locator("#WorkOrder_Summary").FillAsync(summary);
                var host = page.Locator(".bootstrap-select").Filter(new() { Has = page.Locator("select[name='WorkOrder.AssetIds'], select[name*='Asset']") }).First;
                await host.Locator("button.dropdown-toggle").First.ClickAsync();
                await host.Locator(".dropdown-menu li a").Filter(new() { HasTextString = "Alder Street furnace" }).First.ClickAsync();
                await page.Keyboard.PressAsync("Escape");
                await page.Locator("button:has-text('Create')").First.ClickAsync();
                await page.WaitForURLAsync("**/view/**");
                Console.WriteLine("made " + summary);
            }
        }
        else if (step == "dump-type")
        {
            await page.GotoAsync(BaseUrl + "/Admin/assets/types");
            await page.Locator("a.btn:has-text('Add Asset Type')").First.ClickAsync();
            await DumpAsync(page, "new type");
        }
        else if (step == "dump-van-edit")
        {
            await page.GotoAsync(BaseUrl + "/Admin/assets");
            await page.Locator(".list-group-item.item").Filter(new() { HasTextString = "Van 1" }).First.Locator("a:has-text('Edit')").First.ClickAsync();
            await DumpAsync(page, "van edit");
        }
        else if (step == "dump-asset")
        {
            await page.GotoAsync(BaseUrl + "/Admin/assets");
            await page.Locator(".list-group-item.item a[href*='/view/']").Filter(new() { HasTextString = "Van 1" }).First.ClickAsync();
            await DumpAsync(page, "asset view");
            Console.WriteLine((await page.Locator("main").InnerTextAsync()).Replace("\n", " | "));
        }

        await context.CloseAsync();
    }

}

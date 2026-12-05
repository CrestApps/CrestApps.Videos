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

    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1920, Height = 1080 } });
        var page = await context.NewPageAsync();
        var step = Environment.GetEnvironmentVariable("VIDEO_PREPARE") ?? "";

        if (step is "tick-on" or "tick-off")
        {
            await page.GotoAsync(BaseUrl + "/Admin/work-orders/settings/types");
            await page.Locator(".list-group-item").Filter(new() { HasTextString = "Furnace repair" }).First.Locator("a:has-text('Edit')").First.ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await page.Locator("input[name=AppointmentTypeIds]").First.SetCheckedAsync(step == "tick-on");
            await page.Locator("button:has-text('Save')").Last.ClickAsync();
            await page.WaitForURLAsync("**/settings/types");
            Console.WriteLine("type " + step);
        }
        else if (step == "book")
        {
            var tomorrow = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            await page.GotoAsync(BaseUrl + "/Admin/scheduling/appointments/new");
            await page.Locator("#AppointmentTypeId").SelectOptionAsync(new SelectOptionValue { Index = 0 });
            await page.Locator("#Date").FillAsync(tomorrow);
            await page.Locator("main button:has-text('Show Times')").ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            var slot = page.Locator("input[name=Start]").Filter(new() { Has = page.Locator("xpath=self::*") });
            var ids = await page.Locator("input[name=Start]").EvaluateAllAsync<string[]>("els => els.map(e => e.id)");
            Console.WriteLine("slots: " + string.Join(", ", ids));
            await page.Locator("label[for$='T15:00:00Z']").ClickAsync();
            await page.Locator("#CustomerName").FillAsync("Marta Ruiz");
            await page.Locator("#CustomerEmail").FillAsync("marta.ruiz@example.com");
            await page.Locator("#CustomerPhone").FillAsync("555-0177");
            await page.Locator("#Notes").FillAsync("Furnace clicks but doesn't light.");
            await page.Locator("main form button[type=submit]").Last.ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            Console.WriteLine("booked: " + page.Url + " | " + string.Join(" / ", await page.Locator(".alert, .text-danger, .validation-summary-errors, .field-validation-error").AllInnerTextsAsync()));
        }
        else if (step == "asset")
        {
            await page.GotoAsync(BaseUrl + "/Admin/assets/types");
            var add = page.GetByRole(AriaRole.Link, new() { Name = "Add Asset", Exact = true }).First;
            await page.GotoAsync(BaseUrl + await add.GetAttributeAsync("href"));
            await page.Locator("#Asset_Name").FillAsync("Fabrikam boiler room furnace");
            await page.Locator("#Asset_SerialNumber").FillAsync("NW-24-0788");
            var kinds = await page.Locator("#Asset_OwnerKind option").AllInnerTextsAsync();
            Console.WriteLine("kinds: " + string.Join(" | ", kinds));
            await page.Locator("#Asset_OwnerKind").SelectOptionAsync(new SelectOptionValue { Label = kinds.First(k => k.Contains("account", StringComparison.OrdinalIgnoreCase)) });
            await Task.Delay(800);
            await PickQuietAsync(page, "asset-owner-account", "Fabrikam", "Fabrikam Apartments");
            await page.Locator("button.save, button:has-text('Save')").First.ClickAsync();
            await Task.Delay(2500);
            Console.WriteLine("asset: " + page.Url);
        }
        else if (step == "dump-booking")
        {
            await page.GotoAsync(BaseUrl + "/Admin/scheduling/appointments/new");
            await page.Locator("#AppointmentTypeId").SelectOptionAsync(new SelectOptionValue { Index = 0 });
            await DumpAsync(page, "new");
            await page.Locator("button[type=submit]").First.ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await DumpAsync(page, "after submit");
        }
        else if (step == "dump-asset")
        {
            await page.GotoAsync(BaseUrl + "/Admin/assets/types");
            var add = page.GetByRole(AriaRole.Link, new() { Name = "Add Asset", Exact = true }).First;
            await page.GotoAsync(BaseUrl + await add.GetAttributeAsync("href"));
            await DumpAsync(page, "asset");
        }
        else if (step == "dump-type")
        {
            await page.GotoAsync(BaseUrl + "/Admin/work-orders/settings/types");
            await page.Locator(".list-group-item").Filter(new() { HasTextString = "Furnace repair" }).First.Locator("a:has-text('Edit')").First.ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await DumpAsync(page, "type");
        }

        await context.CloseAsync();
    }

}

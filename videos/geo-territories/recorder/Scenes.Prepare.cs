using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task DumpAsync(IPage page, string what)
    {
        Console.WriteLine($"--- {what}: {page.Url}");
        foreach (var e in await page.Locator("main input:not([type=hidden]), main select, main textarea, main button, main a.btn, main summary").AllAsync())
        {
            var tag = await e.EvaluateAsync<string>("e => e.tagName + ' #' + e.id + ' [' + (e.getAttribute('name')||'') + '] ' + (e.type||'') + ' ' + (e.textContent||'').trim().slice(0,40) + ' ' + (e.getAttribute('href')||'')");
            Console.WriteLine("   " + tag.Replace((char)10, (char)32));
        }
    }

    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1920, Height = 1080 } });
        var page = await context.NewPageAsync();
        var step = Environment.GetEnvironmentVariable("VIDEO_PREPARE") ?? "";

        if (step == "wo-radiator")
        {
            await page.GotoAsync(BaseUrl + "/Admin/work-orders/settings/types");
            await page.Locator(".list-group-item.item").Filter(new() { HasTextString = "Furnace repair" }).First.Locator("a:has-text('Add Work Order')").First.ClickAsync();
            await page.Locator("#WorkOrder_Summary").FillAsync("Radiator stays cold");
            await page.Locator("#WorkOrder_AddressLine1").FillAsync("3 Mill Lane");
            await page.Locator("#WorkOrder_City").FillAsync("Cambridge");
            await page.Locator("#WorkOrder_Region").FillAsync("MA");
            await page.Locator("#WorkOrder_PostalCode").FillAsync("02142");
            await page.Locator("#WorkOrder_Country").FillAsync("US");
            await page.Locator("button:has-text('Create')").First.ClickAsync();
            await page.WaitForURLAsync("**/view/**");
            Console.WriteLine("made " + page.Url);
        }
        else if (step == "dump-cards")
        {
            await page.GotoAsync(BaseUrl + "/Admin/geo/territories/edit", new() { WaitUntil = WaitUntilState.NetworkIdle });
            await page.WaitForTimeoutAsync(2500);
            foreach (var h in await page.Locator(".card, fieldset, legend, .card-header, h2, h3").AllAsync())
            {
                var t = await h.EvaluateAsync<string>("e => e.tagName + '.' + e.className + ' | ' + (e.textContent||'').trim().slice(0,50).split(String.fromCharCode(10)).join(' ')");
                Console.WriteLine("  card: " + t);
            }
            foreach (var h in await page.Locator(".leaflet-pm-toolbar a, .leaflet-bar a, .button-container").AllAsync())
            {
                var t = await h.EvaluateAsync<string>("e => e.className + ' | ' + (e.title||'') + ' | ' + (e.parentElement.className)");
                Console.WriteLine("  tool: " + t);
            }
            await page.ScreenshotAsync(new() { Path = Path.Combine(Root, "dump-territory.png") });
        }
        else if (step == "dump-territories")
        {
            await page.GotoAsync(BaseUrl + "/Admin/geo/territories", new() { WaitUntil = WaitUntilState.NetworkIdle });
            await page.WaitForTimeoutAsync(2000);
            Console.WriteLine((await page.Locator("main").InnerTextAsync()).Replace((char)10, (char)32));
            await page.ScreenshotAsync(new() { Path = Path.Combine(Root, "dump-territories.png") });
        }
        else if (step == "dump-find")
        {
            await page.GotoAsync(BaseUrl + "/Admin/geo/territories", new() { WaitUntil = WaitUntilState.NetworkIdle });
            Console.WriteLine(await page.Locator("main .card").Filter(new() { HasTextString = "Find the Territory" }).First.EvaluateAsync<string>("e => e.outerHTML"));
            Console.WriteLine(await page.Locator(".list-group-item.item").First.EvaluateAsync<string>("e => e.outerHTML"));
        }
        else if (step == "vals")
        {
            await page.GotoAsync(BaseUrl + "/Admin/Settings/geo");
            foreach (var e in await page.Locator("main input[type=number], main select").AllAsync())
            {
                Console.WriteLine(await e.EvaluateAsync<string>("e => e.id + ' = ' + e.value"));
            }
        }
        else if (step == "dump-features")
        {
            await page.GotoAsync(BaseUrl + "/Admin/Features", new() { WaitUntil = WaitUntilState.NetworkIdle });
            await page.Locator("input[type=search], #search-box, input[placeholder*=earch]").First.FillAsync("Maps");
            await page.WaitForTimeoutAsync(1200);
            foreach (var e in await page.Locator(".feature:visible, li.list-group-item:visible, .card:visible").AllAsync())
            {
                var t = await e.EvaluateAsync<string>("e => e.tagName + '.' + e.className + ' | ' + (e.textContent||'').trim().split(String.fromCharCode(10)).join(' ').slice(0,160)");
                Console.WriteLine("  " + t);
            }
            await page.ScreenshotAsync(new() { Path = Path.Combine(Root, "dump-features.png") });
        }
        else if (step == "dump-territory")
        {
            await page.GotoAsync(BaseUrl + "/Admin/geo/territories");
            await page.Locator("a.btn:has-text('Add Territory')").First.ClickAsync();
            await DumpAsync(page, "new territory");
        }
        else if (step == "dump-settings")
        {
            await page.GotoAsync(BaseUrl + "/Admin/Settings/geo");
            await DumpAsync(page, "geo settings");
            Console.WriteLine((await page.Locator("main").InnerTextAsync()).Replace((char)10, (char)32));
        }

        await context.CloseAsync();
    }
}

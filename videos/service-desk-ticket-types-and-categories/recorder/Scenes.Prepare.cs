using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1920, Height = 1080 } });
        var page = await context.NewPageAsync();
        var step = Environment.GetEnvironmentVariable("VIDEO_PREPARE") ?? "";

        if (step == "menu")
        {
            await page.GotoAsync(BaseUrl + "/Admin", new() { WaitUntil = WaitUntilState.NetworkIdle });
            await page.Locator("#left-nav button.nav-group-label").Filter(new() { HasTextString = "Tools" }).First.ClickAsync();
            await page.WaitForTimeoutAsync(1500);
            foreach (var e in await page.Locator("#left-nav a, #left-nav button").AllAsync())
            {
                var t = await e.EvaluateAsync<string>("e => (e.offsetParent ? 'VIS ' : 'hid ') + e.tagName + ' | ' + (e.textContent||'').trim().split(String.fromCharCode(10)).join(' ').slice(0,40)");
                if (t.StartsWith("VIS")) Console.WriteLine("  " + t);
            }
            await page.ScreenshotAsync(new() { Path = Path.Combine(Root, "dump.png") });
        }
        else if (step == "dump")
        {
            await page.GotoAsync(BaseUrl + (Environment.GetEnvironmentVariable("VIDEO_PATH") ?? "/Admin"), new() { WaitUntil = WaitUntilState.NetworkIdle });
            await page.WaitForTimeoutAsync(1500);
            await page.ScreenshotAsync(new() { Path = Path.Combine(Root, "dump.png"), FullPage = true });
            foreach (var e in await page.Locator("main a, main button, main input:not([type=hidden]), main select, aside a").AllAsync())
            {
                var t = await e.EvaluateAsync<string>("e => e.tagName + ' #' + e.id + ' [' + (e.getAttribute('name')||'') + '] ' + (e.type||'') + ' | ' + (e.textContent||'').trim().split(String.fromCharCode(10)).join(' ').slice(0,50) + ' | ' + (e.getAttribute('href')||'')");
                Console.WriteLine("  " + t);
            }
        }

        await context.CloseAsync();
    }
}

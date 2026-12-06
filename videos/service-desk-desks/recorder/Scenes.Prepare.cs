using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1920, Height = 1080 } });
        var page = await context.NewPageAsync();
        var step = Environment.GetEnvironmentVariable("VIDEO_PREPARE") ?? "";

        if (step == "copy-dialog")
        {
            await page.GotoAsync(BaseUrl + "/Admin/tickets/desks", new() { WaitUntil = WaitUntilState.NetworkIdle });
            var row = page.Locator("li.list-group-item, .list-group-item.item, tr").Filter(new() { HasTextString = "HR" }).First;
            Console.WriteLine(await row.EvaluateAsync<string>("e => e.outerHTML"));
            page.Dialog += (_, d) => { Console.WriteLine("NATIVE DIALOG: " + d.Message); _ = d.DismissAsync(); };
            await row.Locator("a:has-text('Delete')").First.ClickAsync(new() { NoWaitAfter = true });
            await page.WaitForTimeoutAsync(500);
            Console.WriteLine("url: " + page.Url);
            foreach (var m in await page.Locator(".modal, [role=dialog], .swal2-container").AllAsync())
            {
                Console.WriteLine("modal: " + await m.EvaluateAsync<string>("e => e.className + ' | visible=' + !!e.offsetParent + ' show=' + e.classList.contains('show') + ' | ' + e.textContent.trim().slice(0,120)"));
            }
            await page.ScreenshotAsync(new() { Path = Path.Combine(Root, "dump.png") });
            foreach (var e in await page.Locator("button:visible, a.btn:visible").AllAsync())
            {
                Console.WriteLine("  " + await e.EvaluateAsync<string>("e => e.tagName + ' ' + e.className + ' | ' + (e.textContent||'').trim().slice(0,30) + ' | in modal: ' + !!e.closest('.modal')"));
            }
        }

        await context.CloseAsync();
    }
}

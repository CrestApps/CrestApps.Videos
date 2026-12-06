using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1920, Height = 1080 } });
        var page = await context.NewPageAsync();
        var step = Environment.GetEnvironmentVariable("VIDEO_PREPARE") ?? "";

        if (step == "netidle")
        {
            var open = new Dictionary<IRequest, string>();
            page.Request += (_, r) => open[r] = r.Url;
            page.RequestFinished += (_, r) => open.Remove(r);
            page.RequestFailed += (_, r) => open.Remove(r);
            await page.GotoAsync(BaseUrl + "/Admin/tickets", new() { WaitUntil = WaitUntilState.NetworkIdle });
            var link = page.Locator("li.list-group-item.item").Filter(new() { HasTextString = "Cannot sign in" }).Locator(".summary .me-2 a").First;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                await page.RunAndWaitForNavigationAsync(() => link.ClickAsync(), new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 20000 });
                Console.WriteLine("idle after " + sw.ElapsedMilliseconds);
            }
            catch (Exception e)
            {
                Console.WriteLine("FAILED: " + e.Message.Split((char)10)[0] + " url " + page.Url);
            }
            foreach (var u in open.Values)
            {
                Console.WriteLine("OPEN: " + u);
            }
        }

        if (step == "jamie")
        {
            var jamie = await browser.NewContextAsync(new() { ViewportSize = new() { Width = 1920, Height = 1080 } });
            var other = await jamie.NewPageAsync();
            await other.GotoAsync(BaseUrl + "/Login", new() { WaitUntil = WaitUntilState.NetworkIdle });
            Console.WriteLine("login url: " + other.Url);
            foreach (var e in await other.Locator("input").AllAsync())
            {
                Console.WriteLine("  input " + await e.EvaluateAsync<string>("e => e.id + ' | ' + e.name + ' | ' + e.type"));
            }

            await other.Locator("#LoginForm_UserName, input[name='LoginForm.UserName']").First.FillAsync("jamie");
            await other.Locator("#LoginForm_Password, input[name='LoginForm.Password']").First.FillAsync("Password1!");
            await other.Locator("form button[type=submit], form input[type=submit]").Filter(new() { HasNot = other.Locator("[formaction]") }).Last.ClickAsync();
            await other.WaitForLoadStateAsync(LoadState.NetworkIdle);
            Console.WriteLine("after login: " + other.Url);
            await other.GotoAsync(BaseUrl + "/Admin/tickets", new() { WaitUntil = WaitUntilState.NetworkIdle });
            Console.WriteLine("tickets: " + other.Url + " rows " + await other.Locator("li.list-group-item.item").CountAsync());
        }

        await context.CloseAsync();
    }
}

using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // Nothing to prepare: the site is restored from its seeded copy (see README.md).
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    // Signs a fake buyer in and keeps the sign-in for the clip that shows their account.
    private static async Task<string> BuyerStateAsync(IBrowser browser, string user)
    {
        var path = Path.Combine(Root, $"state-{user}.json");
        var buyer = await browser.NewContextAsync(new BrowserNewContextOptions { ViewportSize = new ViewportSize { Width = Scene.Width, Height = Scene.Height } });
        var page = await buyer.NewPageAsync();
        page.SetDefaultTimeout(60_000);
        await page.GotoAsync(BaseUrl + "/Login");
        await page.Locator("#LoginForm_UserName").FillAsync(user);
        await page.Locator("#LoginForm_Password").FillAsync(Password);
        await page.Locator("#LoginForm_Password").PressAsync("Enter");
        await page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await buyer.StorageStateAsync(new() { Path = path });
        await buyer.CloseAsync();
        return path;
    }
}

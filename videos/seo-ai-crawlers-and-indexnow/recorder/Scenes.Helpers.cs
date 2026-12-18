using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator Btn(Scene scene, string text)
        => scene.Page.Locator("button, a.btn").Filter(new() { HasTextString = text }).First;

    private static ILocator Id(Scene scene, string id) => scene.Page.Locator("#" + id);

    // Picks an option of an ajax selectpicker: opens it, searches, and clicks the result.
    private static async Task PickAsync(Scene scene, string selectId, string search, string option)
    {
        var host = scene.Page.Locator(".bootstrap-select").Filter(new() { Has = scene.Page.Locator("#" + selectId) }).First;
        await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 600);
        await scene.TypeAsync(host.Locator(".bs-searchbox input").First, search, delay: 80);
        var result = host.Locator(".dropdown-menu li a").Filter(new() { HasTextString = option }).First;
        await result.WaitForAsync(new() { Timeout = 15000 });
        await scene.ClickAsync(result, pauseAfter: 600);
    }

    private static async Task PickQuietAsync(IPage page, string selectId, string search, string option)
    {
        var host = page.Locator(".bootstrap-select").Filter(new() { Has = page.Locator("#" + selectId) }).First;
        await host.Locator("button.dropdown-toggle").First.ClickAsync();
        await host.Locator(".bs-searchbox input").First.FillAsync(search);
        var result = host.Locator(".dropdown-menu li a").Filter(new() { HasTextString = option }).First;
        await result.WaitForAsync(new() { Timeout = 15000 });
        await result.ClickAsync();
    }

}

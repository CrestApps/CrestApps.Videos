using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator CardOf(Scene scene, string cssClass) => scene.Page.Locator(".ocat-card-" + cssClass).First;

    // The block of a field: the label, the field and its hint.
    private static ILocator Wrap(Scene scene, string id)
        => scene.Page.Locator("#" + id).Locator("xpath=ancestor::*[contains(concat(' ',normalize-space(@class),' '),' ocat-wrapper ') or contains(concat(' ',normalize-space(@class),' '),' form-check ') or contains(concat(' ',normalize-space(@class),' '),' mb-3 ')][1]");

    private static async Task TickAsync(Scene scene, string id)
    {
        var box = Id(scene, id);
        if (!await box.IsCheckedAsync())
        {
            await scene.ClickAsync(box, pauseAfter: 700);
        }
    }

    // Opens a native select, as a click does, and chooses an option; the popup itself is not drawn by the capture.
    private static async Task ChooseAsync(Scene scene, ILocator select, string label, int pause = 900)
    {
        await select.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(select, pauseAfter: pause);
        await scene.Page.Keyboard.PressAsync("Escape");
        await select.SelectOptionAsync(new SelectOptionValue { Label = label });
        await scene.PauseAsync(500);
    }

    private static async Task OpenCertificationAsync(Scene scene, string title)
    {
        await MenuAsync(scene, "Content", "Certification Types");
        await scene.PauseAsync(600);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }).First);
        await scene.PauseAsync(1000);
    }

    private static ILocator PersonRow(Scene scene, string user)
        => scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = user }).First;

    // Opens People on This Path of a certification type, off camera.
    private static async Task OpenPeopleQuietAsync(Scene scene, string title)
    {
        await scene.Page.GotoAsync(BaseUrl + "/Admin/certifications", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*People on This Path\\s*$") }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
}

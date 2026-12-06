using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task ShowAsync(Scene scene, ILocator target, int pause = 900)
    {
        await scene.HighlightAsync(target);
        await scene.PauseAsync(pause);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator RowOf(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item, .list-group-item.item, tr").Filter(new() { HasTextString = text }).First;

    private static ILocator Text(Scene scene, string text)
        => scene.Page.GetByText(text, new() { Exact = false }).First;

    // The row of a form field: its label, the field and the hint.
    private static ILocator Row(Scene scene, string id)
        => scene.Page.Locator(".ocat-wrapper").Filter(new() { Has = scene.Page.Locator("#" + id) }).First;

    private static ILocator SideLink(Scene scene, string text)
        => scene.Page.Locator("#left-nav a, #left-nav button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator SideLinkLast(Scene scene, string text)
        => scene.Page.Locator("#left-nav a, #left-nav button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).Last;

    // Clicks the entries of the admin menu in turn, such as Service Desk, Statuses.
    private static async Task MenuAsync(Scene scene, params string[] path)
    {
        for (var i = 0; i < path.Length; i++)
        {
            var link = i == 0 ? SideLink(scene, path[i]) : SideLinkLast(scene, path[i]);
            if (i < path.Length - 1)
            {
                // An open group stays open: clicking it again would close it.
                if (await link.GetAttributeAsync("aria-expanded") != "true")
                {
                    await scene.ClickAsync(link, pauseAfter: 700);
                }
            }
            else
            {
                await scene.ClickAndWaitForNavigationAsync(link);
                await scene.PauseAsync(700);
            }
        }
    }

    private static ILocator Picker(IPage page, string selectId)
        => page.Locator(".bootstrap-select").Filter(new() { Has = page.Locator("#" + selectId) }).First;

    private static ILocator ModalButton(Scene scene, string pattern)
        => scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(pattern) }).First;

    // Replaces the number in a field, typing it so it shows.
    private static async Task TypeNumberAsync(Scene scene, string id, string value)
    {
        await Id(scene, id).FillAsync("");
        await scene.TypeAsync(Id(scene, id), value, delay: 140);
    }

    private static async Task ToAsync(Scene scene, string id)
    {
        await scene.Page.Locator("#" + id).First.EvaluateAsync("e => e.scrollIntoView({ block: 'center', behavior: 'smooth' })");
        await scene.PauseAsync(1000);
    }

    // A field of a settings form, found by the end of its id (the ids of a part's settings start with the type and part names).
    private static ILocator Ends(Scene scene, string suffix) => scene.Page.Locator($"[id$='{suffix}']").First;

    private static ILocator RowEnds(Scene scene, string suffix)
        => scene.Page.Locator(".ocat-wrapper").Filter(new() { Has = scene.Page.Locator($"[id$='{suffix}']") }).First;

    private static ILocator PickerHost(Scene scene, string idPrefix)
        => scene.Page.Locator(".bootstrap-select").Filter(new() { Has = scene.Page.Locator($"select[id*='{idPrefix}']") }).First;

    private static async Task ToLocatorAsync(Scene scene, ILocator target)
    {
        await target.EvaluateAsync("e => e.scrollIntoView({ block: 'center', behavior: 'smooth' })");
        await scene.PauseAsync(1000);
    }

}

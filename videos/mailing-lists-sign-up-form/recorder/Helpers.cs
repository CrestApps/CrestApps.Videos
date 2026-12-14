using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static Regex Exact(string text) => new("^" + (char)92 + "s*" + Regex.Escape(text) + (char)92 + "s*$");

    private static async Task OpenDashboardAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
    }

    // Clicks the menus (the ones that are closed) and then the item.
    private static async Task GoToAsync(Scene scene, string item, params string[] menus)
    {
        var link = scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(item) + "\\s*$") }).First;

        for (var i = 0; i < menus.Length; i++)
        {
            if (await link.IsVisibleAsync())
            {
                break;
            }

            // Settings has a Commerce menu of its own, after the top one; a menu that is already open stays open.
            var texts = scene.Page.Locator("#left-nav button[aria-expanded]:visible").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(menus[i]) + "\\s*$") });
            var toggle = i == 0 ? texts.First : texts.Last;

            if (await toggle.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(toggle, pauseAfter: 700);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(link);
        await scene.PauseAsync(250);
    }

    private static async Task SetAsync(Scene scene, ILocator field, string value)
    {
        await field.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(field, pauseAfter: 150);
        await field.FillAsync("");
        await scene.TypeAsync(field, value, 28);
        await scene.PauseAsync(350);
    }

    private static async Task TickAsync(Scene scene, string id, bool on = true)
    {
        var box = scene.Page.Locator("#" + id);
        await box.ScrollIntoViewIfNeededAsync();

        if (await box.IsCheckedAsync() != on)
        {
            await scene.ClickAsync(box, pauseAfter: 700);
        }
    }

    // The field with its label and hint: the parent of the input.
    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id).Locator("xpath=..");

    private static async Task ShowAsync(Scene scene, ILocator locator, int milliseconds = 1800)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(locator);
        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    private static async Task SaveAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:has-text('Save')").First);
        await scene.PauseAsync(800);
    }

    private static ILocator Heading(Scene scene, string text)
        => scene.Page.Locator("h1, h2, h3, h4, h5, .card-header, legend").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator Row(Scene scene, string name) => scene.Page.Locator("li.item").Filter(new() { HasTextString = name }).First;

    // Opens a platform of the list with its Edit link (in the row, or in its actions menu).
    private static async Task EditPlatformAsync(Scene scene, string name)
    {
        var row = Row(scene, name);
        var edit = row.Locator("a").Filter(new() { HasTextString = "Edit" }).First;

        if (!await edit.IsVisibleAsync())
        {
            await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 700);
        }

        await scene.ClickAndWaitForNavigationAsync(edit);
        await scene.PauseAsync(600);
    }

    private static async Task ClickCutAsync(Scene scene, ILocator locator)
    {
        await scene.MoveToAsync(locator);
        await scene.PauseAsync(180);
        await scene.OffCameraAsync(() => scene.WaitForNavigationAsync(() => locator.ClickAsync()), 150);
    }

    private static async Task GoToCutAsync(Scene scene, string item, params string[] menus)
    {
        var link = scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = Exact(item) }).First;

        for (var i = 0; i < menus.Length; i++)
        {
            if (await link.IsVisibleAsync())
            {
                break;
            }

            var toggle = scene.Page.Locator("#left-nav button[aria-expanded]:visible").Filter(new() { HasTextRegex = Exact(menus[i]) }).First;

            if (await toggle.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(toggle, pauseAfter: 500);
            }
        }

        await ClickCutAsync(scene, link);
    }

    private static ILocator SaveButton(Scene scene) => scene.Page.Locator("button[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Save") }).Last;

    private static async Task ScrollByAsync(Scene scene, int pixels, int steps = 6)
    {
        for (var i = 0; i < steps; i++)
        {
            await scene.Page.EvaluateAsync("p => window.scrollBy(0, p)", pixels / steps);
            await scene.PauseAsync(150);
        }
    }

    private static async Task TabAsync(Scene scene, string name)
        => await scene.ClickAsync(scene.Page.Locator("a.nav-link:visible, button.nav-link:visible").Filter(new() { HasTextRegex = Exact(name) }).First, pauseAfter: 700);

    // Opens the picker of a field (a selectpicker) and chooses an entry by its text.
    private static async Task PickAsync(Scene scene, string dataId, string text, string? search = null)
    {
        var button = scene.Page.Locator($"button[data-id='{dataId}']");
        await button.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(button, pauseAfter: 500);

        if (search is not null)
        {
            await scene.Page.Keyboard.TypeAsync(search, new() { Delay = 60 });
            await scene.PauseAsync(1500);
        }

        var item = button.Locator("xpath=following-sibling::div[contains(@class,'dropdown-menu')]").Locator("li a").Filter(new() { HasTextRegex = new Regex("^" + (char)92 + "s*" + Regex.Escape(text)) }).First;
        await item.WaitForAsync();
        await scene.ClickAsync(item, pauseAfter: 600);
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(300);
        await scene.Page.Locator("body").ClickAsync(new() { Position = new() { X = 5, Y = 5 } });
    }




    // A field of the editor with its label and hint, or a checkbox with its label and hint.
    private static ILocator Block(Scene scene, string id)
        => scene.Page.Locator("#" + id).Locator("xpath=ancestor::*[contains(@class,'ocat-wrapper') or contains(@class,'form-check') or contains(@class,'ocat-limited-wrapper') or contains(@class,'mb-3')][1]");

    private static async Task ShowManyAsync(Scene scene, int milliseconds, params ILocator[] targets)
    {
        foreach (var target in targets)
        {
            if (await target.CountAsync() > 0)
            {
                await target.First.ScrollIntoViewIfNeededAsync();
                await scene.HighlightAsync(target.First, padding: 3);
            }
        }

        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }
}

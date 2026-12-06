using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. 03 to 06 read as a signed-out visitor, 07 as a visitor and then as
/// the customer jamie, and 08 changes a widget as the admin, so record them in order on one site.
/// </summary>
public static partial class Scenes
{
    private const string Help = "/help";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-home", HomeAsync),
        ("04-category", CategoryAsync),
        ("05-search", SearchAsync),
        ("06-article", ArticleAsync),
        ("07-readers", ReadersAsync),
        ("08-widgets", WidgetsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    private static async Task GoMenuAsync(Scene scene, string group, string href)
    {
        var button = NavButton(scene, group);

        if (await button.GetAttributeAsync("aria-expanded") != "true")
        {
            await scene.ClickAsync(button, pauseAfter: 400);
        }

        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"#left-nav a[href$='{href}']").First);
        await scene.PauseAsync(600);
    }

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Wrap(ILocator inner)
        => inner.Locator("xpath=ancestor::div[contains(@class,'mb-2') or contains(@class,'mb-3') or contains(@class,'form-check')][1]");

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card-header").Filter(new() { HasTextString = title }).First.Locator("xpath=ancestor::div[contains(@class,'card')][1]");

    private static ILocator Item(Scene scene, string name)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = name }).First;

    private static async Task TypeInAsync(Scene scene, ILocator box, string value, int delay = 45)
    {
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: delay);
        await scene.PauseAsync(300);
    }

    // The confirmation dialog of the page: Cancel is the first button, the action the last.
    private static async Task ConfirmAsync(Scene scene, int before = 1400, int after = 1200)
    {
        await scene.PauseAsync(before);
        await scene.ClickAsync(scene.Page.Locator(".modal.show .modal-footer button").Last, pauseAfter: after);
        await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }



    private static ILocator Holder(Scene scene, string name)
        => scene.Page.Locator("div.bootstrap-select").Filter(new() { Has = scene.Page.Locator($"select[name='{name}']") }).First;

    private static async Task ChooseAsync(Scene scene, string name, string option, int pauseOpen = 1200, int pauseAfter = 800)
    {
        var holder = Holder(scene, name);
        await scene.ClickAsync(holder.Locator("button.dropdown-toggle").First, pauseAfter: pauseOpen);
        await scene.ClickAsync(holder.Locator(".dropdown-menu.show .dropdown-item, .dropdown-menu.show li a").Filter(new() { HasTextString = option }).First, pauseAfter: pauseAfter);
    }




    private static ILocator Section(Scene scene, string heading)
        => scene.Page.Locator("section").Filter(new() { Has = scene.Page.Locator("h2 a", new() { HasTextString = heading }) }).First;

    private static ILocator Searchbox(Scene scene) => scene.Page.Locator("input[name=q]").First;

    private static ILocator SearchButton(Scene scene) => scene.Page.Locator("form.knowledge-base-search button[type=submit]").First;

    private static ILocator Categories(Scene scene) => scene.Page.Locator("nav.knowledge-base-categories").First;

    private static async Task HomeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/");
        await scene.StartCaptureAsync();

        await scene.StepAsync("hm-1", async () =>
        {
            await scene.NavigateAsync(Help);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("form.knowledge-base-search").First, "Search the articles", 3200);
        });

        await scene.StepAsync("hm-2", async () =>
        {
            await ScrollToAsync(Section(scene, "Billing"), "start");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Section(scene, "Billing"), "A section per category", 2600);
            await ShowAsync(scene, Section(scene, "Orders"), "Track your order comes first", 3000);
        });

        await scene.StepAsync("hm-3", async () =>
        {
            await ScrollToAsync(Categories(scene), "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, Categories(scene), "Categories, with their counts", 4000);
        });

        await scene.HoldAsync(2);
    }

    private static async Task CategoryAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync(Help);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ct-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Categories(scene).Locator("a").Filter(new() { HasTextString = "Accounts" }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("section").First, "The articles of Accounts and Passwords", 3400);
        });

        await scene.StepAsync("ct-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("form.knowledge-base-search").First, "Search inside the category", 2400);
            await TypeInAsync(scene, Searchbox(scene), "password", 70);
            await scene.ClickAndWaitForNavigationAsync(SearchButton(scene));
            await scene.PauseAsync(1500);
        });

        await scene.HoldAsync(2);
    }

    private static async Task SearchAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync(Help + "?category=" + await CategoryIdAsync(scene, "Accounts"));
        await scene.StartCaptureAsync();

        await scene.StepAsync("sr-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Categories(scene).Locator("a").Filter(new() { HasTextString = "All articles" }).First);
            await scene.PauseAsync(800);
            await TypeInAsync(scene, Searchbox(scene), "order", 70);
            await scene.ClickAndWaitForNavigationAsync(SearchButton(scene));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("sr-2", async () =>
        {
            await TypeInAsync(scene, Searchbox(scene), "warranty", 70);
            await scene.ClickAndWaitForNavigationAsync(SearchButton(scene));
            await scene.PauseAsync(2800);
        });

        await scene.HoldAsync(2);
    }

    private static async Task<string> CategoryIdAsync(Scene scene, string name)
    {
        await scene.Page.GotoAsync(BaseUrl + Help);
        var href = await scene.Page.Locator("nav.knowledge-base-categories a").Filter(new() { HasTextString = name }).First.GetAttributeAsync("href");
        await scene.Page.GotoAsync(BaseUrl + "/");
        return href!.Split("category=")[1];
    }

    private static async Task ArticleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync(Help);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ar-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.list-group-item").Filter(new() { HasTextString = "Track your order" }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("ar-2", async () =>
        {
            var related = scene.Page.Locator("h2, h3, h4, h5").Filter(new() { HasTextString = "Related Articles" }).First;
            await ScrollToAsync(related, "center");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("ar-3", async () =>
        {
            var link = scene.Page.Locator("a[href^='/help/']").Filter(new() { HasTextString = "Return an item" }).Last;
            await scene.ClickAndWaitForNavigationAsync(link);
            await scene.PauseAsync(1400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Back to the help center" }).First);
            await scene.PauseAsync(1600);
        });

        await scene.HoldAsync(2);
    }

    private static async Task ReadersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync(Help);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rr-1", async () =>
        {
            await ScrollToAsync(Section(scene, "Billing"), "start");
            await scene.PauseAsync(900);
            await ShowAsync(scene, Section(scene, "Billing"), "No Refund exceptions", 2800);
            await ShowAsync(scene, Section(scene, "Orders"), "No Member discounts", 3000);
        });

        await scene.StepAsync("rr-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GotoAsync(BaseUrl + "/Login");
                await scene.Page.Locator("#LoginForm_UserName").FillAsync("jamie");
                await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
                await scene.Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await scene.Page.GotoAsync(BaseUrl + Help);
            });

            await scene.PauseAsync(900);
            await ScrollToAsync(Section(scene, "Orders"), "start");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Section(scene, "Orders"), "Member discounts shows now", 3000);
            await ShowAsync(scene, Categories(scene), "One more article in Orders", 2800);
        });

        await scene.StepAsync("rr-3", async () =>
        {
            await scene.Page.EvaluateAsync("() => window.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, Searchbox(scene), "refund", 70);
            await scene.ClickAndWaitForNavigationAsync(SearchButton(scene));
            await scene.PauseAsync(3000);
        });

        await scene.HoldAsync(2);
    }

    private static ILocator Zone(Scene scene, string name)
        => scene.Page.Locator("div, section, fieldset").Filter(new() { HasTextString = name, Has = scene.Page.Locator("a.add-list-widget, .dropdown-toggle") }).Last;

    private static async Task WidgetsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wd-1", async () =>
        {
            await GoMenuAsync(scene, "Design", "/Admin/Layers");
            await scene.PauseAsync(1200);

            var layer = scene.Page.Locator("li.list-group-item, tr").Filter(new() { HasTextString = "The help center at /help" }).First;
            await ShowAsync(scene, layer, "The layer Help center", 2800);

            foreach (var zone in new[] { "KnowledgeBaseTop", "KnowledgeBaseSidebar", "KnowledgeBaseAfterContent" })
            {
                var heading = scene.Page.Locator("h3, h4, h5, .card-header, legend").Filter(new() { HasTextString = zone }).First;
                await ScrollToAsync(heading, "center");
                await scene.PauseAsync(700);
                await ShowAsync(scene, heading.Locator("xpath=ancestor::*[self::div or self::fieldset][1]"), zone, 2400);
            }
        });

        await scene.StepAsync("wd-2", async () =>
        {
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "RelatedArticlesWidget" }).First;
            await ScrollToAsync(row, "center");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a.btn.edit").First);
            await scene.PauseAsync(1000);

            var count = scene.Page.Locator("#RelatedArticlesPart_Count");
            await ScrollToAsync(count, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, Field(scene, "Articles to show"), "Articles to show", 3400);
            await TypeInAsync(scene, count, "3", 90);
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(1600);
        });

        await scene.StepAsync("wd-3", async () =>
        {
            var add = scene.Page.Locator("a.dropdown-toggle, button.dropdown-toggle").Filter(new() { HasTextString = "Add Widget" }).First;
            await ScrollToAsync(add, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, add, "Add Widget, in each zone", 2800);
            var handle = scene.Page.Locator(".widget-editor-handle, .handle, [class*='handle'], .fa-arrows-alt").First;
            if (await handle.CountAsync() > 0)
            {
                await ShowAsync(scene, handle, "Drag to reorder", 2600);
            }
        });

        await scene.StepAsync("wd-4", async () =>
        {
            await scene.NavigateAsync("/help/track-your-order");
            var related = scene.Page.Locator("h2, h3, h4, h5").Filter(new() { HasTextString = "Related Articles" }).First;
            await ScrollToAsync(related, "center");
            await scene.PauseAsync(2800);
        });

        await scene.HoldAsync(2);
    }
}

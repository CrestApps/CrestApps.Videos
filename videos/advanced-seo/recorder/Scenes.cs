using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Advanced SEO video, one method per "clip" of storyboard.json.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-publisher", PublisherAsync),
        ("04-content-type", ContentTypeAsync),
        ("05-item", ItemAsync),
    ];

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator(".widget-editor").Filter(new() { Has = scene.Page.Locator(".widget-editor-header .fw-semibold", new() { HasTextString = title }) }).First;

    private static ILocator CardHeader(Scene scene, string title) => Card(scene, title).Locator(".widget-editor-header span[role=button]");

    private static ILocator CardSelect(Scene scene, string title, string label) => Card(scene, title).Locator($"select[aria-label='{label}']");

    private static async Task PublisherAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Features");
        await scene.Page.Locator("#search-box").FillAsync("Advanced SEO");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pub-1", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("li[data-feature-id='CrestApps.OrchardCore.Seo']").First, "Advanced SEO is on");
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = "Settings" }).First, pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("#left-nav button").GetByText("Search", new() { Exact = true }).Last, pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = "Search engine optimization" }).First, pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Settings/advanced-seo"));
            await scene.HighlightAsync(scene.Page.Locator("ul.nav-tabs").First, "The page has tabs");
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator("fieldset.ocat-card-pages legend").First, "Pages");
            await scene.HighlightAsync(scene.Page.Locator("fieldset.ocat-card-publisher legend").First, "Publisher");
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("pub-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "Add structured data to pages"), "Add structured data to pages", 2200);
            await ShowAsync(scene, Field(scene, "Describe the web site"), "Describe the web site", 2200);
        });

        await scene.StepAsync("pub-3", async () =>
        {
            await ShowAsync(scene, Field(scene, "Describe the site search"), "Describe the site search", 3000);
        });

        await scene.StepAsync("pub-4", async () =>
        {
            await ShowAsync(scene, Field(scene, "Describe breadcrumbs"), "Describe breadcrumbs", 3500);
        });

        await scene.StepAsync("pub-5", async () =>
        {
            await scene.ScrollAsync(0, 380);
            await scene.PauseAsync(500);
            await scene.ClickAsync(Fld(scene, "ISite.StructuredDataSettings.PublisherType"), pauseAfter: 600);
            await OpenListAsync(scene, Fld(scene, "ISite.StructuredDataSettings.PublisherType"), 3, 1200);
            await CloseListAsync(scene, Fld(scene, "ISite.StructuredDataSettings.PublisherType"));
            await scene.TypeAsync(Fld(scene, "ISite.StructuredDataSettings.PublisherName"), "Contoso", delay: 70);
        });

        await scene.StepAsync("pub-6", async () =>
        {
            await scene.Page.Locator("[name='ISite.StructuredDataSettings.PublisherLogoUrl']").FillAsync("");
            await scene.TypeAsync(Fld(scene, "ISite.StructuredDataSettings.PublisherLogoUrl"), "/media/contoso-logo.png", delay: 40);
            await scene.ScrollAsync(0, 300);
            await scene.TypeAsync(scene.Page.Locator("textarea[name='ISite.StructuredDataSettings.PublisherProfiles'], textarea").First, "https://social.example.com/contoso", delay: 35);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });
    }

    private static async Task ContentTypeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);


        await scene.OpenAsync("/Admin/ContentTypes/List");
        await scene.StartCaptureAsync();

        await scene.StepAsync("type-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/ContentTypes/Edit/Event']").First);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='AddPartsTo/Event']").First);
            await scene.ClickAsync(scene.Page.Locator("div.form-check").Filter(new() { HasTextString = "Schema.org" }).First.Locator("input[type=checkbox]"), pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button, input[type=submit]").Filter(new() { HasTextString = "Add" }).Last);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='ContentParts/SchemaOrgPart/Edit']").First);
        });

        await scene.StepAsync("type-2", async () =>
        {
            var type = scene.Page.Locator("select[id$='-editor-type']");
            await OpenListAsync(scene, type, 24, 2500);
            await type.EvaluateAsync("select => { select.scrollTop = select.scrollHeight; }");
            await scene.PauseAsync(2200);
            await type.EvaluateAsync("select => { select.scrollTop = 0; }");
            await CloseListAsync(scene, type);
            await PickAsync(scene, type, "Event");
            await scene.HighlightAsync(Link(scene, "The type on schema.org"), "The type on schema.org");
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(Link(scene, "Google's guide"), "Google's guide");
            await scene.PauseAsync(1200);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("type-3", async () =>
        {
            await scene.ScrollAsync(0, 330);
            await scene.PauseAsync(500);
            var header = CardHeader(scene, "Start date");
            await scene.HighlightAsync(header.Locator(".fw-semibold"), "Start date");
            await scene.PauseAsync(1500);
            await scene.HighlightAsync(header.Locator(".badge"), "Required");
            await scene.PauseAsync(1500);
            await scene.HighlightAsync(header.Locator("span.ms-2"), "Where the value comes from");
            await scene.PauseAsync(1800);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("type-4", async () =>
        {
            await scene.ClickAsync(CardHeader(scene, "Start date"), pauseAfter: 700);
            await ShowAsync(scene, Card(scene, "Start date").Locator(".ocat-wrapper").First, "Property", 1500);
            var from = CardSelect(scene, "Start date", "Value from");
            await OpenListAsync(scene, from, 16, 3500);
            await CloseListAsync(scene, from);
        });

        await scene.StepAsync("type-5", async () =>
        {
            await scene.ClickAsync(CardHeader(scene, "Start date"), pauseAfter: 500);
            await scene.ClickAsync(CardHeader(scene, "Event status"), pauseAfter: 700);
            var from = CardSelect(scene, "Event status", "Value from");
            await OpenListAsync(scene, from, 10, 600);
            await from.EvaluateAsync("select => { select.scrollTop = select.scrollHeight; }");
            await scene.PauseAsync(3500);
            await CloseListAsync(scene, from);
        });

        await scene.StepAsync("type-6", async () =>
        {
            var from = CardSelect(scene, "Event status", "Value from");
            await PickAsync(scene, from, "A fixed value", 600);
            await PickAsync(scene, Card(scene, "Event status").Locator("select[aria-label='Value']"), "Scheduled", 900);
            await PickAsync(scene, from, "Liquid template", 1800);
            await PickAsync(scene, from, "Editors enter it", 800);
        });

        await scene.StepAsync("type-7", async () =>
        {
            await scene.ClickAsync(CardHeader(scene, "Event status"), pauseAfter: 400);
            await scene.HighlightAsync(Card(scene, "Event status").Locator(".btn-group-sm").First, "Reorder and remove");
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("button.widget-delete[title='Remove startDate']"), pauseAfter: 1800);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add property" }).First, pauseAfter: 2200);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add property" }).First, pauseAfter: 400);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add suggested properties" }).First, pauseAfter: 1500);
        });

        await scene.StepAsync("type-8", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add property" }).First, pauseAfter: 500);
            await scene.ScrollAsync(0, 200);
            await scene.Page.Locator(".dropdown-menu.show").EvaluateAsync("menu => { menu.scrollTop = menu.scrollHeight; }");
            await scene.HighlightAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item").Last, "Another property");
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add property" }).First, pauseAfter: 300);
        });

        await scene.StepAsync("type-9", async () =>
        {
            await scene.ScrollAsync(0, -200);
            await scene.PauseAsync(400);
            await ShowAsync(scene, scene.Page.Locator("h6", new() { HasTextString = "Properties" }).First.Locator("xpath=following-sibling::div[contains(@class,'hint')][1]"), "Filled in for every item", 2200);
            await scene.ScrollAsync(0, 900);
            await scene.PauseAsync(500);
            var preview = scene.Page.Locator("summary, button, a").Filter(new() { HasTextString = "Preview" }).First;
            await scene.ClickAsync(preview, pauseAfter: 1800);
            await scene.ClickAsync(preview, pauseAfter: 300);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });
    }

    private static ILocator SchemaBox(Scene scene, string name) => scene.Page.Locator($"#SchemaOrgPart_Values_{name}");

    private static ILocator SchemaField(Scene scene, string name)
        => scene.Page.Locator(".ocat-wrapper").Filter(new() { Has = SchemaBox(scene, name) }).First;

    private static ILocator SchemaTab(Scene scene) => scene.Page.Locator("a[role=tab], .nav-link").Filter(new() { HasTextString = "Schema.org" }).First;

    private static async Task OpenTabAsync(Scene scene, int pauseAfter)
    {
        await scene.ClickAsync(SchemaTab(scene), pauseAfter: 300);

        if (!await scene.Page.Locator("div.tab-pane.show.active[id^='tab-schema-org']").IsVisibleAsync())
        {
            await SchemaTab(scene).ClickAsync();
        }

        await scene.PauseAsync(pauseAfter);
    }

    private static ILocator EditLink(Scene scene, string title) => Row(scene, title).Locator("a", new() { HasTextString = "Edit" }).First;

    private static async Task ItemAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Contents/ContentItems");
        await scene.StartCaptureAsync();

        await scene.StepAsync("item-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(EditLink(scene, "Spring Open House"));
            await OpenTabAsync(scene, 900);
            await ShowAsync(scene, SchemaField(scene, "endDate"), "End date", 1800);
            await ShowAsync(scene, SchemaField(scene, "eventStatus"), "Event status", 1800);
            await ShowAsync(scene, SchemaField(scene, "location_address"), "Location address", 1800);
        });

        await scene.StepAsync("item-2", async () =>
        {
            await ShowAsync(scene, SchemaField(scene, "location_address").Locator(".badge").First, "Required", 1200);
            await ShowAsync(scene, SchemaField(scene, "endDate").Locator(".badge").First, "Recommended", 1200);
            await scene.NavigateAsync("/Admin/Contents/ContentItems");
            await scene.ClickAndWaitForNavigationAsync(EditLink(scene, "Lemon cake"));
            await OpenTabAsync(scene, 2200);
            await scene.NavigateAsync("/Admin/Contents/ContentItems");
            await scene.ClickAndWaitForNavigationAsync(EditLink(scene, "Spring Open House"));
            await OpenTabAsync(scene, 500);
        });

        await scene.StepAsync("item-3", async () =>
        {
            await scene.ClickAsync(SchemaBox(scene, "endDate"), pauseAfter: 300);
            await SchemaBox(scene, "endDate").FillAsync("2027-04-17T16:00");
            await scene.PauseAsync(600);
            await PickAsync(scene, SchemaBox(scene, "eventStatus"), "Scheduled", 500);
            await scene.TypeAsync(SchemaBox(scene, "location_name"), "Contoso Store", delay: 50);
            await scene.TypeAsync(SchemaBox(scene, "location_address"), "100 Main Street, Springfield", delay: 40);
            await scene.ScrollAsync(0, -600);
            await ShowAsync(scene, scene.Page.Locator("label", new() { HasTextString = "Publish no structured data about this item" }).First, "Publish no structured data about this item", 2000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name='submit.Publish'], button.publish").First);
        });

        await scene.StepAsync("item-4", async () =>
        {
            await scene.NavigateAsync("/Admin/Contents/ContentItems");
            await scene.ClickAndWaitForNavigationAsync(EditLink(scene, "Spring Open House"));
            await OpenTabAsync(scene, 900);
            await scene.ScrollAsync(0, 1600);
            await scene.PauseAsync(600);
            var preview = scene.Page.Locator("summary, button, a").Filter(new() { HasTextString = "Preview of the JSON-LD" }).First;
            await scene.ClickAsync(preview, pauseAfter: 2000);
            await scene.ClickAsync(preview, pauseAfter: 600);
        });
    }
}

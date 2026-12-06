using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json, recorded in order on one site (the site the previous
/// video left, with the product categories imported and the Taxation part added to Product off camera):
/// 05-part sets the defaults of the part and 05's product is made in part-4.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-rounding", RoundingAsync),
        ("04-origin", OriginAsync),
        ("05-part", PartAsync),
        ("06-taxjar", TaxJarAsync),
        ("07-usetax", UseTaxAsync),
    ];

    // Nothing to prepare: the admin sign-in is saved by setup.
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    // Opens the menu groups that are closed, then the link.
    private static async Task GoMenuAsync(Scene scene, string[] groups, string href)
    {
        for (var index = 0; index < groups.Length; index++)
        {
            // A sub-group is the last button of its name: the menu has a top-level "Commerce" and Settings has its own.
            var buttons = scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = groups[index] });
            var button = index == 0 ? buttons.First : buttons.Last;

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 500);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"#left-nav a[href$='{href}']").First);
        await scene.PauseAsync(700);
    }

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    // The block of a field: its label, the box and the hint.
    private static ILocator Wrap(ILocator inner)
        => inner.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'ocat-limited-wrapper') or contains(@class,'mb-3') or contains(@class,'form-check')][1]");

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("legend").Filter(new() { HasTextString = title }).First;

    private static ILocator Id(Scene scene, string id) => scene.Page.Locator($"[id='{id}']");

    private static ILocator SaveBtn(Scene scene) => scene.Page.Locator("button.save, form button[type=submit].btn-primary").Last;

    private static ILocator Intro(Scene scene, string text)
        => scene.Page.Locator("p, .hint, .form-text, small").Filter(new() { HasTextString = text }).First;

    private const string Rounding = "ISite_TaxCalculationSettings_RoundingLevel_";
    private const string Origin = "ISite_TaxOriginSettings_";
    private const string PartSettings = "Product_TaxationPart_TaxationPartSettingsDisplayDriver_";

    private static async Task RoundingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rnd-1", async () =>
        {
            await GoMenuAsync(scene, ["Settings", "Commerce"], "/Admin/Settings/tax-calculation");
            await ShowAsync(scene, Card(scene, "Rounding"), "Rounding", 2500);
            await ShowAsync(scene, Scene_Paragraph(scene), "How tax is rounded to the cent", 3500);
        });

        await scene.StepAsync("rnd-2", async () =>
        {
            await ShowAsync(scene, Wrap(Id(scene, Rounding + "Rate")), "Each tax and rate on the total", 5000);
        });

        await scene.StepAsync("rnd-3", async () =>
        {
            foreach (var level in new[] { "Line", "Tax", "Jurisdiction", "Transaction" })
            {
                await ShowAsync(scene, Wrap(Id(scene, Rounding + level)), level == "Tax" ? "Each kind of tax" : level == "Transaction" ? "The whole order" : level == "Line" ? "Each line" : "Each jurisdiction", level == "Line" ? 3800 : 2200);
            }

            await ScrollToAsync(SaveBtn(scene), "center");
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(2500);
        });

        await scene.HoldAsync(2);
    }

    // The sentence at the top of a settings card.
    private static ILocator Scene_Paragraph(Scene scene) => scene.Page.Locator("fieldset p, .card p, p.text-muted, .ocat-card-description").First;

    private static async Task OriginAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("org-1", async () =>
        {
            await GoMenuAsync(scene, ["Settings", "Commerce"], "/Admin/Settings/tax-origin");
            await ShowAsync(scene, Card(scene, "Origin"), "Origin", 2500);
            await ShowAsync(scene, Scene_Paragraph(scene), "Where the store sells from", 4000);
        });

        await scene.StepAsync("org-2", async () =>
        {
            foreach (var (field, value) in new[] { ("Country", "US"), ("Region", "WA"), ("County", "King"), ("City", "Seattle"), ("PostalCode", "98101"), ("AddressLine1", "100 Main Street") })
            {
                await scene.ClickAsync(Id(scene, Origin + field), pauseAfter: 200);
                await scene.TypeAsync(Id(scene, Origin + field), value, delay: 90);
                await scene.PauseAsync(500);
            }

            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(2500);
        });

        await scene.HoldAsync(2);
    }

    private static async Task PartAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("part-1", async () =>
        {
            await GoMenuAsync(scene, ["Design", "Content Definition"], "/Admin/ContentTypes/List");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/ContentTypes/Edit/Product']").First);
            await scene.PauseAsync(900);
            var edit = scene.Page.Locator("a[href$='/ContentParts/TaxationPart/Edit']").First;
            await ScrollToAsync(edit, "center");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(edit);
            await scene.PauseAsync(800);
            var category = Id(scene, PartSettings + "DefaultTaxCategoryCode");
            await OpenListAsync(scene, category, rows: 5, pauseAfter: 2200);
            await CloseListAsync(scene, category);
            await PickAsync(scene, category, "Drinkware (DRINKWARE)", pauseAfter: 900);
            await ShowAsync(scene, Wrap(category), "Default tax category", 2600);
        });

        await scene.StepAsync("part-2", async () =>
        {
            var classification = Id(scene, PartSettings + "DefaultTaxClassificationCode");
            await PickAsync(scene, classification, "Insulated drinkware (DRINKWARE-INSULATED)", pauseAfter: 900);
            await ShowAsync(scene, Wrap(classification), "Default tax classification", 4500);
        });

        await scene.StepAsync("part-3", async () =>
        {
            await ScrollToAsync(Card(scene, "Behavior"), "start");
            await scene.PauseAsync(800);

            foreach (var (name, caption) in new[] { ("AllowClassificationOverride", "Allow editors to override the classification"), ("ShowClassification", "Show the tax classification"), ("ShowExternalTaxCode", "Show the external tax code") })
            {
                await ShowAsync(scene, Wrap(Id(scene, PartSettings + name)), caption, 3000);
            }

            await ScrollToAsync(SaveBtn(scene), "center");
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("part-4", async () =>
        {
            await scene.NavigateAsync("/Admin/Contents/ContentTypes/Product/Create");
            await scene.ClickAsync(Id(scene, "TitlePart_Title"), pauseAfter: 300);
            await scene.TypeAsync(Id(scene, "TitlePart_Title"), "Contoso Travel Mug", delay: 70);
            await scene.ClickAsync(Id(scene, "ProductPart_Price"), pauseAfter: 300);
            await scene.TypeAsync(Id(scene, "ProductPart_Price"), "24.00", delay: 90);
            await scene.ClickAsync(Id(scene, "ProductPart_Sku"), pauseAfter: 300);
            await scene.TypeAsync(Id(scene, "ProductPart_Sku"), "MUG-TRAVEL", delay: 70);
            await scene.PauseAsync(500);
            var taxable = Id(scene, "TaxationPart_Taxable");
            await ScrollToAsync(taxable, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, Wrap(taxable), "Taxable", 2200);
            await ShowAsync(scene, Wrap(Id(scene, "TaxationPart_TaxCategoryCode")), "Tax category", 2500);
            await ShowAsync(scene, Wrap(Id(scene, "TaxationPart_TaxClassificationCode")), "Tax classification", 2500);
            await ShowAsync(scene, Wrap(Id(scene, "TaxationPart_ExternalTaxCode")), "External tax code", 2500);
            await ScrollToAsync(Publish(scene), "center");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(2500);
        });

        await scene.HoldAsync(2);
    }

    private static async Task TaxJarAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("jar-1", async () =>
        {
            await GoMenuAsync(scene, ["Settings", "Commerce"], "/Admin/Settings/taxjar");
            await ShowAsync(scene, Card(scene, "Connection"), "Connection", 2000);
            await ShowAsync(scene, Scene_Paragraph(scene), "TaxJar", 4500);
        });

        await scene.StepAsync("jar-2", async () =>
        {
            await ShowAsync(scene, Wrap(Id(scene, "ISite_TaxJarSettings_ApiKey")), "TaxJar API token", 4000);
            await ShowAsync(scene, Wrap(Id(scene, "ISite_TaxJarSettings_UseSandbox")), "Sandbox", 3500);
        });

        await scene.StepAsync("jar-3", async () =>
        {
            await ScrollToAsync(Card(scene, "Countries"), "start");
            await scene.PauseAsync(900);
            await ShowAsync(scene, Card(scene, "Countries"), "Countries", 1500);
            await ShowAsync(scene, Wrap(Id(scene, "ISite_TaxJarSettings_Countries")), "Countries", 4500);
        });

        await scene.HoldAsync(2);
    }

    private static ILocator ReturnRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = text }).First;

    private static async Task UseTaxAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("use-1", async () =>
        {
            await GoMenuAsync(scene, ["Commerce", "Taxation"], "/Admin/taxation/types");
            await scene.PauseAsync(1200);
            var row = scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = "UseTax" }).First;
            await ScrollToAsync(row, "center");
            await scene.PauseAsync(800);
            await ShowAsync(scene, row, "UseTax", 5000);
        });

        await scene.StepAsync("use-2", async () =>
        {
            await GoMenuAsync(scene, ["Commerce", "Taxation"], "/Admin/taxation/registrations");
            await ShowAsync(scene, ReturnRow(scene, "Washington sales and use tax"), "Every tax type", 3500);
            await GoMenuAsync(scene, ["Commerce", "Taxation"], "/Admin/taxation/returns");
            var october = ReturnRow(scene, "Washington sales and use tax · 2026-10");
            await ScrollToAsync(october, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, october, "Draft", 2000);
            await scene.ClickAndWaitForNavigationAsync(october.GetByRole(AriaRole.Link, new() { Name = "Open" }));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("use-3", async () =>
        {
            var figures = scene.Page.Locator("legend, .card-header, h5, h4").Filter(new() { HasTextString = "Figures of the period" }).First;
            await ScrollToAsync(figures, "start");
            await scene.PauseAsync(1000);
            var purchases = scene.Page.Locator("tr, li").Filter(new() { HasTextString = "Purchases subject to use tax" }).Last;
            await ShowAsync(scene, purchases, "Purchases subject to use tax", 4000);
            var boxes = scene.Page.Locator("legend, .card-header, h5, h4").Filter(new() { HasTextString = "Boxes of the return" }).First;
            await ScrollToAsync(boxes, "start");
            await scene.PauseAsync(1000);

            foreach (var box in new[] { "UseTaxPurchases", "UseTax", "TotalTax" })
            {
                var row = scene.Page.Locator("tr, li, .row, dt, div").Filter(new() { HasTextString = box }).Last;
                await ShowAsync(scene, row, box, 2600);
            }
        });

        await scene.HoldAsync(2);
    }
}

using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. 03-add, 04-dates and 05-filing each open the New Tax
/// Registration page and fill in what the clips before them showed off camera, 05-filing saves it, and 06-list and
/// 07-periods read the result (so record them in order on one site).
/// </summary>
public static partial class Scenes
{
    private const string RegistrationName = "Michigan sales, use and withholding tax";
    private const string RegistrationNumber = "MI-555-0199";
    private const string Create = "/Admin/taxation/registrations/create";
    private const string List = "/Admin/taxation/registrations";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-add", AddAsync),
        ("04-dates", DatesAsync),
        ("05-filing", FilingAsync),
        ("06-list", ListAsync),
        ("07-periods", PeriodsAsync),
    ];

    // Nothing to prepare: the admin sign-in is saved by setup.
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    // Opens the menu groups that are closed, then the link.
    private static async Task GoMenuAsync(Scene scene, string[] groups, string href)
    {
        foreach (var group in groups)
        {
            var button = NavButton(scene, group);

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

    private static ILocator Reg(Scene scene, string name) => scene.Page.Locator($"[id='MerchantTaxRegistration_{name}']");

    // The block of a field: its label, the box and the hint.
    private static ILocator Wrap(ILocator inner)
        => inner.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'ocat-limited-wrapper') or contains(@class,'mb-3')][1]");

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("legend").Filter(new() { HasTextString = title }).First;

    private static ILocator SaveBtn(Scene scene) => scene.Page.Locator("form button[type=submit].btn-primary").Last;

    // The form as the clips before it left it, typed off camera.
    private static async Task PrefillAsync(Scene scene, bool dates, bool filing)
    {
        await scene.Page.Locator("[id='MerchantTaxRegistration_Name']").FillAsync(RegistrationName);
        await scene.Page.Locator("[id='MerchantTaxRegistration_JurisdictionId']").SelectOptionAsync(new SelectOptionValue { Label = "Michigan" });
        await scene.Page.Locator("[id='MerchantTaxRegistration_RegistrationNumber']").FillAsync(RegistrationNumber);

        if (dates)
        {
            await scene.Page.Locator("[id='MerchantTaxRegistration_EffectiveFrom']").FillAsync("2026-10-01");
        }

        if (filing)
        {
            await scene.Page.Locator("[id='MerchantTaxRegistration_Frequency']").SelectOptionAsync(new SelectOptionValue { Label = "Monthly" });
        }
    }

    private static async Task SetNumberAsync(Scene scene, ILocator box, string value)
    {
        await scene.ClickAsync(box, pauseAfter: 200);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: 90);
        await scene.PauseAsync(500);
    }

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await GoMenuAsync(scene, ["Commerce", "Taxation"], List);
            await ShowAsync(scene, Row(scene, "Idaho sales tax"), "Idaho sales tax", 1500);
            await ShowAsync(scene, Row(scene, "Washington sales and use tax"), "Washington sales and use tax", 1500);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Add Tax Registration"));
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("add-2", async () =>
        {
            await ShowAsync(scene, Card(scene, "Registration"), "Registration", 1200);
            await scene.ClickAsync(Reg(scene, "Name"), pauseAfter: 300);
            await scene.TypeAsync(Reg(scene, "Name"), RegistrationName, delay: 55);
            await scene.PauseAsync(600);
            var jurisdiction = Reg(scene, "JurisdictionId");
            await OpenListAsync(scene, jurisdiction, rows: 4, pauseAfter: 1600);
            await CloseListAsync(scene, jurisdiction);
            await PickAsync(scene, jurisdiction, "Michigan", pauseAfter: 900);
            await ShowAsync(scene, Wrap(jurisdiction), "Jurisdiction", 2200);
        });

        await scene.StepAsync("add-3", async () =>
        {
            var taxType = Reg(scene, "TaxType");
            await OpenListAsync(scene, taxType, rows: 8, pauseAfter: 2200);
            await CloseListAsync(scene, taxType);
            await ShowAsync(scene, Wrap(taxType), "Every tax type", 3000);
        });

        await scene.StepAsync("add-4", async () =>
        {
            await scene.ClickAsync(Reg(scene, "RegistrationNumber"), pauseAfter: 300);
            await scene.TypeAsync(Reg(scene, "RegistrationNumber"), RegistrationNumber, delay: 90);
            await scene.PauseAsync(700);
            await ShowAsync(scene, Wrap(Reg(scene, "IsActive")), "Active", 3000);
        });

        await scene.HoldAsync(2);
    }

    private static async Task DatesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync(Create);
        await PrefillAsync(scene, dates: false, filing: false);
        await ScrollToAsync(Card(scene, "When It Applies"), "start");
        await scene.PauseAsync(600);
        await scene.StartCaptureAsync();

        await scene.StepAsync("date-1", async () =>
        {
            await ShowAsync(scene, Card(scene, "When It Applies"), "When It Applies", 1200);
            await scene.ClickAsync(Reg(scene, "EffectiveFrom"), pauseAfter: 300);
            await Reg(scene, "EffectiveFrom").FillAsync("2026-10-01");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Wrap(Reg(scene, "EffectiveFrom")), "Effective from", 2200);
            await ShowAsync(scene, Wrap(Reg(scene, "EffectiveTo")), "Effective to", 2600);
        });

        await scene.StepAsync("date-2", async () =>
        {
            await ShowAsync(scene, Wrap(Reg(scene, "ThresholdAmount")), "Sales threshold", 6000);
        });

        await scene.HoldAsync(2);
    }

    private static async Task FilingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync(Create);
        await PrefillAsync(scene, dates: true, filing: false);
        await ScrollToAsync(Card(scene, "Returns"), "start");
        await scene.PauseAsync(600);
        await scene.StartCaptureAsync();

        await scene.StepAsync("fil-1", async () =>
        {
            await ShowAsync(scene, Card(scene, "Returns"), "Returns", 1200);
            var frequency = Reg(scene, "Frequency");
            await OpenListAsync(scene, frequency, rows: 4, pauseAfter: 2200);
            await CloseListAsync(scene, frequency);
            await PickAsync(scene, frequency, "Monthly", pauseAfter: 900);
        });

        await scene.StepAsync("fil-2", async () =>
        {
            await SetNumberAsync(scene, Reg(scene, "DueDay"), "20");
            await SetNumberAsync(scene, Reg(scene, "DueMonthsAfterPeriod"), "1");
            await ShowAsync(scene, Wrap(Reg(scene, "DueMonthsAfterPeriod")), "Day 20 and 1 month", 3200);
        });

        await scene.StepAsync("fil-3", async () =>
        {
            await ShowAsync(scene, Wrap(Reg(scene, "MoveToNextBusinessDay")), "Move a due date on a weekend", 3200);
            var form = Reg(scene, "Form");
            await OpenListAsync(scene, form, rows: 3, pauseAfter: 2000);
            await CloseListAsync(scene, form);
            await PickAsync(scene, form, "Generic", pauseAfter: 800);
            await ShowAsync(scene, Wrap(form), "Return form", 2600);
        });

        await scene.StepAsync("fil-4", async () =>
        {
            var annual = Reg(scene, "AnnualForm");
            await OpenListAsync(scene, annual, rows: 3, pauseAfter: 2000);
            await CloseListAsync(scene, annual);
            await PickAsync(scene, annual, "Generic", pauseAfter: 800);
            await SetNumberAsync(scene, Reg(scene, "AnnualDueDay"), "28");
            await SetNumberAsync(scene, Reg(scene, "AnnualDueMonthsAfterYear"), "2");
            await ShowAsync(scene, Wrap(Reg(scene, "AnnualDueMonthsAfterYear")), "Day 28 and month 2", 3000);
            await ScrollToAsync(SaveBtn(scene), "center");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(1800);
        });

        await scene.HoldAsync(2);
    }

    private static ILocator SearchBox(Scene scene) => scene.Page.Locator("input[type=search], input[placeholder*='Search' i]").First;

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync(List);
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            var michigan = Row(scene, RegistrationName);
            await ShowAsync(scene, michigan, "Michigan sales, use and withholding tax", 2000);

            foreach (var tooltip in new[] { "Jurisdiction", "Registration number", "Filing frequency" })
            {
                await ShowAsync(scene, michigan.Locator($"[title='{tooltip}']").First, tooltip, 1500);
            }

            await ShowAsync(scene, Row(scene, "Idaho sales tax"), "Idaho sales tax", 1800);
            await scene.ClickAsync(SearchBox(scene), pauseAfter: 300);
            await scene.TypeAsync(SearchBox(scene), "idaho", delay: 120);
            await scene.PauseAsync(1500);
            await SearchBox(scene).FillAsync(string.Empty);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("list-2", async () =>
        {
            await ShowAsync(scene, Row(scene, "Idaho sales tax").GetByRole(AriaRole.Link, new() { Name = "Edit" }), "Edit", 1500);
            var washington = Row(scene, "Washington sales and use tax");
            await scene.ClickAsync(washington.GetByRole(AriaRole.Link, new() { Name = "Delete" }), pauseAfter: 1800);
            await scene.PauseAsync(2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show .modal-footer button").Last);
            await scene.PauseAsync(3200);
        });

        await scene.StepAsync("list-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Row(scene, RegistrationName).GetByRole(AriaRole.Link, new() { Name = "Edit" }));
            await scene.ClickAsync(scene.Page.Locator("label[for='MerchantTaxRegistration_IsActive']"), pauseAfter: 1000);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await ShowAsync(scene, Row(scene, RegistrationName), "Inactive", 3200);

            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GotoAsync(BaseUrl + List);
                await Row(scene, RegistrationName).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
                await scene.Page.Locator("label[for='MerchantTaxRegistration_IsActive']").ClickAsync();
                await scene.Page.Locator("form button[type=submit].btn-primary").Last.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            });
        });

        await scene.HoldAsync(2);
    }

    private static async Task PeriodsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("per-1", async () =>
        {
            await GoMenuAsync(scene, ["Commerce", "Taxation"], "/Admin/taxation/returns");
            await scene.PauseAsync(1200);
            var october = scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = "Michigan sales, use and withholding tax · 2026-10" }).First;
            await ScrollToAsync(october, "center");
            await scene.PauseAsync(1000);

            foreach (var period in new[] { "2026-10", "2026-11", "2026-12" })
            {
                var row = scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = "Michigan sales, use and withholding tax · " + period }).First;
                await ShowAsync(scene, row, "Michigan " + period, 2000);
            }
        });

        await scene.StepAsync("per-2", async () =>
        {
            var annual = scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = "Michigan sales, use and withholding tax · 2026" }).Filter(new() { HasTextString = "Annual return" }).First;
            await ScrollToAsync(annual, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, annual, "Annual return", 3500);
        });

        await scene.HoldAsync(2);
    }
}

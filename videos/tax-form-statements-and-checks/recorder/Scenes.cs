using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Tax Form Statements, Yearly Values and Checks" video, one method per "clip" of storyboard.json.
/// The site is the one of batch 2-04 after "Tax Form Fields and Formulas": the Washington return exists.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-recipients", RecipientsAsync),
        ("04-lists", ListsAsync),
        ("05-paycodes", PayCodesAsync),
        ("06-yearly", YearlyAsync),
        ("07-checks", ChecksAsync),
        ("08-statement", StatementAsync),
        ("09-use", UseAsync),
    ];

    /// <summary>
    /// Off camera: the tax jurisdiction Washington and the tax registration under it, which the last clip looks at.
    /// </summary>
    public static async Task PrepareAsync(IBrowser browser)
    {
        var page = await Seed.NewPageAsync(browser);

        await SaveFormAsync(page, "/Admin/taxation/jurisdictions/create",
            new() { ["TaxJurisdiction.Name"] = "Washington", ["TaxJurisdiction.Code"] = "US-WA" },
            new() { ["TaxJurisdiction.Level"] = "State", ["TaxJurisdiction.Country"] = "United States (US)" });
        Console.WriteLine("Jurisdiction added");

        await SaveFormAsync(page, "/Admin/taxation/registrations/create",
            new() { ["MerchantTaxRegistration.Name"] = "Washington sales and use tax", ["MerchantTaxRegistration.RegistrationNumber"] = "600123456", ["MerchantTaxRegistration.DueDay"] = "25", ["MerchantTaxRegistration.DueMonthsAfterPeriod"] = "1" },
            new() { ["MerchantTaxRegistration.JurisdictionId"] = "Washington", ["MerchantTaxRegistration.Frequency"] = "Monthly" },
            "MerchantTaxRegistration.IsActive");
        Console.WriteLine("Registration added");

        await page.Context.CloseAsync();
    }

    private static async Task SaveFormAsync(IPage page, string path, Dictionary<string, string> texts, Dictionary<string, string> choices, string tick = null)
    {
        await page.GotoAsync(BaseUrl + path);
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        foreach (var (name, value) in texts)
        {
            await page.Locator($"[name='{name}']").Last.FillAsync(value);
        }

        foreach (var (name, label) in choices)
        {
            await page.Locator($"select[name='{name}']").SelectOptionAsync(new SelectOptionValue { Label = label });
        }

        if (tick != null)
        {
            await page.Locator($"input[type=checkbox][name='{tick}']").CheckAsync();
        }

        await page.RunAndWaitForNavigationAsync(() => page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).First.ClickAsync());
        var errors = await page.Locator(".validation-summary-errors, .field-validation-error, .alert-danger").AllInnerTextsAsync();

        if (errors.Any(text => !string.IsNullOrWhiteSpace(text)))
        {
            throw new InvalidOperationException($"{path} did not save: {string.Join(" | ", errors)}");
        }
    }

    private static ILocator FormRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = text, Visible = true }).First;

    private static ILocator FormField(Scene scene, string id) => scene.Page.Locator("#TaxForm_" + id).Locator("xpath=ancestor::div[contains(@class,'-wrapper')][1]");

    private static ILocator Card(Scene scene, string title) => Heading(scene, title).Locator("xpath=ancestor::fieldset[1]");

    private static ILocator Modal(Scene scene) => scene.Page.Locator("#taxFormFieldModal");

    private static ILocator FieldRow(Scene scene, string list, string number)
        => scene.Page.Locator($"table[data-field-list={list}] tr[data-field-row]").Filter(new() { Has = scene.Page.Locator("td[data-field-show=Number]").Filter(new() { HasTextRegex = Exact(number) }) }).First;

    private static async Task OpenListAsync(Scene scene)
        => await GoToAsync(scene, "Tax Forms", "Commerce", "Taxation");

    private static async Task EditFormAsync(Scene scene, string name)
    {
        await scene.ClickAndWaitForNavigationAsync(FormRow(scene, name).Locator("a.btn").First);
        await scene.PauseAsync(800);
    }

    private static async Task CancelAsync(Scene scene)
        => await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn, button").Filter(new() { HasTextRegex = Exact("Cancel") }).First);

    private static async Task CancelDialogAsync(Scene scene)
    {
        await scene.ClickAsync(Modal(scene).Locator("button[data-bs-dismiss=modal]").Filter(new() { HasTextRegex = Exact("Cancel") }).First, pauseAfter: 700);
        await Modal(scene).WaitForAsync(new() { State = WaitForSelectorState.Hidden });
    }

    private static async Task ShowManyAsync(Scene scene, int milliseconds, params ILocator[] targets)
    {
        foreach (var target in targets)
        {
            if (await target.CountAsync() > 0)
            {
                await scene.HighlightAsync(target, padding: 3);
            }
        }

        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    // The yearly value and the line 7 formula that "06-yearly" types, made without the camera for the clips after it.
    private static async Task PrefillWashingtonAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/taxation/tax-forms");
        var page = scene.Page;
        var href = await page.Locator("li.list-group-item.item").Filter(new() { HasTextString = "US-WA-SALES" }).Locator("a.btn").First.GetAttributeAsync("href");
        await scene.OpenAsync(href.Replace(BaseUrl, string.Empty));
        await page.Locator("[data-add-row=values]").ClickAsync();
        var row = page.Locator("table[data-rows=values] tbody tr").Last;
        await row.Locator("input[aria-label=Name]").FillAsync("PenaltyRate");
        await row.Locator("input[aria-label='From year']").FillAsync("2020");
        await row.Locator("input[aria-label=Value]").FillAsync("0.05");
        await FieldRow(scene, "Filing", "7").Locator("[data-field-edit]").ClickAsync();
        await Modal(scene).WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await page.Locator("#taxFormFieldFormula").FillAsync("IF(ONTIME(), 0, ROUND(LEAST([6] * VALUE('PenaltyRate') * MONTHSLATE(), [6] * 0.25), 2))");
        await Task.Delay(900);
        await page.Locator("[data-formula-result]").Filter(new() { HasTextString = "works" }).WaitForAsync();
        await page.Locator("[data-field-apply]").ClickAsync();
        await Modal(scene).WaitForAsync(new() { State = WaitForSelectorState.Hidden });
        await page.Mouse.MoveAsync(900, 400);
        await Task.Delay(500);
    }
}

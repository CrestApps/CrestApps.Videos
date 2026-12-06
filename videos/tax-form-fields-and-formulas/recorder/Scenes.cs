using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Tax Form Fields and Formulas" video, one method per "clip" of storyboard.json.
/// The site is the one of batch 2-04 after "Tax Forms": Payroll, United States Payroll Filings and Tax Returns on, six forms.
/// Clips 03 to 08 are one sitting on the page "New Tax Form" (nothing is saved before 08-save): each of them builds what the
/// earlier ones made before the capture starts, so it opens on the page as the earlier clip left it.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-start", StartAsync),
        ("04-field", FieldAsync),
        ("05-read", ReadAsync),
        ("06-functions", FunctionsAsync),
        ("07-penalty", PenaltyAsync),
        ("08-save", SaveFormAsync),
        ("09-payroll", PayrollFunctionsAsync),
        ("10-order", OrderAsync),
    ];

    private static readonly (string Number, string Label, string Formula)[] s_fields =
    [
        ("1", "1 Gross sales", "AMOUNT('GrossSales')"),
        ("2", "2 Exempt sales", "AMOUNT('ExemptSales')"),
        ("3", "3 Taxable sales", "[1] - [2]"),
        ("4", "4 Sales tax", "TAX('TaxableSales')"),
        ("5", "5 Use tax", "TAX('UseTaxPurchases')"),
        ("6", "6 Total tax", "[4] + [5]"),
        ("7", "7 Penalty", "IF(ONTIME(), 0, ROUND(LEAST([6] * 0.05 * MONTHSLATE(), [6] * 0.25), 2))"),
    ];

    public const string Title = "Washington sales and use tax return";

    private const string NewFormPath = "/Admin/taxation/tax-forms/create?source=SalesTax";

    private static ILocator Modal(Scene scene) => scene.Page.Locator("#taxFormFieldModal");

    private static ILocator FormulaBox(Scene scene) => scene.Page.Locator("#taxFormFieldFormula");

    private static ILocator FormulaAnswer(Scene scene) => scene.Page.Locator("[data-formula-result]");

    private static ILocator Rows(Scene scene) => scene.Page.Locator("tr[data-field-row]");

    private static ILocator FieldRow(Scene scene, string number)
        => Rows(scene).Filter(new() { Has = scene.Page.Locator("td[data-field-show=Number]").Filter(new() { HasTextRegex = Exact(number) }) }).First;

    // The page "New Tax Form" as the first clip leaves it, without the camera: the form's own card filled in, then the fields.
    private static async Task PrefillAsync(Scene scene, int fields, bool dialog = false)
    {
        await scene.OpenAsync(NewFormPath);
        var page = scene.Page;
        await page.Locator("#TaxForm_DisplayName").FillAsync(Title);
        await page.Locator("#TaxForm_Name").FillAsync("us-wa-sales");
        await page.Locator("#TaxForm_Jurisdiction").FillAsync("US-WA");

        for (var i = 0; i < fields; i++)
        {
            await page.Locator("[data-add-field=Filing]").ClickAsync();
            await Modal(scene).WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await page.Locator("#taxFormFieldNumber").FillAsync(s_fields[i].Number);
            await page.Locator("#taxFormFieldLabel").FillAsync(s_fields[i].Label);
            await FormulaBox(scene).FillAsync(s_fields[i].Formula);
            await Task.Delay(900);
            await FormulaAnswer(scene).Filter(new() { HasTextString = "works" }).WaitForAsync();
            await page.Locator("[data-field-apply]").ClickAsync();
            await Modal(scene).WaitForAsync(new() { State = WaitForSelectorState.Hidden });
        }

        if (dialog)
        {
            await page.Locator("[data-add-field=Filing]").ClickAsync();
            await Modal(scene).WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await Task.Delay(700);
        }

        await page.Mouse.MoveAsync(900, 400);
        await Task.Delay(600);
    }

    // On camera: Add Field, the number and label, and the formula typed (a function button inserts its name and a parenthesis).
    private static async Task OpenFieldDialogAsync(Scene scene, string number, string label)
    {
        await scene.Page.Locator("[data-add-field=Filing]").ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(scene.Page.Locator("[data-add-field=Filing]"), pauseAfter: 300);
        await Modal(scene).WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await scene.PauseAsync(300);
        await FastSetAsync(scene, scene.Page.Locator("#taxFormFieldNumber"), number);
        await scene.Page.Keyboard.PressAsync("Tab");
        await scene.Page.Keyboard.TypeAsync(label, new() { Delay = 24 });
        await scene.PauseAsync(150);
    }

    // Types into a field at a brisk pace: the clips of this video fit a lot into each sentence.
    private static async Task FastSetAsync(Scene scene, ILocator field, string value)
    {
        await field.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(field, pauseAfter: 80);
        await field.FillAsync(string.Empty);
        await field.PressSequentiallyAsync(value, new() { Delay = 24 });
        await scene.PauseAsync(120);
    }

    private static async Task TypeFormulaAsync(Scene scene, string text, int delay = 45)
    {
        await FormulaBox(scene).FocusAsync();
        await scene.Page.Keyboard.PressAsync("Control+End");
        await scene.Page.Keyboard.TypeAsync(text, new() { Delay = delay });
        await scene.PauseAsync(300);
    }

    private static async Task ReplaceFormulaAsync(Scene scene, string text)
    {
        await scene.ClickAsync(FormulaBox(scene), pauseAfter: 200);
        await FormulaBox(scene).FillAsync(string.Empty);
        await TypeFormulaAsync(scene, text);
    }

    private static async Task ClickFunctionAsync(Scene scene, string name)
        => await scene.ClickAsync(Modal(scene).Locator("button[data-insert-function]").Filter(new() { HasTextRegex = Exact(name) }).First, pauseAfter: 150);

    private static async Task WaitAnswerAsync(Scene scene, string contains, int hold = 1400)
    {
        await FormulaAnswer(scene).Filter(new() { HasTextString = contains }).WaitForAsync(new() { Timeout = 15_000 });
        await scene.PauseAsync(hold);
    }

    private static async Task DoneAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator("[data-field-apply]"), pauseAfter: 150);
        await Modal(scene).WaitForAsync(new() { State = WaitForSelectorState.Hidden });
        await scene.PauseAsync(350);
    }

    // Rings the rows of the function list that start with each name, then holds.
    private static async Task ShowFunctionsAsync(Scene scene, int milliseconds, params string[] names)
    {
        foreach (var name in names)
        {
            var row = Modal(scene).Locator("details tr").Filter(new() { Has = scene.Page.Locator("td.font-monospace").Filter(new() { HasTextRegex = new Regex("^" + Regex.Escape(name)) }) }).First;

            if (await row.CountAsync() > 0)
            {
                await row.ScrollIntoViewIfNeededAsync();
                await scene.HighlightAsync(row, padding: 2);
            }
        }

        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    private static async Task ShowRowsAsync(Scene scene, int milliseconds, params string[] numbers)
    {
        foreach (var number in numbers)
        {
            var row = FieldRow(scene, number);

            if (await row.CountAsync() > 0)
            {
                await scene.HighlightAsync(row, padding: 2);
            }
        }

        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    private static async Task OpenListAsync(Scene scene)
        => await GoToAsync(scene, "Tax Forms", "Commerce", "Taxation");

    private static async Task CancelAsync(Scene scene)
        => await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn, button").Filter(new() { HasTextRegex = Exact("Cancel") }).First);

    private static ILocator FormRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = text, Visible = true }).First;
}

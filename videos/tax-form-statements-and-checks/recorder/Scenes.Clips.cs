using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task OpenFormAsync(Scene scene, string name)
    {
        await OpenListAsync(scene);
        await EditFormAsync(scene, name);
    }

    private static async Task RecipientsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rec-1", async () =>
        {
            await OpenFormAsync(scene, "US-1099NEC");
            await Heading(scene, "Recipients").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await ShowAsync(scene, FormField(scene, "HasRecipientStatements"), 3600);
        });

        await scene.StepAsync("rec-2", async () =>
        {
            await ShowAsync(scene, FormField(scene, "HasRecipientStatements"), 2600);
            await ShowAsync(scene, FormField(scene, "StatementPerJurisdiction"), 3600);
        });

        await scene.StepAsync("rec-3", async () => await ShowAsync(scene, FormField(scene, "RecipientCondition"), 4200));

        await scene.StepAsync("rec-4", async () =>
        {
            await ShowAsync(scene, FormField(scene, "RecipientCondition"), 2600);
            await ShowAsync(scene, FormField(scene, "MissingTaxIdNote"), 3600);
        });
    }

    private static async Task ListsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("lst-1", async () =>
        {
            await OpenFormAsync(scene, "US-1099NEC");
            await Heading(scene, "Fields").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await ShowManyAsync(scene, 3200, FieldRow(scene, "Recipient", "1"), FieldRow(scene, "Recipient", "4"));
            await scene.ClickAsync(FieldRow(scene, "Recipient", "1").Locator("[data-field-edit]"), pauseAfter: 900);
            await Modal(scene).WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await scene.PauseAsync(600);
            await scene.SelectAsync(scene.Page.Locator("#taxFormFieldLevel"), "Recipient", 1800);
        });

        await scene.StepAsync("lst-2", async () =>
        {
            await CancelDialogAsync(scene);
            await ShowManyAsync(scene, 4200, FieldRow(scene, "Filing", "3"), FieldRow(scene, "Filing", "4"), FieldRow(scene, "Filing", "5"));
        });

        await scene.StepAsync("lst-3", async () =>
        {
            await OpenListAsync(scene);
            await EditFormAsync(scene, "US-W2");
            await Heading(scene, "Fields").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await scene.ClickAsync(FieldRow(scene, "Recipient", "1").Locator("[data-field-edit]"), pauseAfter: 900);
            await Modal(scene).WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await ShowAsync(scene, scene.Page.Locator("#taxFormFieldAddToFiling").Locator("xpath=ancestor::div[contains(@class,'form-check')][1]"), 3200);
            await CancelDialogAsync(scene);
            await ShowManyAsync(scene, 3600, FieldRow(scene, "Filing", "c"), FieldRow(scene, "Filing", "16"), FieldRow(scene, "Filing", "17"), FieldRow(scene, "Filing", "18"), FieldRow(scene, "Filing", "19"));
        });
    }

    private static async Task PayCodesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pc-1", async () =>
        {
            await OpenFormAsync(scene, "US-W2");
            await Heading(scene, "Fields").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            var row = FieldRow(scene, "Recipient", "12D");
            await row.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(row.Locator("[data-field-edit]"), pauseAfter: 900);
            await Modal(scene).WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.Locator("#taxFormFieldFormula"), 2200);
            await ShowAsync(scene, scene.Page.Locator("#taxFormFieldReported").Locator("xpath=ancestor::div[contains(@class,'form-check')][1]"), 3200);
        });

        await scene.StepAsync("pc-2", async () =>
        {
            await scene.SelectAsync(scene.Page.Locator("#taxFormFieldPrint"), "WhenNotZero", 1800);
            await CancelDialogAsync(scene);
            var row = FieldRow(scene, "Recipient", "12D");
            await ShowManyAsync(scene, 3600, row.Locator(".badge").Filter(new() { HasTextString = "Added up" }), row.Locator(".badge").Filter(new() { HasTextString = "Pay codes" }), row.Locator(".badge").Filter(new() { HasTextString = "Printed when not zero" }));
        });

        await scene.StepAsync("pc-3", async () =>
        {
            await GoToAsync(scene, "Pay Codes", "Payroll", "Management");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = "401K", Visible = true }).First.Locator("a.btn, a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(900);
            var field = scene.Page.Locator("label").Filter(new() { HasTextString = "Tax form fields" }).First;
            await field.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, field.Locator("xpath=ancestor::div[contains(@class,'-wrapper') or contains(@class,'mb-')][1]"), 3600);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task YearlyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("yr-1", async () =>
        {
            await OpenFormAsync(scene, "US-1099NEC");
            await Heading(scene, "Yearly Values").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await ShowAsync(scene, Card(scene, "Yearly Values").Locator("p.hint"), 2600);
            await ShowManyAsync(scene, 3200, Card(scene, "Yearly Values").Locator("tbody tr").Nth(0), Card(scene, "Yearly Values").Locator("tbody tr").Nth(1));
        });

        await scene.StepAsync("yr-2", async () =>
        {
            await ShowAsync(scene, Card(scene, "Yearly Values").Locator("tbody tr").Nth(1), 2600);
            await CancelAsync(scene);
        });

        await scene.StepAsync("yr-3", async () =>
        {
            await EditFormAsync(scene, "US-WA-SALES");
            await Heading(scene, "Yearly Values").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.Locator("[data-add-row=values]"), pauseAfter: 500);
            var row = scene.Page.Locator("table[data-rows=values] tbody tr").Last;
            await FastSetAsync(scene, row.Locator("input[aria-label=Name]"), "PenaltyRate");
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.Page.Keyboard.TypeAsync("2020", new() { Delay = 30 });
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.Page.Keyboard.TypeAsync("0.05", new() { Delay = 30 });
            await scene.PauseAsync(600);
            await Heading(scene, "Fields").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await scene.ClickAsync(FieldRow(scene, "Filing", "7").Locator("[data-field-edit]"), pauseAfter: 900);
            await Modal(scene).WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await scene.PauseAsync(500);
            var formula = scene.Page.Locator("#taxFormFieldFormula");
            await scene.ClickAsync(formula, pauseAfter: 300);
            await formula.FillAsync(string.Empty);
            await formula.PressSequentiallyAsync("IF(ONTIME(), 0, ROUND(LEAST([6] * VALUE('PenaltyRate') * MONTHSLATE(), [6] * 0.25), 2))", new() { Delay = 22 });
            await scene.Page.Locator("[data-formula-result]").Filter(new() { HasTextString = "works" }).WaitForAsync(new() { Timeout = 15_000 });
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("[data-field-apply]"), pauseAfter: 600);
            await Modal(scene).WaitForAsync(new() { State = WaitForSelectorState.Hidden });
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("yr-4", async () =>
        {
            await Heading(scene, "Yearly Values").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, scene.Page.Locator("table[data-rows=values] tbody tr").Last, 3600);
        });
    }

    private static async Task FastSetAsync(Scene scene, ILocator field, string value)
    {
        await field.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(field, pauseAfter: 80);
        await field.FillAsync(string.Empty);
        await field.PressSequentiallyAsync(value, new() { Delay = 28 });
        await scene.PauseAsync(150);
    }

    private static async Task ChecksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await PrefillWashingtonAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("chk-1", async () =>
        {
            await Heading(scene, "Checks").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, Card(scene, "Checks").Locator("p.hint"), 3000);
            await scene.ClickAsync(scene.Page.Locator("[data-add-row=checks]"), pauseAfter: 700);
            await ShowManyAsync(scene, 2800, Card(scene, "Checks").Locator("thead th").Nth(0), Card(scene, "Checks").Locator("thead th").Nth(1));
        });

        await scene.StepAsync("chk-2", async () =>
        {
            var row = Card(scene, "Checks").Locator("tbody tr").Last;
            await FastSetAsync(scene, row.Locator("input[aria-label='Must be true']"), "ISACCOUNT(REGISTRATION('Number'), '#########')");
            await FastSetAsync(scene, row.Locator("input[aria-label='Note when it is not']"), "The Washington registration number has nine digits: correct it on the registration.");
        });

        await scene.StepAsync("chk-3", async () => await ShowAsync(scene, Card(scene, "Checks").Locator("tbody tr").Last, 3600));

        await scene.StepAsync("chk-4", async () =>
        {
            await scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).First.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, FormRow(scene, "US-WA-SALES"), 3200);
        });
    }

    private static async Task StatementAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("st-1", async () =>
        {
            await OpenFormAsync(scene, "US-W2");
            await Heading(scene, "A Recipient's Statement").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await ShowAsync(scene, FormField(scene, "StatementName"), 2600);
            await ShowAsync(scene, FormField(scene, "StatementTitle"), 2200);
            await ShowAsync(scene, FormField(scene, "StatementCopy"), 2600);
        });

        await scene.StepAsync("st-2", async () =>
        {
            await ShowAsync(scene, FormField(scene, "TaxIdLabel"), 2600);
            await ShowAsync(scene, FormField(scene, "TaxIdFormat"), 3600);
        });

        await scene.StepAsync("st-3", async () =>
        {
            await ShowAsync(scene, FormField(scene, "FilerTaxIdLabel"), 2600);
            await ShowAsync(scene, FormField(scene, "FilerAccountJurisdiction"), 3600);
        });

        await scene.StepAsync("st-4", async () =>
        {
            await ShowAsync(scene, FormField(scene, "FileName"), 3600);
            await CancelAsync(scene);
        });
    }

    private static async Task UseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("use-1", async () =>
        {
            await GoToAsync(scene, "Filings", "Payroll", "Liabilities and Filings");
            await ShowAsync(scene, Heading(scene, "Prepare a filing").Locator("xpath=ancestor::*[contains(@class,'card') or self::form][1]"), 2400);
            await scene.SelectAsync(scene.Page.Locator("#form"), "Form 940 (annual federal unemployment return)", 3000);
        });

        await scene.StepAsync("use-2", async () =>
        {
            await GoToAsync(scene, "Tax Registrations", "Commerce", "Taxation");
            await scene.ClickAndWaitForNavigationAsync(FormRow(scene, "Washington sales and use tax").Locator("a.btn").First);
            await scene.PauseAsync(800);
            await Heading(scene, "Returns").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await scene.SelectAsync(scene.Page.Locator("#MerchantTaxRegistration_Form"), "Generic return (totals by kind)", 2600);
            await scene.SelectAsync(scene.Page.Locator("#MerchantTaxRegistration_AnnualForm"), "No annual return", 2600);
            await CancelAsync(scene);
        });
    }
}

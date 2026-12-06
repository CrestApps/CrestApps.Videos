using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task StartAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("start-1", async () =>
        {
            await OpenListAsync(scene);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add Tax Form" }).First, pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.dropdown-item").Filter(new() { HasTextString = "Prepared From Sales tax returns" }).First);
            await scene.PauseAsync(300);
            await FastSetAsync(scene, scene.Page.Locator("#TaxForm_DisplayName"), Title);
            await FastSetAsync(scene, scene.Page.Locator("#TaxForm_Name"), "us-wa-sales");
            await FastSetAsync(scene, scene.Page.Locator("#TaxForm_Jurisdiction"), "US-WA");
        });

        await scene.StepAsync("start-2", async () =>
        {
            await Heading(scene, "Fields").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, scene.Page.Locator("[data-tax-form-fields] p.hint").First, 2600);
            await ShowAsync(scene, scene.Page.Locator("p[data-field-empty]").First, 2000);
            await scene.ClickAsync(scene.Page.Locator("[data-add-field=Filing]"), pauseAfter: 1600);
        });
    }

    private static async Task FieldAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await PrefillAsync(scene, 0, dialog: true);
        await scene.StartCaptureAsync();

        await scene.StepAsync("field-1", async () =>
        {
            await FastSetAsync(scene, scene.Page.Locator("#taxFormFieldNumber"), "1");
            await FastSetAsync(scene, scene.Page.Locator("#taxFormFieldLabel"), "1 Gross sales");
            await scene.PauseAsync(2800);
        });

        await scene.StepAsync("field-2", async () =>
        {
            await ShowAsync(scene, Modal(scene).Locator("div.d-flex.flex-wrap").First, 2600);
            await scene.MoveToAsync(Modal(scene).Locator("button[data-insert-function]").Filter(new() { HasTextRegex = Exact("AMOUNT") }).First);
            await scene.PauseAsync(1600);
            await ClickFunctionAsync(scene, "AMOUNT");
            await TypeFormulaAsync(scene, "'GrossSales')");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("field-3", async () =>
        {
            await WaitAnswerAsync(scene, "works", 2200);
            await DoneAsync(scene);
            await ShowAsync(scene, FieldRow(scene, "1"), 3000);
        });
    }

    private static async Task ReadAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await PrefillAsync(scene, 1);
        await scene.StartCaptureAsync();

        await scene.StepAsync("read-1", async () =>
        {
            await OpenFieldDialogAsync(scene, "2", "2 Exempt sales");
            await ClickFunctionAsync(scene, "AMOUNT");
            await TypeFormulaAsync(scene, "'ExemptSales')");
            await WaitAnswerAsync(scene, "works", 200);
            await DoneAsync(scene);
            await OpenFieldDialogAsync(scene, "3", "3 Taxable sales");
            await TypeFormulaAsync(scene, "[1] - [2]");
            await WaitAnswerAsync(scene, "works", 1200);
        });

        await scene.StepAsync("read-2", async () =>
        {
            await ReplaceFormulaAsync(scene, "[1] - [22]");
            await WaitAnswerAsync(scene, "does not exist", 3000);
            await ReplaceFormulaAsync(scene, "[1] - [2]");
            await WaitAnswerAsync(scene, "works", 1800);
        });

        await scene.StepAsync("read-3", async () =>
        {
            await ReplaceFormulaAsync(scene, "[3] - [2]");
            await WaitAnswerAsync(scene, "reads itself", 3200);
            await ReplaceFormulaAsync(scene, "[1] - [2]");
            await WaitAnswerAsync(scene, "works", 1200);
            await DoneAsync(scene);
            await ShowAsync(scene, scene.Page.Locator("table[data-field-list=Filing]").First, 2600);
        });
    }

    private static async Task FunctionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await PrefillAsync(scene, 4);
        await scene.StartCaptureAsync();

        await scene.StepAsync("fun-1", async () =>
        {
            // Line 4 is on the page when the clip opens (the sentence reads it out); lines 5 and 6 are added on camera.
            await ShowAsync(scene, FieldRow(scene, "4"), 2600);
            await OpenFieldDialogAsync(scene, "5", "5 Use tax");
            await TypeFormulaAsync(scene, "TAX('UseTaxPurchases')", 30);
            await WaitAnswerAsync(scene, "works", 200);
            await DoneAsync(scene);
            await OpenFieldDialogAsync(scene, "6", "6 Total tax");
            await TypeFormulaAsync(scene, "[4] + [5]", 30);
            await WaitAnswerAsync(scene, "works", 1000);
        });

        await scene.StepAsync("fun-2", async () =>
        {
            await scene.ClickAsync(Modal(scene).Locator("summary"), pauseAfter: 1200);
            await ScrollModalAsync(scene, 1600, 5200);
        });

        await scene.StepAsync("fun-3", async () =>
        {
            await ScrollModalAsync(scene, -2400, 1200);
            await ShowFunctionsAsync(scene, 4200, "AMOUNT(", "TAX(", "HASLINES(", "LINEAMOUNT(", "LINETAX(");
        });

        await scene.StepAsync("fun-4", async () =>
        {
            await ShowFunctionsAsync(scene, 2600, "REGISTRATION(");
            await ShowFunctionsAsync(scene, 2600, "DAYSLATE(", "MONTHSLATE(", "ONTIME(");
            await ShowFunctionsAsync(scene, 2600, "PAID(", "PAIDEARLIER(", "AMENDMENT(");
            await ShowFunctionsAsync(scene, 2600, "ISRECONCILIATION(", "PERIODMONTHS(");
        });

        await scene.StepAsync("fun-5", async () =>
        {
            await ShowFunctionsAsync(scene, 4400, "FILINGQUARTER(", "FILINGYEAR(", "ISACCOUNT(", "VALUE(");
            await scene.ClickAsync(Modal(scene).Locator("summary"), pauseAfter: 800);
            await DoneAsync(scene);
        });
    }

    private static async Task ScrollModalAsync(Scene scene, double delta, int milliseconds)
    {
        var box = await Modal(scene).Locator(".modal-body").BoundingBoxAsync();
        await scene.Page.Mouse.MoveAsync((float)(box.X + box.Width * 0.7), (float)(box.Y + box.Height * 0.5));
        var steps = Math.Max(1, milliseconds / 60);

        for (var i = 0; i < steps; i++)
        {
            await scene.Page.Mouse.WheelAsync(0, (float)(delta / steps));
            await Task.Delay(55);
        }

        await scene.PauseAsync(400);
    }

    private static async Task PenaltyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await PrefillAsync(scene, 6);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pen-1", async () =>
        {
            await OpenFieldDialogAsync(scene, "7", "7 Penalty");
            await TypeFormulaAsync(scene, "IF(");
            await ClickFunctionAsync(scene, "ONTIME");
            await TypeFormulaAsync(scene, "), 0, ");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("pen-2", async () =>
        {
            await TypeFormulaAsync(scene, "ROUND(LEAST([6] * 0.05 * ");
            await ClickFunctionAsync(scene, "MONTHSLATE");
            await TypeFormulaAsync(scene, "), [6] * 0.25)");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("pen-3", async () =>
        {
            await TypeFormulaAsync(scene, ", 2))");
            await WaitAnswerAsync(scene, "works", 2400);
            await DoneAsync(scene);
            await ShowAsync(scene, FieldRow(scene, "7"), 3000);
        });
    }

    private static async Task SaveFormAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await PrefillAsync(scene, 7);
        await scene.StartCaptureAsync();

        await scene.StepAsync("save-1", async () =>
        {
            await OpenFieldDialogAsync(scene, "8", "8 Amount due");
            await TypeFormulaAsync(scene, "[6] + [7]");
            await WaitAnswerAsync(scene, "works", 1000);
            await DoneAsync(scene);
            await scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).First.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).First);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator(".validation-summary-errors, .alert-danger").First, 3600);
        });

        await scene.StepAsync("save-2", async () =>
        {
            var amount = scene.Page.Locator("#TaxForm_AmountDueField");
            await amount.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await SetAsync(scene, amount, "8");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, FormRow(scene, "US-WA-SALES"), 3000);
        });

        await scene.StepAsync("save-3", async () =>
        {
            await ShowAsync(scene, FormRow(scene, "US-WA-SALES").Locator(".tags"), 2400);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task PayrollFunctionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("payf-1", async () =>
        {
            await OpenListAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(FormRow(scene, "US-941").Locator("a.btn").First);
            await scene.PauseAsync(700);
            await Heading(scene, "Fields").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await ShowRowsAsync(scene, 3600, "1");
        });

        await scene.StepAsync("payf-2", async () =>
        {
            await ShowRowsAsync(scene, 2600, "2");
            await ShowRowsAsync(scene, 2600, "3");
            await ShowRowsAsync(scene, 2600, "5c");
        });

        await scene.StepAsync("payf-3", async () =>
        {
            await ShowRowsAsync(scene, 3200, "5a", "5b");
            await ShowRowsAsync(scene, 3200, "13", "14");
        });

        await scene.StepAsync("payf-4", async () =>
        {
            await scene.ClickAsync(FieldRow(scene, "5a").Locator("[data-field-edit]"), pauseAfter: 1400);
            await Modal(scene).WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await ShowAsync(scene, Modal(scene).Locator("div.d-flex.flex-wrap").First, 3600);
            await scene.MoveToAsync(Modal(scene).Locator("button[data-insert-function]").Filter(new() { HasTextRegex = Exact("RULE") }).First);
            await scene.PauseAsync(1500);
            await scene.MoveToAsync(Modal(scene).Locator("button[data-insert-function]").Filter(new() { HasTextRegex = Exact("ACCOUNT") }).First);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(Modal(scene).Locator("summary"), pauseAfter: 1000);
            await ScrollModalAsync(scene, 1800, 4200);
            await scene.ClickAsync(Modal(scene).Locator("button[data-bs-dismiss=modal]").Filter(new() { HasTextRegex = Exact("Cancel") }).First, pauseAfter: 900);
        });
    }

    private static async Task OrderAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ord-1", async () =>
        {
            await OpenListAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(FormRow(scene, "US-941").Locator("a.btn").First);
            await scene.PauseAsync(700);
            await Heading(scene, "Fields").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            var row = FieldRow(scene, "5a");
            await row.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(row.Locator("[data-move=down]"), pauseAfter: 1500);
            await scene.ClickAsync(FieldRow(scene, "5a").Locator("[data-move=up]"), pauseAfter: 1500);
            await scene.MoveToAsync(FieldRow(scene, "5a").Locator("[data-remove-row]"));
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("ord-2", async () =>
        {
            await CancelAsync(scene);
            await ShowAsync(scene, scene.Page.Locator("ul.list-group").First, 3200);
        });
    }
}

using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // A row of the Income Tax Rules list by the code of its rule.
    private static ILocator RuleRow(Scene scene, string code, int index = 0)
        => scene.Page.Locator("li.item").Filter(new() { Has = scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact(code) }) }).Nth(index);

    // Replaces what the search box holds, which filters the list as it is typed.
    private static async Task ReplaceSearchAsync(Scene scene, string text)
    {
        var box = scene.Page.Locator("#search-box");
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync("");
        await scene.TypeAsync(box, text, 55);
        await scene.PauseAsync(600);
    }

    // A bootstrap-select picker with a live search: open it, type what to look for, pick the entry.
    private static async Task PickAsync(Scene scene, string selectId, string search, string option, bool close = false)
    {
        await scene.ClickAsync(scene.Page.Locator($"button[data-id='{selectId}']"), pauseAfter: 700);
        await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show .bs-searchbox input").First, search, delay: 90);
        await scene.PauseAsync(900);
        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = option }).First, pauseAfter: 700);

        if (close)
        {
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(400);
        }
    }

    // A quick type: for the long forms that the narration only mentions.
    private static async Task FastAsync(Scene scene, string id, string value)
    {
        var field = scene.Page.Locator("#" + id);
        await field.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(field, pauseAfter: 100);
        await field.FillAsync("");
        await scene.TypeAsync(field, value, 10);
        await scene.PauseAsync(150);
    }

    // Draws the options of a closed native list (a headless browser draws none): shows it as a list, then back.
    private static async Task OpenListAsync(ILocator select, int size)
        => await select.EvaluateAsync("(e, n) => { e.size = n; }", size);

    private static Task CloseListAsync(ILocator select) => select.EvaluateAsync("e => { e.removeAttribute('size'); }");

    private static async Task RulesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rul-1", async () =>
        {
            await GoToAsync(scene, "Recipes", "Tools");
            await SearchListAsync(scene, "Canada");
            var row = ListRow(scene, "Canada Income Tax: 2026 rules");
            await ShowManyAsync(scene, 1800, row);
            await scene.ClickAsync(scene.Page.Locator("#btn-run-IncomeTaxCanada2026"), pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator("#modalOkButton"), pauseAfter: 100);

            // The recipe takes a few seconds.
            await scene.OffCameraAsync(async () => await scene.Page.Locator(".toast.message-success").First.WaitForAsync());
            await ShowManyAsync(scene, 1800, scene.Page.Locator(".toast.message-success").First);
        });

        await scene.StepAsync("rul-2", async () =>
        {
            await GoToAsync(scene, "Income Tax Rules", "Commerce", "Taxation");
            await ReplaceSearchAsync(scene, "CA-FIT");
            await ShowManyAsync(scene, 3400, RuleRow(scene, "CA-FIT"));
            await ReplaceSearchAsync(scene, "CA-ON");
            await ShowManyAsync(scene, 3800, RuleRow(scene, "CA-ON-PIT"));
        });

        await scene.StepAsync("rul-3", async () =>
        {
            await ReplaceSearchAsync(scene, "CA-CPP");
            await ShowManyAsync(scene, 3000, RuleRow(scene, "CA-CPP"), RuleRow(scene, "CA-CPP2"));
            await ReplaceSearchAsync(scene, "CA-EI");
            await ShowManyAsync(scene, 2200, RuleRow(scene, "CA-EI"));
            await ShowManyAsync(scene, 2800, RuleRow(scene, "CA-EI-ER"));
        });

        await scene.StepAsync("rul-4", async () =>
        {
            await ReplaceSearchAsync(scene, "CA-BC");
            await ShowManyAsync(scene, 3600, RuleRow(scene, "CA-BC-PIT", 0), RuleRow(scene, "CA-BC-PIT", 1));
            var notVerified = scene.Page.Locator("li.item").Filter(new() { HasTextString = "CA-BC-PIT" }).First.Locator(".badge").Filter(new() { HasTextString = "Not verified" }).First;
            await ShowManyAsync(scene, 3600, notVerified);
        });
    }

    private static async Task EmployerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/payroll/employers");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("emp-1", async () =>
        {
            await GoToAsync(scene, "Employers", "Payroll", "Management");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextRegex = Exact("Add Employer") }).First);
            await scene.PauseAsync(500);
            await SetAsync(scene, scene.Page.Locator("#Employer_Name"), "Contoso Canada");
            await FastAsync(scene, "Employer_LegalName", "Contoso Canada Ltd");
            await FastAsync(scene, "Employer_TaxId", "123456782");
            await SetAsync(scene, scene.Page.Locator("#Employer_CountryPack"), "CA");
            await PickAsync(scene, "Employer_Currency", "CAD", "CAD - Canadian Dollar");
            await ShowManyAsync(scene, 1600, Heading(scene, "Employer").Locator("xpath=ancestor::fieldset[1]"));
        });

        await scene.StepAsync("emp-2", async () =>
        {
            var card = Heading(scene, "Tax Registrations").Locator("xpath=ancestor::fieldset[1]");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(card.Locator("button[data-repeater-add]"), pauseAfter: 800);
            var row = card.Locator("tr[data-repeater-row]").First;
            await scene.SelectAsync(row.Locator("select[aria-label='Jurisdiction']"), "CA", 600);
            await scene.ClickAsync(row.Locator("input[aria-label='Agency']"), pauseAfter: 150);
            await scene.TypeAsync(row.Locator("input[aria-label='Agency']"), "Canada Revenue Agency", 28);
            await scene.ClickAsync(row.Locator("input[aria-label='Account id']"), pauseAfter: 150);
            await scene.TypeAsync(row.Locator("input[aria-label='Account id']"), "123456782RP0001", 40);
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 2400, card.Locator("p.hint").Nth(1));
        });

        await scene.StepAsync("emp-3", async () =>
        {
            var row = Heading(scene, "Tax Registrations").Locator("xpath=ancestor::fieldset[1]").Locator("tr[data-repeater-row]").First;
            var deposits = row.Locator("select[aria-label='Deposits']");
            await OpenListAsync(deposits, 8);
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 4200, deposits);
            await scene.SelectAsync(deposits, "Monthly", 400);
            await CloseListAsync(deposits);
            await scene.SelectAsync(deposits, "Monthly", 900);
        });

        await scene.StepAsync("emp-4", async () =>
        {
            var card = Heading(scene, "Tax Registrations").Locator("xpath=ancestor::fieldset[1]");
            await ShowManyAsync(scene, 2600, card.Locator("p.hint").Nth(1));
            await PickAsync(scene, "Employer_WorkJurisdictions", "CA-ON", "CA-ON", close: true);
            await ShowManyAsync(scene, 2400, Wrapper(scene, "Employer_WorkJurisdictions"));
        });

        await scene.StepAsync("emp-5", async () =>
        {
            var canada = Heading(scene, "Canada").Locator("xpath=ancestor::fieldset[1]");
            await canada.ScrollIntoViewIfNeededAsync();
            await scene.SelectAsync(scene.Page.Locator("#Employer_DentalBenefitsCode"), "3", 900);
            await ShowManyAsync(scene, 2200, Wrapper(scene, "Employer_DentalBenefitsCode"));
            await FastAsync(scene, "Employer_SignatoryName", "Marcus Hill");
            await FastAsync(scene, "Employer_SignatoryTitle", "Finance Director");
            await FastAsync(scene, "Employer_ContactName", "Priya Patel");
            await FastAsync(scene, "Employer_ContactEmail", "priya.patel@example.com");
            await FastAsync(scene, "Employer_ContactPhone", "416-555-0142");
            await scene.SelectAsync(scene.Page.Locator("#EmployerAddress_Address_Country"), "Canada", 600);
            await FastAsync(scene, "EmployerAddress_Address_AddressLine1", "200 Bay Street");
            await FastAsync(scene, "EmployerAddress_Address_City", "Toronto");
            await scene.SelectAsync(scene.Page.Locator("#EmployerAddress_Address_Region"), "Ontario", 400);
            await FastAsync(scene, "EmployerAddress_Address_PostalCode", "M5J 2J5");
            await scene.SelectAsync(scene.Page.Locator("#Employer_FundingBankAccountId"), "Contoso Canada operating", 900);
            await SaveAsync(scene);
        });

        await scene.StepAsync("emp-6", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(ListRow(scene, "Contoso Canada").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            var rates = Heading(scene, "Assigned Rates").Locator("xpath=ancestor::fieldset[1]");
            await rates.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2400, rates.Locator("tr, .row, li").Filter(new() { HasTextString = "CA-EI-ER" }).Last);
            await ShowManyAsync(scene, 2400, rates.Locator("button").Filter(new() { HasTextString = "Add Multiplier" }).First);
        });
    }

    // The label and field of a row of an editor, for the fields that sit in a narrow column.
    private static ILocator Row2(Scene scene, string id)
        => scene.Page.Locator("#" + id).Locator("xpath=ancestor::div[contains(@class,'-wrapper')][1]");

    private static ILocator Card(Scene scene, string title) => Heading(scene, title).Locator("xpath=ancestor::fieldset[1]");

    private static async Task ClaimsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await ConfirmPasswordAsync(scene);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("clm-1", async () =>
        {
            await GoToAsync(scene, "All Staff", "Staff");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/staff/profile/']").Filter(new() { HasTextString = "Noah Martin" }).First);
            await scene.ClickAsync(scene.Page.Locator("#staff-pay-nav"), pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("Add Pay Profile") }).First);
            await scene.SelectAsync(scene.Page.Locator("#EmployeePayProfile_EmployerId"), "Contoso Canada", 700);
            await scene.SelectAsync(scene.Page.Locator("#EmployeePayProfile_PayScheduleId"), "Every two weeks", 600);
            await ShowManyAsync(scene, 1400, Row2(scene, "EmployeePayProfile_OvertimeStatus"));
            var tax = scene.Page.Locator("#EmployeePayProfile_TaxId");
            await tax.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(tax, pauseAfter: 150);
            await scene.TypeAsync(tax, "130692545", 60);
            await scene.PauseAsync(500);
            await SaveAsync(scene);
            await ShowManyAsync(scene, 2400, scene.Page.Locator(".validation-summary-errors, .field-validation-error, .alert-danger, .text-danger:not(:empty)").First);
            // The corrected number and the home address are typed off camera.
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("#EmployeePayProfile_TaxId").FillAsync("130692544");
                await scene.Page.Locator("#EmployeePayProfileAddress_Address_Country").SelectOptionAsync(new SelectOptionValue { Label = "Canada" });
                await scene.Page.Locator("#EmployeePayProfileAddress_Address_AddressLine1").FillAsync("55 King Street West");
                await scene.Page.Locator("#EmployeePayProfileAddress_Address_City").FillAsync("Toronto");
                await scene.Page.Locator("#EmployeePayProfileAddress_Address_Region").SelectOptionAsync(new SelectOptionValue { Label = "Ontario" });
                await scene.Page.Locator("#EmployeePayProfileAddress_Address_PostalCode").FillAsync("M5K 1A2");
                await scene.Page.Locator("button[type=submit]:has-text('Save')").First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            });
            await ShowManyAsync(scene, 2200, Card(scene, "Tax ID"));
        });

        await scene.StepAsync("clm-2", async () =>
        {
            var card = Card(scene, "New Tax Election");
            await card.ScrollIntoViewIfNeededAsync();
            await SetAsync(scene, scene.Page.Locator("#EmployeePayProfileElections_NewJurisdiction"), "CA");
            await scene.Page.Locator("#EmployeePayProfileElections_NewEffectiveFrom").FillAsync("2026-01-01");
            await scene.PauseAsync(600);
            await ShowEachAsync(
                scene,
                1900,
                Row2(scene, "election-ClaimAmount"),
                Row2(scene, "election-ExtraWithholding"),
                Row2(scene, "election-PrescribedZone"),
                Row2(scene, "election-AnnualDeductions"),
                Row2(scene, "election-Exempt"));
        });

        await scene.StepAsync("clm-3", async () =>
        {
            await SaveAsync(scene);
            await SetAsync(scene, scene.Page.Locator("#EmployeePayProfileElections_NewJurisdiction"), "CA-ON");
            await scene.Page.Locator("#EmployeePayProfileElections_NewEffectiveFrom").FillAsync("2026-01-01");
            await scene.PauseAsync(600);
            await SaveAsync(scene);
            await ShowManyAsync(scene, 3600, Card(scene, "Tax Elections"));
        });

        await scene.StepAsync("clm-4", async () =>
        {
            await scene.Page.Locator("#EmployeePayProfile_EmployerId").ScrollIntoViewIfNeededAsync();
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 3200, scene.Page.Locator(".alert-warning").First);
            var paidBy = scene.Page.Locator("#EmployeePayProfileDistribution_Rows_0__Method");
            await paidBy.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 1200, Card(scene, "Net Pay"));
            await OpenListAsync(paidBy, 3);
            await scene.PauseAsync(400);
            await ShowManyAsync(scene, 3600, paidBy);
            await CloseListAsync(paidBy);
        });
    }

    // A line of the statement by the code of its tax (the code is followed by the name without a space).
    private static ILocator StatementLine(Scene scene, string code)
        => scene.Page.Locator("table tbody tr").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(code) + "(?!-)") }).First;

    private static async Task OpenFirstStatementAsync(Scene scene)
    {
        await GoToAsync(scene, "Pay Runs", "Payroll");
        await scene.PauseAsync(500);
        await WaitSubmitAsync(scene, async () => await scene.SelectAsync(scene.Page.Locator("select[name=employerId]"), "Contoso Canada", 700));
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.item .summary a").First);
        await scene.PauseAsync(600);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("Open") }).Filter(new() { Visible = true }).Last);
        await scene.PauseAsync(600);
    }

    // Runs an action that submits the page (a list that changes with its filter), and waits for the new page.
    private static async Task WaitSubmitAsync(Scene scene, Func<Task> action)
    {
        await scene.WaitForNavigationAsync(action);
        await scene.PauseAsync(500);
    }

    private static async Task StatementAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await ConfirmPasswordAsync(scene);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pay-1", async () =>
        {
            await OpenFirstStatementAsync(scene);
            await ShowEachAsync(scene, 2300, StatementLine(scene, "CA-FIT"), StatementLine(scene, "CA-ON-PIT"), StatementLine(scene, "CA-CPP"), StatementLine(scene, "CA-EI"));
        });

        await scene.StepAsync("pay-2", async () =>
        {
            await ShowEachAsync(scene, 3000, StatementLine(scene, "CA-CPP-ER"), StatementLine(scene, "CA-EI-ER"));
            await ShowManyAsync(scene, 3500, scene.Page.Locator("table tbody tr").Filter(new() { HasTextString = "Net pay" }).First);
        });
    }

    private static async Task RemitAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await ConfirmPasswordAsync(scene);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rem-1", async () =>
        {
            await GoToAsync(scene, "Liabilities", "Payroll", "Liabilities and Filings");
            await scene.SelectAsync(scene.Page.Locator("#employerId"), "Contoso Canada", 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Show") }).First);
            await scene.PauseAsync(700);
            await ShowManyAsync(scene, 5200, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Withholding" }).First);
        });

        await scene.StepAsync("rem-2", async () =>
        {
            await scene.Page.Locator("#NewDeposit_Jurisdiction").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 1200, scene.Page.Locator("form[action$='/liabilities/deposits']"));
            await SetAsync(scene, scene.Page.Locator("#NewDeposit_Jurisdiction"), "CA");
            await scene.Page.Locator("#NewDeposit_PeriodStart").FillAsync("2026-12-01");
            await scene.Page.Locator("#NewDeposit_PeriodEnd").FillAsync("2026-12-31");
            await scene.PauseAsync(500);
            await SetAsync(scene, scene.Page.Locator("#NewDeposit_Amount"), "886.55");
            await scene.Page.Locator("#NewDeposit_PaidOn").FillAsync("2027-01-12");
            await scene.PauseAsync(400);
            await SetAsync(scene, scene.Page.Locator("#NewDeposit_Reference"), "CRA-20261210");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Record") }).First);
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 3500, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Withholding" }).First);
        });
    }

    private static ILocator FilingRowOf(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text }).First;

    private static async Task T4Async(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await ConfirmPasswordAsync(scene);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("t4-1", async () =>
        {
            await GoToAsync(scene, "Filings", "Payroll", "Liabilities and Filings");
            await scene.SelectAsync(scene.Page.Locator("#employerId"), "Contoso Canada", 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Show") }).First);
            await scene.PauseAsync(700);
            await ShowManyAsync(scene, 2400, Row2(scene, "form"), Row2(scene, "prepareYear"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form[action$='/filings/prepare'] button[type=submit]").First);
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 2000, scene.Page.Locator(".toast.message-success").First);
        });

        await scene.StepAsync("t4-2", async () =>
        {
            await CardWith(scene, "Fields").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowLinesAsync(scene, 1700, "19", "27", "80", "82", "86");
            await ShowLinesAsync(scene, 1800, "24", "26");
        });

        await scene.StepAsync("t4-3", async () =>
        {
            var link = CardWith(scene, "Statements of each person").Locator("tbody tr").Filter(new() { HasTextString = "Noah Martin" }).First.Locator("a").Filter(new() { HasTextRegex = Exact("PDF") }).First;
            await ShowManyAsync(scene, 1200, link);
            await scene.ClickAsync(link, pauseAfter: 300);
            await ShowPdfAsync(scene, link);
            await scene.PauseAsync(3500);
            await scene.OpenAsync("/Admin/taxation/tax-forms");
            await SearchListAsync(scene, "RL-1");
            await ShowManyAsync(scene, 3800, scene.Page.Locator("li.item").Filter(new() { HasTextString = "CA-RL1" }).First);
        });

        await scene.StepAsync("t4-4", async () =>
        {
            await GoToAsync(scene, "Recipes", "Tools");
            await SearchListAsync(scene, "T4");
            await ShowManyAsync(scene, 4200, ListRow(scene, "T4 slips as a T4 XML file"));
            await GoToAsync(scene, "Filings", "Payroll", "Liabilities and Filings");
            await scene.SelectAsync(scene.Page.Locator("#employerId"), "Contoso Canada", 500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Show") }).First);
            await scene.ClickAndWaitForNavigationAsync(FilingRowOf(scene, "CA-T4").Locator("a").Filter(new() { HasTextRegex = Exact("Open") }).First);
            await scene.PauseAsync(700);
            await ShowManyAsync(scene, 3500, await BarButtonAsync(scene, "Mark as Filed"));
        });
    }

    private static ILocator CardWith(Scene scene, string header)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-header", new() { HasTextRegex = Exact(header) }) }).First;

    private static ILocator Line(Scene scene, string box)
        => CardWith(scene, "Fields").Locator("tbody tr").Filter(new() { Has = scene.Page.Locator("td", new() { HasTextRegex = Exact(box) }) }).First;

    private static async Task ShowLinesAsync(Scene scene, int each, params string[] boxes)
    {
        foreach (var box in boxes)
        {
            var row = Line(scene, box);

            if (await row.CountAsync() == 0)
            {
                continue;
            }

            await row.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(row, padding: 3);
            await scene.PauseAsync(each);
            await scene.ClearHighlightsAsync();
        }
    }

    private static async Task<ILocator> BarButtonAsync(Scene scene, string text)
    {
        var button = scene.Page.Locator(".action-bar-bottom button, .action-bar-bottom a").Filter(new() { HasTextRegex = Exact(text) }).First;

        if (!await button.IsVisibleAsync())
        {
            var more = scene.Page.Locator(".action-bar-bottom [data-bs-toggle=dropdown], .action-bar-bottom .dropdown-toggle, .action-bar-bottom .more-actions").First;

            if (await more.CountAsync() > 0)
            {
                await scene.ClickAsync(more, pauseAfter: 600);
            }
        }

        return button;
    }

    // Shows the PDF the link would download as a page of a viewer (the recording browser has none): the file is fetched and
    // drawn off the camera, then put over the page.
    private static async Task ShowPdfAsync(Scene scene, ILocator link)
    {
        var href = await link.GetAttributeAsync("href");
        var pdf = Path.Combine(Path.GetTempPath(), "canada-person.pdf");
        var png = Path.Combine(Path.GetTempPath(), "canada-person.png");

        await scene.OffCameraAsync(async () =>
        {
            var response = await scene.Context.APIRequest.GetAsync(BaseUrl + href);
            await File.WriteAllBytesAsync(pdf, await response.BodyAsync());
            var script = Path.Combine(Root, "recorder", "pdf-to-png.py");
            using var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("python", $"\"{script}\" \"{pdf}\" \"{png}\" 1.8") { UseShellExecute = false, CreateNoWindow = true });
            await process.WaitForExitAsync();
        }, 300);

        var data = Convert.ToBase64String(await File.ReadAllBytesAsync(png));
        await scene.Page.EvaluateAsync(@"data => {
            const overlay = document.createElement('div');
            overlay.id = 'pdf-viewer';
            overlay.style.cssText = 'position:fixed;inset:0;z-index:99999;background:#525659;overflow:auto;padding:24px 0;';
            const image = document.createElement('img');
            image.src = 'data:image/png;base64,' + data;
            image.style.cssText = 'display:block;margin:0 auto;width:min(980px,70vw);box-shadow:0 2px 12px rgba(0,0,0,.5);background:#fff;';
            overlay.appendChild(image);
            document.body.appendChild(overlay);
        }", data);
        await scene.PauseAsync(700);
    }
}

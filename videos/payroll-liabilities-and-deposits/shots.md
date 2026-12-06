# Shot list: Payroll, Liabilities and Deposits

Source paths are relative to the CrestApps.OrchardCore repository root. `Payroll/` is
`src/Modules/CrestApps.OrchardCore.Payroll/`, `Payroll.Core/` is `src/Core/CrestApps.OrchardCore.Payroll.Core/`.

## Site

- The site of batch `2-03-payroll-runs`, recorded right after `payroll-garnishments`: setup recipe **Blank**, site name
  **Contoso**, user `admin`, the **Payroll sample** recipe run, plus **Teams**, **Workflows** and **Deployment** (from
  the previous videos). Nothing else to turn on: the Liabilities page is part of **Payroll** `CrestApps.OrchardCore.Payroll`.
- **Multiple Employers** must be off: with it on, the page asks for the employer first (the narration does not).
- Record while the pay dates of the batch's processed runs fall in 2026; the page shows the current year by default.
- The Liabilities page does not ask for the password; the Company page does not either.

## Seed data

Expected from the earlier videos of the batch (processed, so their statements are final, all with pay dates in 2026):
the pay run(s) of the sample's people from the videos on pay runs, *Detroit office pay* (Jamie Chen and Marcus Hill,
from `payroll-us-state-and-local-taxes`) and *Garnishment run* (Riley Chen and Jordan Smith, from
`payroll-garnishments`). The company's registrations are those of the sample and of the state and local video: `US`
(Internal Revenue Service, Deposits *Monthly*), `US-TX` (Quarterly), `US-MI` twice (income tax, *Monthly (default)*;
unemployment, Quarterly) and `US-MI-DETROIT`.

If those runs are missing (the video recorded alone), process one regular run of the sample's four people for the
current period off camera, as the videos on pay runs show.

Before `05-record`, off camera, one wrong deposit to delete in `dep-2` (Payroll, Liabilities and Filings,
Liabilities, **Record a deposit**):

| Field | Value |
| --- | --- |
| Jurisdiction | `US-TX` |
| Taxes | Unemployment |
| Period from / Period to | 2026-10-15 / 2026-12-31 (a typing mistake: the row starts on 2026-10-01) |
| Amount | `120.00` |
| Paid on | 2026-11-30 |
| Confirmation number | `TWC-55501` |

Made on camera and left on the site: the `US` registration's **Deposits** set to **Semi-weekly (US)** (`sch-2`), and
two deposits for the federal withholding row (`rec-3`, `rec-4`) with confirmation numbers `EFT-2026-12001` and
`EFT-2026-12002`. No return is filed in this video, so every deposit can still be deleted (the My Pay video, recorded
next, marks the W-2 filing of 2026 as filed; after that the 2026 deposits are kept).

## Clips

### 03-schedules: Deposit schedules

Source: `Payroll/Views/Company/Index.cshtml` (page **Company**), `Payroll/Views/EmployerRegistrations.Edit.cshtml`
(card **Tax Registrations**, column **Deposits**), `Payroll/Views/Shared/_EmployerRegistrationRow.cshtml`,
`Payroll/Drivers/EmployerDisplayDriver.cs` (`DepositOptions`), `Payroll.Core/Services/PayrollFilings.cs`
(`TaxLiabilityService.Period`). Route `/Admin/payroll/company`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `sch-1` | Menu Payroll, Management, Company; card **Tax Registrations** | Highlight the column **Deposits**; open the list on the `US` row: Monthly (default), Monthly, Semi-weekly (US), Quarterly, Quarterly, by the 15th (Canada), Twice a month (Canada), Four times a month (Canada), Once a year. | The open list. |
| `sch-2` | Same | Choose **Semi-weekly (US)**; highlight the `US-TX` row's *Quarterly*. Click **Save** at the bottom; the success message shows. | The saved page. |
| `sch-3` | Same page | Scroll back to the `US` row and hold on *Semi-weekly (US)* while the rule is spoken. | The US row. |

### 04-liabilities: The Liabilities page

Source: `Payroll/Views/PayrollFilings/Liabilities.cshtml` (page **Liabilities**, fields **Year**, button **Show**, list
columns **Period** and **Owed**), `Payroll/Views/Items/TaxLiabilityPeriod.Fields.SummaryAdmin.cshtml`,
`Payroll/Views/Items/TaxLiabilityPeriod.Tags.SummaryAdmin.cshtml`, `PayrollFilingsController.Liabilities`. Route
`/Admin/payroll/liabilities`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `lia-1` | Menu Payroll, Liabilities and Filings, Liabilities | Highlight the hint under the bar. Type **Year** `2026`, click **Show**. | The list of periods. |
| `lia-2` | Same | Highlight a row's text: `US` *Withholding* with its first and last days (a Wednesday to Friday or Saturday to Tuesday span); then a `US-MI` and a `US-MI-DETROIT` *Withholding* row, and a `US-TX` *Unemployment* row (1 Oct to 31 Dec). | The rows. |
| `lia-3` | Same | On the `US` Withholding row: hover the first badge (tooltip *Owed (employees and employer)*), then *Deposited 0.00*, then the yellow badge "… due …". | The three badges. |
| `lia-4` | Card **Record a deposit** | Open **Taxes** (Withholding, Unemployment, Withholding from other payments) and highlight **Withholding from other payments**; close it on *Withholding*. | The Taxes list. |

### 05-record: Record a deposit

Source: `Payroll/Views/PayrollFilings/Liabilities.cshtml` (card **Record a deposit**: **Jurisdiction**, **Taxes**,
**Period from**, **Period to**, **Amount**, **Paid on**, **Confirmation number**, button **Record**),
`PayrollFilingsController.RecordDeposit`, `Payroll.Core/Services/PayrollFilings.cs` (`TaxDepositHandler` validation).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `rec-1` | Card **Record a deposit** | **Jurisdiction** `US`; **Taxes** *Withholding*. | Two fields. |
| `rec-2` | Same | **Period from** and **Period to**: the first and last days of the `US` Withholding row shown in `lia-3` (point at the row, then type them); highlight the hint "The period's first and last days are the ones shown in the list above." | The period typed. |
| `rec-3` | Same | **Amount**: half of the row's owed figure, rounded down to whole dollars (a part payment). **Paid on**: the day before the due date. **Confirmation number** `EFT-2026-12001`. Click **Record**. Message "The deposit has been recorded." | The message. |
| `rec-3b` | Same card | Type **Jurisdiction** `US` and **Amount** `10` only, click **Record**. The red message lists what is missing: "Give the period the deposit pays." and "Give the day the deposit was made." | The error message. |
| `rec-4` | List | Highlight the `US` row: *Deposited* with the part payment and the yellow badge with the rest due. Record a second deposit for the same period with the rest (the yellow badge's amount), Paid on the same day, `EFT-2026-12002`, **Record**. The row now shows the green badge **Paid**. | The Paid badge. |

### 06-deposits: Deposits and corrections

Source: `Payroll/Views/PayrollFilings/Liabilities.cshtml` (heading **Deposits**, columns **Deposit**, **Actions**),
`Payroll/Views/Items/TaxDeposit.Fields.SummaryAdmin.cshtml`, `Payroll/Views/Items/TaxDeposit.ActionsMenu.SummaryAdmin.cshtml`,
`PayrollFilingsController.DeleteDeposit`, `Payroll/Workflows/PayrollEvents.cs` (`TaxDepositRecordedEvent`).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `dep-1` | Section **Deposits** | Highlight the three rows: amount, `US Withholding`, "for … – …, paid …" and the confirmation number; the `US-TX Unemployment` row for 15 Oct to 31 Dec. | The list. |
| `dep-2` | Same | Open the `US-TX` row's **Actions** menu, click **Delete**, confirm the dialog ("Delete the deposit record? A deposit counted in a filed return is kept."). Message "The deposit has been removed." | Two deposits left. |
| `dep-3` | Workflows, the workflow `Garnishment notices` (from the previous video), **Add Event** | Filter `Tax`; highlight **Tax Deposit Recorded**. Close without adding. | The event. |

## Verify on screen

- `sch-1`: the `US` row of the sample shows *Monthly* (set by the recipe), not *Monthly (default)*.
- `lia-2`: see "Possible bugs": with two `US-MI` registrations, Michigan withholding may follow the unemployment row's
  *Quarterly* schedule instead of monthly. Record what the page shows; the narration names no schedule for Michigan.
- `lia-2`, `lia-3`: rows are sorted by due date. The `US` rows follow *Semi-weekly (US)* only after `sch-2` is saved;
  rows of statements paid before the change also move to the semi-weekly periods (periods are worked out when the page
  is drawn).
- `lia-4`: no contractor with backup withholding is on the site, so no *Withholding from other payments* row shows; the
  option in **Taxes** stands for it.
- `rec-3`: the Amount is typed with a dot for decimals; Paid on may be any day.
- `rec-3b`: the two messages show together in one red notification.
- `dep-2`: the Actions menu has only **Delete**.

## Docs fixes

- `user-manual/finance/payroll-filings.md`, "Liabilities and deposits", step 1: "choose the employer" applies only
  with Multiple Employers; with one company the page shows the year only.
- Same section, step 2: "US unemployment taxes are by quarter": the code puts every unemployment tax in quarterly
  periods, whatever the country (`TaxLiabilityService`). The due dates are not given: monthly by the 15th of the next
  month; semi-weekly, Wednesday to Friday pay dates by the next Wednesday and Saturday to Tuesday by the next Friday;
  quarterly by the last day of the month after the quarter; yearly by 31 January; due dates are not moved off weekends.
- Same section: the **Deposits** list under the form and its **Delete** action are not described, nor that a deposit
  counts only when its **Period from** is the row's first day.

## Possible bugs

- `Payroll.Core/Services/PayrollFilings.cs` (`TaxLiabilityService.ListAsync`): the deposit schedule of a jurisdiction
  is that of the **first registration with a schedule set** for it, ignoring the registration's **Taxes**. A company
  with two `US-MI` registrations (income tax on *Monthly (default)*, unemployment on *Quarterly*) gets Michigan
  withholding in quarterly periods. *Monthly (default)* is stored empty, so it never wins over the other row.
- `Payroll/Views/PayrollFilings/Liabilities.cshtml`: a deposit whose **Period from** does not match a row's first day
  is saved without a warning and counts nowhere (it only shows in **Deposits**). Choosing the period from the row (or a
  warning) would prevent it.
- `Payroll/Views/PayrollFilings/Liabilities.cshtml`: **Jurisdiction** is free text with the placeholder `US`; a typo
  such as `UD` is recorded.
- Same page: the list has no search box and no way to show only the periods with a balance.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/payroll-filings.md`: the whole video at the start of "Liabilities and
  deposits"; chapter `schedules` (03) with step 2 of that section; `record` (05) with step 3.
- `src/CrestApps.Docs/docs/modules/payroll.md`: the whole video on the section about tax liabilities and deposits.

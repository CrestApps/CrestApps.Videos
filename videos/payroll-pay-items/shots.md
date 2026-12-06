# Shot list: Payroll, Pay Items and the Pay Preview

All paths of source files are relative to the CrestApps.OrchardCore repository root. Module folder:
`src/Modules/CrestApps.OrchardCore.Payroll` (below: `Payroll/`). Core: `src/Core/CrestApps.OrchardCore.Payroll.Core`
(below: `Core/`).

Seventh video of batch `2-02-payroll-setup`, recorded right after `payroll-tax-elections-and-pay-distribution`, before
`payroll-multiple-employers`.

## Site

- The batch site (setup recipe **Blank**, site name **Contoso**, see `payroll-pay-schedules-and-pay-codes/shots.md`)
  with **Payroll**, **United States Income Tax**, **United States Payroll Filings**, **Bank Accounts**, **Teams** and
  **Notifications** on; **Multiple Employers** and **Garnishments** off.
- Recipe **United States Income Tax: federal rules for 2026** run (the preview's tax lines need it).
- Record while 2026 dates are current: the preview works out the pay schedule's current period.
- Pay pages ask for the password (**Confirm Your Password**): confirm it off camera before the first clip.

## Seed data

Expects from the earlier videos of the batch, unchanged:

- Pay schedule **Every two weeks** (periods from Monday 2026-01-05, paid 5 days after the period ends).
- Pay code **401K** (*401(k) retirement plan*, Deduction, Income tax *Not taxed*, priority 20) from
  `payroll-pay-schedules-and-pay-codes`; the seeded pay code **LOAN** (*Loan repayment*, Deduction, priority 200,
  carries arrears forward: `Core/Services/PayrollPayCodeSeeder.cs`).
- The company Contoso (US and US-WA registrations), Settings, Payroll, **Least net pay** empty.
- **Jamie Chen** (salary 65,000 a year on the staff member's Pay card) with a pay profile that is **Ready to pay**:
  US elections from 2026-01-01 and 2026-07-01, Net Pay *Jamie savings* 200 then *Jamie checking* what is left
  (`payroll-tax-elections-and-pay-distribution`). **No pay item yet.**

Typed on camera:

| What | Values |
| --- | --- |
| Pay item 1 | Pay code `401K · 401(k) retirement plan (Deduction)`; Each period: Percent `5`; From and to: `2026-01-01`, no last day; Limits and Match: Employer match `50` % up to `6` %; Note `Enrolled at hire` |
| Pay item 2 | Pay code `LOAN · Loan repayment (Deduction)`; Each period: Amount `150`; From and to: `2026-11-01`, no last day; Goal `3000`; Most taken: A period `300`, A year `3900` |
| Settings, Payroll, Calculation | Least net pay: about 100 above the Net pay the preview showed in `pre-4`, rounded (about `2050` with these values), so that only part of the loan is cut |

After the last take, **clear Least net pay** (Settings, Payroll, **Save**) so the last video of the batch sees no cut.
The two pay items stay on the site.

## Clips

### 03-add: Add a pay item

Source: `Payroll/Views/PayProfileFields.Edit.cshtml` (buttons **Pay Items** and **Preview the Next Pay**),
`Payroll/Views/PayItems/Index.cshtml` (page **Pay Items of {name}**), `Payroll/Views/PayItems/Create.cshtml` (page
**New Pay Item**), `Payroll/Views/PayItemFields.Edit.cshtml` (card **Pay Item**), `Payroll/Views/PayItemLimits.Edit.cshtml`
(card **Limits and Match**), `Payroll/Drivers/PayItemDisplayDriver.cs`. Routes `/Admin/payroll/employees/{profileId}/items`,
`.../items/create`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `add-1` | Pay Profile of Jamie Chen | Click **Pay Items**. The empty list: "Nothing here! No recurring earning or deduction yet, such as a retirement contribution or a loan repayment." Click **Add Pay Item**. | Page **New Pay Item**. |
| `add-2` | Card **Pay Item** | Open **Pay code**: each entry reads `CODE · Name (Class)`; highlight a few; choose `401K · 401(k) retirement plan (Deduction)`. | The pay code chosen. |
| `add-3` | Same card | **Each period**: highlight the Amount box, the word *or* and the Percent box with the hint; type `5` in **Percent**. | 5 %. |
| `add-4` | Same card | **From and to**: first box `2026-01-01`; highlight the empty second box and the hint "Leave the last day empty for no end." | The dates. |
| `add-5` | Card **Limits and Match** | **Employer match** `50` %, **up to** `6` %; highlight the hint. **Note** `Enrolled at hire`. Click **Save** (message "The pay item has been added."). | The list with the 401K row. |

### 04-loan: A loan with a goal

Source: as `03-add`, plus `Payroll/Views/Items/EmployeePayItem.Tags.SummaryAdmin.cshtml` and
`EmployeePayItem.ActionsMenu.SummaryAdmin.cshtml`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `loan-1` | Pay Items of Jamie Chen, **Add Pay Item** | Pay code `LOAN · Loan repayment (Deduction)`; Each period: **Amount** `150`; From and to: `2026-11-01`. | The Pay Item card filled in. |
| `loan-2` | Card **Limits and Match** | **Goal** `3000`; highlight its hint. | The goal. |
| `loan-3` | Same card | **Most taken**: A period `300`, A year `3900`. Click **Save**. | The list. |
| `loan-4` | Pay Items of Jamie Chen | Highlight the rows: `401K` with `5 %` and the dates badge; `LOAN` with `150.00 USD`, the dates and the badge "0.00 USD of 3,000.00 USD paid". | Both rows. |
| `loan-5` | Same list | Click **Edit** on `LOAN`, highlight the second box of **From and to**, click **Cancel**. Open the row's **Actions** menu, highlight **Delete**, close the menu without clicking. | The list. |

### 05-preview: Preview the next pay

Source: `Payroll/Controllers/PayPreviewsController.cs`, `Payroll/Views/PayPreviews/Index.cshtml` (page **Next Pay of
{name}**). Route `/Admin/payroll/employees/preview/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `pre-1` | Breadcrumb back to Jamie Chen's pay profile; click **Preview the Next Pay** | Highlight the blue box "A preview of the period ... to ..., paid ..., from the inputs and pay items there are now. Nothing is kept." | The box. |
| `pre-2` | Card **Lines** | Highlight `SAL` (Earning), `401K` (Deduction), `LOAN` (Deduction) and the line *401(k) retirement plan: employer match* of type **Employer contribution**. | Those lines. |
| `pre-3` | Same card | Highlight `US-FIT Federal income tax`, `US-SS-EE Social Security`, `US-MED-EE Medicare` with **Taxable wages**, then an employer tax (`US-SS-ER`, `US-FUTA` or `US-WA-SUI`) with the word *employer*. | The tax lines. |
| `pre-4` | Bottom of the table | Highlight **Gross** and **Net pay** (note the Net pay amount for the seed of `06-least-net-pay`), then **Net pay is paid**: *By deposit* Jamie savings and Jamie checking. | The totals. |
| `pre-5` | Same page | No warning shows on this pay: hold on the top of the page while the step plays. | The top of the page. |

### 06-least-net-pay: Least net pay

Source: `Payroll/Views/PayrollSettingsCalculation.Edit.cshtml` (card **Calculation** of Settings, Payroll),
`Core/Calculation/PayCalculationSteps.cs` (`NetCheckPayCalculationStep`), `Payroll/Views/PayPreviews/Index.cshtml`
(badges *{0} cut*, *{0} owed*), `Payroll/Views/PayItemLimits.Edit.cshtml` (**In arrears**).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `min-1` | Menu Settings, Payroll, card **Calculation** | Highlight **Least net pay** and its hint; type the value of the seed (about `2050`). Click **Save**. | The saved setting. |
| `min-2` | Same | Highlight the hint "Deductions taken after tax are cut, the largest priority number first, ...". Go to Jamie Chen's pay profile and click **Preview the Next Pay**. | The preview. |
| `min-3` | Next Pay of Jamie Chen | Highlight the `LOAN` line's badges *... cut* and *... owed*, then the yellow warning "Loan repayment was cut by ... because net pay was too small; it is owed for the next pay." | The warning and the badges. |
| `min-4` | Pay Items of Jamie Chen | Show the list again (no arrears yet: the preview keeps nothing). Open **Edit** on `LOAN` and hold on the Limits and Match card. | The loan's card. |

## Verify on screen

- `add-2`: the class in the entry is the enum name (`Deduction`, `Earning`); `ImputedIncome` may show without a space.
- `loan-4`: the amount badge format (`150.00 USD`) and the goal badge "{0} of {1} paid" follow the company currency.
- `pre-2`: the match is its own line, *401(k) retirement plan: employer match* (`PayCalculationSteps.cs`).
- `pre-3`: the employer marker is the lower-case word *employer* after the line text.
- `pre-5`: the narration only names the warnings ("hours have no pay rate", "no tax was withheld"); they do not show
  on Jamie's pay. If the lane wants one on screen, it may preview Diego Ramirez (hourly, no pay profile in this batch
  unless seeded) instead: not required.
- `min-1`: the preview's net pay with these values is about 1,950; Least net pay must exceed it by less than the
  loan's 150 so that the loan is cut, not dropped. The narration speaks no amount.
- `min-4`: **In arrears** and the list badge "{0} in arrears" appear only after a processed pay run cut the item;
  this batch runs no pay run, so the step shows the loan without it (the narration says so).

## Docs fixes

- `user-manual/finance/payroll-employees.md`, "Pay items": the buttons are **Pay Items** and **Add Pay Item** (Title
  Case), and **Pay Items** is at the top of the pay profile's page only, not "on a profile's row on the Payroll card"
  (`StaffPayrollCard.cshtml` has only **Open**). The amount field is **Each period** (Amount or Percent), the dates
  **From and to**, the limits **Most taken** (A period, A year), **Goal** and **Employer match** (... up to ... %), on
  the card **Limits and Match**.
- Same section: it does not say that a deduction cut by Least net pay is carried as **In arrears** (for a pay code
  that carries arrears, such as LOAN) and taken back on the next pay.
- `user-manual/finance/income-tax.md`, "Preview what a person will be paid": the button is **Preview the Next Pay**
  (Title Case) and the page is **Next Pay of {name}**.

## Possible bugs

- `Payroll/Drivers/PayItemDisplayDriver.cs`: the pay code list shows the class by its code name (`ImputedIncome`)
  rather than its label (*Imputed income*, as the preview's **Type** column reads).
- `Payroll/Views/PayItemLimits.Edit.cshtml`: the second box of **Most taken** and of **Employer match** have only an
  `aria-label` or a placeholder; with a value typed, nothing on screen says which box is the year and which the limit.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/payroll-employees.md`: the whole video on "Pay items"; chapter `add`
  (03) there as well if the page embeds chapters.
- `src/CrestApps.Docs/docs/user-manual/finance/income-tax.md`: chapter `preview` (05) on "Preview what a person will
  be paid"; chapter `least-net-pay` (06) on "Choose the provider and the least net pay".
- `src/CrestApps.Docs/docs/modules/payroll.md`: the whole video on "Pay profiles and pay items".

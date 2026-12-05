# Shot list: Pay Schedules and Pay Codes

All paths of source files are relative to the CrestApps.OrchardCore repository root. Module folder:
`src/Modules/CrestApps.OrchardCore.Payroll` (below: `Payroll/`). Core: `src/Core/CrestApps.OrchardCore.Payroll.Core`.

First video of batch `2-02-payroll-setup`. Record order of the A3 videos: this one, `payroll-company-setup`,
`payroll-settings-teams-and-access`, then the A4 videos, and `payroll-multiple-employers` **last** (it turns on a
feature that changes the screens of every other video).

## Site

- Setup recipe **Blank**, site name **Contoso**, user `admin`. One site for the whole batch.
- Features to enable (Tools, Features), with the names shown there:
  - **Payroll** `CrestApps.OrchardCore.Payroll`. It turns on **Pay Setup** `CrestApps.OrchardCore.Payroll.PaySetup`,
    **Staff** `CrestApps.OrchardCore.Staff`, **Staff Compensation** `CrestApps.OrchardCore.Staff.Compensation`,
    **Approvals**, **Addresses**, **Income Tax** `CrestApps.OrchardCore.Taxation.IncomeTax` (with **Tax Tables**) and
    **Tax Forms** `CrestApps.OrchardCore.Taxation.TaxForms`.
  - **United States Income Tax** `CrestApps.OrchardCore.Taxation.IncomeTax.UnitedStates` and **United States Payroll
    Filings** `CrestApps.OrchardCore.Payroll.UnitedStates` (the W-2 boxes of the list **Tax form fields** in `lim-4`
    come from its tax forms).
  - **Bank Accounts** `CrestApps.OrchardCore.Banking` and **Teams** `CrestApps.OrchardCore.Teams` (used by the next
    two videos; they change nothing on the screens of this one).
  - Leave **Multiple Employers** `CrestApps.OrchardCore.Payroll.MultipleEmployers` **off** until the last video.
  - Leave **Garnishments** off for this video if the A4 videos allow it: with it on, the pay code list has one more
    code (`GARN`) and **Pays for** one more option (Garnishment). Leave the Workforce features off: with the time
    clock on, a pay code has one more card (shift differential hours), which belongs to the Workforce videos.
- Recipes (Tools, Recipes): run **United States Income Tax: federal rules for 2026** (the taxes listed on the
  **Taxes** card do not need it, but the batch does). If Commerce, Taxation, Tax Forms is empty, run **United States
  Payroll: federal tax forms**.
- Turning Pay Setup on adds the pay codes REG, OT, DT, PTO, PP, HOL, WKND and UNPAID
  (`Core/Services/PayCodeSeeder.cs`); turning Payroll on adds SAL, BONUS, COMM, TIPS, CTIPS, TIPMU, REIMB and LOAN
  (`Core/Services/PayrollPayCodeSeeder.cs`).

## Seed data

Before `03-schedule`: **no pay schedule** (the empty list reads "Nothing here! No pay schedule has been added yet. A
schedule says how often people are paid and when."), the fourteen seeded pay codes, nothing else.

Made on camera, and **left for the next videos** of the batch:

| What | Values |
| --- | --- |
| Pay schedule | Name `Every two weeks`; Periods `Every two weeks`; A period starts on `2026-01-05` (a Monday); Overtime week starts on `Monday`; Paid `A number of days after the period ends`; Days after the period ends `5`; On a day off `Pay the business day before`; Approve by `2`; A year with an extra pay date `Pay the usual salary each time (the year pays one pay more)`; In use ticked. Periods run Monday to Sunday and are paid the Friday after. |
| Pay code | Code `401K`; Name `401(k) retirement plan`; Class `Deduction`; Pays for `Plan contribution`; Multiplier `1`; Calculated as `A percent of earnings`; Percent of `REG · Regular` and `SAL · Salary`; Income tax `Not taxed`; Per year: From `2026-01-01`, Amount `24500`; Priority `20`; Tax form fields `Forms W-2 and W-3 (wage and tax statements): 12 Code D: Elective deferrals to a section 401(k) plan`. |

`08-inuse` turns the code `PP` (Predictability pay) off on camera: tick **In use** on it again after the take, so the
later videos see every seeded code.

## Clips

### 03-schedule: Add a pay schedule

Source: `Payroll/Views/PaySchedules/Index.cshtml`, `Create.cshtml`, `Payroll/Views/PayScheduleFields.Edit.cshtml` (card
**Schedule**), `Payroll/Drivers/PayScheduleDisplayDriver.cs`, `Payroll/Navigation/PayrollAdminMenu.cs`
(`PaySetupAdminMenu`). Routes: `/Admin/payroll/setup/pay-schedules`, `/Admin/payroll/setup/pay-schedules/create`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `sch-1` | Menu Payroll, Management, Pay Schedules (page **Pay Schedules**) | Click **Add Pay Schedule** (page **New Pay Schedule**). Card **Schedule**: type Name `Every two weeks`; open **Periods** and hold the list open (Every week, Every two weeks, Every four weeks, Twice a month, Every month, Every quarter, Every year); choose `Every two weeks`. | The Schedule card with the name and the period chosen. |
| `sch-2` | Same | Set **A period starts on** to `2026-01-05`; highlight the hint "For weekly, every two weeks and every four weeks: a day any period starts on. Its month starts quarterly and yearly periods." | The date and its hint. |
| `sch-3` | Same | Highlight **Second period starts on day** and its hint ("Twice a month: the first period runs from the 1st to the day before, the second to the end of the month."); leave it. Open **Overtime week starts on** (the seven week days), choose `Monday`. | Overtime week starts on: Monday. |

### 04-paydate: The pay date

Source: `Payroll/Views/PayScheduleDates.Edit.cshtml` (card **Pay Date**), `Payroll/Views/PaySchedules/Edit.cshtml`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `pd-1` | New Pay Schedule, card **Pay Date** | Open **Paid** (A number of days after the period ends / On fixed days of the month); keep the first. Type **Days after the period ends** `5`. | Paid and the 5. |
| `pd-2` | Same | Open **Paid** again and point at `On fixed days of the month` and the hint "Fixed days apply to monthly and twice-a-month schedules."; highlight **Fixed pay days** (two number boxes, read by screen readers as First period and Second period) and the hint "The day of the month each period is paid; 0 is the last day of the month."; leave Paid on the first option. | The Fixed pay days row. |
| `pd-3` | Same | Open **On a day off** (Pay the business day before / Pay the business day after / Keep the day); keep `Pay the business day before`. | The list open or just closed. |
| `pd-4` | Same | Type **Approve by** `2`; highlight the hint "Days before the pay date a pay run must be approved." | The field and its hint. |
| `pd-5` | Same | Open **A year with an extra pay date** (Pay the usual salary each time (the year pays one pay more) / Divide the year's salary by that year's pay dates); highlight the hint "Some years have 27 pay dates every two weeks, or 53 every week. Hourly pay is not affected."; keep the first. | The list and its hint. |
| `pd-6` | Same, then the list, then the editor | Highlight **In use** (ticked). Click **Save**: the list shows the row `Every two weeks` with the badge `Every two weeks`, and the message "The pay schedule has been added." Click **Edit** on the row (page **Edit Every two weeks**), scroll to the foot of the Pay Date card: **Next periods** lists four lines such as "11/30/2026 to 12/13/2026, paid 12/18/2026". | The four lines of Next periods. |

### 05-codes: Pay codes

Source: `Payroll/Views/PayCodes/Index.cshtml`, `Create.cshtml`, `Payroll/Views/PayCodeFields.Edit.cshtml` (card **Pay
Code**), `Payroll/Views/Items/PayCode.Fields.SummaryAdmin.cshtml`, `PayCode.Tags.SummaryAdmin.cshtml`,
`Payroll/Drivers/PayCodeDisplayDriver.cs`. Routes: `/Admin/payroll/setup/pay-codes`, `.../create`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `code-1` | Menu Payroll, Management, Pay Codes (page **Pay Codes**) | Move down the list: each row has the code as a link, the name in gray, then badges for the class (Earning, Deduction, ...), what it pays for (Regular hours, Overtime, ...) and, for an earning, the multiplier (`× 1.5`). Click **Add Pay Code** (page **New Pay Code**). | The empty Pay Code card. |
| `code-2` | New Pay Code, card **Pay Code** | Type Code `401K` (hint "Short and unique, such as REG or NIGHT."), Name `401(k) retirement plan`. Open **Class** and hold: Earning, Deduction, Employer contribution, Imputed income (taxed, not paid), Reimbursement (paid, not taxed), Memo (shown only). Choose `Deduction`. | Class: Deduction. |
| `code-3` | Same | Open **Pays for** and scroll it slowly: Regular hours, Overtime, Double time, Holiday hours, Weekend hours, Paid time off, Predictability pay, Call back, A shift differential (a premium for hours in a window), Unpaid time, Salary, Bonus, Commission, Tips, Reimbursement, Loan or advance repayment, Plan contribution. Choose `Plan contribution`. | Pays for: Plan contribution. |
| `code-4` | Same | Highlight **Multiplier** (value `1`, placeholder 1.5) with its hint, then **Premium an hour** (placeholder 2.50) with its hint "Paid on top of the hours, such as for a shift differential. Leave empty to pay the rate times the multiplier." Leave both. | Both fields. |
| `code-5` | Same | Highlight **Export code** (hint "The code an outside payroll system knows it by. Empty for the code.") and the checkbox **In use** (ticked). Do not save yet. | The foot of the Pay Code card. |

### 06-calculation: Calculation and taxes

Source: `Payroll/Views/PayrollPayCode.Edit.cshtml` (card **Calculation**), `Payroll/Views/PayrollPayCodeTaxes.Edit.cshtml`
(card **Taxes**), `Payroll/Drivers/PayrollPayCodeDisplayDriver.cs` (the four cards show only to a user with **Manage
payroll settings and employers**; `admin` has it).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `calc-1` | New Pay Code, card **Calculation** | Open **Calculated as** and hold: Hours times the rate, An amount (from a pay item or an input), A percent of earnings, A percent of disposable earnings (deductions). Choose `A percent of earnings`. | Calculated as: A percent of earnings. |
| `calc-2` | Same | In **Percent of** (a list of the earning codes, `REG · Regular`, `SAL · Salary`, ...) select `REG · Regular` and `SAL · Salary` (Ctrl+click). Highlight the hint "For a percent of earnings: the earnings it is taken of. None chosen for every earning." | Two codes selected. |
| `calc-3` | Card **Taxes** | Highlight the text above the table (it ends "the class decides (Not taxed)" or "(Taxed)", see Verify on screen) and the table **Tax / Treatment** with the rows Income tax, Social insurance (pensionable earnings), Unemployment insurance (insurable earnings), Backup withholding (contractors). Open the list of **Income tax** (Default (...), Taxed, Not taxed) and choose `Not taxed`. | Income tax: Not taxed, the other rows on Default. |
| `calc-4` | Same card, below the table | Highlight in turn **Supplemental pay**, **Counts in the regular rate** and **Counts as hours worked**, each with its hint. Leave them as they are. | The three checkboxes. |
| `calc-5` | Same | Highlight **Recalculated by retro pay** and its hint. | The checkbox. |

### 07-limits: Limits and rules

Source: `Payroll/Views/PayrollPayCodeLimits.Edit.cshtml` (card **Limits**), `Payroll/Views/PayrollPayCodeRules.Edit.cshtml`
(card **Rules**).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `lim-1` | New Pay Code, card **Limits** | Highlight **Per pay period**, then **Per year** (table **From / Amount** with one empty row): type From `2026-01-01`, Amount `24500`; highlight the hint "The most taken or paid in a calendar year, from a day on: add a row when the limit changes for a new year. Leave a row empty to remove it." Highlight **Ever**. | The yearly row filled in. |
| `lim-2` | Card **Rules** | Type **Priority** `20`; highlight the hint "Deductions are taken smallest number first; when net pay is too small, the largest numbers are cut first." | Priority 20. |
| `lim-3` | Same | Open **When pay is too small** (Drop what could not be taken / Owe it and take it on the next pay), keep the first. Open **Part of a period** (Pay or take the whole amount / By working days employed / By calendar days employed), keep the first. | Both lists shown. |
| `lim-4` | Same | In **Tax form fields** scroll to and select `Forms W-2 and W-3 (wage and tax statements): 12 Code D: Elective deferrals to a section 401(k) plan`. Click **Save**: the list shows `401K` with the badges Deduction and Plan contribution, and "The pay code has been added." | The list with the 401K row. |

### 08-inuse: Turn off instead of delete

Source: `Payroll/Views/Items/PayCode.ActionsMenu.SummaryAdmin.cshtml`, `PayCode.Tags.SummaryAdmin.cshtml`,
`Payroll/Controllers/PayCodesController.cs`, `Core/Services/PayrollPayCodeSeeder.cs` (`PayCodeBaseUsage`).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `use-1` | Pay Codes list | On the row `SAL` open **Actions**, click **Delete**. The dialog **Delete** reads "Delete it? One that is in use can't be deleted: turn it off instead."; confirm. The page shows the error "It is in use and can't be removed: the percent of pay code 401K. Turn it off instead." | The error message with the SAL row still there. |
| `use-2` | Pay Codes list, then the editor | Click **Edit** on `PP` (page **Edit Predictability pay**), clear **In use**, click **Save**. The row `PP` has the badge **Off** (ban icon). | The PP row with the badge Off. |

## Verify on screen

- `how-1`: with only Pay Setup on, the Management group holds Pay Schedules and Pay Codes; with Payroll on it also
  holds Company.
- `sch-1`: a new schedule's default values (Periods, Overtime week starts on, Days after the period ends) were not
  read from the code; type every value of the Seed data table.
- `pd-3`: the narration says "falls on a weekend". The code moves a pay date only off a Saturday or a Sunday
  (`PaySchedule.PayDateFor`, default `isBusinessDay`); see Possible bugs.
- `pd-6`: the dates of **Next periods** follow the recording day and the site's date format; four lines are shown,
  only on a saved schedule.
- `code-1`: the list opens in the List layout (code, name, badges in one line); the Grid layout has the columns Name,
  Details, Actions. Record whichever the site shows first.
- `code-3`: the option **Garnishment** is in the list only with the Garnishments feature on.
- `calc-2`: **Percent of** is a plain multiple-selection list (five rows high); selecting two entries takes Ctrl+click.
- `calc-3`: the text above the Taxes table ends with the default of the code's class. On a new code the class is
  still Earning when the page is drawn, so it reads "(Taxed)" and each list starts on "Default (Taxed)" even after
  Deduction is chosen (the page does not redraw). After the save, a deduction reads "(Not taxed)" per the docs
  ("deductions are taken after taxes"); check what the saved 401K page shows. The narration does not say which.
- `calc-4`: which of the three checkboxes are ticked on a new code (the defaults follow the class and kind,
  `PayrollPayCodeSettingsExtensions.DefaultsFor`).
- `lim-4`: the list **Tax form fields** shows only when at least one enabled payroll tax form has a field that
  accepts reported amounts; the entry text is the form's name, a colon and the field's label.
- `use-1`: the error names the use as "the percent of pay code 401K"; the narration only says the page names what
  uses it.

## Docs fixes

- `user-manual/finance/pay-setup.md`, "Add a pay schedule": the button is **Add Pay Schedule**, the card **Pay Date**
  (the page writes "Add pay schedule", "Pay date"). The steps leave out two fields of the card: **A year with an
  extra pay date** (two options) and **In use**. Step 5 says "when that day is a weekend", which matches the code;
  the field is labeled **On a day off**.
- Same page, "How payroll calculates and taxes a code": "see a **Payroll** card on each pay code" is four cards:
  **Calculation**, **Taxes**, **Limits** and **Rules** (`PayrollPayCodeDisplayDriver.Card`). The list leaves out
  **Tax form fields** (Rules card). "people who manage payroll settings for every employer": the check is the
  permission **Manage payroll settings and employers**.
- Same page, "How payroll calculates...": Payroll also adds **Cash tips reported** (CTIPS) and **Tip credit make-up**
  (TIPMU); the page lists "salary, bonus, commission, tips, an expense reimbursement and a loan repayment" and says
  "unless a code with the same name is already there": the seeder skips by **code**, not by name
  (`PayrollPayCodeSeeder.SeedAsync`).
- Same page, "Pay codes" table: **Pays for** also offers **Garnishment** with the Garnishments feature on; the row
  **Shift differential hours** shows only with the Workforce time clock on (say so); the table has no row for
  **Name** and **In use**.
- `modules/payroll.md`: check that "Pay code rules" names the four cards as the screen does.

## Possible bugs

- `Payroll/Views/Items/PayCode.Tags.SummaryAdmin.cshtml`: the "pays for" badge has no label for the kind
  `MinimumWageMakeup`, so the seeded code **TIPMU** (Tip credit make-up) shows the raw text `MinimumWageMakeup` in
  the list (seen on the check site). The kind is not in the **Pays for** list of the editor either
  (`PayCodeDisplayDriver.KindOptions`), where it appears as a raw extra option on that code only.
- `Abstractions/.../Models/PaySchedule.cs` (`PayDateFor`): **On a day off** only moves a pay date off Saturday and
  Sunday. No caller passes a holiday calendar, so a pay date on a public holiday is kept: on the check site the
  sample schedule lists "12/6/2026 to 12/19/2026, paid 12/25/2026" under Next periods. Either the label should say
  "On a weekend", or holidays should count.
- `Payroll/Views/PayrollPayCodeTaxes.Edit.cshtml`: the default treatment in the text and in each list ("Default
  (Taxed)") is worked out from the class when the page is drawn; changing **Class** on the same page does not update
  it, so a new deduction is edited under "the class decides (Taxed)". Verify on the live page.
- `Payroll/Views/PayScheduleDates.Edit.cshtml`: the two boxes of **Fixed pay days** have no visible labels (only
  `aria-label` First period / Second period), and the fields that do not apply to the chosen **Periods** or **Paid**
  rule (Second period starts on day, Fixed pay days, Days after the period ends) stay shown and editable.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/pay-setup.md`: the whole video under the introduction (before "Add a
  pay schedule"). Chapters `schedule` (03) and `pay-date` (04) on "Add a pay schedule"; `pay-codes` (05) on "Pay
  codes"; `calculation` (06) and `limits` (07) on "How payroll calculates and taxes a code".
- `src/CrestApps.Docs/docs/modules/payroll.md`: the whole video on "Pay schedules"; chapter `calculation` (06) on
  "Pay code rules".

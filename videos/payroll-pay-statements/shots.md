# Shot list: Payroll, Pay Statements

Source paths are relative to the CrestApps.OrchardCore repository root. `Payroll/` is
`src/Modules/CrestApps.OrchardCore.Payroll/`, `Payroll.Core/` is `src/Core/CrestApps.OrchardCore.Payroll.Core/`.

Fourth video of batch `2-03-payroll-runs`, recorded on the site `payroll-process-and-pay` left.

## Site

- The site of `payroll-pay-runs/shots.md`: setup recipe **Blank**, site name **Contoso**, the **Payroll sample** run,
  user `admin` / `Password1!`. No other feature.
- Confirm the password off camera before each clip.
- The PDF of `04-stub`: if the recorder cannot show a PDF in the browser, download it off camera and show its pages as
  images in the clip; the narration stays.

## Seed data

Expects from `payroll-process-and-pay`: **run 1**, the regular run of the current period, **Paid**: Riley Chen's
statement (salary, bonus 500, 401(k) with employer match, child support), Jordan Smith's (REG 80 hours and OT 4 hours
at 24.00), Sam Rivera's; Avery Lee's statement voided with its reversal.

Before `05-take-home`, off camera, in this order:

| What | Where | Values |
| --- | --- | --- |
| Sam Rivera's raise | Staff, All Staff, **Sam Rivera**, section **Pay** (confirm the password), card **Pay**, add a salary | Yearly salary `43680` from the **first day of run 1's period** (the earlier salary 41,600 stays from 1 Jan 2026). Retro difference: (43,680 − 41,600) / 26 = 80.00 for run 1. |
| **Run 2**, the next period's regular run | Payroll, Pay Runs, **Add Pay Run** | Name empty; Pay schedule *Every two weeks*; **All staff on the pay schedule**; Type **Regular (salaries, hours, pay items and inputs)**; Bonuses withheld **With regular wages**; **Period**: the day after run 1's period ends, to 13 days later; **Pay date**: that period's Friday pay date if it falls in 2026, otherwise **31 Dec 2026** (the sample's federal rules end on 31 December 2026). **Add**, then **Calculate** once (status Calculated). |

Made on camera:

| Clip | Input on run 2 |
| --- | --- |
| `05-take-home` | Riley Chen, `BONUS · Bonus`, Amount `500`, **The amount is what the person takes home** ticked |
| `06-earned` | Jordan Smith, `COMM · Commission`, Amount `400`, **Earned from** = run 1's first day, **Earned to** = run 1's last day |

What this video leaves: run 2 **Calculated** (not submitted) with the two inputs, holding Riley's take-home bonus,
Jordan's commission and Sam's retro pay. Later videos of the batch do not use run 2; leave it, or cancel it after the
take if a later list must show only run 1. After this video, tick Settings, Payroll, **The person who prepared a pay
run may approve it** and **Save** (the next videos approve their own runs as `admin`).

## Clips

### 03-read: Read a statement

Source: `Payroll/Views/PayRuns/Statement.cshtml` (header "Paid {date}" with the status badge, "Statement {n}", "Period
{from} to {to}.", the warnings box), `Payroll/Views/Shared/PayStatementLines.cshtml` (card **Lines**: columns Line,
Type, Hours, Rate (only when a line has hours), Taxable wages, Amount; footer **Gross**, **Net pay**; types Earning,
Deduction, Tax, Tax · employer, Employer contribution, Imputed income, Reimbursement, Memo; badge "{amount} cut"; card
"Balances on {date}"). Route `/Admin/payroll/pay-runs/statements/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `read-1` | Payroll, Pay Runs, **Open** on run 1; Register, **Open** on Riley Chen | Highlight "Paid {date}", the badge **Paid**, "Statement {n}" and the period line. | The first card. |
| `read-2` | Card **Lines** | Highlight `SAL` Salary and `BONUS` Bonus, then the **Type** column. | The earnings. |
| `read-3` | Same | Highlight the **Taxable wages** column on the federal income tax line, then a line typed **Tax · employer** (employer Social Security or Texas unemployment). | An employer tax line. |
| `read-4` | Same | Highlight `401K` (Deduction), *401(k) retirement plan: employer match* (Employer contribution) and `CSUP` Child support (Deduction). | Those three lines. |
| `read-5` | Same | Highlight **Gross** and **Net pay** in the footer. | The totals. |

### 04-stub: The pay stub

Source: `Payroll/Views/PayRuns/Statement.cshtml` (button **Download the Stub**), `Payroll/Services/PayStubService.cs`
(texts: Pay statement, Current, Year to date, Gross pay, Net pay, Paid by, Deposit, Check, Paid by your employer,
DRAFT, VOID). Route `/Admin/payroll/pay-runs/statements/{id}/pdf`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `stub-1` | Riley's statement | Click **Download the Stub**; show the PDF: highlight the **Current** and **Year to date** columns. | The PDF's lines. |
| `stub-2` | The PDF | Highlight the section **Paid by your employer**, then **Paid by** with the deposit. | The bottom of the stub. |
| `stub-3` | Run 2's Register, **Open** on any person, **Download the Stub** | The draft stub with **DRAFT** and no year-to-date column. | The DRAFT stub. |

### 05-take-home: A take-home bonus

Source: `Payroll/Views/PayRuns/Details.cshtml` (card **Inputs of this run**; the line **A take-home amount, or an amount
earned in earlier weeks**; checkbox **The amount is what the person takes home**, hint "The gross is worked out so the
taxes on it are paid too (a gross-up). One a person a run."), `Payroll.Core/Services/PayRunServices.cs` (warning "Only
one amount a pay can be grossed up: {amount} was left out."), `Payroll.Core/Calculation/PayCalculator.cs`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `net-1` | Payroll, Pay Runs, **Open** on run 2 | Highlight the period line and the badge **Calculated**. | The first card. |
| `net-2` | Card **Inputs of this run** | Person `Riley Chen`, Pay code `BONUS · Bonus`, Amount `500`; click the line to open it; tick **The amount is what the person takes home** (highlight the hint). **Add**. | Message "The input has been added." |
| `net-3` | Same, then Register, **Open** on Riley Chen | (Adding the input recalculates Riley; click **Calculate** if the button is there.) Highlight the `BONUS` line's amount (over 500). | The bonus line. |

### 06-earned: Earned in earlier weeks

Source: as `05-take-home` (fields **Earned from**, **Earned to**, hint "For a bonus or commission earned in weeks already
paid: the overtime of those weeks is paid again on the regular rate it raises."; error "Give both days of the weeks the
amount was earned in, before the run's period, or neither."), `Payroll.Core/Calculation/PayAdjustmentSteps.cs`
(`EarnedRegularRatePayCalculationStep`, line "{overtime code}: premium on the regular rate raised by {code} earned {from}
to {to}").

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `ern-1` | Run 2's page | Hold on **Inputs of this run** (Riley's take-home row). | The inputs. |
| `ern-2` | Same | Person `Jordan Smith`, Pay code `COMM · Commission`, Amount `400`; open the line; **Earned from** run 1's first day, **Earned to** run 1's last day. **Add**. | The new row. |
| `ern-3` | Register, **Open** on Jordan Smith | Highlight `COMM` Commission 400 and the line *Overtime: premium on the regular rate raised by Commission earned {from} to {to}*. | The two lines. |

### 07-retro: Retro pay

Source: `Payroll.Core/Calculation/PayAdjustmentSteps.cs` (`RetroPayCalculationStep`, line "{code}: retro pay for {from}
to {to}"), `Payroll/Views/PayProfileFields.Edit.cshtml` (**Retro pay from**), the staff Pay card of Staff Compensation.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `ret-1` | Staff, All Staff, Sam Rivera, section **Pay** | Highlight the two salaries on the **Pay** card (41,600 from 1 Jan 2026, 43,680 from run 1's first day). | The Pay card. |
| `ret-2` | Run 2, Register, **Open** on Sam Rivera | Highlight *Salary: retro pay for {run 1's period}* (80.00) under the salary line. | The retro line. |
| `ret-3` | Sam's pay profile (card **Payroll**, **Open**), card **Pay Profile** | Highlight **Retro pay from** (empty). | The field. |

## Verify on screen

- `read-3`: the Texas unemployment line and the employer Social Security and Medicare lines read **Tax · employer**.
- `read-4`: the match line text "401(k) retirement plan: employer match"; the child support line's code is `CSUP`.
- `read-5`: the narration mentions the cut badge and warnings, which Riley's statement does not have; the frame
  stays on the totals.
- `stub-2`: the stub's section and line texts are drawn in the PDF (`PayStubDocument`); check the order on the page.
- `net-3`: adding an input to a calculated run recalculates that person on its own (`RecalculateAsync`); the bonus
  amount depends on Riley's tax rates, the narration speaks no figure but 500.
- `ern-3`: the premium line appears only because Jordan's run 1 statement had overtime in those days; if the inputs
  of run 1 have no dates and the line does not appear, read the warning on the statement and report it under "Possible
  bugs" in `DONE.md`.
- `ret-2`: the retro line uses the code `SAL` with the description "Salary: retro pay for …"; the amount is 80.00.
- The sample's schedule pays on a Friday six days after the period ends; check run 2's pay date stays in 2026.

## Docs fixes

- `user-manual/finance/payroll-pay-runs.md`, "Take-home amounts, earlier weeks and retro pay": the page says "check
  **The amount is what the person takes home**": correct; it does not say that the line to open is **A take-home
  amount, or an amount earned in earlier weeks**, nor that **Earned to** must be before the run's period.
- Same page, "Process and pay": "**Download the stub**" is **Download the Stub**; the page does not say that a final
  stub has a **Year to date** column and a draft none.
- Same page, retro pay: the page does not mention **Retro pay from** on the pay profile, which limits how far back
  retro pay reaches.

## Possible bugs

- `Payroll/Views/Shared/PayStatementLines.cshtml`: the statement page shows no year-to-date amounts, only the PDF stub
  does; a payroll user answering a question about the year must download the PDF.
- `Payroll.Core/Calculation/PayAdjustmentSteps.cs` (`RetroPayCalculationStep`): hourly lines are recalculated only
  when they carry dated hours (`RatedHours`); hours typed as run inputs without a date may never get retro pay. Check
  on the live site with an hourly person (this video uses a salary for that reason).
- `Payroll/Views/PayRuns/Details.cshtml`: the take-home checkbox and the earned dates sit in a collapsed line under the
  form; after a failed add (an error message) the line is collapsed again and the values are lost.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/payroll-pay-runs.md`: the whole video on "Take-home amounts, earlier
  weeks and retro pay"; chapter `read` (03) on "Calculate and review" (after "Open a statement to see its lines");
  `stub` (04) on the paragraph about **Download the Stub** in "Process and pay"; `take-home` (05), `earned` (06) and
  `retro` (07) on the three bullets of "Take-home amounts, earlier weeks and retro pay".
- `src/CrestApps.Docs/docs/modules/payroll.md`: the whole video on "Retro pay, tips, earlier weeks, gross-up and an
  extra pay date".

# Shot list: Payroll, Process and Pay

Source paths are relative to the CrestApps.OrchardCore repository root. `Payroll/` is
`src/Modules/CrestApps.OrchardCore.Payroll/`, `Payroll.Core/` is `src/Core/CrestApps.OrchardCore.Payroll.Core/`,
`Banking/` is `src/Modules/CrestApps.OrchardCore.Banking/`.

Third video of batch `2-03-payroll-runs`, recorded on the site `payroll-calculate-review-and-approve` left.

## Site

- The site of `payroll-pay-runs/shots.md`: setup recipe **Blank**, site name **Contoso**, the **Payroll sample** run,
  user `admin` / `Password1!`. The sample turned on **Bank Accounts**, **Checks**, **Disbursements** and **Direct
  Deposit** (without Direct Deposit a deposit row is refused with "Turn on Direct Deposit to pay to a bank account.";
  without Checks a check row with "Turn on Paychecks to pay by check.").
- The company Contoso pays from *Contoso operating account* (Payroll, Management, Company, card **Funding Account**,
  set by the sample) and has the check layout *Contoso paychecks*.
- All clips are recorded as `admin` (it holds Process pay runs and Void pay statements).
- Confirm the password off camera before each clip. The void and reissue forms also ask for it if it has run out.
- No outside service: making a deposit or a check only adds records in Banking; no bank is contacted.

## Seed data

Expects from `payroll-calculate-review-and-approve`: the regular run **Approved**, four draft statements (Avery Lee,
Jordan Smith, Riley Chen and Sam Rivera; the sample pays Avery, Jordan and Riley by deposit to verified accounts, Sam by
check); *Quarterly bonus* cancelled. Nothing else is added.

What this video leaves for the rest of the batch:

| Record | State |
| --- | --- |
| The regular run of the current period | **Paid**; statements of Jordan Smith, Riley Chen and Sam Rivera **Paid** and numbered |
| Avery Lee's statement | **Voided**, with a **Reversal** statement linked to it (Avery's net pay is owed again; nobody pays it in this batch) |
| Banking, Disbursements | Pending deposits for Jordan Smith and Riley Chen (Avery's is stopped), plus the child support remittance of Riley's order if Garnishments pays the payee by check (it is in the check register) |
| Banking, Checks | Sam Rivera's first check **Voided**, his reissued check **Issued** |

This is the "processed (paid) regular pay run of the sample's people for the current period" the later videos of the
batch rely on.

## Clips

### 03-process: Process the run

Source: `Payroll/Views/PayRuns/Details.cshtml` (button **Process and Pay**, dialog title **Process and Pay**, text
"Process the pay run? Its statements become final and net pay is paid: deposits go to the bank file and checks to the
check register."; on a partly paid run the button reads **Pay What Is Left**), `Payroll/Controllers/PayRunsController.cs`
(`Process`, "{run} has been processed."), `Payroll.Core/Services/PayRunProcessing.cs` (`ProcessAsync`).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `pro-1` | Payroll, Pay Runs, **Open** on the regular run (Approved) | Highlight the green badge **Approved**; point at **Process and Pay** in the bottom bar and click it. | The dialog. |
| `pro-2` | The dialog | Highlight its text; click **Process and Pay**. | The message after processing. |
| `pro-3` | The run's page | Badge **Paid** (green). Scroll to the Register. | The register. |
| `pro-4` | Same | Hold on the register (no pay item has a goal on this site; nobody has a user). | The register. |
| `pro-5` | Same | Hold on the status badge **Paid** (the run has no failed payment, so **Pay What Is Left** is not on screen). | The badge. |

### 04-send: Send the pay

Source: `Payroll/Views/PayRuns/Details.cshtml` (card **Next: send the pay**, text "Deposits wait to be batched into a
bank file, and checks wait in the check register to be printed.", buttons **Batch the Deposits**, **Print the
Checks**), `Banking/Views/Disbursements/Index.cshtml` (page **Disbursements**), `Banking/Views/Checks/Index.cshtml`
(page **Checks**). Routes `DisbursementsIndex?Status=Pending`, `ChecksIndex?Status=Issued`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `snd-1` | The run's page | Highlight the card **Next: send the pay**. | The card. |
| `snd-2` | Click **Batch the Deposits** | Page **Disbursements** (filtered on pending): highlight the rows of Avery Lee, Jordan Smith and Riley Chen with their amounts. Do not batch. | The pending deposits. |
| `snd-3` | Back; click **Print the Checks** | Page **Checks** (issued): highlight Sam Rivera's check and its amount. Do not print. | Sam's check. |
| `snd-4` | Same | Hold; then back to the run's page. | The run's page. |

### 05-paid: How a statement was paid

Source: `Payroll/Views/PayRuns/Statement.cshtml` (status **Paid**, "Statement {n}", card **Net pay is paid** with
**By check** / **By deposit**, the reference and the amount). Route `/Admin/payroll/pay-runs/statements/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `pd-1` | Register, **Open** on Sam Rivera | Highlight the badge **Paid**, "Statement {n}" and the period line. | The first card. |
| `pd-2` | Same, card **Net pay is paid** | Highlight **By check**, the check number and the amount. | The payment row. |

### 06-reissue: Reissue a payment

Source: `Payroll/Views/PayRuns/Statement.cshtml` (under each payment: the field with placeholder "Why it is paid again,
such as a lost check", for a deposit the checkbox **Pay it by check**, button **Reissue**),
`Payroll/Controllers/PayRunsController.cs` (`ReissuePayment`, "The payment has been reissued."),
`Payroll.Core/Services/PayRunProcessing.cs` (`ReissuePaymentAsync`).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `rei-1` | Sam Rivera's statement, card **Net pay is paid** | Type `Check lost in the mail` in the reason field. | The reason typed. |
| `rei-2` | Same | Click **Reissue**. Message "The payment has been reissued."; the payment row shows the new check number. | The new check number. |
| `rei-3` | Breadcrumb to the run, **Open** on Jordan Smith | Card **Net pay is paid**: **By deposit**; highlight the unticked **Pay it by check** next to **Reissue**. Do not reissue. | The checkbox. |

### 07-void: Void a statement

Source: `Payroll/Views/PayRuns/Statement.cshtml` (card **Void this statement**, its text, the field "Why it is voided",
button **Void**, dialog **Void the Statement** "Void this pay statement? This can't be undone." with **Void**; then the
status **Voided** and the link "Voided by statement {n}"; on the reversal, status **Reversal** and "Reverses statement
{n}"), `Payroll/Controllers/PayRunsController.cs` (`VoidStatement`, "Statement {n} has been voided."),
`Payroll.Core/Services/PayRunProcessing.cs` (`VoidStatementAsync`).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `void-1` | The run, Register, **Open** on Avery Lee | Scroll to the card **Void this statement**; highlight its text. | The card. |
| `void-2` | Same | Type `Paid at the wrong salary`, click **Void**; in the dialog click **Void**. Message "Statement {n} has been voided." | The voided statement. |
| `void-3` | Same | Highlight the badge **Voided** and the link **Voided by statement {m}**; click it. The reversal: badge **Reversal**, "Reverses statement {n}", lines with negative amounts. | The reversal's lines. |
| `void-4` | Banking, Disbursements | Avery Lee's deposit shows as stopped (cancelled) in the list (clear the Pending filter if needed). | Avery's stopped deposit. |

## Verify on screen

- `pro-3`: the run is **Paid** only if every payment was made: the three deposits need the sample's verified bank
  accounts and the check needs Checks on. If the badge reads **Partly paid**, read the statement's red problem text and
  fix it before the take; `pro-5`'s narration describes Partly paid either way.
- `pro-4`: statement numbers come from the number series `PayrollConstants.PayStatementNumberSeries`; the narration
  says no number.
- `snd-2`: the Disbursements page shows the payee name and amount per row; the page title is **Disbursements** and the
  menu item is under Banking (Banking, Disbursements). Whether Riley's child support remittance is listed here too
  (it is paid to the payee by check in the sample, so it should be in the check register instead).
- `snd-3`: the Checks page may list Riley's child support check next to Sam's; the narration names only Sam's.
- `rei-2`: the old check shows as voided under Banking, Checks; the narration says so, check it.
- `void-4`: the status name of a stopped deposit in Disbursements (cancelled or voided). If the page offers no way to
  see it, end `void-4` on the reversal's page instead; the narration does not depend on the list.
- `void-3`: "the pay drops out of the year's totals": the reversal's amounts are the opposite of the original.

## Docs fixes

- `user-manual/finance/payroll-pay-runs.md`, "Process and pay": "chooses **Process and pay**": the button and the
  dialog are **Process and Pay**; the page writes **Batch the deposits** and **Print the checks**, the buttons are
  **Batch the Deposits** and **Print the Checks**; "**Pay what is left**" is **Pay What Is Left**.
- Same section: "choose it on the employer under **Funding account**": the card is **Funding Account**.
- Same page, "Void or reissue": the void form's button is **Void** in a card **Void this statement**; a deposit's
  reissue form has the checkbox **Pay it by check**, which the page does not mention.
- Same page, "Process and pay": "**Download the stub**" is **Download the Stub**.

## Possible bugs

- `Payroll.Core/Services/PayRunProcessing.cs` (`PayAndSaveAsync`): the problem text for a check row when Checks is off
  says "Turn on Paychecks to pay by check.", but the feature under Tools, Features is named **Checks** (Paychecks is
  only the name of Payroll's internal startup).
- `Payroll/Views/PayRuns/Statement.cshtml`: the void button's confirmation dialog is attached to a submit button
  (`data-url-af="RemoveUrl"` on a `<button>`); check that the dialog shows and that the reason typed is posted.
- `Payroll/Views/PayRuns/Statement.cshtml`: a statement's page has no link back to the pay profile or the person, only
  the run in the breadcrumb.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/payroll-pay-runs.md`: the whole video at the top of "Process and pay";
  chapters `process` (03) and `send` (04) on "Process and pay"; `reissue` (06) and `void` (07) on "Void or reissue".
- `src/CrestApps.Docs/docs/modules/payroll.md`: chapter `process` (03) on "Pay runs".

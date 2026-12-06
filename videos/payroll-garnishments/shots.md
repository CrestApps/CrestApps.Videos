# Shot list: Payroll, Garnishments

Source paths are relative to the CrestApps.OrchardCore repository root. `Payroll/` is
`src/Modules/CrestApps.OrchardCore.Payroll/`, `Payroll.Core/` is `src/Core/CrestApps.OrchardCore.Payroll.Core/`.

## Site

- The site of batch `2-03-payroll-runs`, recorded right after `payroll-us-state-and-local-taxes`: setup recipe
  **Blank**, site name **Contoso**, user `admin`, the **Payroll sample** recipe run (in `payroll-pay-runs`), plus
  **Teams**. The sample turns on **Garnishments** `CrestApps.OrchardCore.Payroll.Garnishments`, **Checks**
  `CrestApps.OrchardCore.Banking.Checks` and **Disbursements** `CrestApps.OrchardCore.Banking.Disbursements`, adds the
  check layout *Contoso paychecks*, the deduction pay codes `401K` and `CSUP` (Child support), and Riley Chen's sample
  support order (case `FC-2026-000123`, 150 each pay from 1 Nov 2026, paid by check to *State disbursement unit*).
  Turning Garnishments on adds the pay code `GARN` *Garnishment* (`Payroll.Core/Services/Garnishments.cs`,
  `GarnishmentPayCodeSeeder`).
- Features this video needs on top (Tools, Features): **Workflows** `OrchardCore.Workflows` (chapter 08, the event
  list) and **Deployment** `OrchardCore.Deployment` (chapter 08, the deployment step). Neither changes the other screens.
- Settings, Payroll, card **Separation of Duties**: **The person who prepared a pay run may approve it** ticked (set in
  the previous video; one admin prepares and approves the off-camera run).
- Record while pay dates fall in 2026 (the sample's federal rules end on 31 December 2026), and after 1 December 2026
  so the order made on camera applies to the current period.
- Every garnishment page asks for the password (page **Confirm Your Password**, card **Confirm it's you**, field
  **Your password**, button **Confirm**): confirm it off camera before each clip; it holds for 10 minutes.

## Seed data

Expected from the earlier videos of the batch: at least one processed regular pay run of the sample's people with a pay
date in December 2026, so Riley Chen's sample order shows something under **Withheld so far** and has a row under
**Sent to the Payee** (if it has not, the off-camera run below gives it one). The video does not depend on the run's
name.

Before `03-order` (off camera), one more order, so the list has a row whose Actions menu still offers **Delete**:

| Field (Payroll, Garnishments, **Add Garnishment**) | Value |
| --- | --- |
| Person | `Sam Rivera (Contoso)` |
| Kind | Student loan |
| Case number | `ED-2026-778201` |
| Court or agency | `U.S. Department of Education` |
| Pay code | `GARN Garnishment` |
| Received | 2026-11-30 |
| From | 2027-01-01 (nothing is withheld in 2026) |
| Percent of disposable earnings | `10` |
| Payee | `Department of Education AWG`, Paid by **Outside payroll (only recorded)** |

Also before recording (off camera), for chapter 08: Workflows, **Create Workflow**, Name `Garnishment notices`,
**Save** (an empty workflow, left disabled), and Tools, Deployments, Plans, **Add Deployment Plan**, Name
`Contoso payroll`, **Create** (no steps).

Made on camera (`03-order` to `05-payee`) and left for the next videos:

| Field | Value |
| --- | --- |
| Person | `Jordan Smith (Contoso)` |
| Kind | Creditor |
| Case number | `CV-2026-004512` |
| Court or agency | `Travis County Justice Court` |
| Pay code | `GARN Garnishment` |
| Received | 2026-11-20 |
| From | 2026-12-01; To empty; Status Active |
| Amount each pay | `600` (more than a creditor may take from Jordan's pay, so the limit shows in `run-2`) |
| Total owed | `4800` |
| Limit, Pay left each week, Exempt each pay, Order of withholding | empty (the kind's values are filled in on save) |
| Payee | `Fabrikam Collections LLC`; Paid by **Check** |
| Payee's Mailing Address | United States, `400 Congress Avenue`, `Austin`, Texas, `78701` |
| Notes | `Writ received by mail.` |

After `pye-3`, before `06-withheld` (off camera): Payroll, Pay Runs, **Add Pay Run**: Name `Garnishment run`, Pay
schedule *Every two weeks*, **Only the staff members I choose**: Riley Chen and Jordan Smith, Type Regular, Period and
Pay date empty, **Add**. On the run's page, **Inputs of this run**: Jordan Smith, `REG` Regular, Hours `80`, **Add**.
Click **Calculate**. Do not submit yet.

After `run-2`, before `06-sent` (off camera): on the same run **Submit for Approval**, approve it, then **Process** (as
the videos on pay runs show). Processing issues a check to *Fabrikam Collections LLC* for Jordan's withholding and one
to *State disbursement unit* for Riley's.

Expected figures (80 hours at 24.00 = 1,920.00 gross): Jordan's disposable earnings are about 1,600, so a creditor
order may take about 400; the statement's warning reads "The garnishment CV-2026-004512 asked for 600.00 and was
limited to …". The narration speaks no amount.

What this video leaves: Jordan's order **Released** with one remittance, Riley's order **Suspended** (`rel-1`), Sam's
order Active with nothing withheld, and the processed run *Garnishment run* (its federal and Texas taxes show on the
Liabilities page of the next video).

## Clips

### 03-order: Add an order

Source: `Payroll/Views/Garnishments/Index.cshtml` (page **Garnishments**, button **Add Garnishment**),
`Payroll/Views/Garnishments/Create.cshtml` (page **New Garnishment**), `Payroll/Views/GarnishmentOrderFields.Edit.cshtml`
(card **Order**), `Payroll/Drivers/GarnishmentOrderDisplayDriver.cs`, `Payroll/Controllers/GarnishmentsController.cs`.
Routes `/Admin/payroll/garnishments`, `/Admin/payroll/garnishments/create`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `ord-1` | Menu Payroll, Garnishments (list with Riley Chen and Sam Rivera) | Click **Add Garnishment**. Card **Order**: **Person** `Jordan Smith (Contoso)`; open **Kind** (Child or spousal support, Federal tax levy, State or local tax levy, Bankruptcy, Student loan, Creditor, Other), choose **Creditor**. | Person and Kind chosen. |
| `ord-2` | Same card | **Case number** `CV-2026-004512` (highlight its hint), **Court or agency** `Travis County Justice Court`, open **Pay code** and choose `GARN Garnishment`. | The three fields. |
| `ord-3` | Same card | **Received** 2026-11-20 (it starts at today), **From** 2026-12-01; highlight **To** with its hint, then **Status** *Active*. | The dates and Status. |

### 04-amount: Amounts and limits

Source: `Payroll/Views/GarnishmentOrderAmounts.Edit.cshtml` (card **Amount**).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `amt-1` | Card **Amount** | **Amount each pay** `600`; highlight **Percent of disposable earnings** and its hint, leave it empty. | Amount typed. |
| `amt-2` | Same | **Total owed** `4800`; highlight its hint. | Total owed. |
| `amt-3` | Same | Highlight **Limit (% of disposable earnings)** and its hint; leave it empty. | The limit field and hint. |
| `amt-4` | Same | Highlight the checkboxes **Supports another spouse or child** and **Arrears over 12 weeks old** with their hints; leave them clear. | The two checkboxes. |
| `amt-5` | Same | Highlight **Pay left each week**, **Exempt each pay** and **Order of withholding** with their hints; leave them empty. | The three fields. |

### 05-payee: The payee

Source: `Payroll/Views/GarnishmentOrderPayee.Edit.cshtml` (card **Payee**), `Payroll/Views/GarnishmentPayeeAddress.Edit.cshtml`
(card **Payee's Mailing Address**), `Payroll/Views/Items/GarnishmentOrder.Tags.SummaryAdmin.cshtml`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `pye-1` | Card **Payee** | **Payee** `Fabrikam Collections LLC`; open **Paid by** (Check, Deposit to the payee's bank account, Outside payroll (only recorded)) and keep **Check**; highlight the hint. | Payee and Paid by. |
| `pye-2` | Cards **Payee's Mailing Address**, then **Payee** | Address: Country United States, `400 Congress Avenue`, `Austin`, State Texas, ZIP `78701`. Highlight **Payee's bank account** (*None*) and its hint, then type **Notes** `Writ received by mail.` | The address and notes. |
| `pye-3` | Bottom of the page | Click **Save**. Message "The garnishment has been added." In the list, highlight Jordan Smith's row: badges *Creditor*, `CV-2026-004512`, `0.00 / 4,800.00`, *Active*. | The list with three orders. |

### 06-withheld: In a pay run, what is withheld

Source: `Payroll/Views/PayRuns/Details.cshtml` (Register), `Payroll/Views/PayRuns/Statement.cshtml` (warnings box),
`Payroll/Views/Shared/PayStatementLines.cshtml`. Routes `/Admin/payroll/pay-runs/{id}`,
`/Admin/payroll/pay-runs/statements/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `run-1` | Payroll, Pay Runs, *Garnishment run* (status Calculated) | In the Register, **Open** Jordan Smith. In the lines, highlight the deduction `Garnishment CV-2026-004512` under GARN and its amount, then the tax lines above it. | The garnishment line. |
| `run-2` | Same statement | Highlight the warning box at the top: "The garnishment CV-2026-004512 asked for 600.00 and was limited to …". Back on the run, open Riley Chen and highlight `Child support FC-2026-000123`. | Riley's support line. |

### 06-sent: In a pay run, what is sent

Source: `Payroll/Views/Garnishments/Edit.cshtml` (page **Garnishment of {name}**),
`Payroll/Views/GarnishmentOrderRemittances.Edit.cshtml` (card **Sent to the Payee**, button **Send Again**),
`Payroll/Views/GarnishmentOrderAmounts.Edit.cshtml` (**Withheld so far**). Route `/Admin/payroll/garnishments/edit/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `run-3` | Payroll, Garnishments, **Edit** on Jordan Smith (page **Garnishment of Jordan Smith**) | Card **Amount**: highlight **Withheld so far** with "… left". Scroll to card **Sent to the Payee**: highlight the row (pay date · Statement n · amount · Check n). | The remittance row. |
| `run-4` | Same card | Hold on the row; no row has a problem on this site, so **Send Again** is not shown (see "Verify on screen"). Highlight the hint of **Paid by** in the Payee card ("… stopped if the statement is voided before it goes out."). | The Paid by hint. |

### 07-release: Suspend, release or delete

Source: `Payroll/Views/GarnishmentOrderFields.Edit.cshtml` (**Status**),
`Payroll/Views/Items/GarnishmentOrder.ActionsMenu.SummaryAdmin.cshtml` (**Release**, **Delete**),
`GarnishmentsController.Release` and `Delete`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `rel-1` | **Edit** on Riley Chen | Open **Status** (Active, Suspended, Completed, Released), choose **Suspended**, **Save**. The list shows Riley's badge *Suspended*. | Riley Suspended. |
| `rel-2` | Garnishments list | Open Jordan Smith's **Actions** menu: only **Release** (it has withheld). Click **Release**, confirm the dialog ("Release the order? Nothing more is withheld; …"). Message "The garnishment has been released: nothing more is withheld."; badge *Released*. Then open Sam Rivera's **Actions** menu: **Release** and **Delete** (do not click). | Sam's menu open. |

### 08-automation: Workflows and deployment

Source: `Payroll/Workflows/PayrollEvents.cs` (event names), `Payroll/Views/Items/Garnishment*Event.Fields.Thumbnail.cshtml`,
`Payroll/Views/GarnishmentsDeploymentStep.Fields.Edit.cshtml`, `GarnishmentsDeploymentStep.Thumbnail.cshtml`. Routes
`/Admin/Workflows/Types`, `/Admin/Deployment/DeploymentPlan`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `auto-1` | Workflows, **Create Workflow** `Garnishment notices` (off camera), designer, **Add Event** | In the event picker, type `Garnishment` in the filter; highlight **Garnishment Order Created**, **Garnishment Withheld**, **Garnishment Remittance Voided**, **Garnishment Order Completed**. Close without adding. | The four events. |
| `auto-2` | Tools, Deployments, Plans; plan `Contoso payroll` (made off camera, no steps), **Add Step** | Find the card **Garnishment orders** and its text; click **Add**. Highlight the checkbox **Include case numbers and payee bank accounts** and its hint; leave it clear; **Save**. The plan lists the step with the badge *Without case numbers*. | The step in the plan. |

## Verify on screen

- `ord-1`: the Person list shows `name (employer)`; with one employer it still reads `Jordan Smith (Contoso)`.
- `ord-3`: **Received** and **From** start at today on a new order; type over both.
- `amt-3`: after **Save**, editing the order shows **Limit (% of disposable earnings)** `25` and **Pay left each week**
  `217.50` filled in from the kind (`GarnishmentOrderHandler.Defaults`). The narration says "Left empty, it takes the
  kind's", which is true either way.
- `pye-2`: the address editor's labels (Street address, City, State, ZIP code) come from the Addresses module; the card
  title is **Payee's Mailing Address**.
- `run-1`: a calculated (not processed) statement opens from the Register; if the register shows no **Open** for a
  draft, use the run's statement link that is shown, or record `run-1` and `run-2` on the pay preview of Jordan Smith
  (Staff, All Staff, Jordan Smith, Pay, Payroll, **Open**, **Preview the Next Pay**), which shows the same line and
  warning.
- `run-2`: the order of the lines (support before creditor) shows only when one person has both kinds; here they are on
  two people, so the narration's sentence on the sequence is spoken over Riley's line.
- `run-3`: the check needs the funding account (*Contoso operating account*) and the Checks feature; the reference
  reads "Check" and a number. If the row shows a problem in red instead ("Turn on Checks to pay the payee by check."),
  that is the case `run-4` describes: record it as it is and click **Send Again** after fixing the cause.
- `rel-2`: the dialog title is **Release**; the Delete item shows only for an order with no remittance.
- `auto-1`: the activity picker's labels (Add Event, filter box) are Orchard Core's.
- `auto-2`: the step card's title is **Garnishment orders**; the summary badges are *With case numbers* / *Without case
  numbers*.

## Docs fixes

- `user-manual/finance/payroll-garnishments.md`, "Add an order": the button is **Add Garnishment**; the cards are
  **Order**, **Amount**, **Payee** and **Payee's Mailing Address**, not "The order", "How much" and "The payee". The
  limit field is **Limit (% of disposable earnings)**, and the fields **Pay left each week** and **Order of withholding**
  are not named.
- Same page, "What happens in a pay run": the card is **Sent to the Payee** and the button **Send Again** (Title Case).
- Same page: the workflow events (Garnishment Order Created, Garnishment Withheld, Garnishment Remittance Voided,
  Garnishment Order Completed) and the deployment step **Garnishment orders** with **Include case numbers and payee bank
  accounts** are not mentioned.
- Same page, step 5: a deposit to the payee also needs the **Disbursements** feature ("Turn on Disbursements to pay the
  payee by deposit."), and a check the **Checks** feature.

## Possible bugs

- `Payroll/Views/Items/GarnishmentOrder.Tags.SummaryAdmin.cshtml`: the kind badge reads *Support* and *State tax levy*,
  while the editor's options are *Child or spousal support* and *State or local tax levy*.
- `Payroll/Views/GarnishmentOrderFields.Edit.cshtml`: **Status** offers *Completed* and *Released* in the editor, so a
  user can mark an order Completed by hand with money still owed, or skip the Release action (which also sets **To**).
- `Payroll/Views/GarnishmentOrderAmounts.Edit.cshtml`: the hint of **Pay left each week** quotes the United States
  federal minimum wage (217.50) to every employer, whatever its country pack.
- `Payroll/Controllers/GarnishmentsController.cs` (`Create`): the page's display name is "New garnishment" (lower case)
  while the breadcrumb title is **New Garnishment**.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/payroll-garnishments.md`: the whole video under the introduction (before
  "Add an order"). Chapters `order` (03), `amount` (04) and `payee` (05) on "Add an order"; `pay-run` (06) on "What
  happens in a pay run"; `release` (07) on "Release or suspend an order".
- `src/CrestApps.Docs/docs/modules/payroll.md`: the whole video on the garnishments section; chapter `automation` (08)
  next to the workflow events and deployment steps.

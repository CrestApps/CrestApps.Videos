# Shot list: Payroll Pay Runs

Source paths are relative to the CrestApps.OrchardCore repository root. `Payroll/` is
`src/Modules/CrestApps.OrchardCore.Payroll/`, `Payroll.Core/` is `src/Core/CrestApps.OrchardCore.Payroll.Core/`.

First video of batch `2-03-payroll-runs`. Record order of the batch: this one, `payroll-calculate-review-and-approve`,
`payroll-process-and-pay`, `payroll-pay-statements` (all four use the same two runs), then
`payroll-us-state-and-local-taxes`, `payroll-garnishments`, `payroll-liabilities-and-deposits`, `payroll-my-pay`.

## Site

- Setup recipe **Blank**, site name **Contoso**, user `admin` / `Password1!`. One site for the whole batch.
- Before recording, turn on only what the Payroll sample does **not** turn on itself (Tools, Features): **Recipes**
  `OrchardCore.Recipes` (for Tools, Recipes) and **Roles** `OrchardCore.Roles`. Do **not** turn Payroll on by hand:
  `smp-1` runs the **Payroll sample** recipe on camera, and it turns on Staff, Staff Compensation, Bank Accounts,
  Checks, Disbursements, Direct Deposit, Payroll (with Pay Setup, Income Tax, Tax Tables, Tax Forms, Approvals,
  Addresses), United States Payroll Filings, Garnishments and My Pay
  (`Payroll/Recipes/payroll-sample.recipe.json`, first step).
- What the sample adds (all fake values): the federal income tax rules for 2026 and *Texas unemployment (SUI)*; the
  employer **Contoso** (Austin, Texas) paid from *Contoso operating account* at Woodgrove Bank; the check layout
  *Contoso paychecks*; the pay schedule **Every two weeks** (periods Sunday to Saturday from 4 Jan 2026, paid six days
  after the period ends, a Friday); the pay codes `401K` and `CSUP`; the staff members **Avery Lee** (P101, salary
  78,000), **Jordan Smith** (P102, 24.00 an hour, overtime paid), **Riley Chen** (P103, salary 65,000, 5% in the
  401(k) with a 50% match, a child support order of 150 a pay) and **Sam Rivera** (P104, salary 41,600, paid by
  check), each with a pay profile, tax elections for `US` and `US-TX`, and (except Sam) a verified bank account.
- Settings, Payroll, card **Separation of Duties**: leave **The person who prepared a pay run may approve it** **off**
  (the default) for the first three videos; the approval video shows why. It is ticked after `payroll-pay-statements`.
- Record while today's date is in 2026, and before 20 December 2026: the run takes the schedule's **current** period,
  and the federal rules of the sample end on 31 December 2026 (a period paid in 2027 has no federal taxes).
- Every page that shows pay asks for the password (page **Confirm Your Password**). `page-1` shows it on camera once;
  before every later clip, confirm it off camera (it holds for 10 minutes).

## Seed data

Nothing before `03-sample`: the site is fresh (no Payroll yet).

Made on camera and **left for the next videos**:

| What | Values |
| --- | --- |
| Pay run 1 (regular) | Name empty (the site names it *Pay for {period} (Every two weeks)*); Pay schedule *Every two weeks*; Who is paid **All staff on the pay schedule**; Type **Regular (salaries, hours, pay items and inputs)**; Bonuses withheld **With regular wages**; Period and Pay date empty. Status Draft. |
| Inputs of run 1 | Jordan Smith, `REG · Regular`, Hours `80`. Jordan Smith, `OT · Overtime`, Hours `4`. Riley Chen, `BONUS · Bonus`, Amount `500`, Note `Q4 sales target`. |
| Pay run 2 | Name `Quarterly bonus`; Pay schedule *Every two weeks*; Who is paid all staff on the schedule; Type **Supplemental (bonuses and commissions: inputs only)**; Bonuses withheld **At each tax's flat supplemental rate**; Period and Pay date empty. No input. Status Draft (the approval video cancels it). |

The run numbers are given by the site (the first run of a site is `#1`, unless the site numbers otherwise: say no
number in the narration).

## Clips

### 03-sample: Try it with the sample

Source: the Orchard Core Recipes page (Tools, Recipes), `Payroll/Recipes/payroll-sample.recipe.json`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `smp-1` | Menu Tools, Recipes | Type `Payroll sample` in the page's search (if it has one; otherwise scroll to it). Highlight its description, click **Run**, confirm. | The success message after the run. |
| `smp-2` | Menu Staff, All Staff | Show the four staff members Avery Lee, Jordan Smith, Riley Chen and Sam Rivera. Then open Payroll, Management, Company for a second: name **Contoso**, Austin, Texas. | The Company page (or the staff list). |

### 04-add: Add a pay run

Source: `Payroll/Views/PayRuns/Index.cshtml` (page **Pay Runs**, button **Add Pay Run**, empty text "**Nothing
here!** No pay run has been added yet."), `Payroll/Views/PayRuns/Create.cshtml` (page **New Pay Run**, buttons
**Add**, **Cancel**), `Payroll/Views/PayRunFields.Edit.cshtml`, `Payroll/Drivers/PayRunDisplayDriver.cs`. Routes
`/Admin/payroll/pay-runs`, `/Admin/payroll/pay-runs/create`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `add-1` | Menu Payroll, Pay Runs | The empty list. Click **Add Pay Run**. | Page **New Pay Run**. |
| `add-2` | Same | Highlight **Name** (leave it empty) and its hint ("Leave it empty for a name made from the dates…"). | The Name field. |
| `add-3` | Same | **Pay schedule**: open the list, choose **Every two weeks**; highlight the hint. | Schedule chosen. |
| `add-4` | Same | **Who is paid**: highlight **All staff on the pay schedule** (kept); click **Only the staff members I choose** to show the **Choose staff members** button, then click **All staff on the pay schedule** again. | All staff chosen. |
| `add-5` | Same | Open **Type** and show its six options; keep **Regular (salaries, hours, pay items and inputs)**. Open **Bonuses withheld**: **With regular wages**, **At each tax's flat supplemental rate**; keep **With regular wages**. | Type Regular. |
| `add-6` | Same | Highlight **Period** (two empty dates) with its hint, and **Pay date** (empty). Click **Add**. | Page **Confirm Your Password**. |

### 05-page: The run's page

Source: `src/Modules/CrestApps.OrchardCore.Users/Views/PasswordConfirmation/Index.cshtml` (page **Confirm Your
Password**, card **Confirm it's you**, field **Your password**, button **Confirm**), `Payroll/Views/PayRuns/Details.cshtml`.
Route `/Admin/payroll/pay-runs/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `page-1` | Confirm Your Password | Highlight the hint ("…won't ask again for 10 minutes…"). Type `Password1!` in **Your password** (masked), click **Confirm**. The run's page opens with the message "*{name}* has been added. Enter its inputs, then calculate it." | The run's page. |
| `page-2` | The run's page | Highlight the first card: header **Regular · run {n}** with the badge **Draft**, the line "Period … to …, paid …", "Pay schedule: Every two weeks". Scroll to **Inputs of this run** and **Register** ("No statement yet: calculate the run."). | The empty Register. |

### 06-inputs: Enter hours and amounts

Source: `Payroll/Views/PayRuns/Details.cshtml` (card **Inputs of this run**: columns Person, Pay code, Hours, Amount,
Note; button **Add**; **Remove**), `Payroll/Controllers/PayRunsController.cs` (`AddInput`, origin "Typed on the pay
run's page"; message "The input has been added.").

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `inp-1` | Card **Inputs of this run** | Highlight the hint of the card. | The empty form. |
| `inp-2` | Same | **Person** `Jordan Smith`, **Pay code** `REG · Regular`, **Hours** `80`, **Add**. | One input row. |
| `inp-3` | Same | `Jordan Smith`, `OT · Overtime`, Hours `4`, **Add**. Then `Riley Chen`, `BONUS · Bonus`, **Amount** `500`, **Note** `Q4 sales target`, **Add**. | Three rows. |
| `inp-4` | Same | Highlight the three rows (Person, Pay code, Hours or Amount, the note and the grey *Typed on the pay run's page*); hover the **Remove** button of a row without clicking. | The rows. |
| `inp-5` | Same | Highlight the hint's last sentence (Save pay inputs). Click the line **A take-home amount, or an amount earned in earlier weeks** to open it, show its fields, click it again to close it. | The closed line. |

### 07-bonus: A bonus run

Source: as `04-add`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `bon-1` | Payroll, Pay Runs, **Add Pay Run** | **Name** `Quarterly bonus`, **Pay schedule** *Every two weeks*. | Name and schedule. |
| `bon-2` | Same | **Type** **Supplemental (bonuses and commissions: inputs only)**; **Bonuses withheld** **At each tax's flat supplemental rate**. | Both chosen. |
| `bon-3` | Same | Open **Type** again and point at Off-cycle, Final pay, Correction, Contractors (nothing withheld); keep Supplemental. Click **Add** (password already confirmed). | The draft run *Quarterly bonus*. |

### 08-list: Find a run

Source: `Payroll/Views/PayRuns/Index.cshtml`, `Payroll/Views/Items/PayRun.Fields.SummaryAdmin.cshtml`,
`PayRun.Tags.SummaryAdmin.cshtml` (badges: run number, pay date, type, status), `PayRun.Buttons.SummaryAdmin.cshtml`
(**Open**).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `lst-1` | Breadcrumb **Pay Runs** | Both runs with their badges (`#n`, pay date, Regular / Supplemental, Draft). Type `bonus` in **Search**: only *Quarterly bonus* stays; clear it. Click **Open** on the regular run. | The regular run's page. |

## Verify on screen

- `smp-1`: the menu path to the recipes (Tools, Recipes or Configuration, Recipes) and whether the Recipes page has a
  search box; the narration says "search for Payroll sample": if there is no search, change it to "find Payroll
  sample". Running the recipe takes a while (it enables features).
- `smp-2`: the narration says the sample adds "the company Contoso with its bank account": the bank account is on the
  Company page's **Funding Account** card.
- `add-5`: the Type badge on the list shows the stored value (`Regular`, `Supplemental`, `OffCycle`): see "Possible
  bugs".
- `page-1`: whether the success message appears on the password page or only on the run's page after Confirm. The
  narration says it "won't ask again for ten minutes": the hint reads "won't ask again for 10 minutes in this browser".
- `inp-2`, `inp-3`: the pay code options read `CODE · Name` (`REG · Regular`, `OT · Overtime`, `BONUS · Bonus`); the
  narration speaks the code and the name.
- `lst-1`: the search is client-side over the row's name and badges; check that `bonus` filters as expected.

## Docs fixes

- `user-manual/finance/payroll-pay-runs.md`, "Try it with the sample": "run the **Payroll sample** recipe under
  **Configuration** → **Recipes**"; other Payroll texts (and the sample's own description) say Tools. Use the menu the
  live admin shows.
- Same page, "Add a pay run", step 1: the button is **Add Pay Run** (Title Case), not "Add pay run".
- Same page, step 2: the example name "Pay for Nov 16 – Nov 29, 2026 (Weekly)"; the page should also say a run's
  number is shown as `#n` in the list and "run n" on its page.
- Same page, step 6: the type options are **Regular (salaries, hours, pay items and inputs)**, **Supplemental (bonuses
  and commissions: inputs only)**, **Off-cycle (inputs only)**, **Final pay**, **Correction** and **Contractors
  (nothing withheld)**, and **Bonuses withheld** offers **With regular wages** and **At each tax's flat supplemental
  rate**; the page lists only two types and does not name the options.
- Same page: the page does not say that opening a run asks for your password (page **Confirm Your Password**, 10
  minutes).

## Possible bugs

- `Payroll/Views/Items/PayRun.Tags.SummaryAdmin.cshtml` and `Payroll/Views/PayRuns/Details.cshtml` (card header
  "{0} · run {1}"): the type is printed as the enum value (`run.Type`), so an off-cycle run reads `OffCycle` and a
  contractor run `Contractor`, not the words of the Type list.
- `Payroll/Views/PayRunFields.Edit.cshtml`: **Bonuses withheld** shows for every type, including Contractors (nothing
  withheld) and a regular run without bonuses.
- `Payroll/Views/PayRuns/Details.cshtml`: the input form offers every pay code in use, including deduction and tax
  codes such as `401K` and `CSUP`, whose meaning as a one-time input is unclear.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/payroll-pay-runs.md`: the whole video under the introduction. Chapter
  `sample` (03) on "Try it with the sample"; `add` (04) on "Add a pay run"; `inputs` (06) on "Enter hours and
  amounts"; `bonus` (07) at the end of "Add a pay run" (step 6).
- `src/CrestApps.Docs/docs/modules/payroll.md`: the whole video on "Pay runs"; chapter `inputs` (06) on "Pay inputs".

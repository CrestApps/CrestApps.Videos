# Shot list: Payroll Settings, Teams and Access

All paths of source files are relative to the CrestApps.OrchardCore repository root. Module folder:
`src/Modules/CrestApps.OrchardCore.Payroll` (below: `Payroll/`).

Third video of batch `2-02-payroll-setup`, recorded on the site the first two videos left.

## Site

- The site of `payroll-pay-schedules-and-pay-codes/shots.md`: setup recipe **Blank**, site name **Contoso**, with
  **Payroll** `CrestApps.OrchardCore.Payroll` (it turns on **Pay Setup** `CrestApps.OrchardCore.Payroll.PaySetup`),
  **United States Income Tax** `CrestApps.OrchardCore.Taxation.IncomeTax.UnitedStates`, **United States Payroll
  Filings** `CrestApps.OrchardCore.Payroll.UnitedStates` (its tax forms are edited in `07-taxform`), **Bank
  Accounts** `CrestApps.OrchardCore.Banking` and **Teams** `CrestApps.OrchardCore.Teams` (without it there is no
  Content, Teams and no Payroll card on a team).
- **Multiple Employers** `CrestApps.OrchardCore.Payroll.MultipleEmployers` **off**: with it on, Settings, Payroll has
  one more card (New Employers) and the role editor one more group per employer; both belong to the last video.
- If Commerce, Taxation, Tax Forms is empty, run the recipe **United States Payroll: federal tax forms** (Tools,
  Recipes).
- The recipe **Payroll: sample roles** must **not** have been run: `acc-5` runs it on camera.

## Seed data

Expects from the earlier videos: the pay code `REG` (seeded) and the saved company; neither is changed here.

Before `03-duties`, off camera:

| What | Where | Values |
| --- | --- | --- |
| Team | Content, Teams, **Add Team** | Name `Seattle Office`, the other fields as they are, no ledger code and no tax jurisdictions yet |
| Role | Access Control, Roles | A role `Payroll Reviewer` with no permission, to edit in `08-access` (so the clip does not change a built-in role) |

Typed on camera and left on the site:

| Where | Values |
| --- | --- |
| Settings, Payroll, Separation of Duties | The three checkboxes stay **off** (they are only explained) |
| Calculation | Tax provider `The only one there is`; Least net pay `0` (left empty); the two tip fields empty |
| Journal Accounts | Net pay owed `2100`, Wages expense `6000`, Deductions payable `2200`, Taxes payable `2300`, Employer taxes expense `6100`, Benefits expense `6200`, Benefits payable `2400`, Reimbursements expense `6300` |
| Pay Code and Tax Accounts | Row 1: Pay code or tax `REG`, Debit account `6010`, Credit account empty |
| Team Seattle Office, card Payroll | Ledger code `SEA-100`, Tax jurisdictions `US-WA` |
| Tools, Recipes | **Payroll: sample roles** run: the roles Payroll administrator, Payroll clerk and Payroll approver exist afterwards |

## Clips

### 03-duties: Separation of duties

Source: `Payroll/Views/PayrollSettings.Edit.cshtml` (card **Separation of Duties**),
`Payroll/Drivers/PayrollSettingsDisplayDriver.cs`, `Payroll/Navigation/PayrollAdminMenu.cs`. Route:
`/Admin/Settings/payroll`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `dut-1` | Menu Settings, Payroll | Highlight the first checkbox, **The person who prepared a pay run may approve it**, and its hint "Off by default. Turn it on only for a business where one person runs payroll." Leave it off. | The checkbox and hint. |
| `dut-2` | Same card | Highlight **People may change their own pay in the admin pages** and its hint "Off by default: nobody changes their own pay rate, pay items, inputs or garnishments." | The checkbox and hint. |
| `dut-3` | Same card | Highlight **Employees review their coming pay before the run is submitted** and its long hint. Leave it off. | The checkbox and hint. |

### 04-calculation: Calculation

Source: `Payroll/Views/PayrollSettingsCalculation.Edit.cshtml` (card **Calculation**).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `cal-1` | Settings, Payroll, card **Calculation** | Open **Tax provider** (The only one there is, Income tax rules); keep `The only one there is`; highlight the hint. | The list. |
| `cal-2` | Same | Highlight **Least net pay** (placeholder 0) and its hint "Deductions taken after tax are cut, the largest priority number first, so net pay is never below it." | The field and hint. |
| `cal-3` | Same | Highlight **Minimum wage of tipped people** and its hint, then **Most tips count an hour** and its hint. Leave both empty. | Both fields. |

### 05-journal: Journal accounts

Source: `Payroll/Views/PayrollJournalSettings.Edit.cshtml` (card **Journal Accounts**),
`Payroll/Views/PayrollJournalMappings.Edit.cshtml` (card **Pay Code and Tax Accounts**),
`Payroll/Drivers/PayrollJournalSettingsDisplayDriver.cs`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `jou-1` | Settings, Payroll, card **Journal Accounts** | Highlight the text at the top of the card ("Each line of a final pay statement becomes a debit and a credit on these ledger accounts, in the Journal entries data set; a data pipeline writes the file your accounting system imports. Payroll keeps no ledger."). | The card's first lines. |
| `jou-2` | Same | Type **Net pay owed** `2100`, **Wages expense** `6000`, **Deductions payable** `2200`, **Taxes payable** `2300`, pausing on each hint (Credited by..., Debited by...). | The first four fields. |
| `jou-3` | Same | Type **Employer taxes expense** `6100`, **Benefits expense** `6200`, **Benefits payable** `2400`, **Reimbursements expense** `6300`. | The last four fields. |
| `jou-4` | Card **Pay Code and Tax Accounts** | Highlight the hint and the table **Pay code or tax / Debit account / Credit account** (three empty rows). In the first row type `REG` and Debit account `6010`, leave Credit account empty. Click **Save** at the foot of the page. | The saved settings with the REG row. |

### 06-team: The Payroll card on a team

Source: `Payroll/Views/PayrollTeam.Edit.cshtml` (card **Payroll**), `Payroll/Drivers/PayrollTeamDisplayDriver.cs`,
registered by `PayrollTeamsStartup` in `Payroll/Startup.cs`; the team editor is
`src/Modules/CrestApps.OrchardCore.Teams/Views/Teams/Edit.cshtml`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `team-1` | Menu Content, Teams; **Edit** on `Seattle Office` | Scroll to the card **Payroll** (below General and Address). Type **Ledger code** `SEA-100`; highlight the hint "The cost center the team's pay costs go to in the payroll journal." | Ledger code filled in. |
| `team-2` | Same card | Type **Tax jurisdictions** `US-WA` (placeholder `US-CA, US-CA-SF`); highlight the hint "For a work site: where the people who work there are taxed for their work, separated with commas." Click **Save**. | The saved team. |

### 07-taxform: The Payroll card on a tax form

Source: `Payroll/Views/PayrollTaxFormSettings.Edit.cshtml` (card **Payroll**),
`Payroll/Drivers/PayrollTaxFormSettingsDisplayDriver.cs` (shown only on a form whose source is Payroll). Route of the
list: `/Admin/taxation/tax-forms`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `tf-1` | Menu Commerce, Taxation, Tax Forms; **Edit** on `Forms W-2 and W-3 (wage and tax statements)` | Scroll to the card **Payroll**. Open **Pay of** (Employees, Contractors, Employees and contractors); leave it. | The Pay of list. |
| `tf-2` | Same card | Highlight **Only people taxed in** (hint "Leave it empty to report everyone; CA-QC reports only people with a tax line of Quebec or under it."), the checkbox **List the income taxes below the country** with its hint, and **Pay code prefix** with its hint. Leave the page with **Cancel**. | The three fields. |

### 08-access: Permissions and sample roles

Source: `Payroll/PayrollPermissionProvider.cs` (`PaySetupPermissionProvider`, `PayrollPermissionProvider`),
`src/Abstractions/CrestApps.OrchardCore.Payroll.Abstractions/PayrollPermissions.cs` (the texts),
`Payroll/Recipes/payroll-sample-roles.recipe.json`. Routes: `/Admin/Roles/Index`, `/Admin/Recipes`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `acc-1` | Menu Access Control, Roles; **Edit** on `Payroll Reviewer` | Scroll to the group **Pay Setup**: the rows **Export payroll data** (marked Security Critical) and **Manage pay setup**. | The Pay Setup group. |
| `acc-2` | Same page, group **Payroll** | Highlight **Manage payroll settings and employers** (Security Critical), **Manage pay profiles**, **View pay profiles**, **View full tax ids** (Security Critical). The rows are in alphabetical order: scroll between them. | The rows named. |
| `acc-3` | Same group | Highlight **Prepare pay runs**, **Approve pay runs**, **Process pay runs** (Security Critical), **Void pay statements**, then **View pay runs**. | The pay run rows. |
| `acc-4` | Same group | Highlight **Manage garnishments**, **Manage payroll filings**, **View payroll reports**, **View the pay of managed staff**, **View own pay** and **Manage own pay details**. Leave the role without saving. | The last rows. |
| `acc-5` | Menu Tools, Recipes | Find **Payroll: sample roles** (its description names the three roles), click **Run** and confirm. Open Access Control, Roles: the list has **Payroll administrator**, **Payroll clerk** and **Payroll approver**; open Payroll clerk and show Prepare pay runs ticked and Approve pay runs not ticked. | The clerk's pay run permissions. |

## Verify on screen

- `how-1`: the four cards of Settings, Payroll, in this order (read on the check site): Separation of Duties,
  Calculation, Journal Accounts, Pay Code and Tax Accounts.
- `cal-1`: the entries of **Tax provider** were `The only one there is` and `Income tax rules` on the check site.
- `jou-4`: the mapping table shows three empty rows; one **Save** button serves the whole settings page.
- `team-1`, `team-2`: the check site has no Teams feature, so the card was confirmed in the code only: card title
  **Payroll**, fields **Ledger code** and **Tax jurisdictions**, placed after the team's other cards (zone position
  8). Other features add cards to a team as well; only the Payroll card is explained.
- `team-2`: "A pay profile names its work site" refers to the field **Work site** of a pay profile
  (`Payroll/Views/PayProfileFields.Edit.cshtml`), which the pay profiles video shows.
- `tf-1`: the form's name in the list was `Forms W-2 and W-3 (wage and tax statements)` on the check site; any form
  under **Prepared From Payroll** has the card. The card's position among the tax form's cards was not checked.
- `acc-1` to `acc-4`: the group headings **Pay Setup** and **Payroll** and every permission text were read on the
  check site's role editor. **View the pay of managed staff** was past the lines read: confirm its spelling.
- `acc-2`: "opens the company, these settings and the team card": also the Calculation, Taxes, Limits and Rules
  cards of a pay code.
- `acc-5`: the recipe's Run button asks for confirmation; the role names are spelled as in the recipe (lower case
  second word). The Staff role holds **View own pay** and **Manage own pay details** by default
  (`PayrollPermissionProvider.GetDefaultStereotypes`); the narration does not say so.
- `acc-5`: the recipe list is under **Tools, Recipes** on the check site (the docs say Configuration, Recipes).

## Docs fixes

- `user-manual/finance/payroll-employers.md`, "Settings": it lists two checkboxes and New Employers only. Missing:
  **Employees review their coming pay before the run is submitted**, the whole **Calculation** card (Tax provider,
  Least net pay, Minimum wage of tipped people, Most tips count an hour), **Journal Accounts** (eight accounts) and
  **Pay Code and Tax Accounts**. Name the first card, **Separation of Duties**.
- Same page, "Give payroll staff access": "Run **Payroll: sample roles** under **Configuration** → **Recipes**": the
  menu is **Tools** → **Recipes**. The permissions of pay schedules and pay codes are under the group **Pay Setup**,
  not **Payroll** (Manage pay setup, Export payroll data).
- Same page, "Teams: ledger codes and work sites": say the card needs the **Teams** feature and where teams are
  (**Content** → **Teams**).
- `user-manual/finance/tax-forms.md`: check that it describes the **Payroll** card of a form prepared from Payroll
  (Pay of, Only people taxed in, List the income taxes below the country, Pay code prefix).
- `modules/payroll.md`, "Teams and settings": the settings sentence leaves out the employee review, the tip fields
  and the journal mapping card; "card **Journal accounts**" is **Journal Accounts**.

## Possible bugs

- `Payroll/Recipes/payroll-sample-roles.recipe.json`: the role names are `Payroll administrator`, `Payroll clerk` and
  `Payroll approver` (lower case second word), next to Title Case role names everywhere else in the admin.
- Same recipe: **Payroll clerk** has neither **Manage garnishments** nor **View full tax ids**, and **Payroll
  administrator** has no **View full tax ids** although its description says "everything".
- `Payroll/Views/PayrollJournalMappings.Edit.cshtml`: the table always offers exactly three empty rows and has no
  button to add one; a fourth mapping needs a save first. Verify on the live page.
- `Payroll/Views/PayrollSettingsCalculation.Edit.cshtml`: the hints of the two tip fields quote United States
  amounts (7.25, 5.12, 2.13) to every site, whatever the company's country pack.
- `Payroll/Views/PayrollTeam.Edit.cshtml`: **Tax jurisdictions** is free text (codes typed by hand), while the
  company's **Where people work** is a list of the known jurisdictions; a typing mistake on a team is not caught.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/payroll-employers.md`: chapters `duties` (03), `calculation` (04) and
  `journal` (05) on "Settings"; chapter `teams` (06) on "Teams: ledger codes and work sites"; chapter `access` (08)
  on "Give payroll staff access". The whole video is not embedded at the top of this page (the company video is).
- `src/CrestApps.Docs/docs/modules/payroll.md`: the whole video on "Teams and settings"; chapter `journal` (05) on
  "Payroll journal".

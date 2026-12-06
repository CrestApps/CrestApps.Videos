# Shot list: Payroll, US State and Local Taxes

Source paths are relative to the CrestApps.OrchardCore repository root. `Payroll/` is
`src/Modules/CrestApps.OrchardCore.Payroll/`, `Taxation/` is `src/Modules/CrestApps.OrchardCore.Taxation/`.

## Site

- The site of batch `2-03-payroll-runs`: setup recipe **Blank**, site name **Contoso**, user `admin`, with the
  **Payroll sample** recipe run (Tools, Recipes, *Payroll sample*), as the video on pay runs does on camera. The sample
  turns on Staff, Staff Compensation, Banking (Bank Accounts, Checks, Disbursements, Direct Deposit), Payroll, United
  States Payroll Filings, Garnishments and My Pay, runs *United States Income Tax: federal rules for 2026*, and adds
  the company Contoso (Austin, Texas), the pay schedule *Every two weeks* and four people.
- Features this video needs on top (Tools, Features):
  - **Teams** `CrestApps.OrchardCore.Teams` (the work site team and the **Payroll** card on a team).
  - **United States Income Tax** `CrestApps.OrchardCore.Taxation.IncomeTax.UnitedStates` (on with the sample: the rule
    kind *State income tax (withholding certificate)* and the state certificate election).
  - **United States Payroll Filings** `CrestApps.OrchardCore.Payroll.UnitedStates` and **Tax Forms**
    `CrestApps.OrchardCore.Taxation.TaxForms` (on with the sample: Forms W-2 and W-3). If Commerce, Taxation, Tax Forms
    has no *Forms W-2 and W-3 (wage and tax statements)*, run the recipe *United States Payroll: tax forms*
    (`Payroll/Recipes/payroll-united-states-tax-forms.recipe.json`).
- Settings, Payroll, card **Separation of Duties**: **The person who prepared a pay run may approve it** ticked (one
  admin prepares and approves the off-camera run).
- Record while pay dates fall in 2026: the federal rules of the sample end on 31 December 2026.
- Every Payroll page that shows pay asks for the password once (page **Confirm Your Password**): confirm it off camera
  before each clip, it holds for 10 minutes.

## Seed data

Before `03-state-rule` (off camera):

| What | Values |
| --- | --- |
| Tax table (Commerce, Taxation, Tables, **Add Tax Table**) | Name `Michigan income tax 2026`, Effective from 1 Jan 2026; one row: Minimum `0`, Maximum empty, Rate `0.0425` |
| Income tax rule, kind **Flat rate** | Name `Michigan unemployment (SUI)`, Tax code `US-MI-SUI`, Jurisdiction `US-MI`, Income taxed *Unemployment insurance (insurable earnings)*, Paid by *The payer (on top of pay)*, Rate (%) `2.7`, **Each payer has its own rate** ticked, Wage base `9500`, From 1 Jan 2026 |
| Team (Content, Teams) | **Detroit Office** (kind Site), no Payroll values yet |
| Users | `jamie.chen`, `marcus.hill` (`first.last@example.com`), role **Staff** |
| Staff (Staff, All Staff) | **Jamie Chen**, employee number `P105`, Account manager, salary 52,000 a year from 1 Jan 2026 (Staff Compensation); **Marcus Hill**, `P106`, Sales representative, salary 52,000 a year. Each linked to its user |
| Pay profile of Jamie Chen (Staff profile, Pay section, card **Payroll**, **Add Pay Profile**) | Pay schedule *Every two weeks*, Employee, tax id `987-65-4330`, Home Address `1200 Woodward Avenue, Detroit, MI 48226`, tax election **US** from 1 Jan 2026 (Form year *2020 or later*, Filing status single), Net Pay: Check, What is left. **No Work site, no US-MI election** (both are made on camera) |
| Pay profile of Marcus Hill | The same with tax id `987-65-4331`, Home Address `22 Garrison Street, Dearborn, MI 48124`, Work site empty; US election as above |

After `04-city-rules`, before `05-company`: nothing (the registrations are made on camera).

After `06-people`, before `07-statement` (off camera): on Marcus Hill's pay profile choose **Work site** *Detroit Office*
and add the election **US-MI** from 1 Jan 2026 with Exemptions `1` (see "Possible bugs" for how to reach the state
certificate's fields).

After `pay-2`, before `pay-3` (off camera): Payroll, Pay Runs, **Add Pay Run**, name `Detroit office pay`, **Only the
staff members I choose**: Jamie Chen and Marcus Hill, type Regular, schedule *Every two weeks*; **Calculate**, **Submit
for Approval**, approve, process (as the videos on pay runs show). Then Payroll, Liabilities and Filings, Filings:
form *Forms W-2 and W-3 (wage and tax statements)*, Year 2026, **Prepare** (leave it a draft).

What this video leaves for the next ones: the Michigan and Detroit rules and registrations, the Detroit Office team,
Jamie Chen and Marcus Hill with pay profiles, one paid run with Michigan and Detroit tax lines (the Liabilities video
shows their rows), and a draft W-2 filing for 2026 (the My Pay video marks it as filed).

Expected figures with these values (26 pay periods, 2,000 gross): Michigan `US-MI-SIT` 75.52 (52,000 less one
exemption of 5,800, at 4.25%, over 26); Detroit resident 47.45 (2,000 less 600/26, at 2.4%); Detroit nonresident
23.72 (at 1.2%). The narration speaks no amount.

## Clips

### 03-state-rule: The state income tax rule

Source: `Taxation/Views/IncomeTaxRules/Index.cshtml` (button **Add Income Tax Rule**, dialog *Which kind of income tax
rule?*), `Taxation/Views/IncomeTaxRuleFields.Edit.cshtml` (card **The Tax**), `Taxation/Views/IncomeTaxWithholding.Edit.cshtml`
(card **United States state withholding certificate (annualized method)**),
`Taxation/Views/IncomeTaxRuleWhen.Edit.cshtml` (card **When**);
`src/Core/CrestApps.OrchardCore.Taxation.Core/UnitedStates/UnitedStatesStateCertificate.cs`. Route
`/Admin/taxation/income-tax-rules`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `st-1` | Menu Commerce, Taxation, Income Tax Rules (page **Income Tax Rules**) | Click **Add Income Tax Rule**; in the dialog highlight the kinds, click **State income tax (withholding certificate)**. Page **New Income Tax Rule**; highlight **Kind of rule** and its description. | The empty editor. |
| `st-2` | Card **The Tax** | **Name** `Michigan income tax`, **Tax code** `US-MI-SIT`, **Jurisdiction** `US-MI`; highlight the Jurisdiction hint. Leave Collected by, Not for people in, By where the person works, Applies to (*Anyone who lives or works there*), Only one of the group, Election of, Income taxed (*Income tax*), Paid by (*The earner (withheld from pay)*) as they are; scroll past them slowly. | The three fields filled in. |
| `st-3` | Card **United States state withholding certificate (annualized method)** | **Brackets of a year's taxable wages**: `Michigan income tax 2026`. **First exemption** `5800`, **Each further exemption** `5800`. | Table and exemptions. |
| `st-4` | Same card | Highlight, without typing: **Standard deduction**, **Head of household deduction**, **Yearly wages at or under which nothing is withheld**, **Each exemption for age or blindness**, **Most of the deducted taxes a year**, then **Deducts the taxes** and its hint. | The Deducts the taxes field. |
| `st-5` | Same card, then card **When** | Tick **The person's election applies**. **From** 1 Jan 2026; **In use** stays ticked. Click **Save**. | The list with `US-MI-SIT Michigan income tax`, badges *State income tax (withholding certificate)*, `US-MI`, Employee, Not verified. |

### 04-city-rules: City tax rules

Source: `Taxation/Views/IncomeTaxRuleFields.Edit.cshtml`, `Taxation/Views/IncomeTaxFlatRate.Edit.cshtml` (card **Rate**),
`Taxation/Views/Items/IncomeTaxRule.Tags.SummaryAdmin.cshtml`, `IncomeTaxRule.ActionsMenu.SummaryAdmin.cshtml`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `city-1` | Income Tax Rules, **Add Income Tax Rule**, kind **Flat rate** | **Name** `Detroit income tax (resident)`, **Tax code** `US-MI-DETROIT-R`, **Jurisdiction** `US-MI-DETROIT`. Open **Applies to** (Anyone who lives or works there, Residents only (home there), Nonresidents who work there), choose **Residents only (home there)**. | Applies to chosen. |
| `city-2` | Same | **Only one of the group** `US-MI-CITY`, **priority** `0`; highlight the hint. | Group and priority. |
| `city-3` | Same, then card **Rate** | **Election of** `US-MI`. **Rate (%)** `2.4`, **Each exemption** `600`. Card **When**: From 1 Jan 2026. **Save**. | The list with the resident rule. |
| `city-4` | Add a second **Flat rate** rule | Name `Detroit income tax (nonresident)`, Tax code `US-MI-DETROIT-NR`, Jurisdiction `US-MI-DETROIT`, Applies to **Nonresidents who work there**, group `US-MI-CITY`, priority `1`, Election of `US-MI`, Rate (%) `1.2`, Each exemption `600`, From 1 Jan 2026. **Save**. | The list with both Detroit rules. |
| `city-5` | Income Tax Rules list | Highlight the badge **Not verified** on `US-MI-SIT`; open the row's **Actions** menu, click **Verify**, confirm the dialog *Verify*. The badge reads **Verified**. | The Verified badge. |

### 05-company: Register the company

Source: `Payroll/Views/Company/Index.cshtml`, `Payroll/Views/EmployerRegistrations.Edit.cshtml`,
`Payroll/Views/Shared/_EmployerRegistrationRow.cshtml`, `Payroll/Views/EmployerTaxValues.Edit.cshtml`,
`Payroll/Drivers/EmployerDisplayDriver.cs`. Route `/Admin/payroll/company`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `co-1` | Menu Payroll, Management, Company (page **Company**), card **Tax Registrations** | The rows `US` and `US-TX` exist. Click **Add Registration**: **Jurisdiction** `US-MI`, **Agency** `Michigan Department of Treasury`, **Account id** `MI-0000001`. | The new row. |
| `co-2` | Same card | **Deposits**: open the list, keep *Monthly (default)*. **Taxes**: open (All taxes, Income tax, Social insurance, Unemployment insurance, Backup withholding), choose **Income tax**. Add a second row `US-MI`, Agency `Michigan Unemployment Insurance Agency`, Account id `UI-0000002`, Deposits Quarterly, Taxes **Unemployment insurance (insurable earnings)**. Add a third row `US-MI-DETROIT`, Agency `City of Detroit`, Account id `DET-000003`. | Three new rows. |
| `co-3` | Same card, field **Where people work** | Open the list and highlight it with its hint; choose nothing (the company's own office is in Texas). | The field and its hint. |
| `co-4` | Bottom of the page, then card **Assigned Rates** | Click **Save** (message that the company was saved). Scroll to **Assigned Rates**: *Michigan unemployment (SUI)* `US-MI-SUI` with "Without a rate of its own, the tax is 2.7%." Click **Add Rate**: **From** 1 Jan 2026, **Rate** `3.1`. **Save**. | The rate row. |

### 06-people: Work sites and homes

Source: `Payroll/Views/PayrollTeam.Edit.cshtml` (card **Payroll** on the team editor, `Payroll/Drivers/PayrollTeamDisplayDriver.cs`),
`Payroll/Views/StaffPayrollCard.cshtml`, `Payroll/Views/PayProfileFields.Edit.cshtml`,
`Payroll/Views/PayProfileAddress.Edit.cshtml`, `Payroll/Views/PayProfileElections.Edit.cshtml`,
`Payroll/Views/PayProfileNewElection.Edit.cshtml`. Routes `/Admin/teams`, `/Admin/payroll/employees/edit/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `ppl-1` | Menu Content, Teams; **Edit** on Detroit Office | Scroll to the card **Payroll**: highlight **Ledger code** in passing, type **Tax jurisdictions** `US-MI, US-MI-DETROIT`; highlight the hint. **Save**. | The saved team. |
| `ppl-2` | Staff, All Staff, Jamie Chen, section **Pay**, card **Payroll**, **Open** (page **Pay Profile of Jamie Chen**) | Card **Pay Profile**: choose **Work site** `Detroit Office`. Scroll to card **Home Address**: highlight City `Detroit` and State `Michigan`. | The home address. |
| `ppl-3` | Same page | Scroll up: the alert **Not ready to pay:** "Enter the tax election for US-MI." Scroll to the card **New Tax Election**: **Jurisdiction and day** `US-MI`, 1 Jan 2026. | Jurisdiction and day typed. |
| `ppl-4` | Same card | The fields of the state certificate: **Exemptions (personal and dependents)** `1`; highlight **Exemptions for age or blindness**, **Head of household**, **Allowances (states that count allowances)**, **Extra withholding each pay period**, **Exempt from withholding**. Click **Save**; reopen the profile: **Ready to pay.** and the row `US-MI` in **Tax Elections**. | The election in the table. |

### 07-statement: On the pay statement

Source: `Payroll/Views/PayPreviews/Index.cshtml` (page **Next Pay of {name}**), `Payroll/Views/PayRuns/Statement.cshtml`,
`Payroll/Views/Shared/PayStatementLines.cshtml`. Routes `/Admin/payroll/employees/preview/{id}`,
`/Admin/payroll/pay-runs/statements/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `pay-1` | Pay Profile of Jamie Chen | Click **Preview the Next Pay**. In **Lines** highlight `US-MI-SIT Michigan income tax` and `US-MI-DETROIT-R Detroit income tax (resident)` with **Taxable wages** and **Amount**, then the federal lines. | The lines of Jamie's preview. |
| `pay-2` | Pay Profile of Marcus Hill, **Preview the Next Pay** | Highlight `US-MI-DETROIT-NR Detroit income tax (nonresident)`; no resident line. | Marcus's lines. |
| `pay-3` | Payroll, Pay Runs, *Detroit office pay*, **Open** on Jamie Chen in the Register | The paid statement: the same tax lines. Highlight the two Michigan lines and the employer line `US-MI-SUI`. | The statement's lines. |

### 08-w2: Form W-2, boxes 15 to 20

Source: `Payroll/Views/PayrollTaxFormSettings.Edit.cshtml` (card **Payroll** of the tax form editor),
`Payroll/Views/PayrollFilings/Details.cshtml`, `Payroll/Services/PayrollTaxFormDocuments.cs`,
`src/Core/CrestApps.OrchardCore.Payroll.Core/TaxForms/PayrollFilingSums.cs`. Routes `/Admin/taxation/tax-forms`,
`/Admin/payroll/filings/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `w2-1` | Menu Commerce, Taxation, Tax Forms; **Edit** on *Forms W-2 and W-3 (wage and tax statements)* | Scroll to the card **Payroll**; highlight the ticked box **List the income taxes below the country** and its hint. Leave without saving. | The checkbox. |
| `w2-2` | Menu Payroll, Liabilities and Filings, Filings; open the W-2 filing of 2026 | Card **Fields**: highlight the rows `16` *16 State wages, tips, etc.*, `17` *17 State income tax*, `18` *18 Local wages, tips, etc.*, `19` *19 Local income tax*. | The four rows. |
| `w2-3` | Same page, card **Statements of each person** | Click **PDF** on Jamie Chen. Show the W-2's state rows: `15 State` MI with the account id `MI-0000001`, boxes 16 and 17, then 18, 19 and `20 Locality name` DETROIT. | The state and local rows of the PDF. |

## Verify on screen

- `st-1`: the dialog title *Which kind of income tax rule?* and the card name **State income tax (withholding
  certificate)**; the method card's title is long: **United States state withholding certificate (annualized method)**.
- `st-5`: whether **The person's election applies** starts ticked on a new rule (the narration says "Tick"; if it is
  already ticked, highlight it).
- `city-1`: the kind is named **Flat rate** in the dialog and its card is **Rate**.
- `city-5`: the Verify action needs the permission *Verify income tax rules* (`admin` has it).
- `co-2`: the exact options of **Taxes** (the income tax categories): Income tax, Social insurance (pensionable
  earnings), Unemployment insurance (insurable earnings), Backup withholding (contractors). Whether a single-select
  **Taxes** list is what the row shows.
- `co-4`: Assigned Rates lists Michigan unemployment only after the registration is saved; *Texas unemployment (SUI)*
  from the sample is listed too.
- `ppl-1`: the team editor's card is **Payroll** and shows only to a user who manages payroll settings.
- `ppl-2`: the staff profile's **Pay** section asks for the password (card *Pay is private*, **Confirm Your
  Password**) before the Payroll card shows.
- `ppl-3`: the blocker text "Enter the tax election for US-MI." appears only once the state rule with **The person's
  election applies** exists and the company is registered in US-MI. The Detroit rules read the US-MI election, so no
  election is asked for US-MI-DETROIT.
- `ppl-4`: see "Possible bugs": on a US company the card shows the Form W-4 fields until the page comes back with
  US-MI typed. If that is still so, post the form once off camera with `US-MI` and **no day** (the page returns with
  "Give the day the election starts." and the state certificate's fields), then record `ppl-3` and `ppl-4` on that
  page; the validation message stays visible until Save.
- `pay-1`, `pay-2`: the line text is the tax code followed by the rule's name; Marcus must have the work site and the
  US-MI election (seed) or his preview has no Detroit line.
- `pay-3`: the run must be processed; the statement's status reads *Paid* or *Final, not fully paid*.
- `w2-2`: the four rows are filing fields of the W-2 form of the recipe; their amounts are the totals of both people.
- `w2-3`: the recorder may not be able to show a PDF. If it cannot, download the PDF, show its first page as an
  image in the clip, or turn `w2-3` into a slide; the narration stays as written.

## Docs fixes

- `user-manual/finance/income-tax.md`, "United States", last paragraph: "On each pay profile, add a **Tax election**
  for the state" does not say that the card is **New Tax Election** with **Jurisdiction and day**, nor the names of the
  certificate's fields as shown: **Exemptions (personal and dependents)**, **Exemptions for age or blindness**,
  **Head of household**, **Allowances (states that count allowances)**, **Extra withholding each pay period**,
  **Exempt from withholding**.
- Same page, step 5 of "Add an income tax rule": the fields are **Applies to** (Anyone who lives or works there,
  Residents only (home there), Nonresidents who work there), **Only one of the group** with **priority**, and
  **Election of**; the page gives them in lower case and without the options' wording.
- Same page: the state rule's amounts are labeled **Yearly wages at or under which nothing is withheld**, **Standard
  deduction**, **Head of household deduction**, **First exemption**, **Each further exemption**, **Each exemption for
  age or blindness**, **Most of the deducted taxes a year** and **Deducts the taxes**; the page names them loosely
  ("the no-tax threshold", "the exemption amounts").
- `user-manual/finance/payroll-employers.md`, "Set up your company", steps 5 to 8: card titles are Title Case
  (**Tax Registrations**, **Assigned Rates**, **Signatory and Contact**, **Funding Account**); the column is
  **Deposits**; the page does not say that a pay profile is "Not ready to pay" until the state election exists.
- `user-manual/finance/payroll-employers.md`, "Teams: ledger codes and work sites": the page does not say that the
  card needs the **Teams** feature, nor that the pay profile's **Work site** chooses the team.
- `user-manual/finance/payroll-filings.md`, "Prepare and file a form", step 3: boxes 15 and 20 print only on the
  person's PDF; the filing's page shows the totals 16 to 19 under **Fields**. The setting that turns the rows on,
  **List the income taxes below the country** on the tax form's **Payroll** card, is not mentioned.

## Possible bugs

- `Payroll.Core/Services/PayrollFilings.cs` (`TaxLiabilityService.ListAsync`): a jurisdiction's deposit schedule is the
  one of its first registration with a schedule set, whatever that registration's **Taxes** say. With the two `US-MI`
  rows of `co-2` (income tax on *Monthly (default)*, stored empty; unemployment on *Quarterly*), Michigan withholding
  falls in quarterly periods on Liabilities. The narration of `co-2` describes what the field is meant to do; the
  `payroll-liabilities-and-deposits` package lists the same bug.
- `Payroll/Drivers/PayProfileDisplayDriver.cs` (`ElectionsAsync`) and `Payroll/Views/PayProfileNewElection.Edit.cshtml`:
  the **New Tax Election** card always shows the fields of the company's **first** registration (Form W-4 for a
  company registered in US first). Typing `US-MI` under **Jurisdiction and day** does not change the fields, so the
  state certificate's Exemptions, Exemptions for age or blindness and Head of household cannot be entered: saving
  stores a US-MI election with only the values whose names both forms share (Allowances, Extra withholding, Exempt).
  The state fields appear only when the form is posted and comes back with an error (for example with no day).
  Confirmed on the check site (`/Admin/payroll/employees/edit/{id}`). The same card is used on My Pay's details page.
- `Payroll/Views/PayProfileNewElection.Edit.cshtml`: the jurisdiction list offers only the company's registrations
  and the person's earlier elections; nothing says which form a jurisdiction asks for until it is saved.
- `Payroll/Views/PayrollFilings/Details.cshtml`: **Statements of each person** shows only the first six boxes of a
  person, so a W-2's state and local amounts (boxes 15 to 20, `JurisdictionAmounts`) are never on the page, only in
  the PDF.
- `Taxation/Views/IncomeTaxRuleFields.Edit.cshtml`: **Jurisdiction**, **Collected by**, **Election of** and **Only
  one of the group** are free text; a typo such as `US-MI-DETRIOT` saves and the rule never applies, with no warning.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/income-tax.md`: the whole video at the end of "United States" (the
  paragraph on state and local taxes); chapter `state-rule` (03) and `city-rules` (04) with that paragraph.
- `src/CrestApps.Docs/docs/user-manual/finance/payroll-employers.md`: chapter `company` (05) on "Set up your company"
  (steps 5 to 8) and "Assigned rates"; chapter `people` (06) on "Teams: ledger codes and work sites".
- `src/CrestApps.Docs/docs/user-manual/finance/payroll-filings.md`: chapter `w2` (08) on "Prepare and file a form".
- `src/CrestApps.Docs/docs/modules/payroll.md`: the whole video on the section about jurisdictions and work sites.

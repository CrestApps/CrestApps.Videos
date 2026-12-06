# Shot list: Income Tax Rules

All paths of source files are relative to the CrestApps.OrchardCore repository root. `Taxation/` is
`src/Modules/CrestApps.OrchardCore.Taxation/`, `TaxCore/` is `src/Core/CrestApps.OrchardCore.Taxation.Core/`.

Fourth video of batch `2-02-payroll-setup`, recorded after `payroll-settings-teams-and-access` on the same site. It
leaves the rules as it found them, except that `US-FIT` ends up **Verified** (harmless for the later videos).

## Site

- The batch site of `payroll-pay-schedules-and-pay-codes/shots.md`: setup recipe **Blank**, site name **Contoso**,
  with **Payroll** `CrestApps.OrchardCore.Payroll` (turns on **Income Tax** `CrestApps.OrchardCore.Taxation.IncomeTax`,
  which turns on **Tax Tables** `CrestApps.OrchardCore.Taxation.Tables`), **United States Income Tax**
  `CrestApps.OrchardCore.Taxation.IncomeTax.UnitedStates`, **United States Payroll Filings**, **Bank Accounts** and
  **Teams** on. **Canada Income Tax** off (it adds Canadian kinds of rule to the dialog).
- **Recipes** `OrchardCore.Recipes` on (Tools, Recipes).
- The recipe **United States Income Tax: federal rules for 2026** was already run when the batch site was set up
  (the company video needs its jurisdiction `US`). Running it again in `rec-1` is harmless: the step
  `IncomeTaxRules` (`Taxation/Recipes/IncomeTaxRulesRecipeStep.cs`) finds each rule by its id (or its tax code and
  first day) and updates it, and the tax tables are matched by id, so nothing is doubled. It also resets the rules to
  **Not verified**, which `rec-4` says.
- The user `admin` holds **Manage income tax rules** and **Verify income tax rules**.

## Seed data

Before `03-recipe`, from the earlier videos: the eight federal rules of the recipe and `US-WA-SUI` *Washington
unemployment (SUI)* (seeded for the company video). Nothing else to add.

Made on camera, and removed again in `07-verify` (so the pay previews of the next videos are not changed):

| What | Values |
| --- | --- |
| Rule 1, kind **Flat rate** | Name `Washington paid family and medical leave`; Tax code `US-WA-PFML`; Jurisdiction `US-WA`; Income taxed **Social insurance (pensionable earnings)**; Kinds of income none; Paid by **The earner (withheld from pay)**; card **Rate**: Rate (%) `0.74`, Each payer has its own rate not ticked, Wage base `184500`, other amounts empty; card **When**: From `2026-01-01`, To empty, In use ticked |
| Rule 2, kind **Flat rate** (the version of `ver-1`) | The same with Rate (%) `0.80`, From `2026-07-01` (first typed as `2026-06-01` for `ver-2`); Rule 1 gets To `2026-06-30` |

After the take: both `US-WA-PFML` rows are deleted (one on camera in `ver-5`, the other off camera).

## Clips

### 03-recipe: The federal rules

Source: Tools, Recipes (`OrchardCore.Recipes`), `Taxation/Recipes/income-tax-united-states-2026.recipe.json`,
`Taxation/Views/IncomeTaxRules/Index.cshtml`, `Taxation/Views/Items/IncomeTaxRule.Fields.SummaryAdmin.cshtml`,
`Taxation/Views/Items/IncomeTaxRule.Tags.SummaryAdmin.cshtml`. Route `/Admin/taxation/income-tax-rules`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `rec-1` | Menu Tools, Recipes | Type `federal` in the page's filter (or scroll) to **United States Income Tax: federal rules for 2026**; highlight its description; click **Run**, confirm. | The message that the recipe ran. |
| `rec-2` | Menu Commerce, Taxation, Income Tax Rules (page **Income Tax Rules**) | Scroll the list slowly: `US-FIT` Federal income tax, `US-SS-EE` Social Security, `US-SS-ER` Social Security (employer), `US-MED-EE` Medicare, `US-MED-ER` Medicare (employer), `US-MED-ADD` Additional Medicare, `US-FUTA` Federal unemployment (FUTA), `US-BWH` Backup withholding (and `US-WA-SUI`). | The list. |
| `rec-3` | Same | On `US-SS-EE` hover the badges: *Flat rate* (tooltip Kind of rule), `US` (Jurisdiction), *Employee* (Paid by), `6.2 %` (Rate), the date (Applies). Type `medicare` in **Search**: three rows stay. Clear it. | The filtered list, then the full list. |
| `rec-4` | Same | Highlight the badge **Not verified** on a row and its tooltip ("Nobody has checked the rule ..."). | The tooltip. |

### 04-flat-rate: Add a flat rate rule

Source: `Taxation/Views/IncomeTaxRules/Index.cshtml` (dialog *Which kind of income tax rule?*),
`Taxation/Views/IncomeTaxRuleSource.Link.cshtml`, `Taxation/Views/IncomeTaxRules/Create.cshtml` (page **New Income Tax
Rule**), `Taxation/Views/IncomeTaxRuleFields.Edit.cshtml` (card **The Tax**), `Taxation/Views/IncomeTaxFlatRate.Edit.cshtml`
(card **Rate**), `Taxation/Views/IncomeTaxRuleWhen.Edit.cshtml` (card **When**), `Taxation/IncomeTaxStartup.cs` (the
kinds). Route `/Admin/taxation/income-tax-rules/create?source=FlatRate`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `flat-1` | **Income Tax Rules** | Click **Add Income Tax Rule**. In the dialog, highlight the cards *Flat rate*, *Share of another tax*, *Tax table or brackets*, *Fixed amount*, *Federal income tax (Form W-4)*, *State income tax (withholding certificate)*; click **Add** on **Flat rate**. | **New Income Tax Rule**, highlight **Kind of rule**. |
| `flat-2` | Card **The Tax** | **Name** `Washington paid family and medical leave`; **Tax code** `US-WA-PFML`; highlight the Tax code hint. | Two fields. |
| `flat-3` | Same | **Jurisdiction** `US-WA`; highlight the hint. | The field and hint. |
| `flat-4` | Same | Open **Income taxed** (Income tax; Social insurance (pensionable earnings); Unemployment insurance (insurable earnings); Backup withholding (contractors)), choose **Social insurance (pensionable earnings)**. Leave **Kinds of income** empty. Open **Paid by**, keep **The earner (withheld from pay)**. | The two lists. |
| `flat-5` | Card **Rate** | **Rate (%)** `0.74`. Highlight **Each payer has its own rate**, leave it unticked. | Rate typed. |
| `flat-6` | Same card | **Wage base** `184500`; highlight **Wage threshold**, **Yearly exemption**, **Yearly maximum** (and **Each exemption**) with their hints, empty. | The card. |
| `flat-7` | Card **When** | **From** `2026-01-01`; **To** empty; **In use** ticked. Click **Save**. | The list with `US-WA-PFML`, message "The income tax rule has been added." |

### 05-local: State and local taxes

Source: `Taxation/Views/IncomeTaxRuleFields.Edit.cshtml`. Route `/Admin/taxation/income-tax-rules/edit/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `loc-1` | **Edit** on `US-WA-PFML`, card **The Tax** | Highlight **Collected by** and **Not for people in** with their hints (empty). | The two fields. |
| `loc-2` | Same | Highlight **By where the person works** and its hint; open **Applies to** (Anyone who lives or works there; Residents only (home there); Nonresidents who work there), keep **Anyone who lives or works there**. | The list. |
| `loc-3` | Same | Highlight **Only one of the group** with **Group** and **priority** and the hint; then **Election of** and its hint. Leave all empty; click **Cancel**. | The list again. |

### 06-kinds: The other kinds of rule

Source: `Taxation/Views/IncomeTaxShareOfTax.Edit.cshtml` (card **Share of Another Tax**),
`Taxation/Views/IncomeTaxTable.Edit.cshtml` (card **Table**), `Taxation/Views/IncomeTaxTableSupplemental.Edit.cshtml`
(card **Bonuses and Commissions**), `Taxation/Views/IncomeTaxFixedAmount.Edit.cshtml` (card **Amount**),
`Taxation/Views/IncomeTaxWithholding.Edit.cshtml` (card **United States Form W-4 (percentage method)**),
`Taxation/Views/TaxTables/Index.cshtml`, `Taxation/Views/TaxTableFields.Edit.cshtml`,
`Taxation/Views/TaxTableRows.Edit.cshtml`. Routes `/Admin/taxation/income-tax-rules/create?source=...`,
`/Admin/taxation/tax-tables`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `kind-1` | **Add Income Tax Rule**, **Add** on *Share of another tax* | Card **Share of Another Tax**: highlight **Times** with "times the tax" and the tax code box, then **Yearly maximum**. Click **Cancel**. | The card. |
| `kind-2` | **Add Income Tax Rule**, **Add** on *Tax table or brackets* | Card **Table**: open **Worked out as** (Progressive, Threshold, Tax table lookup); open **Tax table** (the six federal tables); highlight **Work it out on a year's income** and its hint. | The card. |
| `kind-3` | Same page | Highlight **The person's election applies** and **Each allowance**; scroll to card **Bonuses and Commissions**: **Flat rate (%)**, **Rate over a year's amount (%)** over **Year's amount**. Click **Cancel**. | The bonuses card. |
| `kind-4` | **Add Income Tax Rule**, **Add** on *Fixed amount* | Card **Amount**: highlight **Each pay** and **Yearly maximum**. Click **Cancel**. | The card. |
| `kind-5` | **Edit** on `US-FIT` Federal income tax | Highlight **Kind of rule** *Federal income tax (Form W-4)*; scroll to the card **United States Form W-4 (percentage method)**: the six tables (Single or married filing separately, Married filing jointly, Head of household, each also "Step 2 checked"), then **Line 1g adjustment, married filing jointly**, **Line 1g adjustment, other statuses**. Click **Cancel**. | The method card. |
| `kind-6` | Menu Commerce, Taxation, Tables (page **Tax Tables**) | **Edit** on *US federal withholding 2026: single or married filing separately*: highlight **Effective from** and **Effective to** (empty), then the **Rows**: Minimum, Maximum, Rate (`0.1` on the second row), Fixed amount. Click **Cancel**. | The rows. |

### 07-verify: Versions and verifying

Source: `Taxation/Views/IncomeTaxRuleWhen.Edit.cshtml`, `TaxCore/Services/IncomeTaxRules.cs` (overlap message),
`Taxation/Views/Items/IncomeTaxRule.ActionsMenu.SummaryAdmin.cshtml` (Verify, Delete),
`Taxation/Controllers/IncomeTaxRulesController.cs` (`Verify`, `Delete`).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `ver-1` | **Edit** on `US-WA-PFML` | Card **When**: **To** `2026-06-30`, **Save**. **Add Income Tax Rule**, **Flat rate**: Name `Washington paid family and medical leave`, Tax code `US-WA-PFML`, Jurisdiction `US-WA`, Income taxed Social insurance, Rate (%) `0.80`, Wage base `184500`. | The second version, filled in. |
| `ver-2` | Same | **From** `2026-06-01`, **Save**: the page comes back with "Another version of US-WA-PFML is in effect on some of the same days (Washington paid family and medical leave). Give it a last day first." Change **From** to `2026-07-01`, **Save**. | The list with both versions and their dates. |
| `ver-3` | **Income Tax Rules** | On `US-FIT`, open **Actions**, click **Verify**; the dialog *Verify* ("Mark the income tax rule as checked ..."), confirm. Hover the badge **Verified**: tooltip "Verified by admin". | The tooltip. |
| `ver-4` | **Edit** on the second `US-WA-PFML` version | Clear **In use**, **Save**. Highlight its badges **Not verified** and **Off**. | The Off badge. |
| `ver-5` | **Income Tax Rules** | On that version open **Actions**, click **Delete**; the dialog *Delete* ("Delete the income tax rule? Pay already worked out keeps its taxes. ..."), confirm. | The list with one `US-WA-PFML` row. |

Off camera after the take: delete the first `US-WA-PFML` row too.

## Verify on screen

- `rec-1`: whether Tools, Recipes has a filter box; the confirmation the recipe page shows. Running the recipe a
  second time must not double the rows (it updates by id).
- `rec-3`: the order of the badges and their tooltips (Kind of rule, Jurisdiction, Paid by, Rate, Applies).
- `flat-1`: the kinds in the dialog depend on the features on: with Canada Income Tax off there are six. The kind is
  fixed once saved (the editor shows it as text).
- `flat-4`: the narration says "Income taxed is the tax category, such as unemployment insurance"; the field's list
  shows the four categories above.
- `loc-3`: **Only one of the group** is one label over two inputs (**Group**, **priority**, lower case on screen).
- `kind-2`: **Worked out as** lists only methods that read a table (Progressive, Threshold, Tax table lookup).
- `kind-5`: the method card title is **United States Form W-4 (percentage method)**; the narration says "United States
  Form W-4, percentage method".
- `ver-2`: the overlap message is shown as a validation error near **From**; the name in brackets is the other
  version's name.
- `ver-3`: Verify shows only to a user with **Verify income tax rules**; the tooltip may add "against {source}" when a
  source is given (the menu sends none).
- `ver-4`: editing a rule clears its verification; the second version was never verified, so it reads Not verified
  either way.

## Docs fixes

- `user-manual/finance/income-tax.md`, "Add an income tax rule": the dialog is titled *Which kind of income tax
  rule?* and the kind cannot be changed after saving; the card names are **The Tax**, **Rate**, **Share of Another
  Tax**, **Table**, **Bonuses and Commissions**, **Amount** and **When** (Title Case). Check the page's field names
  against `Taxation/Views/IncomeTaxRuleFields.Edit.cshtml` (Collected by, Not for people in, By where the person works,
  Applies to, Only one of the group, Election of, Income taxed, Kinds of income, Paid by).
- Same page, "Add an income tax rule": it does not say how a rate change is entered (a last day under **To** on the
  current version and a new version with the same tax code), nor that two versions in effect on the same day are
  refused ("Another version of ... is in effect on some of the same days").
- Same page, "Choose the provider and the least net pay": correct as it is; the video leaves the provider to the
  settings video.
- `modules/taxation.md`: the Tax Tables page is titled **Tax Tables** (menu **Tables**), and its rows are Minimum,
  Maximum, Rate (a fraction) and Fixed amount.

## Possible bugs

- `Taxation/Recipes/IncomeTaxRulesRecipeStep.cs`: running a country pack's recipe again overwrites the rules it
  matches, so a rate a payroll user corrected by hand (and verified) silently goes back to the recipe's value and
  loses its verification. Nothing on Tools, Recipes warns about it.
- `Taxation/Views/IncomeTaxRuleFields.Edit.cshtml`: **Only one of the group** puts a lower case "priority" label next to
  "Group" (the hidden label is "Priority").
- `Taxation/Views/TaxTableFields.Edit.cshtml`: the hint of **Name** says the name is "stored on tax lines" and "fixed
  after creation", while income tax rules reference a table by id; the federal tables of the recipe have no
  **Effective from**, so a table cannot be told apart by year in the rule's **Tax table** list except by its name.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/income-tax.md`: the whole video under the introduction; chapter
  `federal-rules` (03) on "United States" (under "Country packs"); `flat-rate` (04) on "Add an income tax rule";
  `verify` (07) on "Verify a rule".
- `src/CrestApps.Docs/docs/modules/taxation.md`: the whole video on "Income tax rules" (under "Income tax").

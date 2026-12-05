# Shot list: Payroll Company Setup

All paths of source files are relative to the CrestApps.OrchardCore repository root. Module folder:
`src/Modules/CrestApps.OrchardCore.Payroll` (below: `Payroll/`). Core: `src/Core/CrestApps.OrchardCore.Payroll.Core`.

Second video of batch `2-02-payroll-setup`, recorded on the site `payroll-pay-schedules-and-pay-codes` left.

## Site

- The site of `payroll-pay-schedules-and-pay-codes/shots.md`: setup recipe **Blank**, site name **Contoso**, with
  **Payroll** `CrestApps.OrchardCore.Payroll`, **United States Income Tax**
  `CrestApps.OrchardCore.Taxation.IncomeTax.UnitedStates`, **United States Payroll Filings**
  `CrestApps.OrchardCore.Payroll.UnitedStates`, **Bank Accounts** `CrestApps.OrchardCore.Banking` (without it the
  page has no **Funding Account** card) and **Teams** `CrestApps.OrchardCore.Teams` on.
- **Multiple Employers** `CrestApps.OrchardCore.Payroll.MultipleEmployers` must be **off**: with it on, the menu item
  is Employers and the first card is named Employer.
- **Canada Payroll Filings** off (it adds a **Canada** card to the page).
- Recipe **United States Income Tax: federal rules for 2026** (Tools, Recipes) already run: its rules give the
  jurisdiction `US` to the Jurisdiction list.
- Do **not** run the **Payroll sample** recipe: it adds the company as Contoso in Austin, Texas, and the page would
  open already filled in.

## Seed data

Expects from the first video: nothing on this page (the pay schedule and the 401K code are not shown here).

Before `03-company`, off camera, in this order:

| What | Where | Values |
| --- | --- | --- |
| Tax jurisdictions | Commerce, Taxation, Jurisdictions, **Add Tax Jurisdiction** | Name `United States`, Code `US`, Level Country, Country United States. Name `Washington`, Code `US-WA`, Level State, Country United States. (The Jurisdiction list of the page then reads `US (United States)` and `US-WA (Washington)`.) |
| Income tax rule | Commerce, Taxation, Income Tax Rules, **Add Income Tax Rule**, or the JSON below under Tools, Deployments, JSON Import | A flat rate rule: Name `Washington unemployment (SUI)`, Tax code `US-WA-SUI`, Jurisdiction `US-WA`, Income taxed Unemployment insurance, Paid by The payer (on top of pay), Rate (%) `1.2`, **Each payer has its own rate** ticked, Wage base `72800`, from `2026-01-01`, no end day, in use. |
| Bank account | Banking, Bank Accounts, **Add Bank Account** | Name `Contoso Operating`, Owner empty (one of the business's own accounts), Account holder `Contoso Ltd`, Account type Checking, Bank name `Woodgrove Bank`, Country `US`, Currency `USD`, Routing number `110000000`, Account number `000123456789`. |
| Company | Payroll, Management, Company | **Not saved yet**: the page must open with Name `Contoso` (the site name) and everything else empty. |

The rule as a recipe step (same shape as the Texas rule of `Payroll/Recipes/payroll-sample.recipe.json`; `ItemId` may
be left out, the step then matches by tax code and first day):

```json
{ "steps": [ { "name": "IncomeTaxRules", "Rules": [ { "TaxCode": "US-WA-SUI", "Name": "Washington unemployment (SUI)",
  "Jurisdiction": "US-WA", "Category": "Unemployment", "Payer": "Employer", "EffectiveFrom": "2026-01-01",
  "Enabled": true, "Source": "FlatRate", "Method": "Percentage", "Rate": 1.2, "PayerValue": "Rate",
  "WageBase": 72800 } ] } ] }
```

Typed on camera, and **left for the next videos** (the A4 pay profiles and the A5 pay runs need the saved company):

| Card | Values |
| --- | --- |
| Company | Name `Contoso`; Legal name `Contoso Ltd`; Employer tax id `12-3456789`; Country pack `US`; Currency `USD - US Dollar`; Logo empty |
| Signatory and Contact | Signatory: Name `Marcus Hill`, Title `Finance Director`. Payroll contact: Name `Priya Patel`, Email `priya.patel@example.com`, Phone `206-555-0142` |
| Tax Registrations | Row 1: Jurisdiction `US (United States)`, Agency `IRS`, Account id `12-3456789`, Deposits `Semi-weekly (US)`, Taxes `All taxes`. Row 2: Jurisdiction `US-WA (Washington)`, Agency `Employment Security Department`, Account id `000-123456-00-1`, Deposits `Quarterly`, Taxes `Unemployment insurance (insurable earnings)`. Where people work: `US-WA (Washington)` |
| Address | Country United States; Street address `100 Pine Street`; City `Seattle`; State Washington; ZIP code `98101` |
| Funding Account | Pay from `Contoso Operating` |
| Assigned Rates | Washington unemployment (SUI): From `2026-01-01`, Rate `0.95` |

## Clips

The cards are placed by `Payroll/Drivers/EmployerDisplayDriver.cs` (`Details`, `AddressAsync`) and
`Payroll/Drivers/EmployerFundingDisplayDriver.cs`. Order on screen (read on the check site): **Company**,
**Signatory and Contact**, **Tax Registrations**, **Assigned Rates**, **Address**, **Funding Account**. The narration
goes to Address and Funding Account before Assigned Rates, because the rates only list their taxes after a save:
`06-address` scrolls past the Assigned Rates card, and `07-rates` scrolls back up to it.

### 03-company: The company

Source: `Payroll/Views/Company/Index.cshtml`, `Payroll/Views/EmployerFields.Edit.cshtml` (card **Company**),
`Payroll/Controllers/CompanyController.cs`, `Payroll/Navigation/PayrollAdminMenu.cs`. Route: `/Admin/payroll/company`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `co-1` | Menu Payroll, Management, Company (page **Company**) | Highlight the text under the title ("The company that pays your staff: its name and tax ID printed on pay statements, checks and tax forms, its tax registrations and the bank account pay is sent from."). **Name** holds `Contoso`. Type **Legal name** `Contoso Ltd`; highlight its hint "Printed on statements, checks and forms. Empty for the name." | Name and Legal name. |
| `co-2` | Same, card **Company** | Type **Employer tax id** `12-3456789`, **Country pack** `US` (hint "Where the employer's taxes and forms come from, such as US."). Open **Currency** (a searchable list, placeholder Search currencies), type `usd`, choose `USD - US Dollar`. | The three fields filled in. |
| `co-3` | Same | Highlight **Logo** (placeholder `payroll/logo.png`) and its hint "A path in the media library, printed on statements and checks."; leave it empty. | The Logo field. |

### 04-contact: Signatory and contact

Source: `Payroll/Views/EmployerContact.Edit.cshtml` (card **Signatory and Contact**).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `sig-1` | Company, card **Signatory and Contact** | In **Signatory** type `Marcus Hill` in the box with the placeholder Name and `Finance Director` in the box Title; highlight the hint "Printed as the signatory of checks." | Both boxes filled in. |
| `sig-2` | Same | In **Payroll contact** type `Priya Patel` (Name), `priya.patel@example.com` (Email), `206-555-0142` (Phone). | The three boxes filled in. |

### 05-registrations: Tax registrations

Source: `Payroll/Views/EmployerRegistrations.Edit.cshtml` (card **Tax Registrations**),
`Payroll/Views/Shared/_EmployerRegistrationRow.cshtml`, `_PayrollRowRepeater.cshtml`; the lists come from
`EmployerDisplayDriver.JurisdictionOptionsAsync`, `DepositOptions`, `CategoryOptions`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `reg-1` | Company, card **Tax Registrations** | Highlight the first hint ("The employer's accounts with tax agencies. Rates an agency assigns, such as an unemployment insurance rate, go under Assigned Rates.") and the text "No tax registrations yet." Click **Add Registration**: a table appears with the columns **Jurisdiction**, **Agency**, **Account id**, **Deposits**, **Taxes** and one row. | The empty first row. |
| `reg-2` | Same | Row 1: **Jurisdiction** (first entry Choose…) `US (United States)`; **Agency** `IRS`; **Account id** `12-3456789`; open **Deposits** and hold (Monthly (default), Monthly, Semi-weekly (US), Quarterly, Quarterly, by the 15th (Canada), Twice a month (Canada), Four times a month (Canada), Once a year), choose `Semi-weekly (US)`. | Row 1 filled in. |
| `reg-3` | Same | Click **Add Registration** again. Row 2: `US-WA (Washington)`, `Employment Security Department`, `000-123456-00-1`, Deposits `Quarterly`; open **Taxes** and hold (All taxes, Income tax, Social insurance (pensionable earnings), Unemployment insurance (insurable earnings), Backup withholding (contractors)), choose `Unemployment insurance (insurable earnings)`. Point at `All taxes` on row 1. | Both rows. |
| `reg-4` | Same | Hover the trash button at the end of a row (tooltip **Remove**), do not click. Highlight the link **Manage tax jurisdictions** next to the button, and the text before it ("The jurisdictions are Taxation's tax jurisdictions, by code (such as US-MI), and the ones the income tax rules are for."). | The link. |
| `reg-5` | Same | Open **Where people work** (a searchable multiple list, empty text No jurisdiction), tick `US-WA (Washington)`; highlight the hint ("The tax jurisdictions of the place people work when their pay profile names no work site team or the team has no jurisdictions, such as a business with one location. A work site team's jurisdictions come first."). | US-WA chosen. |

### 06-address: Address and funding account

Source: `Payroll/Views/EmployerAddress.Edit.cshtml` (card **Address**; the fields are the shared address editor of the
Addresses module), `Payroll/Views/EmployerFunding.Edit.cshtml` (card **Funding Account**),
`Payroll/Handlers/EmployerFundingHandler.cs`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `adr-1` | Company, card **Address** (scroll past Assigned Rates) | Highlight "Printed on statements and checks." Choose **Country** United States; type **Street address** `100 Pine Street`, **City** `Seattle`, choose **State** Washington, type **ZIP code** `98101`. | The address filled in. |
| `adr-2` | Card **Funding Account** | Open **Pay from** (Not chosen yet, Contoso Operating), choose `Contoso Operating`; highlight the hint ("One of the business's own bank accounts (added under Banking > Bank Accounts with no owner): deposits are sent and paychecks drawn from it. Set up its bank file under the account."). | Pay from: Contoso Operating. |
| `adr-3` | Same | Click **Save**. The page reloads with the message "Your company's payroll details have been saved." | The message. |

### 07-rates: Assigned rates

Source: `Payroll/Views/EmployerTaxValues.Edit.cshtml` (card **Assigned Rates**),
`Payroll/Views/Shared/_EmployerTaxValueRow.cshtml`, `EmployerDisplayDriver.TaxValueEditorsAsync`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `rate-1` | Company, card **Assigned Rates** (scroll up) | Highlight the first hint ("Rates an agency gives this company for a tax, such as a state unemployment insurance rate. A pay run uses the one in effect on the pay date; without one, the tax rule's own rate applies."), then the tax: **Washington unemployment (SUI)**, the badge `US-WA-SUI`, and "Without a rate of its own, the tax is 1.2%." | The tax with its text. |
| `rate-2` | Same | Click **Add Rate**: a table **From / Rate** with one row. Set **From** `2026-01-01`, type **Rate** `0.95` (the box ends with `%`). | The row filled in. |
| `rate-3` | Same | Click **Add Rate** again to show a second row, set From `2027-01-01` and Rate `1.10`, hold, then remove that row with its trash button (the narration only describes it). | One row left. |
| `rate-4` | Same | Highlight the last hint of the card ("The taxes come from the income tax rules of the jurisdictions this company is registered in. Save after adding a registration to see its taxes.", link **Manage income tax rules**). Click **Save**; the message shows again and the rate is kept. | The saved rate. |

`08-use` is a slide chapter.

## Verify on screen

- `co-1`: on a company never saved, **Name** holds the site name (`CompanyController.FindAsync`).
- `co-2`: **Currency** is the searchable list when the site knows currency codes (it did on the check site: entries
  such as `USD - US Dollar`); otherwise a three-letter text box. A new company's Country pack and Currency may start
  filled from the site's payroll settings.
- `sig-1`, `sig-2`: the boxes have placeholders only (Name, Title, Email, Phone), no labels of their own.
- `reg-2`: the Jurisdiction entries read `CODE (Name)` when a tax jurisdiction with that code has a name, the bare
  code otherwise (the check site, with no tax jurisdictions, showed `US` and `US-TX`).
- `reg-4`: the link **Manage tax jurisdictions** shows to a user who may manage taxation; it opens in another tab.
- `adr-1`: the address labels (Street address, City, State, ZIP code) are those of the shared address editor for the
  United States, read on the check site; the second address line has no label. Other countries rename them.
- `adr-2`: the hint speaks of "Banking > Bank Accounts"; the narration says "Banking, Bank Accounts".
- `adr-3`: saving with an empty Pay from is allowed; an account that is closed, failed or owned by someone is refused
  with "Choose one of the business's own bank accounts that is open."
- `rate-1`: before the first save the card reads "No tax of this company's registered jurisdictions takes a rate of
  its own. A tax rule asks for one with Each payer has its own rate." After the save it lists the Washington rule.
  If it stays empty, check the rule is in use and its Jurisdiction is `US-WA`.
- `rate-2`: the rate is typed with a dot; a rate without its first day is refused ("Each rate of US-WA-SUI needs the
  day it starts.").
- `rate-4`: **Add Multiplier** shows only for a tax whose rule is a share of another tax with a multiplier per payer
  (Canada's employer EI premium); no such tax is on this site, so the button is only named.

## Docs fixes

- `user-manual/finance/payroll-employers.md`, "Set up your company": the cards are **Signatory and Contact**, **Tax
  Registrations**, **Assigned Rates** and **Funding Account** (the page writes them in sentence case). The steps
  put the Address before Assigned Rates; on screen Assigned Rates is above Address. The **Logo** field is not
  mentioned. Step 9 says "With Banking on": the feature is named **Bank Accounts** under Tools, Features.
- Same section, step 5: the **Deposits** list has eight entries (Monthly (default), Monthly, Semi-weekly (US),
  Quarterly, Quarterly, by the 15th (Canada), Twice a month (Canada), Four times a month (Canada), Once a year); the
  page only says "how often taxes are deposited".
- Same page, "Assigned rates": the heading and the card name are **Assigned Rates**; before a registration is saved
  the card shows a sentence, not an empty list (quote it).
- `modules/payroll.md`, "Multiple Employers": it says the filter is a `Field` on liabilities and year end and a
  `Card` on filings, which matches `PayrollFilingsController`; no fix. "Teams and settings" says the journal card is
  **Journal accounts**: the cards are **Journal Accounts** and **Pay Code and Tax Accounts**.

## Possible bugs

- `Payroll/Views/EmployerFields.Edit.cshtml`: the label is **Employer tax id** (and **Account id** in the
  registrations table) while the page's own introduction writes "tax ID"; labels elsewhere in the admin are Title
  Case.
- `Payroll/Views/EmployerFields.Edit.cshtml`: **Logo** is a free text path into the media library, with no media
  picker and no check that the file exists; a wrong path is only noticed on a printed statement or check.
- `Payroll/Views/EmployerTaxValues.Edit.cshtml`: the taxes of a registration added on the page appear only after a
  save, so setting up a company takes two saves; the card says so only in its last line.
- `Payroll/Views/EmployerRegistrations.Edit.cshtml`: the second hint of the card explains the Canadian accounts (CRA,
  Revenu Québec) to every company, including one whose country pack is US.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/payroll-employers.md`: the whole video under the introduction (before
  "Set up your company"). Chapters `company` (03), `registrations` (05) and `funding` (06) on "Set up your company";
  chapter `rates` (07) on "Assigned rates".
- `src/CrestApps.Docs/docs/modules/payroll.md`: the whole video on "The company" (under "Employers").

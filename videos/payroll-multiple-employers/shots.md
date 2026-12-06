# Shot list: Payroll for Multiple Employers

All paths of source files are relative to the CrestApps.OrchardCore repository root. Module folder:
`src/Modules/CrestApps.OrchardCore.Payroll` (below: `Payroll/`). Core: `src/Core/CrestApps.OrchardCore.Payroll.Core`
(below: `Core/`). Abstractions: `src/Abstractions/CrestApps.OrchardCore.Payroll.Abstractions` (below: `Abs/`).

**Last** video of batch `2-02-payroll-setup`: it turns on Multiple Employers, which changes the Company page, the pay
run and pay profile editors and the role editor of every other video of the batch.

## Site

- The batch site (setup recipe **Blank**, site name **Contoso**, see `payroll-pay-schedules-and-pay-codes/shots.md`)
  after every other video of the batch, with **Payroll**, **United States Income Tax**, **United States Payroll
  Filings**, **Bank Accounts**, **Teams** and **Notifications** on.
- Off camera, before `03-employers`, in this order:
  1. Tools, Features: turn on **Multiple Employers** `CrestApps.OrchardCore.Payroll.MultipleEmployers`. The menu item
     Payroll, Management, Company becomes **Employers**.
  2. Settings, Payroll, card **New Employers**: **Country pack** `US`, **Currency** `USD`, **Save**.
  3. Settings, Payroll, card **Calculation**: **Least net pay** empty (the pay items video clears it).
- Pay pages ask for the password (**Confirm Your Password**): confirm it off camera before `04-runs`; it holds for
  10 minutes, so confirm again if a take runs long.

## Seed data

Expects from the earlier videos: the company **Contoso** (Employer tax id `12-3456789`, registrations US and US-WA,
Funding Account *Contoso Operating*), the pay schedule **Every two weeks**, the staff members **Jamie Chen** (pay
profile with Contoso, ready to pay) and **Diego Ramirez** (P202, hourly 24.00, user `diego.ramirez`, no pay profile).

Off camera, before `03-employers`:

| What | Where | Values |
| --- | --- | --- |
| Bank account | Banking, Bank Accounts, **Add Bank Account** | Name `Contoso Logistics Operating`, Owner empty (the business), Account holder `Contoso Logistics LLC`, Account type Checking, Bank name `Woodgrove Bank`, Country `US`, Currency `USD`, Routing number `110000000`, Account number `000987654321` |
| Role | Access Control, Roles, **Add Role** | Name `Logistics Payroll Clerk`, description `Prepares the pay of Contoso Logistics`, no permission |
| Pay run of Contoso | Payroll, Pay Runs, **Add Pay Run** (after step 1 of Site, so it carries an employer) | Employer *Contoso*, Name empty, Pay schedule *Every two weeks*, **All staff on the pay schedule**, Type Regular, period and pay date empty. Leave it a draft. |

Typed on camera (`03-employers`), the employer **Contoso Logistics**:

| Card | Values |
| --- | --- |
| Employer | Name `Contoso Logistics`; Legal name `Contoso Logistics LLC`; Employer tax id `98-7654321`; Country pack `US` and Currency `USD - US Dollar` (prefilled); Logo empty; **Runs payroll** ticked |
| Signatory and Contact | Signatory: Name `Priya Patel`, Title `Payroll Manager`. Payroll contact: Name `Priya Patel`, Email `priya.patel@example.com`, Phone `253-555-0188` |
| Tax Registrations | Row 1: `US (United States)`, Agency `IRS`, Account id `98-7654321`, Deposits `Monthly`, Taxes `All taxes`. Row 2: `US-WA (Washington)`, Agency `Employment Security Department`, Account id `000-654321-00-2`, Deposits `Quarterly`, Taxes `Unemployment insurance (insurable earnings)`. Where people work: `US-WA (Washington)` |
| Address | Country United States; Street address `500 Harbor Way`; City `Tacoma`; State Washington; ZIP code `98402` |
| Funding Account | Pay from `Contoso Logistics Operating` |

Off camera, between `03-employers` and `04-runs`: Staff, All Staff, **Diego Ramirez**, Pay, **Add Pay Profile**:
Employer *Contoso Logistics*, Pay schedule *Every two weeks*, Worker type Employee, Paid overtime; Save; then tax id
`987-65-4321` (New tax id), Home Address `220 Pacific Avenue, Tacoma, WA 98402`, Net Pay row 1 *Check*, *What is left*,
Save. (Contoso Logistics is then in use by one pay profile, which `del-1` needs.)

Made on camera in `04-runs` and left on the site: a draft regular pay run of **Contoso Logistics** on *Every two
weeks*, all staff on the pay schedule. Made in `06-permissions`: the role `Logistics Payroll Clerk` with **Prepare pay
runs for Contoso Logistics** and **Manage pay profiles for Contoso Logistics**. Made in `07-inactive`: Contoso
Logistics with **Runs payroll** cleared (Inactive).

## Clips

### 03-employers: The employers list

Source: `Payroll/Navigation/PayrollAdminMenu.cs`, `Payroll/Controllers/EmployersController.cs`,
`Payroll/Views/Employers/Index.cshtml` (page **Employers**), `Payroll/Views/Items/Employer.Fields.SummaryAdmin.cshtml`,
`Employer.Tags.SummaryAdmin.cshtml` (badges **Your company**, country pack, currency, *n registrations*, **Inactive**),
`Payroll/Views/Employers/Create.cshtml` (page **New Employer**), `Payroll/Drivers/EmployerDisplayDriver.cs` (cards
**Employer**, **Signatory and Contact**, **Tax Registrations**, **Assigned Rates**, **Address**),
`Payroll/Views/EmployerFields.Edit.cshtml`, `Payroll/Drivers/EmployerFundingDisplayDriver.cs` (**Funding Account**),
`Payroll/Views/PayrollSettingsNewEmployer.Edit.cshtml`. Routes `/Admin/payroll/employers`, `/Admin/payroll/employers/create`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `emp-1` | Menu Payroll, Management, **Employers** | One row, **Contoso**, with *Contoso Ltd*, badges **Your company**, `US`, `USD`, *2 registrations*. Hover **Your company** to show its tooltip. | The list. |
| `emp-2` | Click **Add Employer** (page **New Employer**) | Card **Employer**: **Name** `Contoso Logistics`, **Legal name** `Contoso Logistics LLC`, **Employer tax id** `98-7654321`; highlight **Country pack**, **Currency** and **Logo**. | The card filled in. |
| `emp-3` | Same card | Highlight **Country pack** `US` and **Currency** USD (prefilled), then **Runs payroll** (ticked) and its hint. | Runs payroll. |
| `emp-4` | The other cards | Fill in **Signatory and Contact**, **Tax Registrations** (two rows with **Add Registration**; Where people work), **Address** and **Funding Account** with the values of Seed data, scrolling at a steady pace; click **Save** ("The employer has been added."). | The list with two employers. |

### 04-runs: Pay runs and pay profiles

Source: `Payroll/Drivers/PayRunDisplayDriver.cs` (`PayRunEmployerDisplayDriver`: field **Employer** on card **Pay
Run**, the employer badge on rows), `Payroll/Views/PayrollEmployer.Edit.cshtml`,
`Payroll/Views/PayrollEmployerSelect.Toolbar.cshtml` (**Every employer**), `Payroll/Views/PayRuns/Index.cshtml`,
`Payroll/Drivers/MultipleEmployersDisplayDrivers.cs` (`PayProfileEmployerDisplayDriver`),
`Payroll/Views/StaffPayrollCard.cshtml`, `Payroll/Drivers/StaffPayrollDisplayDriver.cs`. Routes `/Admin/payroll/pay-runs`,
`/Admin/payroll/pay-runs/create`, `/Admin/payroll/employees/edit/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `run-1` | Menu Payroll, Pay Runs; **Add Pay Run** | Card **Pay Run**: open **Employer** (Contoso, Contoso Logistics), highlight its hint, choose **Contoso Logistics**. Pay schedule *Every two weeks*, **All staff on the pay schedule**, Type Regular. Click **Add**. (The run's page opens; go back to Pay Runs.) | The run added. |
| `run-2` | Payroll, Pay Runs | Highlight the employer badge on each row (Contoso, Contoso Logistics); open the toolbar filter **Every employer**, choose **Contoso Logistics** (one row), then **Every employer** again. | Both runs. |
| `run-3` | Staff, All Staff, Jamie Chen, Pay, **Open** on the Contoso profile | Card **Pay Profile**: highlight **Employer** *Contoso* and its hint "The legal entity that employs and pays the person. A person has one pay profile with each employer." | The Employer field. |
| `run-4` | Back to Jamie Chen's **Pay** section | Card **Payroll**: the row is titled **Contoso** (the employer); highlight the **Add Pay Profile** button (Jamie has none with Contoso Logistics). Do not click it. | The Payroll card. |

### 05-filters: Liabilities, filings and year end

Source: `Payroll/Controllers/PayrollFilingsController.cs` (`FilterAsync`: Field on Liabilities and Year End, Card on
Filings), `Payroll/Views/PayrollFilings/Liabilities.cshtml`, `Index.cshtml`, `YearEnd.cshtml`,
`Payroll/Views/PayrollEmployerSelect.Field.cshtml`, `PayrollEmployerSelect.Card.cshtml`. Routes `/Admin/payroll/liabilities`,
`/Admin/payroll/filings`, `/Admin/payroll/year-end`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `fil-1` | Menu Payroll, Liabilities and Filings, Liabilities | Highlight the **Employer** list among the filters and the message "Choose the employer whose payroll taxes you want to see." Choose **Contoso** and show the page. | Contoso's liabilities (empty). |
| `fil-2` | Liabilities and Filings, **Filings**, then **Year End** | Filings: the **Employer** card with **Show**; choose Contoso Logistics, click **Show** (card **Prepare a filing** appears). Year End: highlight **Employer** next to **Year**. | Year End's filters. |

### 06-permissions: Permissions for each employer

Source: `Payroll/PayrollPermissionProvider.cs` (`PayrollEmployerPermissionProvider`), `Abs/PayrollPermissionTemplates.cs`
(names *Prepare pay runs for {0}*, group *Payroll: {1}*), `Abs/PayrollPermissions.cs`. Route `/Admin/Roles/Edit/{name}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `per-1` | Menu Access Control, Roles; **Edit** on `Logistics Payroll Clerk` | Scroll to the group **Payroll** (Manage payroll settings and employers, Manage pay profiles, Prepare pay runs, ...); then to the groups **Payroll: Contoso** and **Payroll: Contoso Logistics**. | The Contoso Logistics group. |
| `per-2` | Same page | Tick **Prepare pay runs for Contoso Logistics** and **Manage pay profiles for Contoso Logistics**. Click **Save**. | The saved role. |
| `per-3` | Same page, group **Payroll** | Highlight **View own pay**, **Manage own pay details**, **View the pay of managed staff** (no copy in the employer groups). | The three permissions. |

### 07-inactive: An employer that stops paying

Source: `Payroll/Controllers/EmployersController.cs` (`Delete`), `Payroll/Views/Items/Employer.ActionsMenu.SummaryAdmin.cshtml`,
`Core/Services/PayProfileServices.cs` (`PayProfileUsage`), `Payroll/Views/EmployerFields.Edit.cshtml` (**Runs payroll**).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `del-1` | Payroll, Management, Employers | Open the **Actions** menu of Contoso Logistics, click **Delete**, confirm the dialog. Highlight the error "It is in use and can't be removed: one pay profile. Make it inactive instead." | The error. |
| `del-2` | **Edit** on Contoso Logistics | Clear **Runs payroll**, click **Save**. The row carries the badge **Inactive**. | The Inactive badge. |

## Verify on screen

- `emp-1`: the legal name shows next to the name only when it differs (*Contoso Ltd*).
- `emp-3`: Country pack and Currency start from **New Employers** only on a new employer, and only when the card was
  saved (Seed step 2); the narration says so.
- `run-1`: creating the run opens its page and asks for the password if the 10 minutes have passed. If the Employer
  list is not first on the card, adjust the highlight.
- `run-4`: **Add Pay Profile** shows because Contoso Logistics is active and Jamie has no profile with it.
- `fil-2`: the Filings employer card's button is **Show**; Year End's employer list sits next to **Year** and **Show**.
- `per-1`: the role editor groups permissions by category: the per-employer copies are under **Payroll: Contoso** and
  **Payroll: Contoso Logistics** (`Abs/PayrollPermissionTemplates.cs`, category "Payroll: {1}"). The menu path of
  roles may be Access Control, Roles or Security, Roles: follow the screen.
- `del-1`: the exact error text is `"It is in use and can't be removed: {0}. Make it inactive instead."` with "one pay
  profile" (Diego Ramirez's).

## Docs fixes

- `user-manual/finance/payroll-employers.md`, "Pay the people of more than one employer": the button is **Add
  Employer** (Title Case); the page does not mention the badges (**Your company**, **Inactive**), nor that the
  Filings page's filter is a card with **Show** while Liabilities and Year End have a list.
- Same page, "Give payroll staff access": "Run **Payroll: sample roles** under **Configuration** → **Recipes**": the
  menu is **Tools** → **Recipes**.
- Same page: the role editor's per-employer group is **Payroll: Contoso** (correct), and the permission names read
  "... for Contoso" (correct); it does not say that **View the pay of managed staff** also has no copy per employer.

## Possible bugs

- `Payroll/Views/PayrollFilings/Index.cshtml` and `YearEnd.cshtml`: with Multiple Employers on and no employer
  chosen, the pages show only the employer filter, with no sentence (Liabilities says "Choose the employer whose
  payroll taxes you want to see.").
- `Payroll/Views/PayrollFilings/Index.cshtml`: the card header **Prepare a filing** is sentence case among Title Case
  admin labels.
- `Payroll/Views/PayrollSettingsNewEmployer.Edit.cshtml`: **Country pack** and **Currency** are free text boxes,
  while the employer editor offers a currency picker; a typo such as `UDS` is saved and copied to new employers.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/payroll-employers.md`: the whole video on "Pay the people of more than
  one employer"; chapter `permissions` (06) on "Give payroll staff access".
- `src/CrestApps.Docs/docs/modules/payroll.md`: the whole video on "Multiple Employers" (under "Employers"); chapter
  `permissions` (06) on "Permissions per employer".

# Shot list: Payroll, Pay Profiles

All paths of source files are relative to the CrestApps.OrchardCore repository root. `Payroll/` is
`src/Modules/CrestApps.OrchardCore.Payroll/`, `Staff/` is `src/Modules/CrestApps.OrchardCore.Staff/`.

Fifth video of batch `2-02-payroll-setup`, recorded on the site the first four videos left
(`payroll-pay-schedules-and-pay-codes`, `payroll-company-setup`, `payroll-settings-teams-and-access`,
`income-tax-rules`). The next video, `payroll-tax-elections-and-pay-distribution`, continues on Jamie Chen's profile.

## Site

- The batch site of `payroll-pay-schedules-and-pay-codes/shots.md`: setup recipe **Blank**, site name **Contoso**, with
  **Payroll** `CrestApps.OrchardCore.Payroll` (turns on Pay Setup, **Staff** `CrestApps.OrchardCore.Staff`, **Staff
  Compensation** `CrestApps.OrchardCore.Staff.Compensation`, Approvals, Addresses, Income Tax and Tax Forms), **United
  States Income Tax** `CrestApps.OrchardCore.Taxation.IncomeTax.UnitedStates`, **United States Payroll Filings**
  `CrestApps.OrchardCore.Payroll.UnitedStates`, **Bank Accounts** `CrestApps.OrchardCore.Banking` and **Teams**
  `CrestApps.OrchardCore.Teams` on.
- **Multiple Employers** off (with it on, the new profile asks for an **Employer** and the Payroll card shows the
  employer's name instead of "Pay profile").
- **Garnishments** and **My Pay** may be on or off; they change nothing on these screens.
- Needed from the earlier videos: the pay schedule **Every two weeks** (first video), the saved company **Contoso**
  with the registrations `US` (All taxes) and `US-WA` (second video), the federal rules of 2026 (recipe, fourth
  video), the team **Seattle Office** (third video). Without the US registration and the federal rules, the yellow
  box does not ask for a tax election.
- Every page that shows pay asks for the password once (page **Confirm Your Password**, field **Your password**,
  button **Confirm**); it then holds for 10 minutes. `add-1` shows it on camera; confirm again off camera before a
  later clip if more than 10 minutes have passed.

## Seed data

Before `03-add`, off camera, in this order:

| What | Where | Values |
| --- | --- | --- |
| Users | Access Control, Users, **Add User** | `jamie.chen` (`jamie.chen@example.com`) and `diego.ramirez` (`diego.ramirez@example.com`), role **Staff**, password `Password1!` |
| Staff member | Staff, All Staff, **Add Staff Member** | **Jamie Chen**: Employee number `P201`, Job title `Account manager`, User account `jamie.chen`. Card **Pay** (Staff Compensation): Pay type **Salary**, **Add New Salary**: Yearly amount `65000`, Starting on `2026-01-01` |
| Staff member | Same | **Diego Ramirez**: Employee number `P202`, Job title `Warehouse associate`, User account `diego.ramirez`. Card **Pay**: Pay type **Hourly**, **Add New Rate**: Rate `24.00`, Starting on `2026-01-01`, For work *All work* |
| Pay profile of Diego Ramirez | Diego's profile, section **Pay**, card **Payroll**, **Add Pay Profile** | Pay schedule `Every two weeks`, Worker type `Employee`, Overtime `Paid overtime`, **Save**; then **New tax id** `987-65-4321`, **Save**. Nothing else (Diego stays not ready to pay; he is only there so the duplicate warning of `tax-2` names him) |

Jamie Chen has **no pay profile** before `03-add`: the Payroll card reads "Not paid through payroll yet."

Typed on camera, and **left for the next video**:

| Card | Values |
| --- | --- |
| Pay Profile | Staff member `Jamie Chen`; Pay schedule `Every two weeks`; Worker type `Employee`; Overtime `Exempt from overtime`; Status `Active`; Legal name `Jamie L. Chen`; Work site `Seattle Office`; Retro pay from empty; Paid a tipped wage and Withhold on a contractor's payments not ticked |
| Tax ID | `987-65-4320` (first typed as `987-65-4321` to show the warning, then replaced) |
| Where the Cost Goes | Department empty (None); Activity and Job empty |
| Home Address | Country United States; Street address `2200 Westlake Avenue`; City `Seattle`; State Washington; ZIP code `98121` |

Jamie's profile is left **without a tax election and without net pay**: the yellow box still lists "Enter the tax
election for US." and "Choose how net pay is paid: a bank account or a check." The next video adds both.

## Clips

### 03-add: Add a pay profile

Source: `Staff/Views/StaffPayConfirmation.cshtml` (card *Pay is private*),
`src/Modules/CrestApps.OrchardCore.Users/Views/PasswordConfirmation/Index.cshtml` (page **Confirm Your Password**),
`Staff/Views/StaffProfilePay.cshtml`, `Payroll/Views/StaffPayrollCard.cshtml`,
`Payroll/Drivers/StaffPayrollDisplayDriver.cs`, `Payroll/Views/PayProfiles/Create.cshtml` (page **New Pay Profile**),
`Payroll/Views/PayProfileFields.Edit.cshtml`. Routes `/Admin/payroll/employees/create?staffMemberId=...`, then
`/Admin/payroll/employees/edit/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `add-1` | Menu Staff, All Staff; open **Jamie Chen** | Click the section **Pay**. Highlight *Pay is private* and its line. Click **Confirm Your Password**; on **Confirm Your Password** type the password in **Your password**, click **Confirm**. | The Pay section, open. |
| `add-2` | Same section | Highlight the card **Pay** (Yearly salary today 65,000). Scroll to the card **Payroll**: "Not paid through payroll yet." Click **Add Pay Profile**. | The page **New Pay Profile**. |
| `add-3` | **New Pay Profile**, card **Pay Profile** | Highlight **Staff member** (Jamie Chen, filled in). Open **Pay schedule**, choose `Every two weeks`. | Schedule chosen. |
| `add-4` | Same card | Open **Worker type** (Employee; Contractor (no withholding unless backup withholding applies)), keep **Employee**. Open **Overtime**, choose **Exempt from overtime**. | The three choices. |
| `add-5` | Same page | Click **Save**. The page **Pay Profile of Jamie Chen** opens. Highlight the alert **Not ready to pay:** with its three lines: "Enter the tax id.", "Enter the tax election for US.", "Choose how net pay is paid: a bank account or a check." | The yellow box. |

### 04-profile: The Pay Profile and Pay cards

Source: `Payroll/Views/PayProfileFields.Edit.cshtml`, `Payroll/Views/PayProfilePay.Edit.cshtml`,
`Payroll/Drivers/PayProfilePayDisplayDriver.cs`. Route `/Admin/payroll/employees/edit/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `prof-1` | **Pay Profile of Jamie Chen**, card **Pay Profile** | Highlight **Paid a tipped wage** and its hint; leave it unticked. | The checkbox and hint. |
| `prof-2` | Same card | Highlight **Withhold on a contractor's payments** and its hint; leave it unticked. | The checkbox and hint. |
| `prof-3` | Same card | Open **Status** (Active, On leave, Terminated), keep **Active**. **Legal name** `Jamie L. Chen`. | Status and legal name. |
| `prof-4` | Same card | Open **Work site**, choose `Seattle Office`; highlight its hint. Highlight **Retro pay from**, leave it empty. | Work site chosen. |
| `prof-5` | Card **Pay** | Highlight **Pay type** Salary and **Yearly salary** 65,000 "since" 1/1/2026; hover **Change Pay** and its line ("Pay is changed on the staff member, ..."). Do not click it. | The Pay card. |

### 05-tax-id: The tax id

Source: `Payroll/Views/PayProfileTaxId.Edit.cshtml` (card **Tax ID**), `Payroll/Views/PayProfiles/TaxId.cshtml`
(page **Tax Id of {name}**), `Payroll/Controllers/PayProfilesController.cs` (`TaxId`). Routes
`/Admin/payroll/employees/edit/{id}`, `/Admin/payroll/employees/tax-id/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `tax-1` | Card **Tax ID** | **On file** reads *None yet*. Type `987-65-4321` in **New tax id** (highlight the hint "Kept protected: ..."). Click **Save**. | The saved page. |
| `tax-2` | Same card | **On file** shows the last characters. Highlight the warning "The same tax id is on file for: Diego Ramirez." | The warning. |
| `tax-3` | Same card | Click **Show the Full Number**. Page **Tax Id of Jamie Chen**: the number and "This view was recorded. Don't copy the number anywhere it isn't needed." | The full number page. |
| `tax-4` | Same page, then the profile | Click **Back to the Pay Profile**. Type `987-65-4320` in **New tax id**, **Save**: the warning is gone. Highlight **Remove the tax id** without ticking it. | The card without the warning. |

### 06-address: Cost and home address

Source: `Payroll/Views/PayProfileAllocation.Edit.cshtml` (card **Where the Cost Goes**),
`Payroll/Views/PayProfileAddress.Edit.cshtml` (card **Home Address**),
`src/Modules/CrestApps.OrchardCore.Addresses/Views/AddressEditor.cshtml`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `adr-1` | Card **Where the Cost Goes** | Open **Department** (None and the site's departments), keep None. Highlight **Activity and job** (Activity, Job) and the hint "Used when an input says nothing about where its cost goes." | The card. |
| `adr-2` | Card **Home Address** | Highlight "For taxes and forms." Country `United States`; Street address `2200 Westlake Avenue`; City `Seattle`; State `Washington`; ZIP code `98121`. Click **Save**. | Saved, message "The pay profile has been updated." or the like, the yellow box with two lines left. |

### 07-ready: Ready to pay

Source: `Payroll/Views/StaffPayrollCard.cshtml`, `Payroll/Views/PayProfileFields.Edit.cshtml`,
`Payroll/Views/PayrollSettings.Edit.cshtml` (setting named in `rdy-3`).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `rdy-1` | Staff, All Staff, Jamie Chen, section **Pay**, card **Payroll** | Highlight the row **Pay profile** with the badges `Every two weeks`, `Employee` and the end of the tax id; hover **Open**. | The card's row. |
| `rdy-2` | Same card | Highlight the two remaining lines (tax election, net pay). Cut to Diego Ramirez's card (four lines missing) only if needed; do not show any profile as Ready to pay (the next video does). | The list under the row. |
| `rdy-3` | Click **Open**, card **Pay Profile** | Open **Status** and point at **Terminated** without choosing it (Esc). Then show Settings, Payroll, card **Separation of Duties**, highlight **People may change their own pay in the admin pages** (unticked); do not save. | The setting. |

## Verify on screen

- `add-1`: the Pay section's card text: *Pay is private* / "Confirm your password to see pay details and pay
  statements." and the button **Confirm Your Password** (Staff module). Whether the Pay section asks again for an
  admin viewing someone else's pay within 10 minutes (it should not).
- `add-3`: on **New Pay Profile** reached from the card, **Staff member** is filled in and may be read-only.
- `add-5`: the three blocker lines exactly, and their order. "Enter the tax election for US." appears only with the US
  registration and the federal rule *Federal income tax* (`US-FIT`, The person's election applies) in use.
- `prof-5`: the Pay card text "since {date}" and whether **Change Pay** opens the staff member's editor.
- `tax-2`: the duplicate warning shows right after saving the duplicate number (it is drawn by the card); if it is
  not there, reopen the profile.
- `tax-3`: **Show the Full Number** shows only with **View full tax ids** (admin has it). The page title is
  **Tax Id of Jamie Chen** while the card is **Tax ID** (see Possible bugs).
- `tax-4`: whether **Remove the tax id** is a checkbox or a button.
- `adr-2`: the address labels come from the address format of the chosen country (US: Street address, City, State,
  ZIP code); the success message text after Save.
- `rdy-3`: the narration says "Nobody changes their own pay profile on these pages, unless Settings, Payroll allows
  it": the setting's label is **People may change their own pay in the admin pages**.

## Docs fixes

- `user-manual/finance/payroll-employees.md`, table at the top: the permissions are **View pay profiles** and **View
  full tax ids** (the page writes "See pay profiles", "See full tax ids").
- Same page, "Add a pay profile", step 1: the button is **Add Pay Profile**; step 2: **Employer** is asked only with
  Multiple Employers on.
- Same page, "See a full tax id": the link is **Show the Full Number**; the page it opens says "This view was
  recorded." and has **Back to the Pay Profile**.
- Same page, "Pay items": **Pay Items** is a button at the top of the pay profile's page only; the Payroll card's row
  has only **Open**.
- Same page, "Fill in what is missing": the blocker for the rate reads "Enter the salary in the staff member's Pay
  card." / "Enter a pay rate in the staff member's Pay card."; the page does not mention the cards **Where the Cost
  Goes** (Department, Activity and job) and the fields Status, Legal name, Work site and Retro pay from.

## Possible bugs

- `Payroll/Views/PayProfiles/TaxId.cshtml`: the page title is "Tax Id of {0}" while the card is **Tax ID** and the
  Payroll card's tooltip "Tax id": three spellings of one label.
- `Payroll/Views/PayProfiles/Edit.cshtml` and `Create.cshtml`: **Cancel** links to `asp-route-action="Index"` of
  `PayProfilesController`, which has no Index action: the link is likely dead or goes to the wrong page. Cancel
  should go back to the staff member's Pay section.
- `Payroll/Views/Items/EmployeePayProfile.ActionsMenu.SummaryAdmin.cshtml`: the **Delete** action of a pay profile
  is drawn only in the SummaryAdmin display, and no page lists pay profiles in that display, so a profile added by
  mistake cannot be deleted from the admin.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/payroll-employees.md`: the whole video under the introduction (before
  "Add a pay profile"); chapter `add` (03) on "Add a pay profile"; `tax-id` (05) on "See a full tax id"; `ready` (07)
  on "Fill in what is missing".
- `src/CrestApps.Docs/docs/modules/payroll.md`: the whole video on the section about pay profiles.

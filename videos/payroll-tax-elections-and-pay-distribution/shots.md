# Shot list: Payroll, Tax Elections and Net Pay

All paths of source files are relative to the CrestApps.OrchardCore repository root. Module folder:
`src/Modules/CrestApps.OrchardCore.Payroll` (below: `Payroll/`). Core: `src/Core/CrestApps.OrchardCore.Payroll.Core`
(below: `Core/`). Taxation core: `src/Core/CrestApps.OrchardCore.Taxation.Core` (below: `TaxCore/`).

Sixth video of batch `2-02-payroll-setup`, recorded on the site the first five videos left (record order:
`payroll-pay-schedules-and-pay-codes`, `payroll-company-setup`, `payroll-settings-teams-and-access`,
`income-tax-rules`, `payroll-pay-profiles`, **this one**, `payroll-pay-items`, `payroll-multiple-employers`).

## Site

- The batch site of `payroll-pay-schedules-and-pay-codes/shots.md`: setup recipe **Blank**, site name **Contoso**,
  user `admin`, with **Payroll** `CrestApps.OrchardCore.Payroll`, **United States Income Tax**
  `CrestApps.OrchardCore.Taxation.IncomeTax.UnitedStates`, **United States Payroll Filings**
  `CrestApps.OrchardCore.Payroll.UnitedStates`, **Bank Accounts** `CrestApps.OrchardCore.Banking` (without it the
  Net Pay card has no bank accounts to offer) and **Teams** on.
- One more feature for this video: **Notifications** `OrchardCore.Notifications` (the notice of `rdy-2`). It changes
  nothing on the screens of the other videos except the bell in the top bar.
- **Multiple Employers** off (it adds an Employer field to the Pay Profile card). **My Pay** off: `rdy-3` only names it.
- Recipe **United States Income Tax: federal rules for 2026** already run (by the earlier videos): the federal income
  tax rule reads a Form W-4 election, so the yellow box asks for the election for US.
- Record while 2026 dates are current (the rules end on 31 December 2026).
- The staff profile's **Pay** section and the pay profile page ask for the password (page **Confirm Your Password**):
  confirm it off camera before the first clip; it holds for 10 minutes.

## Seed data

Expects from `payroll-pay-profiles`: the staff member **Jamie Chen** (P201, salary 65,000 a year, user `jamie.chen`)
with a pay profile: Pay schedule *Every two weeks*, Employee, tax id `987-65-4320`, home address in Seattle, WA, **no
tax election and no Net Pay row**. Its yellow box reads **Not ready to pay:** with "Enter the tax election for US."
and "Choose how net pay is paid: a bank account or a check." (and nothing else). The company Contoso is registered in
`US` and `US-WA` (`payroll-company-setup`).

Before `05-net-pay`, off camera (Banking, Bank Accounts, **Add Bank Account**; then **Edit**, card **Verification**):

| Name | Owner | Account holder | Account type | Bank name | Country | Currency | Routing number | Account number | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `Jamie checking` | Jamie Chen (staff member) | `Jamie Chen` | Checking | `Woodgrove Bank` | `US` | `USD` | `110000000` | `000111222333` | **Verified** |
| `Jamie savings` | Jamie Chen (staff member) | `Jamie Chen` | Savings | `Woodgrove Bank` | `US` | `USD` | `110000000` | `000444555666` | **Verified** |

Typed on camera, and **left for the next videos** (`payroll-pay-items` previews this pay):

| Card | Values |
| --- | --- |
| New Tax Election (first) | Jurisdiction `US`, From `2026-01-01`; Form year *2020 or later*; Filing status (Step 1c) *Single or married filing separately*; everything else empty or unticked |
| New Tax Election (second, `04-change`) | Jurisdiction `US`, From `2026-07-01`; Form year *2020 or later*; Filing status *Married filing jointly or qualifying surviving spouse*; Dependents and other credits, a year (Step 3) `2000` |
| Net Pay | Row 1: Paid by *Deposit*, Bank account *Jamie savings (Verified)*, Takes *An amount*, Amount or % `200`. Row 2: Paid by *Deposit*, Bank account *Jamie checking (Verified)*, Takes *What is left* |

## Clips

### 03-election: Enter a tax election

Source: `Payroll/Views/PayProfiles/Edit.cshtml` (page **Pay Profile of {name}**), `Payroll/Views/PayProfileFields.Edit.cshtml`
(the box **Not ready to pay:**), `Payroll/Views/PayProfileNewElection.Edit.cshtml` (card **New Tax Election**),
`Payroll/Views/PayProfileElections.Edit.cshtml` (card **Tax Elections**), `Payroll/Drivers/PayProfileDisplayDriver.cs`
(`ElectionsAsync`), `TaxCore/UnitedStates/UnitedStatesFormW4.cs` (the field labels). Route
`/Admin/payroll/employees/edit/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `el-1` | Staff, All Staff, Jamie Chen, **Pay**, card **Payroll**, **Open** (page **Pay Profile of Jamie Chen**) | Highlight "Enter the tax election for US." in the yellow box. Scroll to the card **New Tax Election**; highlight its hint. Under **Jurisdiction and day**, click the text box (the list offers `US` and `US-WA`), type `US`; in the date box enter `2026-01-01`. | Jurisdiction and day filled in. |
| `el-2` | Same card | **Form year**: open the list (*2020 or later*, *2019 or earlier (allowances)*), choose *2020 or later*. **Filing status (Step 1c)**: open it, choose *Single or married filing separately*. | The two lists chosen. |
| `el-3` | Same card | Highlight, without typing: **Multiple jobs or spouse works (Step 2c)**, **Dependents and other credits, a year (Step 3)**, **Other income, a year (Step 4a)**, **Deductions, a year (Step 4b)**. | The four fields. |
| `el-4` | Same card | Highlight **Extra withholding each pay period (Step 4c)**, **Allowances (form from 2019 or earlier)**, **Exempt from withholding**, **Nonresident alien**. | The last fields. |
| `el-5` | Bottom of the page | Click **Save**. Scroll to the card **Tax Elections**: one row `US`, 1/1/2026, "Form year: 2020 · Filing status (Step 1c): Single · Multiple jobs or spouse works (Step 2c): No · ..." and the time and `admin` under **Entered**. | The row in Tax Elections. |

### 04-change: Change an election

Source: as `03-election`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `chg-1` | Same page, card **New Tax Election** | **Jurisdiction and day** `US`, `2026-07-01`; Form year *2020 or later*; Filing status *Married filing jointly or qualifying surviving spouse*; **Dependents and other credits, a year (Step 3)** `2000`. Click **Save**. | The saved page. |
| `chg-2` | Card **Tax Elections** | Highlight the two `US` rows: 7/1/2026 above 1/1/2026. | Both rows. |
| `chg-3` | Card **New Tax Election** | Click into **Jurisdiction and day** so the list opens (`US`, `US-WA`); highlight it, then press Escape and leave it empty. | The open list. |

### 05-net-pay: Where net pay goes

Source: `Payroll/Views/PayProfileDistribution.Edit.cshtml` (card **Net Pay**), `Payroll/Drivers/PayProfileDisplayDriver.cs`
(`DistributionAsync`, `ReadDistribution`), `Core/Services/PayProfileServices.cs` (`DistributionProblems`),
`Payroll/Handlers/PayProfileAccountHandler.cs`; Banking list `src/Modules/CrestApps.OrchardCore.Banking/Views/BankAccounts/Index.cshtml`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `net-1` | Menu Banking, Bank Accounts (page **Bank Accounts**) | Highlight the rows `Jamie checking` and `Jamie savings` with their badge **Verified**; open **Edit** on `Jamie checking` and highlight **Owner** (Jamie Chen); go back without saving. | The Owner field. |
| `net-2` | Pay Profile of Jamie Chen, card **Net Pay** | Highlight the hint. Row 1: **Paid by** *Deposit*; **Bank account**: open the list (`Jamie checking (Verified)`, `Jamie savings (Verified)`), choose *Jamie savings (Verified)*. | Row 1, first two columns. |
| `net-3` | Same row | **Takes**: open the list (What is left, An amount, A percent), choose **An amount**; **Amount or %** `200`. | Row 1 filled in. |
| `net-4` | Row 2 | **Paid by** *Deposit*, **Bank account** *Jamie checking (Verified)*, **Takes** *What is left*. | Two rows. |
| `net-5` | Same card | Open **Paid by** of the next empty row to show **Check** and **(none)**; leave it *(none)*. Click **Save**. | The saved page with the two rows. |
| `net-6` | Same card | Change row 1's **Takes** to *What is left* and click **Save**: the page comes back with "The last row takes what is left, and only the last row does." Highlight it. Then reopen the profile from the staff profile (nothing was saved), so the next clip starts clean. | The message. |

### 06-ready: Ready, and what the person is told

Source: `Payroll/Views/PayProfileFields.Edit.cshtml`, `Payroll/Views/StaffPayrollCard.cshtml`,
`Core/Services/PayDetailsChangedNotificationObserver.cs`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `rdy-1` | Pay Profile of Jamie Chen, top | The green box **Ready to pay.** Highlight it. | The green box. |
| `rdy-2` | Same page | Hold on the Tax Elections and Net Pay cards (scroll slowly). Optional, if the lane can sign in as `jamie.chen` off camera and back: show Jamie's bell with *Your tax election was changed* and *Where your pay goes was changed*. | The cards (or the bell). |
| `rdy-3` | Staff, All Staff, Jamie Chen, **Pay** | The card **Payroll** with the profile, Employee, the end of the tax id and **Ready to pay.** | The staff card. |

## Verify on screen

- `el-1`: the jurisdiction box is a text box with a list (`datalist`); the browser shows the list on click or typing.
  The fields shown are those of the company's first registration (Form W-4 for `US`), so they are right here.
- `el-5`: the **Election** column shows the stored values with labels, joined by " · "; booleans read Yes or No.
- `net-1`: the owner shows on the bank account editor under **Owner** ("Whose account"); the badge in the list is
  **Verified**. If **Status** cannot be chosen on **Add Bank Account**, set it on **Edit**, card **Verification**.
- `net-6`: where the message shows (validation summary at the top or under the card). If the form accepts the split,
  say so in `DONE.md` and turn the step into a highlight of the hint.
- `rdy-2`: needs the **Notifications** feature and a user linked to the staff member (`jamie.chen`). Subjects: *Your
  tax election was changed* and *Where your pay goes was changed*.

## Docs fixes

- `user-manual/finance/payroll-employees.md`, "Add a pay profile": the buttons are **Add Pay Profile** (Title Case);
  "Fill in what is missing" names **Tax elections** but the cards are **Tax Elections** and **New Tax Election**, with
  the field **Jurisdiction and day**, and **Net Pay** with the columns **Paid by**, **Bank account**, **Takes** and
  **Amount or %**.
- Same page: it does not say that an election cannot be edited, nor that the person gets a notification (*Your tax
  election was changed*, *Where your pay goes was changed*) when someone else adds an election or changes net pay.
- Same page: it does not list what the Net Pay card refuses (an amount row without an amount above zero, percents over
  100, a deposit with no bank account, a row that takes what is left before the last one), nor that a deposit account
  must be **Verified** before the person is paid ("The bank account {0} isn't verified yet.").
- Same page, header table: the permissions are **View pay profiles** and **View full tax ids**, not "See ...".

## Possible bugs

- `Payroll/Drivers/PayProfileDisplayDriver.cs` (`ReadDistribution`): a row is dropped only when both **Paid by** and
  **Bank account** are empty; a row with **Paid by** *(none)* and an account still chosen is kept as a **Deposit**
  (`Enum.TryParse` fails and the method falls back to `BankAccount`). The hint says "Leave a row empty to drop it".
- `Payroll/Drivers/PayProfileDisplayDriver.cs` (`ElectionsAsync`): the **New Tax Election** fields follow the
  company's first registration, not the jurisdiction typed (see `payroll-us-state-and-local-taxes/shots.md`). Not a
  problem for `US` in this video.
- `Payroll/Views/PayProfileElections.Edit.cshtml`: the **Election** column shows the stored codes of choices
  (`Filing status (Step 1c): Single`, `Form year: 2020`), not the labels of the choices shown in the form.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/payroll-employees.md`: the whole video at the end of "Fill in what is
  missing"; chapter `election` (03) on the "Tax elections" bullet and chapter `net-pay` (05) on the "Net pay" bullet
  of that section.
- `src/CrestApps.Docs/docs/user-manual/finance/income-tax.md`: chapter `election` (03) on the section about the
  United States (Form W-4).

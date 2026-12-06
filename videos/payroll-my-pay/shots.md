# Shot list: Payroll, My Pay

Source paths are relative to the CrestApps.OrchardCore repository root. `Payroll/` is
`src/Modules/CrestApps.OrchardCore.Payroll/`, `Payroll.Core/` is `src/Core/CrestApps.OrchardCore.Payroll.Core/`,
`Staff/` is `src/Modules/CrestApps.OrchardCore.Staff/`.

## Site

- The site of batch `2-03-payroll-runs`, recorded last, after `payroll-liabilities-and-deposits`: setup recipe
  **Blank**, site name **Contoso**, the **Payroll sample** recipe run (it turns on **My Pay**
  `CrestApps.OrchardCore.Payroll.SelfService`), plus **Teams**, **Workflows** and **Deployment** from the earlier
  videos.
- Feature to turn on (Tools, Features): **Notifications** `OrchardCore.Notifications`, so the notices people get (the
  coming pay to review, the tax form ready, a change to pay details) show under the bell. Without it nothing else
  changes; the narration only says people are told.
- Users: `admin` for chapters 05 (`rev-1`) and 08 (`acc-2`) and the off-camera steps; **`jamie.chen`** (Jamie Chen,
  role **Staff**, linked to the staff member Jamie Chen in `payroll-us-state-and-local-taxes`) for the rest;
  **`taylor.morgan`** for `acc-1`. Every password is `Password1!`. The role **Staff** has **View own pay** and **Manage
  own pay details** by default (`Payroll/PayrollPermissionProvider.cs`).
- Settings, Payroll, card **Separation of Duties**: **The person who prepared a pay run may approve it** ticked (from
  the earlier videos); **Employees review their coming pay before the run is submitted** **clear** until `rev-1`.
- Record while pay dates fall in 2026.
- My Pay asks for the password each time the profile's **Pay** section opens; the password confirmation is part of
  `03-open` (on camera). Before later clips, confirm it off camera.

## Seed data

Expected from `payroll-us-state-and-local-taxes`: Jamie Chen (user `jamie.chen`) and Marcus Hill with pay profiles
(net pay by check), the processed run *Detroit office pay*, and a **draft** filing *Forms W-2 and W-3 (wage and tax
statements)* for 2026.

Off camera, before `03-open`, in this order (as `admin`):

| What | Values |
| --- | --- |
| Password | Security, Users, `jamie.chen`: set the password `Password1!` if it was made without one. |
| User | Security, Users, **Add User**: `taylor.morgan`, `taylor.morgan@example.com`, password `Password1!`, role **Staff**; **no** staff member linked to it. |
| A voided pay | Payroll, Pay Runs, **Add Pay Run**: Name `Jamie Chen bonus`, schedule *Every two weeks*, **Only the staff members I choose**: Jamie Chen, Type **Supplemental**, Period and Pay date empty. Input: Jamie Chen, `BONUS` Bonus, Amount `250`, **Add**. **Calculate**, **Submit for Approval**, approve, **Process**. Open Jamie Chen's statement in the Register and **Void** it with the reason `Paid twice`. Jamie then has three statements: *Detroit office pay*, the voided bonus and its reversal. |

Off camera, after `rev-1` and before `rev-2` (as `admin`): Payroll, Pay Runs, **Add Pay Run**: Name `Detroit office pay,
review`, schedule *Every two weeks*, **Only the staff members I choose**: Jamie Chen and Marcus Hill, Type Regular,
Period `2026-12-06` to `2026-12-19`, Pay date `2026-12-24` (a pay date in 2026), **Add**, then **Calculate**. Do not
submit it: it stays calculated and is left on the site.

Off camera, after `rev-4` and before `06-tax-forms` (as `admin`): Payroll, Liabilities and Filings, Filings, open the
W-2 filing of 2026, **Prepare Again**, then card **Mark as filed**: **Filed on** today, **Confirmation number**
`SSA-2026-000451`, **Mark as Filed**. (Once filed, the year's deposits of the previous video can no longer be deleted.)

Typed on camera (`07-details`) and left on the site: a tax election `US` from today for Jamie Chen with **Extra
withholding** `25` (see "Verify on screen" for the other answers of the form).

## Clips

### 03-open: Open My Pay

Source: `Staff/Views/Staff/Me.cshtml` (page **My Profile**, card **My work**), `Payroll/MyPayStartup.cs`
(`MyPayStaffHomeLinks`: link **My pay**), `Staff/Views/StaffPayConfirmation.cshtml` (**Pay is private**, **Confirm Your
Password**), `src/Modules/CrestApps.OrchardCore.Users/Views/PasswordConfirmation/Index.cshtml` (page **Confirm Your
Password**, card **Confirm it's you**, **Your password**, **Confirm**), `Payroll/Drivers/MyPayProfileDisplayDriver.cs`,
`Payroll/Views/MyPayProfile.cshtml` (card **My pay**). Routes `/Admin/staff/me`, `/Admin/staff/profile/{id}#staff-pay`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `open-1` | Signed in as `jamie.chen`; menu Staff, My Profile | Highlight the card **My work** and its link **My pay** with "Your pay statements, tax elections and where your pay goes." | The link. |
| `open-2` | Click **My pay** | The profile opens at **Pay** with the card **Pay is private**. Click **Confirm Your Password**, type `Password1!` under **Your password**, click **Confirm**. | The Pay section again. |
| `open-3` | Card **My pay** | Highlight the headings **Your pay details** and **Pay statements** (no coming pay and no tax form yet, so two of the four lists show). | The card. |

### 04-statements: Pay statements and stubs

Source: `Payroll/Views/Items/MyPayStatementRow.*.SummaryAdmin.cshtml` (columns **Pay Date**, **Pay**, buttons **Open**,
**Stub**; badges **Net …**, **Being paid**, **Voided**, **Reversal**), `Payroll/Views/MyPay/Statement.cshtml` (page
**Pay of {date}**, card **Your net pay is paid**, **Download the Stub**, **Print**),
`Payroll/Views/Shared/PayStatementLines.cshtml`. Routes `/Admin/my-pay/statements/{id}`, `/Admin/my-pay/statements/{id}/pdf`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `stm-1` | List **Pay statements** | Highlight the *Detroit office pay* row: pay date, *Contoso*, badge *Net …* (and *Being paid* if shown). Click **Open**. | The statement page. |
| `stm-2` | Page **Pay of {date}** | Highlight "Statement n" and "Period … to …, paid …", then scroll the lines: earnings, deductions, taxes with taxable wages and amounts, then Gross and Net pay. | The totals. |
| `stm-3` | Same | Highlight the card **Your net pay is paid** (*By check*), then the buttons **Download the Stub** and **Print**. Click **Download the Stub**; show the PDF's first page with the year's totals. | The stub. |
| `stm-4` | Back to the profile's **Pay** section | Highlight **Stub** on a row, then the bonus row with **Voided** and the row with **Reversal**. | The three rows. |

### 05-setting and 05-review: Review your coming pay

Clip `05-setting` is `rev-1` (as `admin`); clip `05-review` is `rev-2` to `rev-4` (as `jamie.chen`), recorded after the
off-camera run is calculated.

Source: `Payroll/Views/PayrollSettings.Edit.cshtml` (card **Separation of Duties**, checkbox **Employees review their
coming pay before the run is submitted**), `Payroll/Views/Items/MyPayComingPayRow.*.SummaryAdmin.cshtml` (list **Your
coming pay**, columns **Pay Date**, **Your Answer**, badge **To review**, button **Review**), `Payroll/Views/MyPay/Review.cshtml`
(page **Your Coming Pay**, card **Something wrong?**, **What looks wrong**, **This Looks Right**, **Ask About It**),
`Payroll.Core/Services/PayStatementReviews.cs`. Routes `/Admin/settings/payroll`, `/Admin/my-pay/review/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `rev-1` | As `admin`: menu Settings, Payroll, card **Separation of Duties** | Tick **Employees review their coming pay before the run is submitted**; highlight its hint. **Save**. | The ticked box. |
| `rev-2` | As `jamie.chen`: Staff, My Profile, **My pay** (password off camera) | The bell shows "Review your coming pay". In **Your coming pay**, highlight the pay date 24 Dec 2026 and the badge **To review**. Click **Review**. | The review page. |
| `rev-3` | Page **Your Coming Pay** | Highlight the sentence "Contoso will pay you on …", scroll the lines. In **What looks wrong** type `My overtime from 18 December is missing.` and click **Ask About It**. | The answer recorded. |
| `rev-4` | Back on **My pay** | The badge reads **You asked about it**. | The badge. |

### 06-tax-forms: Tax forms

Source: `Payroll/Views/Items/MyPayTaxForm.*.SummaryAdmin.cshtml` (list **Tax forms**, column **Form**, button
**Download**), `Payroll/Services/MyPayPageBuilder.cs`, `PayrollFilingService.MarkFiledAsync` (notice). Route
`/Admin/my-pay/tax-forms/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `tf-1` | As `jamie.chen`, **My pay** | Open the bell: "Your … for 2026 is ready". In **Tax forms**, highlight "Form W-2 … for 2026" and *Contoso*; click **Download** and show the PDF's first page. | The W-2 PDF. |

### 07-details: Change your pay details

Source: `Payroll/Views/Items/MyPayProfileRow.*.SummaryAdmin.cshtml` (button **Tax elections and where your pay goes**),
`Payroll/Views/MyPay/Details.cshtml` (page **Your Pay Details With Contoso**), `Payroll/Views/PayProfileElections.Edit.cshtml`
(card **Tax Elections**: Jurisdiction, From, Election, Entered), `Payroll/Views/PayProfileNewElection.Edit.cshtml` (card
**New Tax Election**, **Jurisdiction and day**), `Payroll/Views/PayProfileDistribution.Edit.cshtml` (card **Net Pay**:
Paid by, Bank account, Takes, Amount or %). Route `/Admin/my-pay/details/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `det-1` | **My pay**, list **Your pay details** | Click **Tax elections and where your pay goes**. Card **Tax Elections**: highlight the rows `US` and `US-MI` with From and Entered. | The elections. |
| `det-2` | Card **New Tax Election** | **Jurisdiction and day**: `US`, today. Answer the form's fields as the current US row shows them, and type **Extra withholding** `25`. Highlight the hint "An election applies from its day on; earlier ones are kept as history." | The new election typed. |
| `det-3` | Card **Net Pay** | Highlight the hint, then the row: **Paid by** *Check*, **Takes** *What is left*; open **Paid by** (Deposit, Check) and **Takes** (What is left, An amount, A percent) without changing them. | The Net Pay row. |
| `det-4` | Same card | Highlight the hint "The person has no bank account yet: …", then the page's introduction (deposits only to a verified account, **My bank accounts**). | The introduction. |
| `det-5` | Bottom | Click **Save**. Message "Your pay details have been saved."; open the bell: the notice about the change. | The notice. |

### 08-access: Who can use My Pay

Source: `Payroll/Views/MyPay/Index.cshtml` (page **My Pay**, "Your user is not linked to a staff member, …"),
`Payroll/PayrollPermissionProvider.cs`, `src/Abstractions/CrestApps.OrchardCore.Payroll.Abstractions/PayrollPermissions.cs`.
Routes `/Admin/my-pay`, `/Admin/Roles/Edit/Staff`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `acc-1` | Signed in as `taylor.morgan`, address `/Admin/my-pay` | Highlight the alert "Your user is not linked to a staff member, so there is no pay to show. Ask your payroll contact to link it." | The alert. |
| `acc-2` | As `admin`: Access Control, Roles, **Edit** on *Staff* | Scroll to the Payroll group; highlight **View own pay** and **Manage own pay details** (both ticked). Leave without saving. | The two permissions. |

## Verify on screen

- `open-1`: the link text is **My pay** (sentence case, `MyPayStaffHomeLinks`), the card **My work**.
- `open-3`: **Your pay details** shows only when the person has a pay profile, **Your coming pay** only while a draft
  is to review, **Tax forms** only once a filing is filed.
- `stm-1`: whether the *Detroit office pay* row shows **Being paid** depends on whether its check is printed and
  cleared; the narration explains the badge either way.
- `stm-3`: the recorder may not show a PDF in the browser; if it cannot, download it and show its first page as an
  image, as the other payroll videos do.
- `stm-4`: the reversal is listed with its own pay date (the day it was voided may differ); both rows say *Contoso*.
- `rev-2`: the coming pay shows only with the setting on **and** a calculated run not yet submitted; the notice
  "Review your coming pay" needs the Notifications feature.
- `rev-3`: after **Ask About It**, the page returns to the profile with the badge; the run's page (as admin) shows the
  question, which is not part of this video.
- `tf-1`: the row reads the form's statement name (for the W-2 form of the recipe: *Form W-2*) "for 2026"; the notice's
  subject uses the form's name.
- `det-2`: see the "Possible bugs" of `payroll-us-state-and-local-taxes/shots.md`: the **New Tax Election** card shows
  the fields of the company's first registration (Form W-4 for `US`), which is what this step uses. Required W-4
  answers (form year, filing status) are typed as on the current `US` row so the save is accepted; if the page refuses
  the election, read the message and fill what it names.
- `det-4`: Jamie has no bank account, so the deposit option has no account to choose and the card's hint about adding
  one under Banking shows. **My bank accounts** shows only with Direct Deposit's page for people (`CanManageBankAccounts`).
- `acc-2`: the group name of the permissions in the role editor (the Payroll feature's name).

## Docs fixes

- `user-manual/finance/payroll-my-pay.md`, "Confirm your password": the button is **Confirm Your Password** (Title
  Case), and the page is **Confirm Your Password** with the card **Confirm it's you**.
- Same page, "See your pay statements": the button is **Download the Stub**; the page's title is "Pay of {date}".
- Same page, "Review your coming pay": the buttons are **This Looks Right** and **Ask About It**, the field **What looks
  wrong**; the setting is **Employees review their coming pay before the run is submitted** on the **Separation of
  Duties** card of Settings, Payroll (not named on the page).
- Same page, "Change your tax election …": the cards are **Tax Elections**, **New Tax Election** (field **Jurisdiction
  and day**) and **Net Pay** (Title Case).
- Same page: the notices a person gets (pay statement ready, review your coming pay, tax form ready, pay details
  changed) need the Notifications feature; the page does not say so.

## Possible bugs

- `Payroll/Views/MyPay/Index.cshtml`: the alert for a user with no staff member is reachable only at `/Admin/my-pay`
  (no menu item points there); Staff, My Profile shows a different text ("You aren't a staff member yet. …").
- `Payroll/MyPayStartup.cs`: the link on My Profile reads **My pay** while the page breadcrumbs read **My Pay**.
- `Payroll/Views/MyPay/Review.cshtml`: the hint under **What looks wrong** says payroll sees it "before the run is
  approved", while the setting's label and the service say "before the run is submitted"; the review never blocks a
  submission.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/payroll-my-pay.md`: the whole video under the introduction. Chapters
  `open` (03) on "Confirm your password"; `statements` (04) on "See your pay statements"; `review` (05) on "Review your
  coming pay"; `tax-forms` (06) at the paragraph on tax forms; `details` (07) on "Change your tax election or where your
  pay goes".
- `src/CrestApps.Docs/docs/modules/payroll.md`: the whole video on the My Pay section; chapter `access` (08) next to
  the permissions.

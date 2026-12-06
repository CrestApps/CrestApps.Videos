# Payroll: Tax Elections and Net Pay

**Feature:** `CrestApps.OrchardCore.Payroll` (with `CrestApps.OrchardCore.Taxation.IncomeTax.UnitedStates` and
`CrestApps.OrchardCore.Banking`)

How a payroll user finishes a pay profile: a federal Form W-4 tax election entered field by field, a second election
from the day it changes (the dated history and the jurisdictions offered), the Net Pay rows that split pay between the
person's verified bank accounts and a paper check, what the form refuses, the green Ready to pay box, and the
notification the person gets for each change. The video shows the admin only: no code or configuration files. The
title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

1. Site of batch `2-02-payroll-setup` (setup recipe **Blank**, site name **Contoso**), after `payroll-pay-profiles`,
   with **Notifications** turned on as well. Record while 2026 dates are current.
2. Seed as `shots.md` lists: Jamie Chen's pay profile left by the pay profiles video (no election, no net pay), and
   Jamie's two verified bank accounts, *Jamie checking* and *Jamie savings*.
3. Record the clips in order: `03-election`, `04-change`, `05-net-pay`, `06-ready`. In `net-6` the refused save is
   not kept: reopen the profile before `06-ready`.
4. The elections and net pay stay on the site: `payroll-pay-items` previews Jamie's next pay with them.

### What the December 2026 recording did

- Recorded on the `payroll` site of batch `2-02-payroll-setup` as the pay profiles video left it: Jamie Chen with a pay
  profile that had no tax election and no net pay. Two **Verified** bank accounts owned by Jamie Chen (`Jamie checking`,
  `Jamie savings`) were added off camera (the BankAccounts recipe step with the owner kind Staff and the status
  Verified; the list shows Owner "Staff"). **Notifications** was not turned on, so `rdy-2` names the notification
  but shows no bell.
- The password is confirmed off camera at the start of each clip (each clip is a new browser session).
- After a saved election the **New Tax Election** card shows `US` only as a placeholder (the box is empty again), so
  `chg-1` types `US` again. The list under **Jurisdiction and day** is a browser datalist and cannot be filmed open;
  the caption names its entries.
- The **Election** column of **Tax Elections** shows the stored code of the filing status (`MarriedFilingJointly`,
  `Single`) in the second row's text, not its label (see Possible bugs).
- The Net Pay card has four rows; the take fills the first two and saves. In `net-6` the first row's **Takes** is
  changed to *What is left* and the page comes back with "The last row takes what is left, and only the last row
  does." in a red box on top; the green **Ready to pay.** box stays, because the saved profile is unchanged.
- The profile reads **Ready to pay.** after `net-5`, on both the profile page and the staff member's Payroll card.
- Clips `03-election` to `06-ready` were recorded in one take, in order, each from the state the one before left.
  Jamie ends with two elections (1/1/2026 Single, 7/1/2026 Married filing jointly with 2000 of dependents) and net pay
  of 200 to `Jamie savings`, then what is left to `Jamie checking`.

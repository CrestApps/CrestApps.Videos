# Payroll: My Pay

**Feature:** `CrestApps.OrchardCore.Payroll.SelfService` (with `CrestApps.OrchardCore.Payroll`)

How an employee uses My Pay: reaching it from Staff, My Profile and confirming the password, reading a pay statement
and downloading its stub, voided and reversing statements, reviewing the coming pay before the run is submitted (and
the setting that turns reviews on), downloading the year's Form W-2 once payroll files it, changing their own tax
election and seeing where their pay goes, and who may use My Pay (a linked staff member, View own pay and Manage own pay
details). The video shows the admin only: no code or configuration files. The title, description, tags and chapters
YouTube shows are in `video.json`.

## Recording it again

1. Site of batch `2-03-payroll-runs`, recorded last, after `payroll-liabilities-and-deposits`: setup recipe **Blank**,
   site name **Contoso**, the **Payroll sample** recipe run, plus **Teams**, **Workflows**, **Deployment** and
   **Notifications**. The employee is `jamie.chen` (Jamie Chen, role Staff); `taylor.morgan` is a Staff user with no
   staff member. Passwords `Password1!`. Use a build with the fix of the tax form's Download link (pull request 1466).
2. Seed off camera: link `jamie.chen` to her staff member (Staff, **Edit**, **User account**; the name stays *Jamie
   Chen*); tick **Access admin panel** on the role **Staff** (without it the Staff users cannot reach the admin); add
   `taylor.morgan` with the role Staff; as `shots.md` lists, a supplemental bonus run for Jamie Chen, processed and
   then voided (*Paid twice*), so she has three statements.
3. Record `03-open`, `04-statements` and `05-setting`. The clip `05-review` needs the run *Detroit office pay, review*
   (Jamie Chen and Marcus Hill, period 6 to 19 December 2026, pay date 24 December 2026) calculated after the setting
   is on, so create and calculate it between the two clips. Before `06-tax-forms`, as admin, open the W-2 filing of
   2026 in Payroll, Liabilities and Filings, Filings, **Prepare Again**, then **Mark as Filed** with the confirmation
   number `SSA-2026-000451`. Then record `06-tax-forms`, `07-details` and `08-access`.
   `rev-1` and `acc-2` are recorded as `admin`, `acc-1` as `taylor.morgan`, everything else as `jamie.chen`.
4. The Pay section of a profile asks for the password each time it opens (and `/Admin/my-pay` does too), so the
   recorder confirms it off camera wherever the page opens again; only `open-2` shows it. The headless browser has no
   PDF viewer: `04-statements` and `06-tax-forms` save the PDF, render its first page to a picture with
   `recorder/pdf2png.py` (Python with `pypdfium2`) and show that picture over the page.

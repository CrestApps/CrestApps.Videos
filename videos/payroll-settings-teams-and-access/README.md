# Payroll Settings, Teams and Access

**Feature:** `CrestApps.OrchardCore.Payroll`

How a payroll administrator sets the rules for the people who run payroll: Settings, Payroll with its cards
Separation of Duties (who may approve their own run, changes to one's own pay, employees reviewing their coming pay),
Calculation (tax provider, least net pay, the tipped minimum wage), Journal Accounts and Pay Code and Tax Accounts;
the Payroll card on a team (ledger code and work site tax jurisdictions); the Payroll card on a tax form; and the
payroll permissions with the sample roles recipe. The video shows the admin only: no code or configuration files.
The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

1. Site of batch `2-02-payroll-setup` after the first two videos: setup recipe **Blank**, site name **Contoso**, with
   Payroll, United States Income Tax, United States Payroll Filings, Bank Accounts and **Teams** on, Multiple
   Employers off, the federal tax forms present and the company saved. The recipe **Payroll: sample roles** must not
   have been run.
2. Seed off camera as `shots.md` lists: the team *Seattle Office* and an empty role *Payroll Reviewer*.
3. Record the clips in order: `03-duties`, `04-calculation`, `05-journal`, `06-team`, `07-taxform`, `08-access`.
   The journal accounts, the team's ledger code `SEA-100` and tax jurisdiction `US-WA`, and the three sample roles
   stay on the site.
4. Third video of the batch; `income-tax-rules` follows.

### What the December 2026 recording did

- Recorded on the `payroll` site of batch `2-02-payroll-setup` as the company video left it (company saved, Blue admin
  scheme). The Payroll sample recipe had not been run.
- Seeded off camera by recipe: the team **Seattle Office** (kind Site) and the role **Payroll Reviewer** with no
  permission. The team saves without an address, although the address card marks Country, Street address and City
  with a star.
- Typed on camera and kept: the eight journal accounts (2100, 6000, 2200, 2300, 6100, 6200, 2400, 6300), the mapping
  row `REG` with debit account 6010 (after the save the table shows a fourth, empty row), Ledger code `SEA-100` and
  Tax jurisdictions `US-WA` on Seattle Office. The three checkboxes of Separation of Duties and the tax provider stay
  as they are.
- The three lists (Tax provider, Pay of) are native lists that cannot be filmed open, so their entries are named in a
  caption. The tax form shown is **Forms W-2 and W-3 (wage and tax statements)**: its Payroll card had Pay of
  Employees, List the income taxes ticked and Pay code prefix `W2:` already, so those values are on screen.
- `08-access` runs **Payroll: sample roles** from Tools, Recipes after typing `sample roles` in the page's search
  box; the roles Payroll administrator, Payroll approver and Payroll clerk exist afterwards (Payroll clerk has Manage
  pay profiles, Prepare pay runs, View pay profiles, View pay runs and View payroll reports ticked, Approve pay runs
  not). The role list then also holds them for the later videos.
- The Garnishments feature is off, yet **Manage garnishments** is listed in the Payroll group of the role editor.

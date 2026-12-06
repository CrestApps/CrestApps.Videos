# Payroll: Pay Items and the Pay Preview

**Feature:** `CrestApps.OrchardCore.Payroll`

How a payroll user adds the amounts that repeat on every pay: a 401(k) pay item as a percent of pay with an employer
match, a loan repayment with a goal and the most taken a period and a year, the list of pay items with its edit and
delete actions, the preview of the next pay (earnings, deductions, the employer match, taxes, gross, net pay and how
it is paid), and Least net pay under Settings, Payroll, which cuts a deduction and carries it as owed. The video shows
the admin only: no code or configuration files. The title, description, tags and chapters YouTube shows are in
`video.json`.

## Recording it again

1. Site of batch `2-02-payroll-setup` (setup recipe **Blank**, site name **Contoso**), right after
   `payroll-tax-elections-and-pay-distribution`: Jamie Chen's pay profile is ready to pay and has no pay item.
   Record while 2026 dates are current.
2. Nothing else to seed (the 401K code comes from the pay schedules video, LOAN is seeded by Payroll).
3. Record the clips in order: `03-add`, `04-loan`, `05-preview`, `06-least-net-pay`. Note the Net pay of `pre-4` and
   type Least net pay about 100 above it in `min-1`.
4. After the take, clear Least net pay under Settings, Payroll, so `payroll-multiple-employers` sees no cut.

### What the December 2026 recording did

- Recorded on the `payroll` site of batch `2-02-payroll-setup` as the tax elections video left it: Jamie Chen ready to
  pay with her tax election and net pay. The pay codes `401K` and `LOAN` already existed, so nothing was seeded.
- The password is confirmed off camera at the start of each clip (each clip is a new browser session).
- Items added: `401K` 5 percent from 2026-01-01 with an employer match of 50 percent up to 6 percent and the note
  "Enrolled at hire"; `LOAN` 150 from 2026-11-01 with the goal 3000 and the most taken 300 per pay and 3900 in total.
- The preview shows a net pay of 1,993.37, which differs from the estimate of `shots.md`. With **Least net pay** at
  2050 the loan line is cut by 56.63 and owed, and the warning "Loan repayment was cut by 56.63 because net pay was
  too small; it is owed for the next pay." shows.
- **Least net pay** is cleared off camera at the end of `06-least`, so `payroll-multiple-employers` sees no cut.
  Both pay items stay on the site.
- The list of pay codes is a native select and cannot be filmed open; the caption names its entries.

# Payroll: Liabilities and Deposits

**Feature:** `CrestApps.OrchardCore.Payroll`

How a payroll user sees and pays the payroll taxes the company owes: the deposit schedule of each tax registration and
the due dates it gives, the Liabilities page with each agency's taxes by deposit period (owed by employees and
employer, deposited, and the balance with its due date), recording a deposit and a part payment, what a refused deposit
says, and the list of deposits with deleting a wrong one; the Tax Deposit Recorded workflow event is named. The video
shows the admin only: no code or configuration files. The title, description, tags and chapters YouTube shows are in
`video.json`.

## Recording it again

1. Site of batch `2-03-payroll-runs`, after `payroll-garnishments`: setup recipe **Blank**, site name **Contoso**, the
   **Payroll sample** recipe run, plus **Teams**, **Workflows** and **Deployment**; Multiple Employers off. The
   processed runs of the earlier videos (pay dates in 2026) give the page its rows.
2. Seed as `shots.md` lists, off camera before `05-record`: one wrong deposit (`US-TX`, Unemployment, period 15 Oct
   to 31 Dec 2026, 120.00, paid 30 Nov 2026, confirmation `TWC-55501`) to delete on camera. It is saved without a
   warning because its period does not match any row.
3. Record the clips in order: `03-schedules`, `04-liabilities`, `05-record`, `06-deposits`. The `US` registration is
   switched to *Semi-weekly (US)* in `03-schedules`, and `05-record` reads the **US Withholding** row off camera (its
   dates, the amount owed and the due date) to record half of it, a refused deposit with a wrong period, and the
   rest. In `06-deposits` the workflow designer's *Search activities* panel names the Tax Deposit Recorded event.
4. Record it before `payroll-my-pay`: once the W-2 filing of 2026 is marked filed, the year's deposits can no longer
   be deleted.

# Payroll: Calculate, Review and Approve

**Feature:** `CrestApps.OrchardCore.Payroll` (with `CrestApps.OrchardCore.Approvals`)

How a pay run is checked before anyone is paid: calculating the run and reading its totals and the cash it needs,
fixing a blocker (a missing tax id) and calculating again, the register of draft statements, submitting the run for
approval, the Separation of Duties settings, a second person rejecting with a note and then approving, and cancelling
a run that is not needed. The video shows the admin only: no code or configuration files. The title, description,
tags and chapters YouTube shows are in `video.json`.

## Recording it again

1. The site `payroll-pay-runs` left (batch `2-03-payroll-runs`): setup recipe **Blank**, site name **Contoso**, the
   **Payroll sample** run, the regular run with three inputs and the run *Quarterly bonus*, both Draft. Settings,
   Payroll: **The person who prepared a pay run may approve it** off.
2. Seed off camera as `shots.md` lists: run the recipe **Payroll: sample roles**, add the user `priya.patel` with the
   role Payroll approver, and remove Sam Rivera's tax id (the clip `04-issues` puts it back off camera between `iss-2` and `iss-3`). Keep a sign-in per user next to the
   recorder (`state-admin.json`, `state-priya.patel.json`; `07-decide` signs in again off camera).
3. Record the clips in order: `03-calculate`, `04-issues`, `05-register`, `06-submit`, `07-decide` (signed in as
   `priya.patel` for `dec-1` and `dec-3`, as `admin` for `dec-2` and `dec-4`), `08-cancel`.
4. It leaves the regular run Approved for `payroll-process-and-pay`.

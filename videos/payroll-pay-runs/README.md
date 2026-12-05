# Payroll Pay Runs

**Feature:** `CrestApps.OrchardCore.Payroll`

How a payroll user starts paying people: trying Payroll with the Payroll sample recipe, adding a regular pay run
(the pay schedule, who is paid, the type, bonuses withheld, the period and pay date), confirming the password to open
the run's page, entering hours and a bonus as inputs of the run, adding a supplemental bonus run, and finding a run
on the Pay Runs list. Calculating, approving, processing and the statements have their own videos. The video shows
the admin only: no code or configuration files. The title, description, tags and chapters YouTube shows are in
`video.json`.

## Recording it again

1. Setup recipe **Blank**, site name **Contoso**, user `admin`; turn on **Recipes** (Tools, Features) first. Payroll is **not** turned on before recording: the
   **Payroll sample** recipe is run on camera (`smp-1`). Leave **The person who prepared a pay run may approve it**
   (Settings, Payroll) off. Record while the current pay period is paid in 2026 (before 20 December 2026).
2. Seed nothing: the sample adds everything; the clips add the regular run, its three inputs and the run *Quarterly
   bonus* (values in `shots.md`).
3. Record the clips in order: `03-sample`, `04-add`, `05-page`, `06-inputs`, `07-bonus`, `08-list`. Confirm the
   password off camera before each clip after `05-page`.
4. First of the batch `2-03-payroll-runs`: `payroll-calculate-review-and-approve`, `payroll-process-and-pay` and
   `payroll-pay-statements` continue with the same two runs.

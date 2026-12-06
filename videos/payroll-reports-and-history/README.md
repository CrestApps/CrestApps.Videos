# Payroll: Reports and History

**Feature:** `CrestApps.OrchardCore.Payroll` (with `CrestApps.OrchardCore.Reports`,
`CrestApps.OrchardCore.Reports.Subscriptions`, `OrchardCore.AuditTrail`, `OrchardCore.AdminDashboard`,
`CrestApps.OrchardCore.Calendars` and `OrchardCore.Deployment`)

How a payroll user answers questions after payday: the six payroll reports under Reports, Workforce & Payroll (Payroll
Register, Payroll Summary, Cash Requirement, Deductions and Contributions, Labor Distribution, Year-to-date Earnings)
with the date range and export, a report subscription, the payroll dashboard widgets and pay days on the calendar,
the Payroll events of the audit trail and their settings, and the Pay history deployment step that moves final
statements to another site as a historical pay run. The Payroll data source and the Report Builder are named only.
The video shows the admin only: no code or configuration files. The title, description, tags and chapters YouTube
shows are in `video.json`.

## Recording it again

1. The site of batch `2-04-payroll-filings` (setup recipe **Blank**, site name **Contoso**, Payroll sample run), with
   Audit Trail, Reports, Report Subscriptions, Admin Dashboard and Calendars turned on. Record it after
   `payroll-year-end`, before `payroll-canada`.
2. Seed as `shots.md` lists: one processed regular pay run made **after** Audit Trail is on, Avery Lee's full tax id
   shown once, and an empty deployment plan *Contoso payroll history*.
3. Record the clips in order: `03-reports`, `04-subscribe`, `04-dashboard`, `05-audit`, `06-history`. Never execute
   the plan or import a pay history file on this site.

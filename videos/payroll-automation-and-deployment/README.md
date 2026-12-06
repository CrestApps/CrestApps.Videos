# Payroll: Automation and Deployment

**Feature:** `CrestApps.OrchardCore.Payroll` (with `CrestApps.OrchardCore.Payroll.AI`, `OrchardCore.Workflows`,
`OrchardCore.DataPipelines`, `CrestApps.OrchardCore.Webhooks` and `OrchardCore.Deployment`)

How a payroll administrator lets payroll's routine steps run on their own: the recipe workflow that opens, calculates
and submits the period's pay run every weekday and its activities, Payroll's workflow events and tasks, the payroll
journal export pipeline and the pay inputs pipeline steps, the Payroll webhook events, the Payroll deployment steps,
and the two Payroll AI tools on an AI profile with a real answer. The video shows the admin only: no code or
configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

1. The site of batch `2-04-payroll-filings` (setup recipe **Blank**, site name **Contoso**, Payroll sample run), with
   Workflows, Timers, Notifications, Data Pipelines, Webhooks, the AI features and the journal accounts set as
   `shots.md` lists. Record it after `payroll-reports-and-history`, before `payroll-canada`.
2. Seed as `shots.md` lists: two processed regular runs of *Every two weeks*, an empty plan *Contoso payroll setup*,
   the AI profile *Payroll assistant*, and the pay schedule's id.
3. Record the clips in order: `03-schedule`, `04-events`, `05-pipelines`, `06-webhooks`, `06-deploy`, `07-ai`. Leave
   the scheduled workflow off at the end; never publish a pipeline with a destination.

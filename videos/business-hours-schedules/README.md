# Business Hours Schedules

**Feature:** `CrestApps.OrchardCore.BusinessHours`

Why opening hours belong in one shared schedule, and how to create one under Content, Business Hours: the General card, weekly hours with a lunch break, holidays and days with special hours, copying, disabling and deleting a schedule, and where it is used: a service level policy's Counted on, a ticket desk's Business hours, the Check Business Hours workflow task and the Business hours schedules deployment step. The video shows the admin and the site only: no code or configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Record on the batch's shared site (Blank recipe, site **Contoso**; features and recipes in `shots.md`, section Site). The Help desk starter recipe seeds the schedule **Help desk hours**, the policy **Standard help desk** and the desks; add the empty workflow type **After-hours reply** and the empty deployment plan **Service desk setup** before recording. The schedule **Support hours** is made on camera and kept for the next videos of the batch.

Clips, in order: `03-create`, `04-weekly`, `05-special`, `06-manage`, `07-uses`.

What the recording did:

- The site is the Blank recipe with the features of the batch (Tickets, Tickets Portal, Business Hours, Service Levels,
  Accounts, Agreements, Reports, Report Builder, Notifications, Workflows, Deployment, Knowledge Base, AI Chat, AI Agent)
  and the **Help desk starter** and **Knowledge Base** recipes, time zone America/New_York. The workflow type
  **After-hours reply** (empty) and the deployment plan **Service desk setup** (no step) were added before the clips.
- `03-create` to `05-special` fill the new-schedule editor of **Support hours** (Monday to Friday 09:00 to 12:00 and 13:00
  to 17:30, Saturday 09:00 to 12:00, Sunday closed, special days 2027-12-25 and 2027-12-24 with hours). Each clip opens a
  new editor and fills what the previous clips showed off camera; `05-special` saves, so only that clip creates the
  schedule.
- `06-manage` copies **Support hours** into **Weekend hours**, edits it, unticks **Enabled**, and deletes it after the
  dialog.
- `07-uses` opens the pickers of the policy **Standard help desk** and the desk **Support** without saving, adds the task
  **Check Business Hours** to the workflow type **After-hours reply** with the schedule **Support hours** (not saved as a
  new version), shows the step **Business hours schedules** in the plan (not added), and searches the **Editor** role's
  permissions without saving.
- **Copy** on a schedule's row posts at once on this build: the dialog the page promises does not appear (the link lacks
  `RemoveUrl`; CrestApps/CrestApps.OrchardCore#1471). The narration of `m-1` therefore does not mention a confirmation.

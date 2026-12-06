# Approvals: Reminders and Automation

**Feature:** `CrestApps.OrchardCore.Approvals`

What surrounds approval requests: the recipe that adds a reminder workflow, the workflow itself, the six approval
events and four tasks of the workflow designer, each person's notification preferences, the three permissions, the
audit trail of policy changes, the Approval requests data set of the Report Builder, and the two deployment steps.
Admin screens only.

## Recording it again

1. The batch site after `approvals-policies` (see `approvals-deciding-requests/shots.md`), with **Workflows**, **Audit
   Trail**, **Reports**, **Report Builder** and **Deployment** on.
2. Seed: the pay run **Regular pay 5**, calculated; an empty deployment plan **Approvals to staging**.
3. Clips in order: `03-recipe`, `04-workflow` (admin, then `priya` for the reminder), `05-events`, `06-tasks`
   (admin, one scratch workflow), `07-preferences` (priya), `08-control`, `09-data` (admin).
4. The reminder of `wf-5` needs a request made after the workflow is enabled, and the timer set to every minute off
   camera.

## Notes from the take

Narration changed in five steps, where the live screen differs from the script:

- **wf-4**: "open its Properties, and tick Enabled" is now "open its Workflow tab, tick Enabled, and publish" (that is where **Enabled** is in the designer).
- **ev-1**: "click Add Event and choose Approvals" is now "open Approvals in the Activities list" (the designer has a toolbox, not an Add Event button).
- **task-1**: "Add Task, Approvals" is now "On the Tasks tab, Approvals" (same toolbox, **Tasks** filter).
- **pref-1**: the notification preferences are on the user's own edit page, so the clip is shot as `admin` on `priya`'s **Edit User** page, and the narration says "On a user's page, Notifications lists the kinds of notice". The **Notifications** card only appears when the Email or SMS notification features are on.
- **data-2**: the step **Approval policies** shows an empty card in the list of available steps (no title, no text, hidden by the search), so only **Approval requests** is added on camera and the narration speaks of that one step. Fixed in a separate pull request in CrestApps.OrchardCore (the step had no display driver).

How the clips were made:

- `04-workflow`: the timer is set to every minute off camera, **Regular pay 5** is submitted, and the clip cuts to `priya`'s notification **Waiting for your approval** when it arrives; the timer is then put back to `0 9 * * 1-5`.
- `06-tasks` uses one scratch workflow, and the stray activity it adds is deleted.
- `08-control` and `09-data` are shown as `admin`; the report in `09-data` is not saved.
- Things that look like bugs: a free-text **Approval type** needs the technical name (`PayRun`); the outcome names `NotAllowed` and `NotFound` show without a space; the recipe description says "Workflows" while the menu is **Design**, **Workflows**.

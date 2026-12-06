# Invoicing: Settings and Automation

**Feature:** `CrestApps.OrchardCore.Invoicing`

The invoicing settings under Settings, Commerce, Invoicing (General, Behavior, Links and Validity, Printed Text),
approval of large invoices (the threshold, Submit for Approval, Approve and Issue or Reject by someone else), the
Invoicing workflow events and tasks, the Invoicing tools of an AI profile and an answer in the admin chat, the six
invoicing reports and the Report Builder's Invoicing data source, and the deployment steps, with webhooks, the API and
privacy requests on a slide. The video shows the admin only: no code or configuration files. Last video of the batch
`2-06-invoicing`.

## Recording it again

1. The batch site (`invoicing-invoices/shots.md`, "Site"; setup recipe `OnlineStore`) after the seven earlier videos,
   with Invoicing Estimates, Billing, Recurring and Collections still on.
2. Enable Workflows, Deployment, Reports, Report Builder and the AI features of `shots.md` ("Site"), then seed the role
   Invoice approver, the user `priya`, the draft *Website redesign* for Northwind Traders, the AI profile Billing
   helper as the admin widget's profile, and the empty deployment plan Move invoicing. `snap settings`.
3. Narrate, then record the clips in order: `03-settings`, `04-text`, `05-approval` (signs in as `priya` for app-3 and
   app-4), `06-workflows`, `07-ai`, `08-reports`, `09-move`.

## What the recording did

- The Behavior card's **Approve invoices from** is set to `5000` on camera; the draft for Northwind Traders (*Website
  redesign*, 6,000.00 plus 8% sales tax, 6,480.00) is then submitted by `admin` and approved by `priya`, who has the role
  Invoice approver (View invoices, Approve invoices, Access admin panel). Sign-in as `priya` is off camera and cut.
- The workflow designer of this Orchard Core version has no **Add Event** or **Add Task** button: the activities are in a
  panel on the left with the tabs **All**, **Events** and **Tasks** and a group **Invoicing**. The narration of `wf-1` and
  `wf-3` was changed to say so, and `mv-1` says **Tools**, **Deployments**, **Plans**, the menu the site has.
- The AI answer in the admin chat is real (the profile Billing helper with Find invoices, Get an invoice and Summarize
  receivables); the wait is cut. The numbers on screen are the site's and are not spoken.
- The deployment plan *Move invoicing* gets the **Invoices** step with its transactions ticked; the other steps are only
  pointed at.

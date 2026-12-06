# Service Desk Workflows and Automation: shot list

Source paths are relative to `src/Modules/CrestApps.OrchardCore.Tickets/` of CrestApps.OrchardCore
(`C:\cavideo\r4\oc-main`, `de69f2ee7`) unless they start with `src/`. Admin routes are relative to the site root.

## Site

- **Setup recipe:** Blank, site name **Contoso**, SQLite, user `admin`. Admin theme TheAdmin (Blue scheme), front end
  TheTheme.
- **Features for this video:** **Tickets** (`CrestApps.OrchardCore.Tickets`), **Workflows** (`OrchardCore.Workflows`;
  the events and tasks register in `WorkflowsStartup.cs`), **Deployment** (`OrchardCore.Deployment`, for the plan
  steps), the CrestApps **Webhooks** feature and **Audit Trail** (`OrchardCore.AuditTrail`). All are in the batch's
  shared feature list; check Deployment is on.
- With Work Orders on, the Tickets category also lists the task **Create Work Order From Ticket**; with an AI feature
  on, **Triage Ticket With AI**. Both are covered in other videos of the batch and only pass by in the list here.

## Seed data

The whole batch `2-08-service-desk-portal-and-more` records on **one site** with one shared seed. The full list
(features, the **Help desk starter** recipe, the users `priya`, `jamie` and `marcus` with password `Password1!`, the
staff records, the account **Contoso**, the **Support team**, the **Order number** field and the tickets T-1001 to
T-1003) is under "Seed data" in `service-desk-portal/shots.md`. Seed it once, off camera, then `snap seeded`. In
short: Blank site **Contoso**; `admin` and Priya Patel are agents and administrators; Jamie Chen and Marcus Hill are
customers of the account Contoso; the desks **Support** (serves Customers) and **IT** (serves People inside the
organization); T-1001 `Invoice shows the wrong address` (Jamie, Solved), T-1002 `Cannot sign in to the customer area`
(Jamie, Open, assigned to admin, High), T-1003 `Export to spreadsheet is empty` (Marcus, New, unassigned). The ticket
numbers are the ones the site gives; if they differ, the captions follow the site.

Additions for this video: none before recording.

- The **Help desk starter** recipe (shared seed) added the workflows **Escalate a ticket whose target is breached**
  and **Note a ticket reopened by its requester**, both turned off.
- `05-action` builds the workflow **Escalate to tier 2** on camera and runs it on T-1003 **Export to spreadsheet is
  empty**; T-1003 must still be open and not waiting for approval.
- For `07-move`: one deployment plan **Service desk setup** is created on camera; one webhook subscription form is
  opened but not saved (address `https://hooks.example.com/tickets`).

## 03-events

Renders: `Workflows/TicketEvents.cs`, `Workflows/TicketActivityDisplayDrivers.cs`, `Views/Shared/_TicketEventFields.cshtml`, `Views/Items/*Event.Fields.Thumbnail.cshtml` and `*Event.Fields.Edit.cshtml`.

- **evt-1** Signed in as `admin`. Click **Workflows**, **Create Workflow Type**; name `Escalate to tier 2`; save. In the editor click **Add Event** and choose the category **Tickets**. Scroll slowly through the sixteen cards. End frame: the Tickets events.
- **evt-2** Highlight in turn the cards **Ticket Created**, **Ticket Updated**, **Ticket Status Changed**, **Ticket Assigned**, **Ticket Solved**, **Ticket Reopened**, **Ticket Closed**, **Ticket Merged**. End frame: the list.
- **evt-3** Highlight **Ticket Customer Replied**, **Ticket Agent Replied**, **Ticket Note Added**, **Ticket Rated**, **Ticket Service Level Warning**, **Ticket Service Level Breached**, **Ticket Time Elapsed**, **Ticket Action Requested**. End frame: the list.
- **evt-4** Click **Ticket Updated**. On its form highlight **Desks** ("Leave none selected to start for every desk."), **Ticket types** and **Ticket categories** ("A category takes the categories below it along. Leave none selected to start for any ticket, with a category or without."). Tick the desk **IT**. End frame: the three filters.
- **evt-5** Under **Only when these change** point at the options **Status**, **Priority**, **Desk**, **Team**, **Assignee**, **Subject**, **Category**, **Escalation level**, **Links**; tick **Priority**. Cancel the form. Open **Ticket Status Changed** from Add Event and highlight **Status categories** ("Moves into these categories; none selected for any move."). Cancel. End frame: the Status categories field.

## 04-tasks

Renders: `Workflows/TicketTasks.cs`, `Views/Shared/_TicketTaskFields.cshtml`, `Views/Items/*Task.Fields.Thumbnail.cshtml` and `*Task.Fields.Edit.cshtml`.

- **task-1** In the same workflow click **Add Task**, category **Tickets**. Scroll through the cards. Click **Update Ticket** and highlight the field **Ticket** with its hint "Liquid giving the ticket's id. The default is the ticket of the event that started the workflow." End frame: the Update Ticket form.
- **task-2** On **Update Ticket** move down **Status** ("Empty keeps the status."), **Priority**, **Desk**, **Team**, **Assignee**, **Subject**, **Category**. Cancel. End frame: the form's fields.
- **task-3** Open **Assign Ticket**: **Team**, **Agent** ("Liquid giving a user id. Empty, with team assignment below, lets the team choose."), **Then** with **Leave it to an agent** and **Give it to a team member (desk's strategy)**. Cancel. Open **Escalate Ticket**: **Escalation level** ("Liquid giving a number; empty raises the level by one."). Cancel. End frame: the Escalate Ticket form.
- **task-4** Open **Add Ticket Reply**: **Reply** ("Liquid. The requester sees it and is e-mailed it.") and **Then set the status**. Cancel. Open **Add Ticket Note**: **Note** ("Liquid. Only agents see it."). Cancel. Open **Notify About Ticket**: **Who** with **The requester, by e-mail** and **The assignee, by notification**, **Subject**, **Message**. Cancel. End frame: the Notify About Ticket form.
- **task-5** Open **Create Ticket** (**Subject**, **First message**, **Desk**, **Priority**, **Ticket type**, **Requester**, **Requester's name**, **Requester's e-mail**) and cancel; highlight the cards **Link Tickets**, **Get Ticket**, **Find Tickets** (outcomes **Found**, **None**) and **Check Ticket Service Level** (outcomes **OnTrack**, **Warning**, **Breached**, **Paused**). End frame: the task list.

## 05-action

Renders: `Views/Items/TicketActionRequestedEvent.Fields.Edit.cshtml` (`_TicketEventFields.cshtml`, **Action name**), `Views/Tickets/Display.cshtml` (the **Actions** menu, `RunAction`), `Workflows/TicketWorkflowObserver.cs`.

- **act-1** In the workflow **Escalate to tier 2**: **Add Event**, **Tickets**, **Ticket Action Requested**. **Action name**: `Escalate to tier 2`; highlight the hint "Shown under Actions on the ticket page, such as Escalate to tier 2." Save and set the event as the start. End frame: the event on the canvas.
- **act-2** **Add Task**, **Escalate Ticket** (level empty), save. **Add Task**, **Add Ticket Note**, **Note**: `Escalated to tier 2 by an agent.`, save. Connect the event's **Done** to Escalate Ticket and its **Done** to Add Ticket Note. Click **Save**; check the workflow type is enabled. End frame: three connected activities.
- **act-3** Click **Service Desk**, **Tickets**, open T-1003. Click **Actions** in the bar: the item **Escalate to tier 2**. Click it. End frame: the ticket with the internal note "Escalated to tier 2 by an agent." in **Conversation** (and the escalation in **History**).

## 06-elapsed

Renders: `Views/Items/TicketTimeElapsedEvent.Fields.Edit.cshtml` (`_TicketEventFields.cshtml`: **Hours**, **Since**, **Count the desk's business hours only**, **Status categories**), `Recipes/help-desk-starter.recipe.json` (the two workflow types).

- **ela-1** Click **Workflows**, **Create Workflow Type**, name `Remind a silent requester`, save. **Add Event**, **Tickets**, **Ticket Time Elapsed**. **Hours**: `72`. Open **Since** and point at **The ticket was created**, **The requester's last reply**, **The last agent reply**, **The last status change**; choose **The last agent reply**. End frame: Hours and Since.
- **ela-2** Tick **Count the desk's business hours only** (hint "Off counts every hour of the clock."). Under **Status categories** tick **Pending** (hint "Tickets in these categories; none selected for the ones still being worked on."). Save the event. End frame: the event's form filled, then the canvas.
- **ela-3** Click **Workflows**. Highlight **Escalate a ticket whose target is breached** and **Note a ticket reopened by its requester**, both shown as disabled. Open the first: **Ticket Service Level Breached** connected to **Escalate Ticket** and **Add Ticket Note**. End frame: its canvas.

## 07-move

Renders: `Views/Items/Ticket*DeploymentStep.Thumbnail.cshtml` and `.Summary.cshtml` (`Deployments/*DeploymentStepDisplayDriver.cs`), `Integrations/TicketWebhooksAndAudit.cs` (webhook events `ticket.created`, `ticket.updated`, `ticket.assigned`, `ticket.reply_added`, `ticket.solved`, `ticket.closed`; audit trail category **Tickets**).

- **move-1** Click **Configuration**, **Import/Export**, **Deployment Plans**, **Add Deployment Plan**, name `Service desk setup`, create, open it, click **Add Step**. Type `ticket` in the filter: the cards **Ticket statuses** ("Exports every ticket status."), **Ticket priorities**, **Ticket views**, **Ticket boards**; clear the filter and show **Desks** ("Exports every desk."). Add **Desks**. End frame: the plan with the Desks step.
- **move-2** Open the Webhooks page of the admin (see `webhooks/shots.md` on `public/main` for its menu), start a subscription with the address `https://hooks.example.com/tickets`, and open its event list: `ticket.created`, `ticket.updated`, `ticket.assigned`, `ticket.reply_added`, `ticket.solved`, `ticket.closed`. Do not save. End frame: the ticket events in the list.
- **move-3** Click **Settings**, **Audit Trail** and find the category **Tickets** on its events tab: **Ticket moved to another desk** ("A ticket was moved to another desk, which changes who may see it."), **Ticket merged**, **Ticket deleted**, all ticked. End frame: the three events.

## Verify on screen

- **evt-1**: Orchard Core's workflow editor labels (**Create Workflow Type**, **Add Event**, **Add Task**, the category filter) and that the Tickets category lists sixteen events.
- **evt-4**: **Ticket types** shows only when the site has more than one ticket type and **Ticket categories** only when a type has categories (`_TicketEventFields.cshtml`); the shared seed has both.
- **evt-5**: that **Only when these change** is on Ticket Updated only, and **Status categories** on Ticket Status Changed (and Ticket Time Elapsed).
- **task-1**: the tasks listed under Tickets (eleven, plus **Create Work Order From Ticket** with Work Orders on and **Triage Ticket With AI** with AI on).
- **task-2** to **task-5**: field labels are from `Workflows/TicketTasks.cs`; check each form's order on screen. Several are Liquid text boxes, others selects (Status, Priority, Desk).
- **act-2**: how the editor marks the start activity and connects outcomes (the events and tasks have the outcome **Done**; tasks also **Failed**).
- **act-3**: that the **Actions** button shows on T-1003 (it shows only when at least one enabled workflow has a Ticket Action Requested event that allows the ticket's desk, type and category) and where the escalation shows (History entry, an escalation badge).
- **ela-2**: the status category names in the list (New, Open, Pending, On hold, Solved, Closed).
- **ela-3**: how the workflow list marks a disabled workflow type, and the button that enables it.
- **move-1**: the deployment step titles as the Add Step page shows them (**Desks**, **Ticket statuses**, **Ticket priorities**, **Ticket views**, **Ticket boards**) and Orchard Core's own labels on the way there.
- **move-2**: the Webhooks admin path and how the subscription form lists events (names such as `ticket.created` are event ids a person picks in the form, not code shown for its own sake; if the form shows display names, narrate those).
- **move-3**: where Orchard Core's Audit Trail settings list the events (Settings, Audit Trail, the events tab) and that the three are on by default.

## Docs fixes

- There is no user-manual page for ticket workflows: `user-manual/service-desk/` covers the Help desk starter's two examples only, and the events and tasks are described in `modules/tickets/workflows.md` (technical). A page "Automate tickets with workflows" under Service Desk would give this video a home; until then it is embedded in the technical guide and in `help-desk-starter.md`.
- `modules/tickets/workflows.md`: check the events table against the sixteen events of `Workflows/TicketEvents.cs` (Ticket Created, Updated, Status Changed, Assigned, Customer Replied, Agent Replied, Note Added, Service Level Warning, Service Level Breached, Solved, Reopened, Closed, Rated, Merged, Action Requested, Time Elapsed) and the task names (the task is **Notify About Ticket**, and the outcomes of **Check Ticket Service Level** are OnTrack, Warning, Breached, Paused).
- `modules/tickets/recipes-and-deployment.md`: the deployment steps are titled **Desks**, **Ticket statuses**, **Ticket priorities**, **Ticket views** and **Ticket boards** on the Add Step page; name them as shown.

## Possible bugs

- `Views/Items/TicketDesksDeploymentStep.Thumbnail.cshtml`: the step is titled **Desks** while its four siblings are **Ticket statuses**, **Ticket priorities**, **Ticket views** and **Ticket boards**; a filter on "ticket" in Add Step does not find it. Probably should be "Ticket desks".
- The deployment step titles are sentence case ("Ticket statuses") while admin labels are Title Case elsewhere ("Ticket Statuses"); same for the AI tool titles ("Search tickets"). Check against the Title Case rule.
- `Workflows/TicketTasks.cs`: the outcome of **Check Ticket Service Level** is spelled **OnTrack** (one word, a code name) next to **Warning**, **Breached** and **Paused**; on the canvas it reads as an identifier. Probably should be "On track".

## Docs embeds

- `modules/tickets/workflows.md`: the whole video under the introduction; chapter 03 (`events`) on the events table, chapter 04 (`tasks`) on the tasks table, chapter 05 (`action`) and 06 (`time-elapsed`) where those events are described.
- `user-manual/service-desk/help-desk-starter.md`: chapter 06 (`time-elapsed`, which shows the two example workflows) on "What it sets up".
- `modules/tickets/recipes-and-deployment.md` and `modules/tickets/webhooks-and-audit-trail.md`: chapter 07 (`deployment`) under the introduction.

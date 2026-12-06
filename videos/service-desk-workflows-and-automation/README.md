# Service Desk Workflows and Automation

**Feature:** `CrestApps.OrchardCore.Tickets`

What the Tickets feature adds to Orchard Core Workflows and to the site's plumbing: the sixteen events of the
category **Tickets** with their filters (**Desks**, **Ticket types**, **Ticket categories**, **Only when these
change**, **Status categories**), the ticket tasks (**Create Ticket**, **Update Ticket**, **Assign Ticket**, **Add
Ticket Reply**, **Add Ticket Note**, **Notify About Ticket**, **Escalate Ticket**, **Link Tickets**, **Get Ticket**,
**Find Tickets**, **Check Ticket Service Level**), a **Ticket Action Requested** workflow whose **Action name**
shows under **Actions** on the ticket page, **Ticket Time Elapsed**, the two example workflows of the Help desk
starter, the deployment steps **Desks**, **Ticket statuses**, **Ticket priorities**, **Ticket views** and **Ticket
boards**, the ticket webhook events and the **Tickets** audit trail events. **Triage Ticket With AI** is in
`service-desk-ai-assistant` and **Create Work Order From Ticket** in `service-desk-time-agreements-and-work-orders`. The video shows the admin only: no code or configuration files.

## Recording it again

- **Site:** a fresh site from the **Blank** recipe, site name Contoso, with the shared seed of the batch
  `2-08-service-desk-portal-and-more` (see `shots.md` of this package and of `service-desk-portal`: features, the
  **Help desk starter** recipe, the users `priya`, `jamie` and `marcus`, the account Contoso, three tickets).
- **Features:** Tickets, Workflows, Deployment, Webhooks, Audit Trail.
- **Seed for this video:** none beyond the shared seed (the Help desk starter recipe brings the two example workflows, turned off).
- **Clips, in order:** `03-events` (admin), `04-tasks` (admin), `05-action` (admin), `06-elapsed` (admin), `07-move` (admin).
- The workflow **Escalate to tier 2** is built on camera in `05-action` and run on T-1003. The workflow editor is Orchard Core's: the clips only open the Tickets activities.

### What the December 2026 recording did

- Recorded on the `desk` site of batch `2-08-service-desk-portal-and-more`: a **Blank** site named Contoso with the
  shared service desk seed (users `admin`, `priya`, `jamie` and `marcus`, the desks **Support** and **IT**, tickets T-2
  and T-3 and the Help desk starter's two workflows, turned off). Nothing else was added before recording.
- The clips run in order on one site. `03-events` makes the workflow **Escalate to tier 2** and `04-tasks` and
  `05-action` open it again. Each form that is only looked at is closed with the trash icon of the activity panel
  (**Delete the activity**), which also clears the canvas; the editor then shows its *Deleted 1 activity. Undo* toast.
- The editor is the newer one (toolbox with **Events** and **Tasks** tabs, activity panel at the bottom). Three things
  to know when recording it: a new activity lands exactly on the last one (drag it apart); a drag moves the *selected*
  activity, so click its title bar first; and **Publish** is the save (the **Publish the workflow?** dialog only appears
  when the workflow has warnings).
- `05-action` connects **Ticket Action Requested** to **Escalate Ticket** and then to **Add Ticket Note**
  (*Escalated to tier 2 by an agent.*), publishes, and runs the action on T-3 from **Actions** in the ticket's bar. The
  note is added by the workflow a moment after the click, so the clip reloads the page off camera until it shows.
- `06-elapsed` fills **Hours** (72), **Since** (a native select, so its list can't show in the capture; the chosen
  *The last agent reply* does), the business-hours box and the status categories **Pending**. The list offers *New,
  Open, Pending* and *OnHold* (one word). The clip then opens the two starter workflows from the list; the narration
  says to turn them on, which is the **Actions** menu of a row (shown, not clicked).
- `07-move` makes the deployment plan **Service desk setup** (creating it opens the plan), filters the available steps
  with `ticket` (**Ticket boards**, **Ticket priorities**, **Ticket statuses**, **Ticket views**; **Desks** does not match
  the word), and adds **Desks**. The Webhooks form is left unsaved, with the six ticket events listed with their ids,
  and **Audit Trail** shows the three ticket events ticked.
- OCR of the finished MP4 (1 fps and scene changes) found only the fake `example.com` addresses of the seeded users.

# Time, Agreements and Work Orders on Tickets

**Feature:** `CrestApps.OrchardCore.Tickets`

What Time Tracker, Agreements, Accounts and Work Orders add to a ticket: the desk's **Time Tracking** card
(**Time on tickets**, **Time not billed to the customer**), the ticket's **Time** card (**Start Working on This
Ticket**, **Stop Working on This Ticket**, **Log Time**, **Entries**), the **Tickets** card of an agreement
(**Covers the account's tickets**, **Desks**, **Ticket types**, **Service level**), the ticket's **Agreement** card
with the hours used, **Billing type** and **Agreement** under **Planning**, the **Tickets** tab of an account, and
the ticket's **Work Order** card with **Create a Work Order**. The video shows the admin only: no code or configuration files.

## Recording it again

- **Site:** a fresh site from the **Blank** recipe, site name Contoso, with the shared seed of the batch
  `2-08-service-desk-time-approvals-and-reports` (see `shots.md` of this package and of `service-desk-portal`: features, the
  **Help desk starter** recipe, the users `priya`, `jamie` and `marcus`, the account Contoso, three tickets).
- **Features:** Tickets, Time Tracker, Accounts, Agreements, Work Orders, Staff, Teams.
- **Seed for this video:** two Time Tracker stages (**Ticket work**, **Internal ticket work**), the agreement **Contoso support plan** (Active, a block of 20 hours, rounded to 15 minutes), the work order type **On-site repair**; T-1002 belongs to the account Contoso.
- **Clips, in order:** `03-desk` (admin), `04-time` (admin), `05-agreement` (admin), `06-account` (admin), `07-workorder` (admin).
- Record the clips in order: `04-time` must run before T-1002 gets its agreement in `05-agreement`, so that only the 45 minutes logged in `agr-5` count against the agreement and the card reads 0.75 of 20 hours.

## Notes from the take

- No narration changed. The screen matched every step.
- The seed was made off the camera: the Time Tracker categories **Payable** and **Billable**, the stages **Ticket work** (both
  categories) and **Internal ticket work** (payable only), the agreement **Contoso support plan** (a block of 20 hours, rounded
  up to 15 minutes) and the work order type **On-site repair**. The tickets of the shared seed had no account, so T-1 and T-2
  were given the account **Contoso** off the camera (the site numbers them T-1 to T-3).
- A person's time entries may not overlap. A time logged without **Started** ends now, so it would overlap the entry the
  timer just made. `time-3` and `agr-5` therefore fill **Started** (4 and 8 hours before now) off the camera; the narration
  already names the field. The wait in `time-2` is cut out of the clip so that the timer entry reads 1 min.
- `time-4` shows "Not billed: 1 h 30 min" under the person's total; "In all" does not show with one person.
- `agr-5` reads "0.75 of 20 hours used, 19.25 left": the earlier entries were logged before the ticket had an agreement.
- `acc-2`: the agreement list is on the account's **Service** tab, under **Work Orders** and **Service Level**.
- `wo-3` cancels the work order off the camera (the page asks for a reason) and shows the internal note in the ticket's
  **History**: "Work order WO-000001 was canceled: ...".

## Seen on screen, not fixed

- The ticket's **Time** card words a timer stopped after a few seconds as "0 min" and keeps that entry in **Entries**; with an
  agreement that rounds up to 15 minutes such an entry would count as a quarter of an hour.
- The page prints the buttons as **Start Working on This Ticket**, **Stop Working on This Ticket** and **Log Time** (the admin
  theme capitalizes them); the docs write them in sentence case.

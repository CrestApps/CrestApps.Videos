# Service Desk Reports

**Feature:** `CrestApps.OrchardCore.Tickets`

Every report the Tickets feature adds to the **Reports** page: **Ticket Volume and Backlog**, **Ticket
Distribution**, **Ticket Response and Resolution Times** and **Ticket Service Level Compliance** (Operations),
**Ticket Agent and Team Performance**, **Ticket Time** and **Ticket Resolution and Work Time** (Agent Performance),
and **Account Health** (Executive), with the sections and measures of each; then the **Tickets** data source of the
Report Builder with its six data sets. Running, filtering and exporting a report in general is in
`contact-center-reports`; the Report Builder has its own videos. The video shows the admin only: no code or configuration files.

## Recording it again

- **Site:** a fresh site from the **Blank** recipe, site name Contoso, with the shared seed of the batch
  `2-08-service-desk-time-approvals-and-reports` (see `shots.md` of this package and of `service-desk-portal`: features, the
  **Help desk starter** recipe, the users `priya`, `jamie` and `marcus`, the account Contoso, three tickets).
- **Features:** Tickets, Reports, Report Builder, Time Tracker, Accounts, Agreements, Service Levels.
- **Seed for this video:** the shared seed plus what the earlier videos of the batch left (time on T-1002, the agreement, solved and refused tickets); twelve more tickets spread over desks, priorities and assignees so no section is empty.
- **Clips, in order:** `03-volume` (admin), `04-speed` (admin), `05-people` (admin), `06-builder` (admin).
- Record this video after `service-desk-time-agreements-and-work-orders` and `service-desk-approvals`, so the time and account reports have rows. The backlog table fills only after the site has run past a midnight: the narration says the backlog is recorded once a day.

## Notes from the take

- No narration changed. The screen matched every step.
- The site was seeded off the camera after the other videos of the batch: twelve more tickets (six on **Support**, six on **IT**,
  all of the type **Ticket**, because **IT request** now waits for approval after the approvals video), four assigned to `admin`,
  four to `priya`, four unassigned, eight with a public reply, six solved (three by each agent), time of 20 min, 45 min and
  1 h 10 min on three solved tickets, and one solved ticket reopened by an agent (the portal is not on this site, so the requester
  could not reply).
- The site is a few hours old, so the times read in minutes and seconds, **Satisfaction** reads "-" (no ticket was rated) and
  **Backlog at the start of each day** has one row, for today.
- The data set window groups the data sets by source on the left; **Tickets** (six) is one of those sources. The designer
  saves a draft as soon as a data set is added; the report is never published.
- The reports are in the admin menu under **Reports**, in a category each; `05-people` opens **Ticket Time** and **Ticket Resolution
  and Work Time** under **Agent Performance**, and **Account Health** under **Executive**.

## Seen on screen, not fixed

- **Ticket Time** and **Ticket Resolution and Work Time** are in the category **Agent Performance**, not under **Operations** with
  the other ticket reports.

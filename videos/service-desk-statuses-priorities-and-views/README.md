# Service Desk: Statuses, Priorities and Views

**Feature:** `CrestApps.OrchardCore.Tickets`

Why ticket statuses have categories, then the three settings lists of the Service Desk menu: adding the status Waiting for a part (category, what customers see, pausing service-level timers, color, order), adding the priority Critical (rank, color), what deleting does, and adding the saved view Urgent IT and using it on the ticket list. The video shows the admin only: no code or configuration files. The title, description, tags and
chapters YouTube shows are in `video.json`.

## Recording it again

The video is recorded on a **fresh site** with fake data only (made-up people, the company Contoso,
`name@example.com` addresses), so it needs no mask script. It is one of the eight videos of the batch
`2-07-service-desk-setup-and-agents`, which share one site and are recorded in the order of the batch file.

1. Start from the snapshot `desk-tickets` (the batch's base site with the HR desk and the ten seeded tickets; see `service-desk-getting-started/shots.md`).
2. Nothing else to seed. The status **Waiting for a part**, the priority **Critical** and the view **Urgent IT** are made on camera and stay for the later videos.

Clips, in order: `03-statuses`, `04-priorities`, `05-views`. The shot list of the content package (`shots.md`) has every step, value and end frame.

Notes for recording:

- The three clips run in order on one site from the snapshot `desk-tickets`: each opens from the admin home and uses the menu, `03-statuses` makes the status **Waiting for a part**, `04-priorities` makes **Critical**, `05-views` makes **Urgent IT**.
- The Color fields are `input type=color`: the recorder sets them with a fill (`#0d9488`, `#991b1b`). The select lists (Category, Assigned to, Tickets in order of) are drawn by the browser and show closed in a headless capture.
- The Ticket Statuses list is not sorted by **Order** (a status made with order 45 is listed after Closed, whose order is 60), although the status menu on a ticket is.

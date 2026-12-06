# Service Desk: Desks

**Feature:** `CrestApps.OrchardCore.Tickets`

Why desks, the cards of the desk editor, and adding an HR desk on camera: who it serves and its ticket types, routing to a team and its members, business hours and the service-level policy, the reopen window and closing solved tickets, telling requesters and assignees, the priority matrix, then Copy, Delete and the desk's own permissions. The video shows the admin only: no code or configuration files. The title, description, tags and
chapters YouTube shows are in `video.json`.

## Recording it again

The video is recorded on a **fresh site** with fake data only (made-up people, the company Contoso,
`name@example.com` addresses), so it needs no mask script. It is one of the eight videos of the batch
`2-07-service-desk-setup-and-agents`, which share one site and are recorded in the order of the batch file.

1. Start from the snapshot `desk-base` that `service-desk-getting-started` leaves (Blank site Contoso, Tickets on, the Help desk starter recipe run, the teams, staff and the role Support Agent).
2. Add the team **People Operations** with Priya Patel as a member.
3. The desk **HR** is made on camera. Afterwards, off camera, give **Support** the default team Customer Support and **IT** the default team IT Help Desk, then seed the ten tickets of `service-desk-getting-started/shots.md`.

Clips, in order: `03-desk`, `04-routing`, `05-hours`, `06-solved`, `07-people`, `08-matrix`, `09-manage`. The shot list of the content package (`shots.md`) has every step, value and end frame.

Notes for recording:

- Each clip after `03-desk` opens the new desk form and fills the earlier cards off camera (`PrefillAsync`), because a clip is recorded on its own; only `08-matrix` saves the desk, so record the clips in order from a snapshot made before `03-desk`.
- The selectpickers (Ticket types, Default team, Business hours) are `.bootstrap-select`; the plain selects (Serves, New tickets go to, Service-level policy, the matrix cells) are drawn by the browser, which a headless capture does not show open.
- **Copy** in a desk's Actions menu makes the copy at once: this build asks nothing first (the markup has the text "Create a copy of this desk?" but no dialog appears), so `list-1` only points at it. **Delete** asks (**Cancel**, **Ok**).
- The seed for the next videos is made off camera by `recorder/seed-tickets.py` (default teams of Support and IT, then ten tickets T-1 to T-10); snapshot `desk-tickets` afterwards.

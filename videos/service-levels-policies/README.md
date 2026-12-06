# Service Level Policies

**Feature:** `CrestApps.OrchardCore.ServiceLevels`

Why work needs measurable targets, how policies, metrics, priorities and timers fit together, and how to write a service level policy under Content, Service Levels: the policy types, the General card (Name, For, Counted on, Warn at), the Targets table, copying, editing and deleting, choosing the policy on a ticket desk, a ticket type and a ticket category, the deployment step and the permission. The video shows the admin and the site only: no code or configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Record on the batch's shared site after `business-hours-schedules` (its schedule **Support hours** is picked in **Counted on**). The Help desk starter recipe seeds the policy **Standard help desk**, the desks, the ticket type **IT request** and the **IT categories** taxonomy. Add the role **Service desk lead** before recording. The policy **Premium support** is made on camera and kept for the next two videos.

Clips, in order: `03-list`, `04-general`, `05-targets`, `06-manage`, `07-assign`, `08-admin`.

What the recording did:

- The site is the batch's shared site after `business-hours-schedules`: the schedule **Support hours** exists, the
  policy **Standard help desk** comes from the Help desk starter recipe, the empty deployment plan **Service desk
  setup** and the role **Service desk lead** (no permissions) were added before the clips.
- `03-list` to `05-targets` fill the new-policy editor of **Premium support** (For Tickets, Counted on **Support hours**,
  Warn at `80`; Urgent 30/60/240, High 60/120/480, Normal 120/240/960, Low 240/-/1920, Any other priority 240/-/1920).
  Each clip opens a new editor and fills what the earlier clips showed off camera; `05-targets` saves, so only that
  clip creates the policy.
- `06-manage` copies **Premium support** into **Premium support (copy)**, saves it, opens the targets of **Standard help
  desk**, tries to delete **Standard help desk** (refused: it is in use) and deletes the copy after the dialog.
- `07-assign` opens the **Service-level policy** pickers of the desk **Support**, the ticket type **IT request** and the
  taxonomy term **Hardware** without saving.
- `08-admin` adds the step **Service level policies** to the plan **Service desk setup** and ticks **Manage service
  level policies** on the role **Service desk lead**; both stay for later clips.
- **Copy** on a policy's row posts at once on this build: the dialog the page promises does not appear (the link lacks
  `RemoveUrl`; CrestApps/CrestApps.OrchardCore#1471). The narration of `man-1` therefore does not mention a confirmation.

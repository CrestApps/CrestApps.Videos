# Service Desk: Getting Started

**Feature:** `CrestApps.OrchardCore.Tickets`

Why a service desk, how tickets, desks, ticket types and categories fit together, turning on the Tickets feature, a tour of the Service Desk menu, running the Help desk starter recipe, the ticket permissions of a role (for all desks and for each desk), and the deployment plan steps of the ticket settings. The video shows the admin only: no code or configuration files. The title, description, tags and
chapters YouTube shows are in `video.json`.

## Recording it again

The video is recorded on a **fresh site** with fake data only (made-up people, the company Contoso,
`name@example.com` addresses), so it needs no mask script. It is one of the eight videos of the batch
`2-07-service-desk-setup-and-agents`, which share one site and are recorded in the order of the batch file.

1. Run CrestApps.OrchardCore's `CrestApps.OrchardCore.Cms.Web` on an empty `App_Data`, behind the dead proxy, and set it up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`.
2. Enable **Staff**, **Teams**, **Calendars**, **Skills** and **Deployment**, and seed the users, staff members, teams and the role **Support Agent** of the batch's base state (`shots.md`, "Seed data").
3. **Tickets is off** when recording starts: `03-features` enables it on camera, and `05-recipe` runs the **Help desk starter** recipe on camera. After the last clip, snapshot the site: the other seven videos start from it.

Clips, in order: `03-features`, `04-menu`, `05-recipe`, `06-roles`, `07-deployment`. The shot list of the content package (`shots.md`) has every step, value and end frame.

Notes for recording:

- The admin menu names (this build): **Tools** holds Deployments (JSON Import, Package Import, Remote Clients, Remote Instances, **Plans**), Features, Recipes and Testing; Workflows is under **Design**; Roles is under Access Control; Service Desk settings are under **Settings**, Service Desk.
- The sidebar groups are `#left-nav button` elements (the top ones carry `nav-group-label`; nested groups such as Deployments do not). The clip opens a group only when `aria-expanded` is not `true`.
- Roles: the permissions table rows are `tr[data-text="..."]`, and the search box needs real key presses (typing), not a fill. Rows are scrolled into view with `scrollIntoView`.
- Deployment plans: **Add Step** opens a dialog with a search box; each step has an **Add** link (`type=TicketDesksDeploymentStep`, `type=TicketStatusesDeploymentStep`) that leads to a page with **Create**. The clip ends with a reload so the plan shows both steps.
- Recorder preparation steps: `VIDEO_PREPARE=dump` (with `VIDEO_PATH`) and `menu` (lists the visible sidebar items after opening Tools).

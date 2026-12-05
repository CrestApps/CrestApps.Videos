# Workforce Roles and Permissions

**Feature:** `CrestApps.OrchardCore.Workforce`

Which Workforce and Time Tracker permissions exist and how to put them into roles: what the Authenticated role has
from the start (My Work, time off requests, the time clock), a Team Manager role for approving and correcting within
one's own teams, Payroll and Workforce Planner roles, the four Time Tracker permissions, giving users their roles,
and Manage the whole workforce. The role and user editors are OrchardCore's and have their own video (`users-roles`);
this one names every Workforce permission of the time clock, labor rules, My Work, adherence, forecasting and Time
Tracker. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Recorded on a **fresh site** with fake data only (Contoso, Marcus Hill), so it needs no mask script.

1. Set the site up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`.
2. Enable every Workforce feature, Time Tracker and the Workforce for Contact Center features (ids in `shots.md`), so
   every permission is listed. The Interaction Center menu appears with them.
3. Seed the user `marcus.hill` (role Staff only) and the team Customer Support with Marcus Hill as its manager. No
   custom roles exist; the recording creates Team Manager, Payroll and Workforce Planner on camera.
4. Record the clips in order: `03-workers`, `04-managers`, `05-payroll`, `06-tracker`, `07-users`. Each clip starts
   from the state the previous one left, so use a snapshot of the site after each clip when you redo one. Chapters 01
   and 02 are slides.
5. The permission search box needs real key events (the recorder types into it), and the permission rows are matched
   by their label text, for example `Clock in and out`.

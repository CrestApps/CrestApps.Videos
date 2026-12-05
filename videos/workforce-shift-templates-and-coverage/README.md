# Shift Templates, Rotations and Coverage

**Feature:** `CrestApps.OrchardCore.Workforce.ShiftPlanning`

Why a schedule is built from reusable pieces, where those pieces are in the menu, and how to make each one: a shift
template with its hours, breaks, color, teams and skills, a rotation with its pattern of weeks and the people who
follow it, and a coverage requirement with its rows of minimum, target and maximum people. The last chapter shows
what the planner board does with them. Planning and publishing a schedule is the `workforce-shift-planning` video.
The video shows the admin only: no code or configuration files. The title, description and tags YouTube shows are in
`video.json`; the shot list is in `shots.md`.

## Recording it again

The video is one of the five of batch `1-05-wf-shifts`, recorded on one site in this order:
`workforce-shift-templates-and-coverage`, `workforce-shift-planning`, `workforce-open-shifts-and-trades`,
`workforce-time-off`, `workforce-time-off-requests`. Fake data only (the company Contoso and made-up people), so it
needs no mask script.

1. Start a fresh site from the shared Release build with the **Blank** setup recipe (`newsite wfshifts Blank`): site
   name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy so nothing reaches a provider. Set
   the site's time zone to Pacific (`America/Los_Angeles`).
2. Enable **Workforce**, **Workforce Shift Planning**, **Workforce Time Off** and **Time Tracker**
   (`CrestApps.OrchardCore.Workforce`, `CrestApps.OrchardCore.Workforce.ShiftPlanning`,
   `CrestApps.OrchardCore.Workforce.TimeOff`, `CrestApps.OrchardCore.TimeTracker`) before any team is made. Workforce
   turns on Staff, Teams, Skills and Calendars. Labor Rules, Time Clock, My Work and OR-Tools stay off.
3. Seed the data of `shots.md`, "Seed data": the base records of the batch (three users, five teams, six staff
   members, two skills), then the shift template **Day** and an empty draft schedule **Preview** for Service Desk. The template **Late**, the rotation **Service Desk days** and the coverage requirement **Phones** are made on camera.
4. Snapshot the site (`snap`), narrate, and record the clips in order: `03-templates`, `04-rotations`, `05-coverage`, `06-board`. Delete the **Preview** schedule afterwards (its Actions menu, Delete) and snapshot again: the next video starts there.

The recording session completes this section with what it actually did.

`seed-workforce.json` is a recipe with the base records of the batch (steps `Users`, `Skills`, `Teams`, `Staff`, `Workforce` and the `Day` shift template, with the Pacific time zone); import it through Tools, Deployment Plans, Import/Export, Recipe/JSON Import after the features are on.

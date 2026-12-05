# Shift Planning

**Feature:** `CrestApps.OrchardCore.Workforce.ShiftPlanning`

Why a schedule is planned as a draft, how drafts, the planner board and publishing fit together, and how to plan one:
starting a schedule for a team, filling the board with Apply Rotations, single shifts, an open shift and Copy,
running Auto-Schedule, reading the Coverage row and closing a gap, publishing to the team's Workforce calendar,
publishing changes, changing one published shift and reading the change log. Shift templates, rotations and coverage
requirements are made in the `workforce-shift-templates-and-coverage` video; open shifts and trades are the
`workforce-open-shifts-and-trades` video. The video shows the admin only: no code or configuration files. The title,
description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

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
   members, two skills), then the end state of `workforce-shift-templates-and-coverage` (templates Day and Late, the rotation, the coverage requirement), plus an earlier published schedule of Service Desk over the recording week.
4. Snapshot the site (`snap`), narrate, and record the clips in order: `03-start`, `04-fill`, `05-auto`, `06-coverage`, `07-publish`, `08-changes`. Keep the end state: `workforce-open-shifts-and-trades` builds on the published schedule.

The recording session completes this section with what it actually did.

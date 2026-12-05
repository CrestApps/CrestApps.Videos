# Open Shifts and Shift Trades

**Feature:** `CrestApps.OrchardCore.Workforce.ShiftPlanning`

Why a published schedule needs open shifts and trades, where they are in the menu, and how a manager uses them: the
two team settings that decide who an open shift goes to and whether trades need a manager, posting an open shift and
giving it to someone, deciding on claims, offering a trade for a worker, and accepting, approving, declining or taking
back a trade. What workers do themselves in the My Work portal is another video. The video shows the admin only: no
code or configuration files. The title, description and tags YouTube shows are in `video.json`; the shot list is in
`shots.md`.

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
   members, two skills), then the end state of `workforce-shift-planning` (the published two-week schedule of Service Desk with one open shift), plus the two Sunday open shifts and the claims of `shots.md`.
4. Snapshot the site (`snap`), narrate, and record the clips in order: `03-settings`, `04-open`, `05-claims`, `06-trade`, `07-approve`, `08-permissions`. Record while the schedule's first week is still ahead. Keep the end state for the two time-off videos.

The recording session completes this section with what it actually did.

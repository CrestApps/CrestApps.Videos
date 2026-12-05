# Time-Off Requests and Approvals

**Feature:** `CrestApps.OrchardCore.Workforce.TimeOff`

Why a time-off request is checked before it is accepted, where requests, allotments and blackout dates are in the
menu, and how a manager works with them: requesting time off for a person with Check First, the list of requests and
its bulk actions, a request's page with Approve, Decline, Withdraw and Cancel the Time Off, what approved time off
does to published shifts and how it shows on the team calendar, allotments with their waitlist, blackout dates, and
the time-off permissions. Types, policies and balances are the `workforce-time-off` video. The video shows the admin
only: no code or configuration files. The title, description and tags YouTube shows are in `video.json`; the shot
list is in `shots.md`.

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
   members, two skills), then the end state of `workforce-time-off` (types, the Vacation policy, four opening balances) and of `workforce-shift-planning` (the published schedule), plus the three pending requests of `shots.md`.
4. Snapshot the site (`snap`), narrate, and record the clips in order: `03-request`, `04-decide`, `05-shifts`, `06-allotments`, `07-blackout`, `08-permissions`. Record while the schedule's second week is still ahead.

The recording session completes this section with what it actually did.

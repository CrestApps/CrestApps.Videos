# Time Off: Types, Policies and Balances

**Feature:** `CrestApps.OrchardCore.Workforce.TimeOff`

Why time off is kept by rules, how types, policies, balances and the ledger fit together, and how to set them up:
a time-off type and each of its options, a time-off policy with its accrual, limits and teams, a person's balances on
their Time off page, changing a balance by hand, the ledger, and a policy of a person's own. Requesting and approving
time off, allotments and blackout dates are the `workforce-time-off-requests` video. The video shows the admin only:
no code or configuration files. The title, description and tags YouTube shows are in `video.json`; the shot list is
in `shots.md`.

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
   members, two skills), then the time-off type **Vacation**. The type **Sick time**, the policy **Vacation** and Jamie Chen's opening balance are made on camera.
4. Snapshot the site (`snap`), narrate, and record the clips in order: `03-types`, `04-policies`, `05-balances`, `06-adjust`. Then give Sofia Reyes, Daniel Okafor and Elena Rossi their opening balances off camera: `workforce-time-off-requests` builds on them.

The recording session completes this section with what it actually did.

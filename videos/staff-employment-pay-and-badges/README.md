# Staff: Leave, Leavers, Pay and Badges

**Feature:** `CrestApps.OrchardCore.Staff` (with `CrestApps.OrchardCore.Staff.Compensation` and
`CrestApps.OrchardCore.Staff.Badges`)

The parts of a staff record the `staff` video leaves out: the HR or payroll id, the seniority date, the date of
birth, the home base and the time zone; the statuses On leave, Suspended and Terminated, the last day worked and what
termination does; deleting a staff member and adding someone under a manager; the Pay card and the Pay section of the
profile; and the Badge card with its PIN. The video shows the admin only: no code or configuration files. The title,
description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

The video is recorded on the site the Staff, Teams, Skills and Workforce videos share, with fake data only (the
company Contoso and made-up people, pay and PINs), so it needs no mask script.

1. Start a fresh site that reaches no outside provider (in the December 2026 round: `newsite staff Blank`).
2. The site is set up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`, Blue admin scheme.
3. Enable the features **Staff**, **Staff Compensation**, **Staff Badges**, **Teams** and **Workforce**
   (`CrestApps.OrchardCore.Staff`, `CrestApps.OrchardCore.Staff.Compensation`, `CrestApps.OrchardCore.Staff.Badges`,
   `CrestApps.OrchardCore.Teams`, `CrestApps.OrchardCore.Workforce`).
4. In Settings, Staff, tick **Show where each person works** and save. Seed the data of `shots.md`, "Seed data": the team tree, the six staff members, and two more, Tom Becker and Rosa
   Diaz. Everything else is entered on camera.
5. Copy the site's `App_Data` aside, narrate, and record the clips in order: `03-details`, `04-leaving`, `05-pay`,
   `06-badge`. `05-pay` starts in a fresh browser context: the Pay card asks for the signed-in user's password first. Restore the seeded state afterwards: this video changes Tom Becker's status, and the other videos of
   the group expect the six people only.

### What the December 2026 recording did

- The site is the one of the `staff` video, with **Staff Compensation** and **Staff Badges** switched on afterwards
  (Payroll itself stays off) and the people Tom Becker (1007, Installer, reports to Marcus Hill, Install Crew A) and
  Rosa Diaz (1008, Service agent, Service Desk) added off camera by recipe: Rosa is made Active first and then
  Terminated with `terminationDate` 2026-11-30 in a second recipe run, so her Employment history has the rows for
  both. The recipe field for the last day worked is `terminationDate`.
- `05-pay` starts in a fresh browser context (every clip does): the Pay card shows **Pay is private**, **Confirm Your
  Password** opens the confirmation page, and the editor comes back with the Pay card open. The profile's **Pay**
  section then opens at once, because the confirmation lasts ten minutes in the browser, so the narration of `pay-4`
  says "unless you confirmed it in the last ten minutes".
- The rate rows put the newest rate first (**Add New Rate** inserts the row above): the raise starts 2027-01-01, the
  first rate starts on Elena's hire date (2024-09-02). The profile lists them the same way.
- Tom Becker is set to On leave with a last day worked of 2027-01-31 (the last day of the month after the recording),
  so the video is recorded again with dates that are still in the future if the clock moves on.
- Marcus Hill's PIN is set on camera (`4821`); the clip ends on the edit form with **Remove the PIN** showing, without
  ticking it.
- This video leaves the site with Tom, Rosa, pay and a PIN: use `restore` of the snapshot taken before it (or a fresh
  seed) for the videos that expect the six people only.


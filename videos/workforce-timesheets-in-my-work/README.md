# Timesheets in My Work

**Feature:** `CrestApps.OrchardCore.Workforce.TimeClock`

The round trip of a timesheet between a worker and their manager, in the My Work portal: the worker's Timesheet page
(status, totals by pay code, the days), asking for a missed punch, the manager's Approvals page with its Missed
Punches and Timesheets sections, sending a timesheet back from the full timesheet, the worker fixing and submitting it
again, the notifications each step sends, the Status filter of the Timesheets list, the Timesheet action of a staff
row, and the two timesheet and attendance topics of My Work, Settings. Setting up the time clock and the manager's
punch corrections are in `workforce-time-clock`. The video shows the admin only. The title, description, tags and
chapters YouTube shows are in `video.json`.

## Recording it again

Recorded with fake data only (Contoso, the team Customer Support, Jamie Chen, Priya Patel, Marcus
Hill), so it needs no mask script.

1. Start from the clock site of batch `1-04-wf-clock` (Blank recipe, site name **Contoso**, user `admin`), restored
   to its common base snapshot.
2. Enable **Workforce Time Clock** and **Workforce My Work Portal** (ids in `shots.md`); leave Shift Planning off.
3. Seed what `shots.md` lists: a two-week pay schedule whose current period started on the Monday of last week, the
   policy on the team, the role Team manager with Approve timesheets for Marcus Hill, Jamie Chen's punches (one day
   with no clock-out, one with no meal, a holiday added by hand, a locked previous period) and Priya Patel's
   submitted timesheet. Record on a Tuesday to Friday.
4. Record the clips in order, switching users as `shots.md` says: `03-status` and `04-ask` as `jamie.chen`,
   `05-punch` as `marcus.hill`, `06-approve` (Jamie, Marcus, then `admin`), `07-sent-back` (Jamie and Marcus),
   `08-settings` as `jamie.chen`. Chapters 01 and 02 are slides.

The recording session completes this section with what it actually did.

## What the recording session did

- Built a Blank site with **Time Clock** and **My Work** turned on, a Customer Support team with Jamie Chen, Priya Patel and Marcus Hill (the manager), a two-week pay schedule starting Monday 7 December, and a time clock policy with daily overtime after 8 hours.
- Seeded Jamie's punches for the current period (one day with no meal, one public holiday, and Monday 14 December with only a clock-in), a locked and paid previous period, and Priya's submitted timesheet.
- Recorded the clips as Jamie, Marcus and the admin in one go, in story order: Jamie asks for the missing punch, Marcus adds it, Jamie submits, Marcus sends the timesheet back, Jamie fixes it and sends it again, Marcus approves it.
- Opened the timesheet from the My Work menu instead of clicking the notification, because a notification whose link starts with `~/` opened a page-not-found (fixed in CrestApps.OrchardCore PR 1578).
- Recorded with the fix for approved missed punches that stayed in the Missed Punches list (PR 1579).

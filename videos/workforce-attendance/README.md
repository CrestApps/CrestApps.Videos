# Workforce Attendance

**Feature:** `CrestApps.OrchardCore.Workforce.TimeClock`

What an attendance exception is and when the time clock raises one, the Attendance Points card of a time clock
policy, the Attendance list with its filters and the Confirm and Excuse actions, deciding an exception on the
timesheet and in My Work, and a worker's points on their Time clock page. The video shows the admin only: no code or
configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Recorded on a **fresh site** with fake data only (Contoso, the team Customer Support, Jamie Chen, Priya Patel, Sofia
Garcia, Marcus Hill), so it needs no mask script.

1. Set the site up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`.
2. Enable **Workforce Time Clock**, **Workforce Shift Planning** and **Workforce My Work Portal**.
3. Enable **Roles** too, and give a role **Team manager** the permissions *Access admin panel*, *Use the My Work portal*
   and *Approve timesheets*; the user `marcus.hill` has that role (his sign-in is `state-marcus.json`).
4. Seed, off camera: the pay schedule *Every two weeks* (anchor Monday 23 Nov 2026), the policy **Contoso hourly staff**
   (Late grace 5, Longest meal 45, no points), the team Customer Support with that policy, the staff members Marcus Hill
   (Manager; line manager of the others), Jamie Chen, Priya Patel and Sofia Garcia (Members); a schedule for the week of
   30 Nov with 09:00 to 17:00 shifts for Jamie Chen and Sofia Garcia and 12:00 to 20:00 for Priya Patel on Wed 2, Thu 3
   and Fri 4 Dec, published; then the punches through **Add a Punch** (reason `Seed`): everyone's Wed 2 Dec as scheduled,
   Jamie Chen Thu 3 in 09:25 out 17:00 (late start) and Fri 4 in 09:00 only (missed punch), Priya Patel Fri 4 with a
   meal 15:00 to 16:10 (long meal), Sofia Garcia nothing on Fri 4 (no-show). Then change Sofia Garcia's Wed 2 clock-in
   to 09:20 and Priya Patel's Wed 2 and Thu 3 clock-ins to 12:25 and 12:20, so that there are late starts to confirm and to
   excuse (the bulk actions need two rows). Take a snapshot.
5. Record `03-policy` (it opens every timesheet once at its end, so the days are worked out again with the points), take
   a snapshot, then `04-list`, `05-timesheet` and `06-worker` in that order, each from the state the previous one left.
   `06-worker` starts by excusing Sofia Garcia's Wed 2 late start and adding a clock-in at 10:00 and a clock-out at 17:00
   on Fri 4 for her, off camera, so that her total reaches the limit by a newly raised exception (the notice to her line
   manager is sent only then). Chapters 01 and 02 are slides.

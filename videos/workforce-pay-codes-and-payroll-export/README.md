# Pay Codes and Payroll Export

**Feature:** `CrestApps.OrchardCore.Workforce.TimeClock`

The pay codes worked hours are paid under (kept by Pay Setup under Payroll, Management, Pay Codes), a shift
differential with the time clock's Shift Differential Hours card, the Overtime and Holidays And Weekends cards of a
time clock policy, a worker's pay rates as the Time Clock page shows them, making and locking the timesheets of a pay
period, and the export: the recipe that adds the Pay inputs export data pipeline, its steps, publishing and running
it, the Exported badge, and the Past Payroll Exports page. Pay schedules, the other kinds of pay code and the staff
Pay card belong to the Payroll and Staff videos and are only named. The video shows the admin only: the exported file
is never opened on camera. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Recorded on a **fresh site** with fake data only (Contoso, Customer Support, Jamie Chen, Priya Patel), so it needs no
mask script. Pay rates are made-up round numbers.

1. Set the site up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`.
2. Enable **Workforce Time Clock** (it turns on Pay Setup and Time Tracker), **Staff Compensation**, **Data
   Pipelines** and **Media** (ids in `shots.md`).
3. Seed, off camera: the pay schedule *Every two weeks* (anchor Monday 16 Nov 2026, so that the previous period, 16 to
   29 Nov, ended last Sunday and the current one, 30 Nov to 13 Dec, is open); the policies **Contoso hourly staff**
   (rounding 5 minutes, overtime after 40 hours a week) and **Warehouse nights** (rounding 5 minutes, daily overtime 8,
   Late 1 point, *Workers clock in at the work site* with a radius, *In use* unticked), both on that schedule; the team
   Customer Support (kind Team) with Contoso hourly staff; the staff members Jamie Chen (employee number 1001) and
   Priya Patel (1002), members of Customer Support, with no user account; on each staff editor's **Pay** card (confirm
   the password first) Jamie Chen's rates 24.00 from 1 Jan 2025 and 25.50 from 1 Jan 2026 and Priya Patel's 22.00 from
   1 Jan 2026, all for all work. Then make the previous period's timesheets (**Make This Period's Timesheets** with
   that period chosen), add the punches through **Add a Punch** (reason `Seed`) on each of the ten working days, 16 to
   20 and 23 to 27 Nov (Jamie Chen 09:00 to 17:30, Priya Patel 12:00 to 20:00) and **Approve** both timesheets. Do not
   make the current period's timesheets. Take a snapshot.
4. Record `03-codes`, `04-differential`, `05-policy` and `06-rates` in that order (`04` adds the code NIGHT with the
   default multiplier 1, which the form needs, and a premium of 2.50; `05` is cancelled, nothing is saved), take a
   snapshot, then `07-lock` (it makes the current period's timesheets and locks the previous one), take a snapshot, and
   `08-export` (it runs the recipe, publishes and runs the pipeline with **Save to the media library** after Payroll CSV).
   The exported file is never opened. Chapters 01 and 02 are slides.

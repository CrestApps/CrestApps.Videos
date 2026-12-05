# Time Clock Kiosks

**Feature:** `CrestApps.OrchardCore.Workforce.TimeClock`

What a time clock kiosk is, the Time clock page of a staff member with its Kiosk PIN card, adding a kiosk for any
worker or one team and copying its private address, clocking in and out on the kiosk page with a badge number and a
PIN, and giving a kiosk a fresh address, stopping it or deleting it. The video shows the admin and the kiosk page
only. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Recorded on a **fresh site** with fake data only (Contoso, the teams Warehouse, Customer Support and Reception, Daniel
Kim, Sofia Garcia, Priya Patel, Marcus Hill), so it needs no mask script. The kiosk's address holds a private token: it
belongs to a throw-away site that is deleted after recording.

1. Set the site up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`.
2. Enable **Workforce Time Clock** (and what it needs: Payroll, Teams, Staff).
3. Set the site time zone to **America/Los_Angeles** (Settings, General). The kiosk page shows the clock in the
   browser's time zone, so the site and the recording browser must agree.
4. Seed, off camera: the pay schedule *Every two weeks* (anchor Monday 23 Nov 2026); the policy **Contoso hourly staff**
   with nothing ticked under *Workers can punch from*; the teams Warehouse and Customer Support with that policy and
   Reception with none; the staff members Daniel Kim (Warehouse, employee number 1004), Sofia Garcia (Warehouse, no
   employee number), Priya Patel (Customer Support, 1002) and Marcus Hill (Reception, 1003), none with a user account.
   Set Priya Patel's PIN to 3902 and Marcus Hill's to 7150 on their Time clock pages. Take a snapshot.
5. Record `03-pin` (sets Daniel Kim's PIN to 4821), take a snapshot, then `04-kiosk` (adds the kiosk *Warehouse back
   door* for the team Warehouse and writes its address to a temporary file), take a snapshot, then `05-punch` (the
   kiosk page in a window that is not signed in; it also adds a second kiosk, *Front desk*, off camera, for any worker,
   to show that Marcus Hill's team has no policy) and `06-manage`. `06-manage` first makes the period's
   timesheets off camera, because the timesheet a kiosk punch creates is not listed until they are made. Chapters 01
   and 02 are slides.

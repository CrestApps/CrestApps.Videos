# The Workforce Time Clock

**Feature:** `CrestApps.OrchardCore.Workforce.TimeClock`

Why hours are better recorded as they are worked, how a pay schedule, time clock policies, teams and timesheets fit
together, and how to add a pay schedule and a policy, give a team its policy and site coordinates, clock in and out with
breaks and meals from My Work, read the worker's timesheet and ask for a missed punch, correct punches as a manager,
and submit, approve, send back, reopen and lock timesheets. Attendance, kiosks, pay codes and the export to payroll are only
named (each has its own video; pay schedules and pay codes belong to Pay Setup of the Payroll module). The video shows the admin only: no code or configuration files. The title, description, tags and chapters
YouTube shows are in `video.json`.

## Recording it again

Recorded on a **fresh site** with fake data only (the company Contoso, the team Customer Support, the staff members
Jamie Chen, Priya Patel and Marcus Hill), so it needs no mask script.

1. Set the site up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`.
2. Enable **Workforce Time Clock** (it turns on **Pay Setup** and **Time Tracker**) and **Workforce My Work Portal**
   (ids in `shots.md`). Leave Workforce Shift Planning
   off, so clocking in at recording time raises no late start.
3. Seed, off camera: the team **Customer Support** and the three staff members linked to their user accounts. No pay
   schedule and no policy exist before `03-policy`.
4. Record `03-policy` and `04-team` as `admin`. Then, off camera, add the earlier days of the pay period (the previous
   Monday to Friday of the current period, 9:00 to 17:00 with a 30-minute meal) for Jamie Chen, leaving Monday's
   clock-out missing, and for Priya Patel, through **Add a Punch** on their timesheets; submit and approve Priya Patel's
   timesheet of the previous pay period (the one the lock step uses), and give Marcus Hill no punches. Sign in once as
   `jamie.chen` and choose **Mark All Read** on My Work, so the Home entry shows no count. Take a snapshot.
5. Run `Recorder setup` to sign in as `admin` (`state.json`), and keep one sign-in per worker (`state-jamie.json`,
   `state-priya.json`). Record `05-clock`, `06-timesheet` as `jamie.chen`, `07-corrections` as `admin` and `08-approve`
   (its first step as `jamie.chen`, the rest as `admin`; the Priya Patel submission is made off camera). Record from the
   snapshot, in this order. Chapters 01 and 02 are slides.
6. The user names show as `jamie.chen`, `marcus.hill` and `priya.patel`, as the screens do. Notifications are hidden
   during the capture by an init script of the recorder, and the policy form's numbers are typed after clearing their
   defaults.

# Payroll: US State and Local Taxes

**Feature:** `CrestApps.OrchardCore.Taxation.IncomeTax.UnitedStates` (with `CrestApps.OrchardCore.Payroll` and
`CrestApps.OrchardCore.Payroll.UnitedStates`)

How a payroll user sets up United States state and city income taxes and sees them: a state income tax rule with the
state withholding certificate method, city rules for residents and nonresidents in one group, verifying a rule, the
company's state and local tax registrations, where people work and assigned rates, work site jurisdictions on a team,
the home address and the state tax election on a pay profile, the state and city lines on the pay preview and the pay
statement, and boxes 15 to 20 of Form W-2. The video shows the admin only: no code or configuration files. The title,
description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

1. Site of batch `2-03-payroll-runs`: setup recipe **Blank**, site name **Contoso**, the **Payroll sample** recipe
   run, plus the **Teams** feature. Settings, Payroll: **The person who prepared a pay run may approve it** ticked.
   Record while pay dates fall in 2026.
2. Seed as `shots.md` lists (a tax table, a Michigan unemployment rule, the team Detroit Office, the staff members
   Jamie Chen and Marcus Hill with pay profiles in Detroit and Dearborn). Create the two staff members **without** a
   user: a staff member linked to a user takes the user name as its name on screen (`jamie.chen`), so the video shows
   them with the Name field instead. Confirm the password off camera before the clips that show pay.
3. Record the clips in order: `03-state-rule`, `04-city-rules`, `05-company`, `06-people`, `07-statement`, `08-w2`.
   - `06-people` posts Jamie Chen's pay profile once off camera with the jurisdiction `US-MI` and no day: the New Tax
     Election card shows the Form W-4 fields until a post, then the state certificate's fields (see `shots.md`,
     "Possible bugs").
   - Between `06-people` and `07-statement`, and before `pay-3`, do the off-camera steps of `shots.md` (Marcus Hill's
     work site and election; the run *Detroit office pay* processed for the two people, period 22 Nov to 5 Dec, pay
     date 11 Dec; a draft W-2 filing).
   - The headless browser has no PDF viewer, so `08-w2` saves Jamie Chen's W-2 PDF, renders it to a picture with
     `recorder/pdf2png.py` (Python with `pypdfium2`) and shows the picture over the page with the highlights.
4. This is the first of four videos recorded on the site after the pay run videos: `payroll-garnishments`,
   `payroll-liabilities-and-deposits` and `payroll-my-pay` follow and use what it leaves.

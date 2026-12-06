# Payroll: Pay Profiles

**Feature:** `CrestApps.OrchardCore.Payroll`

How a payroll user sets up a staff member to be paid: where pay profiles live (the Pay section of a staff member's
profile, behind a password), adding a pay profile with its pay schedule, worker type and overtime, the yellow box
that lists what is still missing, every field of the Pay Profile card (tipped wage, backup withholding, status, legal
name, work site, retro pay), the Pay card read from the staff member, the protected tax id with its duplicate warning
and the page that shows the full number, where the cost goes, the home address, and the Payroll card on the staff
profile. The video shows the admin only: no code or configuration files. The title, description, tags and chapters
YouTube shows are in `video.json`.

## Recording it again

1. Site of batch `2-02-payroll-setup` (setup recipe **Blank**, site name **Contoso**), after the first four videos:
   Payroll, United States Income Tax, United States Payroll Filings, Bank Accounts and Teams on, Multiple Employers
   off; the pay schedule *Every two weeks*, the saved company with its US and US-WA registrations, the federal rules
   of 2026 and the team *Seattle Office* in place.
2. Seed as `shots.md` lists: the users and staff members Jamie Chen (salary 65,000) and Diego Ramirez (hourly 24.00),
   and a bare pay profile for Diego with the tax id `987-65-4321`.
3. Record the clips in order: `03-add`, `04-profile`, `05-tax-id`, `06-address`, `07-ready`. Confirm the password on
   camera in `add-1`, and again off camera if a later clip starts more than 10 minutes after.
4. Leave Jamie Chen's profile without a tax election and without net pay: `payroll-tax-elections-and-pay-distribution`
   adds them on camera next.

### What the December 2026 recording did

- Recorded on the `payroll` site of batch `2-02-payroll-setup` as the income tax rules video left it, with two staff
  members added off camera: **Jamie Chen** (`P201`, salary 65,000 from 2026-01-01, user `jamie.chen`) and **Diego
  Ramirez** (`P202`, hourly 24.00 from 2026-01-01, user `diego.ramirez`), both with the password of the other sites.
  The pay schedule **Every two weeks** of the first video had to be created again off camera (a Monday start of
  2026-01-05, paid 5 days after the period ends), because the batch site carried no schedule. Diego's pay profile was
  added off camera with the tax id `987-65-4321`, so the duplicate warning of `tax-2` names him.
- The password is confirmed on camera in `add-1` and off camera at the start of every later clip, since each clip is
  recorded in a new browser session. After the confirmation the profile opens on the Pay section by itself.
- **Show the Full Number** is a button, not a link, and the page it opens says "This view was recorded. Don't copy the
  number anywhere it isn't needed." (the page is titled **Tax Id of Jamie Chen**).
- `04-profile` types the legal name and chooses the work site without saving on camera; the take saves the page off
  camera at the end so the next clips find them. Pay type and the salary on the Pay card are read-only there.
- Clips `03-add` to `07-ready` were recorded in one take from the same snapshot, in order, because each clip needs the
  saved profile of the one before. Jamie's profile ends **without** a tax election and without net pay (the yellow
  box keeps its two lines); the next video adds them.
- The yellow box lists, in this order: "Enter the tax id.", "Enter the tax election for US.", "Choose how net pay is
  paid: a bank account or a check."

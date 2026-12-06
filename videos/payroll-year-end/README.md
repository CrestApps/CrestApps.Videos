# Payroll Year End

**Feature:** `CrestApps.OrchardCore.Payroll.UnitedStates` (with `CrestApps.OrchardCore.Payroll`, My Pay and Data
Pipelines)

How a payroll user closes a payroll year: the Year End page and the pay runs that block closing, closing the year and
what a closed year stops, the Forms W-2 and W-3 it prepares with their totals, each person's statement and PDF,
Forms 1099-NEC and 1096 for contractors with the note for a missing tax id, marking a form as filed and the
notification and Tax forms list each person sees, the SSA EFW2 wage file written by a data pipeline, and reopening a
year. The video shows the admin only: no code or configuration files. The title, description, tags and chapters
YouTube shows are in `video.json`.

## Recording it again

1. The site `payroll-filings` leaves (batch `2-04-payroll-filings`): Blank, Contoso, Payroll sample, two processed
   runs in September 2026, Notifications on.
2. Seed off camera as `shots.md` lists: the user `riley.chen` linked to Riley Chen, the contractor Dana Brooks with a
   pay profile and no tax id, a processed Contractors run paying 2,500.00, a regular run left **Approved** (the
   blocker), and a `US` registration with Agency `SSA`.
3. Run `Recorder prepare` once: it signs `riley.chen` in and saves `state-riley.chen.json` (not committed). The PDF of
   `w2-4` is drawn by `recorder/pdf-to-png.py` (Python with `pymupdf`), because the recording browser has no PDF viewer.
   Record the clips in order: `03-check`, `04-close`, `05-w2`, `06-1099`, `07-file` (with the switch to `riley.chen`
   for `tell-2`), `08-efw2`, `09-reopen`. The last clip reopens 2026, so the next videos find the year open.
4. Fifth video of the batch; `payroll-reports-and-history`, `payroll-automation-and-deployment` and `payroll-canada`
   follow.

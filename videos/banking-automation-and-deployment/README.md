# Banking Automation and Deployment

**Feature:** `CrestApps.OrchardCore.Banking` (with `CrestApps.OrchardCore.Banking.Checks` and
`CrestApps.OrchardCore.Banking.Disbursements`)

Why banking needs daily tasks and a trace, and how an administrator schedules the Mark Stale Checks and Settle
Disbursement Batches tasks with a Timer Event, starts workflows on the banking events (bank accounts, checks,
disbursements), reads the Banking, Checks and Disbursements events of the Audit Trail and their settings, moves bank
accounts, check layouts, the check register and disbursements to another site with deployment plans, and which data
sets the Report Builder reads. The video shows the admin only: no code, recipe files or configuration files. The
title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Last video of batch `2-01-banking`, recorded on the site the other seven videos left (fake data only: Contoso,
Woodgrove Bank, made-up payees), so it needs no mask script.

1. The **Blank** site named **Contoso**, with **Bank Accounts**, **Checks**, **Disbursements**, **Direct Deposit**,
   **Audit Trail**, **Workflows**, **Deployment** and the Report Builder on (ids in `shots.md`).
2. Expected from the earlier videos: the workflow **Mark stale checks daily** (`banking-check-register` seed), the
   Audit Trail records of the number shown, the account changes, the check edit and the bank file download. If a
   video was skipped, make those records off camera (`shots.md`, "Seed data").
3. Record the clips in order: `03-stale`, `04-settle`, `05-events`, `06-audit`, `07-deploy`, `08-reports`. Chapters
   01 and 02 are slides.

The recording session completes this section with what it actually did.

## Notes from the take

- One narration change: `dep-3` no longer says what the **Check layouts** step exports and adds only **Check register** and
  **Disbursements** on camera. On the screen the **Check layouts** card of **Add Step** and its row in the plan have no
  name and no description (the step has no display driver), so adding it would show an empty row.
- The Audit Trail records of the earlier videos were already there; the records **Bank account added** and **Bank account
  removed** are made off the camera (an account **Old Savings** is added and deleted).
- `03-stale` opens the workflow **Mark stale checks daily** that `banking-check-register` made; its **Instances** list shows
  the runs the timer made since then (finished ones and one waiting for the next run).
- `04-settle` saves and publishes the workflow **Settle bank file batches** (Timer Event `0 7 * * *`, task **Settle
  Disbursement Batches**, 3 days). `05-events` creates **Tell payroll about verified accounts** with a **Bank Account
  Status Changed** event set to **Verified**; the workflow is deleted afterwards and never published.
- `07-deploy` makes the deployment plan **Banking to new site** (**Bank accounts** without the numbers, **Check register**,
  **Disbursements**), runs it to a file download (the file is never opened) and shows the import page, importing nothing.
- `08-reports` opens a new report in the Report Builder, looks at the data set picker (Banking, Checks, Disbursements) and
  leaves without saving.

## Seen on screen, not fixed

- The **Check layouts** deployment step has no card title or description in **Add Step** and no row title in a plan.
- The audit entry **Bank account number shown** shows who and when only; the number is never written, as intended.

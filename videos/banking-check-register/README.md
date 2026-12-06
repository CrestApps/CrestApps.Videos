# The Check Register

**Feature:** `CrestApps.OrchardCore.Banking.Checks`

Why a printed check still needs a record, how the register is organized, and how to read it (rows, badges, search,
the bank account and status filters, the statuses), mark a check cleared and take that back, void a check with a void
date and a reason, record a stop payment, reissue a check and spot a replaced check the bank paid anyway, recognize
stale checks, set up the positive pay file with its recipe and data pipeline, and grant the three Checks permissions.
Check layouts, writing and printing checks, and the automation each have their own video. The video shows the admin
only: no code or configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Recorded on the site `banking-writing-and-printing-checks` left, with fake data only (Contoso Operating at Woodgrove
Bank; the payees Fabrikam Inc, Adventure Works, Northwind Traders, Litware Inc, Jamie Chen, Priya Patel and Marcus
Hill), so it needs no mask script.

1. The **Blank** site named **Contoso** of batch `2-01-banking`, with **Bank Accounts**, **Checks** and **Audit
   Trail** on, the account **Contoso Operating** and the checks the previous video left (table in `shots.md`).
2. Seed, off camera: the hand-written check 187 to Litware Inc dated 200 days ago, and the workflow **Mark stale
   checks daily** run once so that check reads **Stale** (`shots.md`, "Seed data"). Take a snapshot.
3. Record the clips in order: `03-read`, `04-clear`, `05-void`, `06-reissue`, `07-stale`, `08-positive`,
   `09-permissions`. Chapters 01 and 02 are slides.
4. Take a snapshot: `banking-automation-and-deployment` starts from this state (the workflow and the Audit Trail
   records it shows).

The recording session completes this section with what it actually did.

## Notes from the take

- No narration was changed.
- The workflow **Mark stale checks daily** is made off the camera: its Timer Event needs the feature **Workflow Timers**
  (`OrchardCore.Workflows.Timers`), and the first run waits for the next minute of the CRON expression, so check 187
  reads **Stale** about three minutes after the workflow is published.
- `08-positive` runs the recipe **Positive pay file** on the camera and shows the Void field (`[IsVoid]`) on the
  **Fields** tab of the Check register step. The other clips only look at the draft pipeline it makes.
- `09-permissions` opens the role **Bank Clerk** and ends without saving anything.
- The PDF and CSV files are never shown.

## Seen on screen, not fixed

- Petty Cash is listed as "Petty Cash ()" in the bank account lists of the register filters.
- The Reissue confirmation says "a new check with the next number" even when the replacement waits to print.

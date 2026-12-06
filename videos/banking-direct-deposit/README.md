# Direct Deposit

**Feature:** `CrestApps.OrchardCore.Banking.DirectDeposit`

Why paying by ACH needs a bank file, how the settings, test entries, files and returns fit together, and how to set
up bank files on the business's account, check a payee's account with a test entry (prenote), batch and release
payments sent by Bank file (ACH), download the file or deliver it with a data pipeline, import the bank's return
file, and mark a batch paid. The video shows the admin only: no code, configuration files or file contents. The
title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only; no bank is contacted. Third of four videos on one site, after `banking-disbursements`.

1. Start from the site the earlier videos left (Jamie Chen's and Marcus Hill's accounts Verified, Priya Patel's
   Unverified).
2. Enable **Direct Deposit** (`CrestApps.OrchardCore.Banking.DirectDeposit`), **Data Pipelines**
   (`OrchardCore.DataPipelines`) and **Data Pipelines - SFTP** (`OrchardCore.DataPipelines.Sftp`). Leave the Plaid
   features and Payroll off.
3. Seed a pending payment to **Marcus Hill** (480.00, Bank file (ACH)) and an empty pipeline **Send bank files to
   Woodgrove**.
4. Record `03-setup`, `04-prenote`, `05-batch`, `06-release`; then release the test entry's batch off camera and
   make the two-line return file from the trace numbers (see `shots.md`); record `07-pipeline`, `08-returns`,
   `09-settle`.
5. Afterwards set **Jamie Chen's Checking** back to Verified for `banking-plaid`.

## Notes from the take

- `pre-2`: the account's **Status** box on its page still reads **Unverified** after the test entry starts; the words
  **Verification sent** are on the **Bank Accounts** list row, so the clip shows that row.
- `stl-2` (narration changed): the settled test entry did not move the payee's account to **Verified**, so the step now
  says the settling is what finishes the check, and the clip shows the settled test entry instead of the account. See
  "Seen on screen" below.
- The batch date (`Arrives`) is typed on the month part of the date box, `12/07/2026`, the next working day of the take.
- Releasing a batch lists the earlier **Settled** batch of the Disbursements video too, so rows are found by amount
  (`1,730.00`), not by "2 disbursements".
- `07-pipeline` throws away an unfinished draft of **Send bank files to Woodgrove** off camera before it records; the
  designer only drags a step while its step panel is open, so the clip never closes the panel before a drag.
- The return file `contoso-return.txt` is a two-line text file the lane makes after `06-release` from the two trace
  numbers (R03 for Marcus Hill, a C01 change to `000111222399` for Jamie Chen); it is not committed.

## Seen on screen, not fixed

- **Check With Test entry (prenote)** leaves a second record of the payee's account: the **Bank Accounts** list shows
  **Priya Patel's Checking** twice (one **Unverified**, one **Verification sent**), and "N items / M items in total"
  disagree. When the test entry settles, the account is not verified: the first record answers the lookup and is not
  in **Verification sent**. Corrected accounts of a return (Jamie Chen's Checking) did not duplicate.


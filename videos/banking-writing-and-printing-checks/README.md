# Writing and Printing Checks

**Feature:** `CrestApps.OrchardCore.Banking.Checks`

Why checks are better written and printed from one register, the three ways a check gets its number, and how to set
the next check number when stock is loaded, write a check (bank account, check number, payee, amount, date, memo and
the payee's address), record a check written by hand, edit a check before it prints, print checks from the register
as one PDF with vouchers, print queued checks in a print run on pre-printed checks with the confirmation of every
sheet and spoiled checks, and reprint a printed check with a reason. Check layouts, and voiding, reissuing, stopping
and clearing checks, each have their own video. The video shows the admin and the printed PDF only: no code or
configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Recorded on the site `banking-check-layouts` left, with fake data only (Contoso Operating at Woodgrove Bank, the
payees Fabrikam Inc, Northwind Traders, Adventure Works, Jamie Chen, Priya Patel and Marcus Hill), so it needs no mask
script.

1. The **Blank** site named **Contoso** of batch `2-01-banking`, with **Bank Accounts**, **Checks** and **Audit
   Trail** on (ids in `shots.md`), the account **Contoso Operating** and its default layout **Woodgrove pre-printed**.
2. Seed, off camera: three checks that wait for a number (Jamie Chen, Priya Patel, Marcus Hill). Take a snapshot.
3. Record `03-numbers`, `04-write`, `05-hand` and `06-edit`; write check 5002 (Adventure Works) off camera; record
   `07-print`, `08-run` and `09-reprint`. Chapters 01 and 02 are slides.
4. The prints are file downloads: reload the register after each, and show the first page of the PDF where the shot
   list asks for it.
5. Take a snapshot: `banking-check-register` starts from the checks this video leaves (table in `shots.md`).

The recording session completes this section with what it actually did.

## Notes from the take

- No narration was changed.
- The PDF files the print answers with are downloaded, never shown: `print-2` holds on the register (after a reload,
  both rows read **Printed**) and the narration describes the file; `run-4` stays on **Print and Confirm** after
  **Download the Checks**.
- Printing from the list asks "Are you sure you want to print with the account's default layout these items?" in a
  **Bulk Action** dialog; the take confirms it with **Ok**.
- The three checks that wait for a number are written off the camera before `03-numbers`; check 5002 (Adventure Works,
  480.00) is written off the camera between `06-edit` and `07-print`.
- The **Bank account** list of **Write a Check** also offers **Petty Cash ()**, because it lists every business
  account.

## Seen on screen, not fixed

- The warning on **Reprint Check 5001** says the Audit Trail records the reprint and why; the narration does not
  repeat it (see "Possible bugs" above).
- **Next Check Numbers** lists every business account, **Petty Cash** included, in the card **Now**.


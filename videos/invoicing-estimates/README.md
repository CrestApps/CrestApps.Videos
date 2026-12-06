# Invoicing Estimates

**Feature:** `CrestApps.OrchardCore.Invoicing.Estimates`

Writing an estimate under Commerce, Estimates (Prepared For, the lines, the offer with validity, a deposit and what
happens when it is accepted, the printed text), sending it and its link for the customer, revising it, the customer's
page where it is accepted or declined without signing in, recording an answer yourself, canceling and expiry, and
turning it into a deposit invoice, a part invoice or the whole invoice. The video shows the admin and the customer's
page only: no code or configuration files. Fourth video of the batch `2-06-invoicing`.

## Recording it again

1. The batch site (`invoicing-invoices/shots.md`, "Site"; setup recipe `OnlineStore`), after
   `invoicing-credit-notes-and-corrections`. Enable **Invoicing Estimates**. E-mail stays on the pickup directory of the batch site.
2. Seed the two draft estimates of `shots.md` ("Seed data") for Adventure Works and Fabrikam Inc, unsent. `snap estimates`.
3. Narrate, then record the clips in order: `03-write`, `04-send`, `05-revise`, `06-customer` (customer's page in a
   private window), then off camera Send to the Customer on the two drafts (EST-1002, EST-1003), then `07-answer`, `08-invoice`.

## What the recording did

- The estimate for Northwind Traders is written with **Name on the estimate** `Jamie Chen` and **E-mail**
  `jamie.chen@example.com`, because an estimate for a business account has no e-mail of its own: with both empty,
  **Send to the Customer** numbers the estimate but says "The estimate has no e-mail to send it to. Type one." The
  recording shows the two fields filled so the confirmation reads "Estimate EST-1001 was e-mailed to the customer."
  (`shots.md` has them empty; the docs fix is to say that a business account needs the e-mail typed on the estimate.)
- The search of `07-answer` uses `Jamie`, the name on the estimates, because the list does not search the account's name.
- The two drafts of the seed (Adventure Works, Fabrikam Inc) are sent off camera, with no e-mail, so they are numbered
  EST-1002 and EST-1003 and stay Awaiting answer. The list then shows no draft row, so "Draft rows have Edit" is narrated only.
- Valid until is three weeks from the recording day (12/26/2026); the revision is valid for the site's default days.
- No part of the e-mail pickup folder is shown.

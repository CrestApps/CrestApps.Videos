# Invoicing: Create and Issue Invoices

**Feature:** `CrestApps.OrchardCore.Invoicing`

The invoices list under Commerce, Invoices (search, the Status and Payment filters, the badges), every card of the
invoice editor (Billed To, Lines, Payment Schedule, Payment, Printed Text), and what issuing does: the number, the due
date from the payment term, the Open and Unpaid badges, the history and the transaction the invoice posts. The video
shows the admin only: no code or configuration files. First video of the batch `2-06-invoicing`.

## Recording it again

1. `newsite invoicing OnlineStore` (site name **Contoso**, user `admin`, Blue admin scheme, dead proxy).
2. Enable the batch's features (the table in `shots.md`, "Site"), and set **Settings, Email** to SMTP with a pickup
   directory off camera (needed from the second video on).
3. Seed the site as `shots.md` says ("Seed data"): the payment terms Net 30, Net 15 and Due on receipt, the default
   currency USD, the 8% sales-tax rule, the products Ergonomic Desk Chair and Standing Desk, the business accounts
   Fabrikam Inc, Northwind Traders and Adventure Works, the four issued invoices and the draft *Office fit-out*.
   `snap seeded`.
4. Narrate, then record the clips in order: `03-list`, `04-billed-to`, `05-lines`, `06-schedule`, `07-payment`,
   `08-text`, `09-issue`. Clips `04` to `08` are one pass through the editor of one invoice (Fabrikam Inc); `09-issue`
   issues it and then issues the seeded draft *Office fit-out*, which has the payment schedule.
5. Leave the site as it is for `invoicing-sending-and-payments`, which starts from the invoice issued here.

# Invoicing: Late Fees and Statements

**Feature:** `CrestApps.OrchardCore.Invoicing.Collections`

Invoicing Collections: a late-fee policy under Commerce, Late Fees (its Policy, Fee and Schedule cards), charging the
late fee due on an overdue invoice and the debit note it makes, keeping one invoice (No late fees) or one customer
(Reminders and late fees on the account's page) out of late fees, and customer statements under Commerce, Statements:
open invoices with their age, or a period's activity, as a PDF or by e-mail. The video shows the admin only: no code or
configuration files. Seventh video of the batch `2-06-invoicing`.

## Recording it again

1. The batch site after `invoicing-recurring-invoices`.
2. Enable **Invoicing Collections**. No late-fee policy may exist yet.
3. Seed as `shots.md` says: the overdue invoice *Network upgrade* (issued 55 days back, Net 30), the partly paid
   invoice *On-site support* (issued 100 days back), and the draft *Server maintenance*, all for Northwind Traders.
   `snap seeded7`.
4. Narrate, then record the clips in order: `03-policy`, `04-fee`, `05-schedule`, `06-charge`, `07-spare`,
   `08-statement`. Clips `03` to `05` are one pass through the policy editor. Record `03` to `06` without crossing a
   quarter past the hour (the late-fee task).

## What the recording did

- Overdue invoices (seed): INV-1015 (Network upgrade, 2,400.00 plus 8% tax, issued 55 days before, due 25 days late) and
  INV-1016 (On-site support, 4 hours at 150.00, issued 100 days before, 200.00 paid by cash) for Northwind Traders, and
  the draft Server maintenance (300.00). Dates were typed through the New Invoice form's **Issue date**.
- The policy (`1.5% a month after 10 days`, 1.5% of what is due, 10 grace days, every 30 days, at most 6, minimum balance
  50) was made over clips 03 to 05 on a new policy page filled card by card, saved in `05-schedule`, and the fee on
  INV-1015 (38.88: 1.5% of 2,592.00, tax included) was charged by hand in `06-charge`. `03-policy` to `06-charge` were
  taken in the minutes after quarter past, before the hourly task could run.
- The draft Server maintenance was not saved with **No late fees** ticked. Adventure Works got **Charge no late fees**.
- The statement e-mail went to the pickup directory; no page or folder of it is shown.

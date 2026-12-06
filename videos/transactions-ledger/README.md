# Transactions: The Ledger

**Feature:** `CrestApps.OrchardCore.Transactions`

Why every balance a customer owes is a transaction, how the Transactions list, the Summary, the Timeline and the
actions fit together, and how to find a transaction, read it, record a payment that arrived outside the site, keep an
overpayment as customer credit and spend it on another balance, adjust or waive what is owed, take an entry back, send
a reminder or the invoice, pause the scheduled reminders, add a note, mark a balance paid and cancel one. A balance
charged to a saved card is shown on slides. The video shows the admin only: no code or configuration files. The
title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Recorded on the batch's **Online store** site (`newsite <name> OnlineStore`, site name **Contoso**, user `admin`)
with fake data only (the customers Jamie Chen and Priya Patel, `@example.com` addresses); nothing reaches a provider.

1. Record `payment-terms` first on the same site: it leaves the term **Net 30** and one issued invoice for Fabrikam Inc.
2. Enable **Invoicing**, **Transaction Reminders**, **Store Credit** and **Send Payment Receipts** (ids in
   `shots.md`). Transactions, Receipts, Customers, Orders and Pay Later come with the setup recipe.
3. Seed off camera (`shots.md`, "Seed data"): the users `jamie.chen` and `priya.patel`, and four issued invoices
   (Commerce, Invoices, **New Invoice**), which post the four transactions the video works on. Take a snapshot.
4. Record the clips in order: `03-list`, `04-summary`, `05-payment`, `06-credit`, `07-adjust`, `08-remind`,
   `10-close`. Chapters 01, 02 and 09 are slides.
5. `transactions-automation` is recorded after this video on the same site and uses what it leaves.

What the recording did:

- The clips ran in order on one site, from a snapshot with four issued invoices (INV-1002 to INV-1005, all due in 30
  days). `03-list` searches, opens the **Status** and **Source** filters and opens INV-1002. `04-summary` walks the
  **Summary** and the **Timeline** of that balance.
- `05-payment` records a payment of 250.00 by check on INV-1002 (it becomes **Partially paid**). `06-credit` records a
  payment of 450.00 by bank transfer on INV-1003 with **Customer credit** ticked, so the extra amount stays as credit, and
  then applies that credit to INV-1004 from its **Apply customer credit** card.
- `07-adjust` takes 50.00 off INV-1002 as a **Discount** and then takes that adjustment back; the 250.00 payment stays.
  `08-remind` clicks **Send Reminder** (the owner has no notification channel on this site, so the page says the reminder
  could not be sent), points at **Send Invoice** without sending it, and pauses the scheduled reminders.
- `10-close` adds a note to INV-1004, uses **Mark as Paid**, and cancels INV-1005 with a reason.
- The site ends with INV-1002 **Partially paid** (250.00 paid, 500.00 outstanding), INV-1003 and INV-1004 **Paid** and
  INV-1005 **Canceled**; `transactions-automation` is recorded next on it.
- The narration of the reminder step was reworded after the recording: it no longer claims the reminder was sent.

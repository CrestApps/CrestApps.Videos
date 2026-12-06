# Invoicing: Credit Notes and Corrections

**Feature:** `CrestApps.OrchardCore.Invoicing`

Correcting an issued invoice: a credit note (the reason, the three ways to give the credit, crediting lines in part,
issuing, print and PDF), voiding, writing off and reinstating, and revising an invoice, which voids the original and
links the two. The video shows the admin only: no code or configuration files. Third video of the batch
`2-06-invoicing`.

## Recording it again

1. The site of `invoicing-sending-and-payments`, after that video (setup recipe `OnlineStore`; features and seed in
   the `shots.md` of `invoicing-invoices` and of that package).
2. Check the records this video expects (`shots.md`, "Seed data"): the Fabrikam Inc invoice partly paid, the open
   unpaid invoice of Northwind Traders, the invoice *Duplicate of the March retainer* and the partly paid invoice of
   Adventure Works. `snap seeded3`.
3. Narrate, then record the clips in order: `03-credit`, `04-lines`, `05-void`, `06-write-off`, `07-revise`.

## What the recording did

- `03-credit` to `07-revise` were recorded in order on the site left by `invoicing-sending-and-payments` (snapshot
  `sent`). `New Credit Note` makes a draft credit note at once, so `04-lines` opens that draft from the invoice's
  *Credit notes* card and fills the reason off camera before the capture starts.
- The select of `cn-3` and `cn-4` is a native control, which a recording does not draw open: the clip highlights it
  and changes its value instead.
- The first credit note is CN-1001 (339.23); the revision of *Support hours, March* is INV-1011.
- After `07-revise` the site is left as it is for `invoicing-estimates` (snapshot `revised`).

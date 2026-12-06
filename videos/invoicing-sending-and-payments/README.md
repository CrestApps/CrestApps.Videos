# Invoicing: Send Invoices and Take Payments

**Feature:** `CrestApps.OrchardCore.Invoicing`

Sending an invoice by e-mail, printing it, its PDF and its share link; the page a customer opens from the link, the
Invoices page of their account and the Invoices section of a business account's page; recording an offline payment
on the invoice's transaction, the *Charge the customer's saved card* option, deposit invoices, and the invoices made
for draft orders and for orders paid on account. The video shows the admin and the customer's pages only: no code or
configuration files. Second video of the batch `2-06-invoicing`.

## Recording it again

1. The site of `invoicing-invoices` (setup recipe `OnlineStore`, the features and the seed of its `shots.md`), after
   that video: the invoice of Fabrikam Inc is issued and unpaid.
2. Add the seed of this package's `shots.md`: the user `dana.reed` as a member of Fabrikam Inc, the draft *Training,
   two days* for Northwind Traders, the draft order, and (if it can be placed) the order on account. `snap seeded2`.
3. Narrate, then record the clips in order: `03-send`, `04-share`, `05-customer`, `06-payment`, `07-deposit`,
   `08-orders`.
4. Leave the site as it is for `invoicing-credit-notes-and-corrections`: it expects the Fabrikam Inc invoice partly
   paid and the Northwind Traders job invoice issued.

## What the recording did

- `03-send` to `08-orders` were recorded in order on the site left by `invoicing-invoices`, after the seed of
  `shots.md` (snapshot `seeded2`); the page of the sent invoice is warmed off camera, since its first load is slow.
- `05-customer` signs in and out inside one browser context off camera: signed out for the share link, as
  `dana.reed` for the account's invoices, then as the admin for the business account's page.
- The order on account was placed as `dana.reed` on the front end with a flat shipping rate of 10.00. The invoice of
  an order is made as a draft when its total differs from the ledger's debt: the order's checkout did not tax the
  shipping but the invoice does (the invoice came to 387.72 and the ledger entry to 386.92), so the draft was
  issued off camera with the shipping line set to 9.26 so that the two match. `ord-3` shows the issued invoice.
- After `08-orders` the site is left as it is for `invoicing-credit-notes-and-corrections` (snapshot `sent`).

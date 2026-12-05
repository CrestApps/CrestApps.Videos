# Disbursements

**Feature:** `CrestApps.OrchardCore.Banking.Disbursements`

Why outgoing payments need one record, how disbursements, batches and ways to send fit together, and how to record a
payment by hand, read and filter the list, cancel a payment, batch payments with an arrival date, release a batch,
and what to do when a release fails, plus the two permissions. The video shows the admin only: no code or
configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only (Contoso, Northwind Traders, Fabrikam Inc, Adventure Works). Second of four videos on one site, after
`banking-bank-accounts`.

1. Start from the site `banking-bank-accounts` left (Blank recipe, Bank Accounts, Staff; **Contoso Operating**
   Verified).
2. Enable **Disbursements** (`CrestApps.OrchardCore.Banking.Disbursements`). Leave Direct Deposit, the Plaid
   features and Payroll off.
3. Seed two pending payments sent by Paid outside the system: **Fabrikam Inc** 2,400.00 and **Adventure Works**
   320.00.
4. Record the clips in order: `03-record`, `04-list`, `05-batch`, `06-release`, `08-permissions`. Chapter `07` is
   slides.

## Notes from the take

- No narration was changed: every step matches the screen.
- The **Disbursement Batches** status filter is a plain list (**All batches**, Open, Released, Settled, Cancelled); the
  clip highlights it instead of opening it, since the browser draws a plain list outside the page.
- Batching asks for a confirmation (**Bulk Action**) before the batch is made; the clip confirms it.
- The take ends with **Northwind Traders** and **Fabrikam Inc** Settled in one batch of 4,250.00 USD from
  **Contoso Operating**, and **Adventure Works** Cancelled.
- Seen on screen, not changed: the **Disbursement From** list reads "Petty Cash ()" for an account without numbers.


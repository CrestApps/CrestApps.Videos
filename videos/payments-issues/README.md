# Payment issues

**Feature:** `CrestApps.OrchardCore.Transactions`

The **Payment Issues** page under **Commerce**: the list of money operations that failed and must be finished by hand
(**A refund failed**, **The payment provider did not change a subscription**, **A promotion code's use was not
recorded**, and **A payment operation failed** for any other), what a row shows (what to do, why it failed, the badges **Needs attention** and **Resolved**, the
payment method, the provider's reference), **Filter by status**, and **Mark Resolved** with **What you did**. The
**Payments** and **Refunds** lists next to it are in `payments`. The video shows the admin only: no code or
configuration files.

## Recording it again

`newsite <name> OnlineStore` (site name **Contoso**; behind the dead proxy). No feature to enable.

**What cannot be produced on camera:** an issue is recorded only when a payment provider refuses an operation (a
refund while undoing a checkout, a subscription cancel, pause or resume, a saved card that is declined on its
schedule, or counting a promotion code after a settled payment). Neither the Test provider nor the dead proxy
produces one through the admin. Import `seed-payment-issues.recipe.json` (in the content package; a **Transactions**
recipe step with four made-up issues) with `recipe <file>` outside the capture, then `snap seeded`. The values are in
`shots.md`. If the import is not possible, record the empty list ("Nothing here! There are no payment issues that
match the current filter.") for `lst-1` and turn the other steps of chapters 03 and 04 into slides with the same
words.

Clips, in order: `03-list`, `04-resolve`. `04-resolve` resolves one issue and cannot be undone, so `restore seeded`
before each full take.

Notes from the take: the list opens on the **Open** filter, so after an issue is resolved it leaves the list; `res-3`
picks **Any status** first so the resolved row can be shown. The recorded clips use the refund row (the third open
row), not the first one.

# Order approvals and pay on account

**Feature:** `CrestApps.OrchardCore.Accounts.B2B` (Accounts B2B)

One order of an account that buys as a business, followed from start to finish: the buyer's **Order limit** and the
account's **Payment terms** on the **Business** tab, the **Business account** step of the checkout with **Ask for
approval**, an admin of the account approving on the **Business account** page of their own account, **Pay on
account** with a deposit, and the invoice under **Commerce > Transactions** with **Record an offline payment**. This is
the next version of the published video of this slug (v1 was recorded when companies were a module of their own under
Commerce > Companies; they are accounts today). How each setting is filled in is taught in `b2b-accounts` and
`b2b-price-lists-approvals-quotes`; this video is the walk-through of one order. The video shows the admin and the
storefront only: no code or configuration files.

## Recording it again

Setup recipe **Online store** (`newsite <name> OnlineStore`), site name **Contoso**, behind the dead proxy. Enable
**Accounts B2B** (`CrestApps.OrchardCore.Accounts.B2B`; it turns on Accounts, Account Members and Account Locations).

Seed data (exact values in `shots.md`): the users **Riley Brooks** and **Morgan Lee**, the account **Northwind
Traders** with both as members (Riley **Admin**, Morgan **Member**), business buying on, **Order limit** 300 for
Morgan, **Net days** 30, **Deposit (%)** 20, **Credit limit** 5000, **Monthly budget** 2000, **Buyers give a purchase
order number** ticked; one product at 129.00 with stock; a flat shipping rate; an offline payment method (bank
transfer) for the deposit.

Clips, in order: `03-terms`, `04-buyer`, `05-approve`, `06-pay`, `07-owed`. Three sign-ins are used (admin, Morgan,
Riley): record each clip in its own browser context. Chapters 01, 02 and 08 are slides.

`published-youtube.json` holds the `youtube` block of the published `video.json` on `public/main`: the recording
session puts it back into `video.json` (the release then becomes v2 and unlists v1).

## What the recording session did

- Built an Online store site named Contoso, loaded the sample products, turned on the Test payment provider and the
  **Accounts B2B** feature (with Accounts, Account Members and Account Locations), and renamed one sample watch to
  **Field Watch** (129.00 USD).
- Seeded fake people: the buyers `riley` (Riley Brooks, account admin) and `morgan` (Morgan Lee, buyer, with a saved
  address in Portland), and the account **Northwind Traders** buying as a business: order limit 300 on Morgan's row,
  net 30, 20% deposit, credit limit 5000, monthly budget 2000, purchase order number required.
- Recorded the five clips in order on one copy of the site (`04-buyer` creates the order that `05-approve` approves,
  `06-pay` pays and `07-owed` records the payment), so restore the seeded copy before another take. The sign-ins of
  Morgan and Riley are made by the recorder itself.
- The deposit is paid with the Test payment provider, so the Transactions list shows one transaction (the part on
  account); narration step `owed-1` says so. The buyer's order list shows **Awaiting payment** for the waiting order,
  so `buyer-4` says the order is listed and that it says why it is waiting once opened.

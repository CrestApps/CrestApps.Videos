# B2B Accounts

**Feature:** `CrestApps.OrchardCore.Accounts.B2B`

Why a business buys differently from a shopper, how business buying sits on an account (its members are its buyers, its
locations the places it ships to), and how to turn it on, set the payment terms (net days, deposit, credit limit,
purchase order numbers), follow a buyer through the Shipping, Business account and payment steps of the checkout with
Pay on account, read the Business account page of a buyer and of an account admin, and see what the account owes on
its page in the admin and settle it on the transaction under Commerce, Transactions. Price lists, order limits, budgets, approvals, quotes and punchout are in
`b2b-price-lists-approvals-quotes`. The video shows the admin and the storefront only: no code or configuration files.
The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only (the store Contoso, the business customer Fabrikam Supply, Jamie Chen and Priya Patel at example.com),
and no payment provider is contacted. The full shot list is in `shots.md`.

1. `newsite <name> OnlineStore` (the shared build of `C:\cavideo\r4\oc-main`, behind the dead proxy, Blue admin
   scheme).
2. Site name **Contoso**, SQLite, user `admin`.
3. Enable **Accounts B2B** (it enables Accounts, Account Members and Account Locations; leave **Invoicing** and the
   Omnichannel CRM off), and prepare the shop as the
   Orders video does: products, a shipping zone with a flat rate, and a payment method that needs no provider.
4. Seed the records under "Seed data" in `shots.md`: the users, the account Fabrikam Supply with its two members and
   two locations (business buying still **off**), and two other accounts that already buy as a business.
5. `snap seeded`, narrate, and record the clips in order: `03-enable`, `04-terms`, `05-checkout`,
   `06-buyer`, `07-owed`. `03-enable` and `04-terms` set what `05-checkout` uses, and `05-checkout` places the order
   that `06-buyer` and `07-owed` show.

Notes from the take:

- The seed also needs the shop's payment methods: the **Bank transfer** method on, so the shopper has a method that
  contacts no provider. At checkout choose the **Bank transfer** radio (the card method is the default and, with no
  Stripe key, would leave an unpaid order behind), and the button then reads **Place order**.
- Priya's saved address (18 Aspen Court, Reno, NV) is added off camera, so the **Ship to** step offers it next to the
  account's two locations.
- `PrepareAsync` signs Priya and Jamie in off camera and saves `state-priya.patel.json` and `state-jamie.chen.json` in
  the workspace (never commit them). A restored snapshot invalidates those sessions: run `prepare` again after a
  restore. An abandoned checkout leaves a Canceled order, so do not try the checkout on the site meant for the take.
- `snap` after `04-terms`: `05-checkout` needs the terms and the Business buying switch from `03` and `04`.

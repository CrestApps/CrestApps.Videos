# B2B price lists, approvals and punchout

**Feature:** `CrestApps.OrchardCore.Accounts.B2B`

What a business account gets beyond payment terms: a price list with prices by SKU and a percentage off everything
else, an order limit for a buyer and a monthly budget for the account, the approval of an order (the buyer asks at the
Business account step, an account admin approves or rejects from the Business account page, the buyer pays), a quote
asked for with a purchase order number, and punchout from the account's procurement system. Turning business buying on,
payment terms, locations and Pay on account are in `b2b-accounts`. The video shows the admin and the storefront only: no
code or configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only (the store Contoso, the business customer Fabrikam Supply, Jamie Chen and Priya Patel at example.com),
and no payment provider or procurement system is contacted. The full shot list is in `shots.md`.

1. Use the site prepared for `b2b-accounts` after its clips were recorded (Fabrikam Supply buys as a business, net 30,
   20% deposit, purchase order numbers required), or build it again: `newsite <name> OnlineStore`, site name
   **Contoso**, **Accounts B2B** enabled, the shop prepared as the Orders video does.
2. Seed the records under "Seed data" in `shots.md`: the three products with their SKUs and prices, the user
   `fabrikam.punchout` as a third member of Fabrikam Supply, and *Take quote requests* ticked under Settings, Commerce,
   Orders (card **Quotes**).
3. `snap seeded`, narrate, and record the clips in order: `03-pricelist`, `04-limits`, `05-ask`,
   `06-approve`, `07-quote`, `08-punchout`. `03-pricelist` makes the prices the later clips show, `04-limits` sets the
   limit that sends the order of `05-ask` for approval, and `06-approve` decides that order.
4. `08-punchout` shows a punchout key on screen. It belongs to the throwaway recording site; make a new key off camera
   afterwards anyway (tick **Make a new key**) so the key in the video never works anywhere.

Notes from the take:

- Started from the site of `b2b-accounts` after its clips (snapshot taken after `07-owed`). Off camera: *Take quote
  requests* ticked (Settings, Commerce, Orders) and `fabrikam.punchout@example.com` added as a third member of
  Fabrikam Supply on its Members tab.
- The storefront's shop and product pages keep showing the store's prices ($32 for the helmet) after a price list is
  chosen; the price list applies in the cart and at checkout ($24, and $16.20 for the vest). So `pl-5` is recorded in
  the cart and its narration says so.
- The orders list of the buyer shows the waiting order with the badge **Awaiting payment**; the words *Waiting for
  approval* are on the order's own page, so `ask-3` opens the order.
- `05-ask` and `07-quote` fill the buyer's cart off camera first (the scene empties it, then adds 15 Safety Helmets or
  40 Work Gloves). `08-punchout` reads the key and the address from the notification, signs `fabrikam.punchout` in
  through the address off camera (state file `state-punchout.json`, never committed) and then shows the cart.
- Snapshots between the clips (`snap` after each) make a single clip easy to record again; `prepare` has to run after a
  restore because a restored site invalidates the saved sign-ins.

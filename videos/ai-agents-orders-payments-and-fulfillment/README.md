# Store AI Agents: Orders, Payments, Fulfillment and Bookings

**Feature:** `CrestApps.OrchardCore.Orders` (with `CrestApps.OrchardCore.AI.Agent` and the features listed below)

Why an assistant with the order agents answers "where is my order" in one place, the four agents and the features their tools need, ticking **Orders Agent**, **Payments Agent**, **Fulfillment Agent** and **Bookings Agent** on an AI profile, and real conversations in the admin chat that list unshipped orders, diagnose one, draft an order, ship an order with a carrier and tracking number, preview a refund, issue a gift card and list bookings and booking dates, with the admin page that proves each change. The title, description, tags and chapters YouTube shows are in `video.json`; the shot list is in
`shots.md`.

## Recording it again

Fake data only (Contoso, Jamie Chen, Priya Patel, Marcus Hill, `name@example.com`, 555 numbers). The AI answers are
real (the recording site's Azure OpenAI connection); no other outside service is contacted.

1. Site: the `OnlineStore` site of `ai-agents-catalog-inventory-and-marketing` (or `newsite storeai OnlineStore`), then the **Bookings sample** recipe. Code: CrestApps.OrchardCore `de69f2ee7`.
2. Features: **AI Services** (`CrestApps.OrchardCore.AI`), **Azure OpenAI** (`CrestApps.OrchardCore.OpenAI.Azure`), **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`), **AI Chat** (`CrestApps.OrchardCore.AI.Chat`), **AI Chat Admin Widget** (`CrestApps.OrchardCore.AI.Chat.AdminWidget`), **Roles** (`OrchardCore.Roles`), **Orders** (`CrestApps.OrchardCore.Orders`), **Gift Cards** (`CrestApps.OrchardCore.Orders.GiftCards`), **Returns** (`CrestApps.OrchardCore.Orders.Returns`), **Shipping** (`CrestApps.OrchardCore.Shipping`), **Test payments** (`CrestApps.OrchardCore.Checkout.TestProvider`), **Bookings** (`CrestApps.OrchardCore.Bookings`).
3. Seed (see `shots.md`): three products, two paid orders (Jamie Chen, Marcus Hill) placed with Test payments, one booking of the Alpine Lakes Tour, the AI profile **Contoso store assistant**, the role **Store clerk**.
4. Record in order: `03-agents`, `04-orders`, `05-fulfillment`, `06-payments`, `07-bookings`, `08-permissions`. Restore the seeded snapshot before each full take: the conversations change records.

## What the recording session did

- Recorded on the Store AI site with the Orders, Payments, Fulfillment and Bookings agents ticked on the **Contoso store assistant** profile; live answers from the model.
- The draft order and the refund preview need the product and the order found first. The Orders Agent had no product lookup and the Payments Agent no order lookup, so the take uses a build with that fixed (CrestApps.OrchardCore PR #1532). Without it the assistant asks for an id or answers that the product "is no longer available".
- The take also uses the build with the fix for tools that save a record (PR #1530).
- Approvals (ship the order, issue the gift card) are clicked on the **Allow** card in the chat; the refund is only previewed, never made.
- The gift card's full code is blurred on its page. The paid booking of the Alpine Lakes Tour was paid in full at checkout, so no balance is owed; the clip only lists the booking and the tour's dates.

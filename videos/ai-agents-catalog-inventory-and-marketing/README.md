# Store AI Agents: Catalog, Inventory and Marketing

**Feature:** `CrestApps.OrchardCore.Products` (with `CrestApps.OrchardCore.AI.Agent` and the features listed below)

Why an assistant with the store's agents saves form filling, how an agent comes with each store feature, ticking **Catalog Agent**, **Inventory Agent** and **Marketing Agent** on an AI profile, and real conversations in the admin chat that list products, put one on sale, receive a delivery into stock, list purchase orders and create a coupon after an approval, a shopper helped by the **Shop Agent** with a link to buy, with the admin page that proves each change, and the per-agent permissions on a role. The title, description, tags and chapters YouTube shows are in `video.json`; the shot list is in
`shots.md`.

## Recording it again

Fake data only (Contoso, Jamie Chen, Priya Patel, Marcus Hill, `name@example.com`, 555 numbers). The AI answers are
real (the recording site's Azure OpenAI connection); no other outside service is contacted.

1. Site: `OnlineStore` setup recipe (`newsite storeai OnlineStore`, several minutes, in the background). Code: CrestApps.OrchardCore `de69f2ee7`.
2. Features: **AI Services** (`CrestApps.OrchardCore.AI`), **Azure OpenAI** (`CrestApps.OrchardCore.OpenAI.Azure`), **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`), **AI Chat** (`CrestApps.OrchardCore.AI.Chat`), **AI Chat Admin Widget** (`CrestApps.OrchardCore.AI.Chat.AdminWidget`), **Roles** (`OrchardCore.Roles`), **Products** (`CrestApps.OrchardCore.Products`), **Inventory** (`CrestApps.OrchardCore.Inventory`), **Purchase Orders** (`CrestApps.OrchardCore.Inventory.PurchaseOrders`), **Checkout** (`CrestApps.OrchardCore.Checkout`), **Product Feeds** (`CrestApps.OrchardCore.Products.Feeds`), **Agentic Commerce** (`CrestApps.OrchardCore.AgenticCommerce`).
3. Seed (see `shots.md`): three products with stock, one purchase order, the coupon WELCOME5, the AI profile **Contoso store assistant** chosen in the Admin Widget settings, the AI profile **Contoso website assistant** (Show on admin menu, Shop Agent ticked), and the role **Store clerk**.
4. Record in order: `03-agents`, `04-catalog`, `05-stock`, `06-coupon`, `07-shop`, `08-permissions`. Restore the seeded snapshot before each full take: the conversations change records.

## What the recording session did

- Site `OnlineStore` with the AI features and the model connection as the default chat deployment; the three products carry the Inventory part (SKU TRS-001, CDP-001, SWB-001) with 12, 8 and 25 on hand, one purchase order for Northwind Supply (100 Canvas Day Pack at 12.00, marked ordered), the coupon **WELCOME5**, the profiles **Contoso store assistant** (nothing ticked; chosen in the Admin Widget settings, side panel) and **Contoso website assistant** (on the admin menu, Shop Agent ticked), and the roles **Store clerk** and **Bookkeeper**.
- **Code fix needed.** On `de69f2ee7` and on `main` the Catalog Agent's price tool (and every product, account and access-rule AI tool that saves) fails with "An object with the same identity is already part of this transaction": the tool flushes the session and then reads the item again, and the content manager hands back the copy it loaded before. The recording ran on a build with the fix, [CrestApps.OrchardCore#1530](https://github.com/CrestApps/CrestApps.OrchardCore/pull/1530); on a build without it, `cat-2` ends with the assistant saying it could not change the price.
- The sale prompt names the date written out (the model has no sense of today's date).
- `mkt-1` stops at the **Allow this action?** card of **Save Coupon** and holds on it; `mkt-2` clicks Allow. Other steps click Allow when a card appears.
- `shop-2` is the full-page chat of **Contoso website assistant** as the admin; the model's answer varies (it may also add the bottle to the cart), so the narration says it points the shopper to where to buy it.
- The raw values of tool cards and code spans in the chat are blurred; no key, connection or deployment name shows.

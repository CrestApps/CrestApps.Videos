# Back Office AI Agents: Customers, Accounts, Invoices and Balances

**Feature:** `CrestApps.OrchardCore.Customers` (with `CrestApps.OrchardCore.AI.Agent` and the features listed below)

Why an assistant with the back office agents answers customer and balance questions in one place, the five agents and the features their tools need, ticking them on an AI profile, and real conversations in the admin chat that show a customer, add an address, describe an account and add a member, sum the receivables, draft an invoice, add a note to a transaction and list subscriptions, with the admin page that proves each change. The title, description, tags and chapters YouTube shows are in `video.json`; the shot list is in
`shots.md`.

## Recording it again

Fake data only (Contoso, Jamie Chen, Priya Patel, Marcus Hill, `name@example.com`, 555 numbers). The AI answers are
real (the recording site's Azure OpenAI connection); no other outside service is contacted.

1. Site: the `OnlineStore` site of `ai-agents-catalog-inventory-and-marketing` (or `newsite storeai OnlineStore`). Code: CrestApps.OrchardCore `de69f2ee7`.
2. Features: **AI Services** (`CrestApps.OrchardCore.AI`), **Azure OpenAI** (`CrestApps.OrchardCore.OpenAI.Azure`), **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`), **AI Chat** (`CrestApps.OrchardCore.AI.Chat`), **AI Chat Admin Widget** (`CrestApps.OrchardCore.AI.Chat.AdminWidget`), **Roles** (`OrchardCore.Roles`), **Customers** (`CrestApps.OrchardCore.Customers`), **Accounts** (`CrestApps.OrchardCore.Accounts`), **Account Members** (`CrestApps.OrchardCore.Accounts.Members`), **Account Locations** (`CrestApps.OrchardCore.Accounts.Locations`), **Accounts B2B** (`CrestApps.OrchardCore.Accounts.B2B`), **Invoicing** (`CrestApps.OrchardCore.Invoicing`), **Transactions** (`CrestApps.OrchardCore.Transactions`), **Subscriptions** (`CrestApps.OrchardCore.Subscriptions`), **Test payments** (`CrestApps.OrchardCore.Checkout.TestProvider`).
3. Seed (see `shots.md`): the customers Jamie Chen and Priya Patel, the users priya.patel and marcus.hill, the account Fabrikam Supply, one overdue invoice, one open transaction, one subscription, the AI profile **Contoso back office assistant**, the role **Bookkeeper**.
4. Record in order: `03-agents`, `04-customers`, `05-accounts`, `06-invoices`, `07-balances`, `08-permissions`. Restore the seeded snapshot before each full take: the conversations change records.

## What the recording session did

- Recorded on the Store AI site with the Customer, Account, Invoicing, Transactions and Subscriptions agents ticked on the **Contoso back office assistant** profile; live answers from the model.
- Seeded by hand: two users, the customers Jamie Chen and Priya Patel, the account Fabrikam Supply (member Marcus Hill, one location, Net 30, credit limit 5,000), an overdue invoice of 450.00, a Pay Later order for Jamie Chen of 79.00 (its open transaction), and Priya Patel's Contoso Care Plan paid with Test payments. A second guest customer that checkout made for Jamie Chen was disabled so the agent finds one.
- The take uses the build with the fix for tools that save a record (CrestApps.OrchardCore PR #1530); without it **Set Account Members** can fail with "same identity already part of this transaction".
- The transaction of a guest is titled by its order number, so the agent finds it by the order number, not by the name Jamie Chen: the note prompt names order 261214-4P8TFK.
- Approval (Set Account Members) is clicked on the **Allow** card; the draft invoice is never issued.

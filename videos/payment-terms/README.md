# Payment Terms

**Feature:** `CrestApps.OrchardCore.Transactions.PaymentTerms`

Why a store keeps its payment terms in one list, how to add a term (the name, when it is due, an early-payment
discount), the four ways a term sets a due date, how to change a term, turn it off or delete it, where a term is chosen
(the Invoicing settings, an invoice, a recurring invoice, the Pay Later settings), and the deployment step that copies
terms to another site. The video shows the admin only: no code or configuration files. The title, description, tags
and chapters YouTube shows are in `video.json`.

## Recording it again

Recorded on the batch's **Online store** site (`newsite <name> OnlineStore`, site name **Contoso**, user `admin`) with
fake data only (the customer **Fabrikam Inc**, `ap@fabrikam.example.com`); nothing reaches a provider.

1. Enable **Payment Terms** (`CrestApps.OrchardCore.Transactions.PaymentTerms`), **Invoicing**
   (`CrestApps.OrchardCore.Invoicing`), **Invoicing Recurring** (`CrestApps.OrchardCore.Invoicing.Recurring`) and
   **Deployment** (`OrchardCore.Deployment`). Orders, Transactions and Pay Later come with the setup recipe.
2. Seed (see `shots.md`): no payment term; under Settings, Commerce, Offline Payments tick **Offer Pay Later at checkout**; one
   deployment plan **Store setup** with no step. The terms, the invoice and the recurring plan are made on camera.
3. Record the clips in order: `03-add`, `04-kinds`, `05-discount`, `06-manage`, `07-use`, `08-deploy`. `04-kinds`
   to `07-use` use the terms the earlier clips made, so take a snapshot after each clip.
4. The video leaves the terms **Net 30**, **Due on receipt**, **End of month** and **2/10 Net 30** (and **15th of next
   month**, turned off); the `transactions-ledger` video expects **Net 30**. Record order on this site:
   `payment-terms`, `transactions-ledger`, `transactions-automation`.

What the recording did:

- The clips ran in the order above on one site, from a snapshot with the features on, **Offer Pay Later** ticked and the
  plan **Store setup** empty. `03-add` to `05-discount` add the terms **Net 30**, **Due on receipt**, **End of month**,
  **15th of next month** and **2/10 Net 30**. `06-manage` changes the notes of **Net 30**, turns **15th of next month**
  off, opens the **Delete** dialog of **End of month** and cancels it, and searches the list.
- `07-use` sets **Net 30** as the default under Settings, Commerce, Invoicing, issues one invoice to **Fabrikam Inc** with
  the term **2/10 Net 30** (it is due 30 days after the issue date), opens a new recurring plan to show its **Payment
  term**, and ends on the Pay Later settings without changing them. The recurring plan is not saved.
- `08-deploy` adds the step **Payment terms** to the plan **Store setup**; it does not run the plan.
- The holds were kept short so that the clips follow the narration: the whole video is about 6 minutes.

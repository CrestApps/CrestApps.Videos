# Transactions: Reminders, Customer Pages and Automation

**Feature:** `CrestApps.OrchardCore.Transactions.Notification` (with `CrestApps.OrchardCore.Transactions`)

Why collection can run largely on its own, where its settings, customer pages and integrations are, and how to set
the reminder schedule (first reminder, interval, limit, the reminder before the due date, reminder steps, sending
hours and the retries of a declined saved card), what a customer sees on Commerce, My Transactions and on the website's
Balances and invoices page (including paying part of a balance), the workflow events and tasks of transactions, the
webhook events, the Report Builder data sets, the Transactions deployment step, and the five permissions. The video
shows the admin and the storefront only: no code or configuration files. The title, description, tags and chapters
YouTube shows are in `video.json`.

## Recording it again

Recorded on the batch's **Online store** site after `payment-terms` and `transactions-ledger`, with fake data only
(the customer Jamie Chen and the invoices the ledger video left); nothing reaches a provider.

1. Enable **Workflows**, **Commerce Webhooks**, **Report Builder** and **Deployment** (ids in `shots.md`); Invoicing,
   Transaction Reminders, Store Credit and Send Payment Receipts are on from `transactions-ledger`.
2. Seed off camera: the role **Customer Portal** (Access admin panel) for `jamie.chen`, one draft workflow
   **Overdue balances** with the event **Transaction Overdue**, one webhook **Contoso Books**, and one deployment plan
   **Ledger move** with no step. Take a snapshot.
3. Record the clips in order: `03-settings`, `04-schedule` (saved at the end), `05-mine` and `06-account` (signed in as
   `jamie.chen`), then as `admin`: `07-workflows`, `08-connect`, `09-permissions`. Chapters 01 and 02 are slides.

What the recording did:

- The clips ran in order on one site, from a snapshot made after `transactions-ledger` (INV-1002 **Partially paid**,
  INV-1003 and INV-1004 **Paid**, INV-1005 **Canceled**). The user `jamie.chen` has the role **Customer Portal**; her
  sign-in is saved once with `prepare` (`state-jamie.chen.json`, never committed) and used by `05-mine` and `06-account`.
- `03-settings` shows the **Reminders** card under Settings, Commerce, Transactions without changing it. `04-schedule`
  types the reminder steps `-3, 0, 7, 14, 30`, shows **Sending Hours** and **Card Retries**, and saves.
- `05-mine` and `06-account` are signed in as Jamie Chen: My Transactions (search, status filter, the detail with the
  receipt and **Pay Now**), then the website's Balances and invoices page and the page that offers **Pay another amount**.
  Nothing is paid.
- `07-workflows` opens the draft **Overdue balances**, shows the events and the tasks, and opens the settings of
  **Transaction Overdue**; nothing is saved. `08-connect` ticks two events on the webhook **Contoso Books** without
  saving, opens the Add data set picker of a new report, and shows the **Transactions** and **Payment terms** steps of
  the plan **Ledger move** without adding them. `09-permissions` scrolls the permissions of the **Customer Portal** role
  without saving.
- The holds were kept short so that the clips follow the narration: the whole video is about 6 minutes.


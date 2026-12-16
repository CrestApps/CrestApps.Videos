# Fulfillment partners

**Feature:** `CrestApps.OrchardCore.Fulfillment` (Fulfillment Partners)

How a store works with the outside companies that make and ship its products: turning on **Fulfillment Partners**,
the **Settings > Commerce > Fulfillment Partners** page (the **Partners** card and the **Sending Orders** card with
**Send paid orders automatically**), sending a paid order from its **Fulfillment partners** card and what each status
means, the **Commerce > Fulfillment Requests** list (search, **Status** filter, **Send Again**), the two permissions,
the **Fulfillment needing attention** notification, the AI tools, the **Fulfillment settings** deployment step and the
**Send orders to fulfillment partners** background task. The video shows the admin only: no code or configuration
files.

No partner ships with CrestApps.OrchardCore (a partner is a separate module), so a stock site has no connected
partner: the order's card, its statuses and a filled list cannot be recorded there. Chapter 05 is slides for that
reason. If the recording site has a partner feature, record chapter 05 on a paid order instead and keep the narration.

## Recording it again

Setup recipe **Online store** (`newsite <name> OnlineStore`), site name **Contoso**, behind the dead proxy. Enable
**Fulfillment Partners** (`CrestApps.OrchardCore.Fulfillment`; on camera in `03-enable`), and before recording
**Notifications** (`OrchardCore.Notifications`), **Deployment** (`OrchardCore.Deployment`) and **AI Agent**
(`CrestApps.OrchardCore.AI.Agent`).

Seed data (exact values in `shots.md`): one AI profile **Store Assistant**, one deployment plan **Store settings**,
one role **Warehouse**. No orders are needed: without a partner the Fulfillment Requests list stays empty.

Clips, in order: `03-enable`, `04-settings`, `06-requests`, `07-permissions`, `08-more` (chapters 01, 02 and 05 are
slides). Snapshot the site before `03-enable` with the feature off; every later clip needs it on.

What the recording session did:

- Site: the store site of the batch with the **Fulfillment Partners** feature turned off at the start. Made off camera before recording: the role **Warehouse** (without the Ship orders permission), the deployment plan **Store settings**, and the AI profile **Store Assistant**; Notifications, Email notifications, Deployments, Background Tasks and AI Agent were already on.
- No partner module (such as a print-on-demand service) exists yet, so no order can be sent: the order card, the status badges and a filled Fulfillment Requests list cannot be recorded. Chapter 05 is slides, and the Fulfillment Requests clip shows the empty list, the search, the Grid layout headers and the **Needs attention** filter.
- The Features page is opened once before the capture of `03-enable` (it is slow the first time), and the waits while it opens and while the feature turns on (the site restarts) are cut.
- The AI profile **Store Assistant** is opened off camera in `08-more`; the tools **List Fulfillment Requests** and **Send Order To Fulfillment Partners** are shown on its Capabilities tab, then the **Fulfillment settings** step of the deployment plan and the background task **Send orders to fulfillment partners**.
- The notification preferences page is shown with Email notifications on, because the kind **Fulfillment needing attention** is only listed when a way to receive it is on.
- Native drop-down lists are not drawn by the capture.
- On screen: the module text says Configuration > Features, the menu is Tools > Features; the settings page is under Settings > Commerce > Fulfillment Partners.

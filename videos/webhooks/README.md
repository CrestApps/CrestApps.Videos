# Webhooks

**Feature:** `CrestApps.OrchardCore.Commerce.Webhooks` (Commerce Webhooks; it turns on `CrestApps.OrchardCore.Webhooks`, Webhooks)

Why webhooks, adding one under **Settings > Webhooks** (the **General**, **Events** and **Signing Secret** cards), the
events, what the receiver checks, the deliveries log (the status filter, **Send a Test Event**, **Send Again** and the
retry schedule), **New Secret**, pausing with the **On** switch, **Delete**, and the features, the **Manage webhooks**
permission and the **Webhook subscriptions** deployment step. The receiver's address cannot be reached, so every
delivery waits to be retried: that is what the log shows. The signing secret shown belongs to a throwaway demo webhook.
The video shows the admin only: no code or configuration files.

This package is the **next version** of the published video (`v1`, <https://youtu.be/0oMUwHf6pOs>). `published.json`
holds the `youtube` block, the length and the chapters of `v1` exactly as `public/main` has them: `video.json` on the
recording branch keeps that `youtube` block (the release makes this recording the next version and unlists the old one).

## Recording it again

Setup recipe **Online store** (`newsite <name> OnlineStore`), site name **Contoso**, Blue admin scheme, behind the dead
proxy. Enable **Commerce Webhooks** (`CrestApps.OrchardCore.Commerce.Webhooks`), which turns on **Webhooks**.

Seed data (exact values in `shots.md`): one product, one order of **Jamie Chen** that is waiting for payment (so it can
be canceled on camera), and nothing under **Settings > Webhooks** (the webhook **Warehouse** is added on camera). For
`08-access`: a role **Store manager** to show the permission on, and a deployment plan **Store setup**.

Clips, in order: `03-add` (adds the webhook; keep its id), `06-deliveries` (cancels the order, then the log, a test
event and Send Again), `07-secret` (New Secret, the On switch, Delete: stop before confirming the delete if the take is
to be repeated), `08-access`. Chapters 01, 02, 04, 05 and 09 and the clip `06-retries` are slides. Snapshot the site
before `03-add` and restore it before another full take.

## What the recording session did

- Built an Online store site named Contoso (the sample store: `Product listing: online store sample` after deleting the
  setup recipe's Shop listing), turned on **Commerce Webhooks** (which turns on **Webhooks**), **Deployment** and
  **Pay Later**, and ran a recipe with the role **Store manager** and a deployment plan **Store setup** (no steps).
- The store has only Stripe for card payments, which is not set up, so **Bank transfer** was switched on under
  **Settings > Pay Later**. Jamie Chen checked out as a guest and chose Bank transfer: the order waits for payment and
  is the one canceled on camera. The webhook's address is `hooks.example.com`, which the site refuses to call (it is on
  the site's own network), so every delivery is **Failed** with that message; that is what the log, Send Again and the
  test event show.
- `03-add` adds the webhook, `06-deliveries` cancels the order, `07-secret` ends by deleting the webhook, so restore the
  seeded copy before another take. The role page's permission search and the deployment step list are shown but nothing
  is saved in `08-access`.

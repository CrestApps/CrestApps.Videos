# Platform AI Agents: Data Connectors, Webhooks, Tenant Hierarchy and the Admin Inbox

**Feature:** `CrestApps.OrchardCore.AI.Agent` (with Data Connectors, Media Files Data Connector, Webhooks, AI Webhooks,
Tenant Hierarchy Platform, Audit Trail and Notifications)

Why the platform agents help with plumbing jobs and lookups, where each agent comes from, ticking **Data Connectors
Agent**, **Webhooks Agent**, **Parent Tenants Agent** and **Admin Inbox Agent** on the admin assistant's profile (the
**Tenant Hierarchy Agent** lives on parent tenants and is named), and real conversations in the admin chat widget
that create a media files connection and a data set and preview it, create and ping a webhook and explain its failed
deliveries, show the tenant hierarchy, find an admin page, read the audit trail and send a notification, each proved
on the admin page; then the per-agent permissions. The **Reports Agent** and **Report Builder Agent** are in
`report-builder-ai-tools`. The title, description, tags and chapters YouTube shows are in `video.json`; the shot list
is in `shots.md`.

## Recording it again

Fake data only (Contoso, Jamie Chen, example.com, a fake customers file). The AI answers are real; the webhook
receiver is unreachable on purpose (dead proxy).

1. Site: the shared site of batch 2-28 (`newsite <name> Blank`, then `seed.recipe.json`, the Admin Widget's chat
   profile, the three users and Jamie's edit of Shipping times; see `shots.md`). Code: CrestApps.OrchardCore
   `de69f2ee7`.
2. Record last of the batch, from the seeded snapshot, in order: `03-agents`, `04-data`, `05-webhooks`, `06-tenants`,
   `07-inbox`, `08-permissions`. Restore the snapshot before each full take.

## What the recording session did

- Recorded on the Blank site Contoso (second site of batch 2-28) from `seed.recipe.json`, with the admin widget as a side panel and the profile Admin Assistant. After the import, the audit trail's **Content** tab was set to record Article and Event, and Jamie (Editor) published **Shipping times** so the audit trail has an event.
- The audit trail names the user by user name (`jamie`), so the narration says Jamie. The agent does not know today's date, so the prompt gives it: 15 December 2026.
- The notification step could not be shown: Send User Notification needs a user id, the Admin Inbox Agent can only look people up with Find Party (Users Core Components), and this build has only an email notification method, which needs an email provider. The step shows the details of the audit event instead; the narration of `in-4` still says the agent sends notifications, emails and texts after you allow them.
- The webhook step asks the agent to look at the recent deliveries; without that it sends another test ping. The receiver fails with the site's own network-guard text, which is what the Deliveries page shows.
- The data connection step reads one file; the test says one readable file was found.

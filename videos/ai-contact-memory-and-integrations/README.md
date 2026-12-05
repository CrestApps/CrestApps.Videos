# Contact Memory and Integrations

**Feature:** `CrestApps.OrchardCore.AI` (contact memory, the Update Contact Memory and Send Signed Webhook workflow tasks) with `CrestApps.OrchardCore.AI.Chat`, `CrestApps.OrchardCore.AI.Webhooks`, `CrestApps.OrchardCore.Webhooks` and `CrestApps.OrchardCore.Omnichannel.Managements`

Why an AI assistant needs to remember each contact, how the note, the profile options, the workflow tasks and the
webhook subscriptions fit together, and how to use every screen: the two contact memory options of an AI profile, the
note on a contact (correct it, empty it, rebuild it), the memory instructions in the AI settings, the Update Contact
Memory and Send Signed Webhook tasks in the workflow editor, and a webhook that subscribes to AI events. A slide
chapter explains how calendars and CRMs connect through workflows. The video shows the admin only: no code, payloads
or configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only ("Contoso", Jamie Chen and Priya Patel at example.com, 555 numbers). No screen of this video needs a
model's answer; the full shot list is in `shots.md`.

1. `newsite aiconv Blank` (site name **Contoso**, SQLite, user `admin`, Blue admin scheme), then enable
   `OrchardCore.Workflows`, `OrchardCore.Workflows.Http`, `CrestApps.OrchardCore.AI`, `CrestApps.OrchardCore.AI.Chat`,
   `CrestApps.OrchardCore.AI.ToolInstances`, `CrestApps.OrchardCore.OpenAI.Azure`,
   `CrestApps.OrchardCore.ContactCenter` and **AI Webhooks** (which turns on **Webhooks**), and run the **Omnichannel
   CRM starter** recipe (`omnichannel-crm-starter.recipe.json`: the CRM, the Contact and Lead types).
2. Import `seed.recipe.json` (Tools, Deployments, JSON Import): the default deployments, the AI profile **Contoso
   support** and the workflows **Remember resolved conversations** (one event, AI Chat Session Closed) and **Tell the
   quality tool** (one event, AI Conversation Evaluated with Only conversations that failed ticked).
3. Type the records in the editors: the contacts **Jamie Chen** (What the AI remembers: "Prefers text messages to
   calls. Waiting for a refund on order 1042, promised by Friday. Has the Trail Runner shoes in size 9.") and **Priya
   Patel**, and the lead **Marcus Hill** ("Asked for a quote for 40 team jerseys. Wants a call back after 3 pm."), all
   at example.com with 555 numbers.
4. Record the clips in order: `03-profile`, `04-contact`, `05-instructions`, `06-task`, `07-signed`,
   `08-subscriptions`. `03` and `04` change what the next clip shows (the ticked options, the corrected note);
   `08-subscriptions` creates the webhook on camera, so restore the seeded snapshot before a second take.

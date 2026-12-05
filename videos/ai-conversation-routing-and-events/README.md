# Route, Decline and Follow AI Conversations

**Feature:** `CrestApps.OrchardCore.AI` (AI Services: Use AI Profile, Decline Conversation) with `CrestApps.OrchardCore.AI.Chat.Core`, `CrestApps.OrchardCore.ContactCenter` (the Contact Center Event) and `CrestApps.OrchardCore.Omnichannel.Activities` (Create AI Activity)

The parts of the conversation workflows that the two companion videos (`ai-conversation-workflows`,
`ai-live-call-actions`) only name: the editor of **Use AI Profile** (Profile, Version) and of **Decline
Conversation** (Reason), the outcomes Not starting, No conversation and Not in a conversation, the optional fields of
**Create AI Activity** (Contact, Subject type, Campaign), and every AI entry of the **Contact Center Event**'s Event
type list (AI call answered, AI answerer detected, AI handoff requested, AI conversation ended, the missed recording
disclosure, and the secure capture entries). The video shows the workflow editor only: no code, expressions read
aloud, or configuration files.

## Recording it again

Fake data only: the company **Contoso**, two made-up AI profiles, made-up workflows. No step shows a model's answer
and no call is placed, so the site needs neither an AI deployment nor a phone provider. The full shot list is in
`shots.md`.

1. `newsite aiconv Blank`, then enable `OrchardCore.Workflows`, `OrchardCore.Workflows.Http`,
   `CrestApps.OrchardCore.AI`, `CrestApps.OrchardCore.AI.Chat`, `CrestApps.OrchardCore.AI.ToolInstances`,
   `CrestApps.OrchardCore.OpenAI.Azure` and `CrestApps.OrchardCore.ContactCenter` (which turns on Omnichannel
   Activities, for **Create AI Activity**).
2. Import `seed.recipe.json` (Tools, Deployments, JSON Import): the AI profiles **Contoso assistant** and **Contoso VIP
   assistant**, and the workflows **Route gold customers**, **Greet known customers**, **Booking flow**, **Call back web
   leads** and **Follow AI calls**.
3. Narrate, then record `03-features`, `04-profile`, `05-decline`, `06-outcomes`, `07-activity` and `08-events`.
   No clip depends on what an earlier one saved, except `05-decline`, which continues on the workflow of `04-profile`.

The designer drags activities from the list on the left onto the canvas and edits them in a panel below it
(**Apply**); **Publish** turns the workflow on. The recorder opens each workflow before the capture starts and makes
that panel tall enough for a form. AI Services and AI Chat Services are not rows on the Features page (they come with
AI Chat), so `03-features` shows the AI Chat row.

# Messaging: Route Texts by Campaign

**Feature:** `CrestApps.OrchardCore.Omnichannel.Messaging` with `CrestApps.OrchardCore.Omnichannel.Messaging.Sms`

How a messaging conversation gets its campaign (an AI handoff, the **Campaign** field of the **Send Text Message**
workflow task, or the contact's latest campaign activity), how a routing rule takes one campaign's conversations with
its **Campaigns** list, and how the inbox is narrowed to a campaign. The video shows the admin only: no code or
configuration files; the workflow task's fields are shown as the editor shows them, and nothing is typed into them.

## Recording it again

Fake data only; no SMS provider is reached, so no workflow text is really sent: the conversation of chapter 05 gets its
campaign from the contact's campaign activity, and the customer's text is simulated with a signed post to the site's
own `/api/twilio/webhook/sms`.

1. Use the site of the batch (`shots.md`), plus Workflows and Omnichannel CRM with the **Omnichannel CRM starter**
   recipe, the contact Marcus Hill with an activity of the campaign **Spring Tune-Up**, and the workflow **Text after a
   missed call**. Disable the batch's other routing rules. `snap seeded`.
2. Record as `admin`, in order: `03-task`, `04-rule` (creates the rule), `05-inbox` (simulates Marcus Hill's text
   before the clip, with `priya.patel` in the inbox in a second session).

## Notes from the take

- One narration change: step `task-1` said "Open Tools, Workflows"; on this version the workflow list is under **Design, Workflows**, so it now says "Open Design, Workflows". Everything else matches the screen.
- Seed details beyond `shots.md`: a contact's phone number is a **Phone Number** item added under **Contact Methods** of the contact editor (type Cell, `+1 415 555 0131`); the subject `Tune-Up Call` has **Default campaign** Spring Tune-Up and **Direction** Outbound; Marcus Hill has one open outbound activity of it, assigned to Alex Morgan; the workflow has a **Contact Center Event** start (Matched) joined to **Send Text Message** with From, To and Message filled in, Agent and Campaign empty, and is saved as published but **Disabled**. The two routing rules of the batch were disabled; `04-rule` makes `Spring Tune-Up replies` (order 5, **Members of teams**, Sales team, Round robin).
- `05-inbox`: a second session as `priya.patel` kept the inbox open (Available on) off camera. The text from `+14155550131` was routed by `Spring Tune-Up replies` to Priya Patel (the thread line reads "Assigned to Priya Patel by the routing rule Spring Tune-Up replies"), and the inbox's **Campaign** filter lists it with the chip Spring Tune-Up, so both checks of `shots.md` hold. The campaign came from the contact's activity (no workflow ran).
- The task's fields sit in a small panel under the diagram, so the clip wheels the panel to each field; **Campaign** shows its placeholder `{{ Workflow.Input.Data.CampaignId }}` (the product's own example; nothing is typed).
- Not checked: that a workflow's **Send Text Message** with **Campaign** filled really moves the conversation (the workflow is never run), and the first-sentences wording of the hint beyond what the panel shows.
- Possible bugs seen (not fixed): the ones in `shots.md` stand (the task sits in the **Contact Center** category; the inbox's **Campaign** picker lists only campaigns with a messaging channel while the rule's list offers all; the **Campaign** placeholder suggests typing what the default does).

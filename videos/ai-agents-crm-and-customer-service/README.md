# CRM AI Agents: Activities, Leads, Setup and Customer Service

**Feature:** `CrestApps.OrchardCore.Omnichannel.Managements` (with `CrestApps.OrchardCore.AI.Agent` and the features listed below)

Why an assistant with the CRM agents works the day's list from what you say, the three agents and what each is for, ticking **CRM Agent**, **Omnichannel Setup Agent** and **Customer Service Agent** on an AI profile, and real conversations in the admin chat that list activities due today, complete one with a disposition, convert a lead, record an opt-out, add a disposition, list and create tickets, check service levels at risk and list inbox conversations. The title, description, tags and chapters YouTube shows are in `video.json`; the shot list is in
`shots.md`.

## Recording it again

Fake data only (Contoso, Jamie Chen, Priya Patel, Marcus Hill, `name@example.com`, 555 numbers). The AI answers are
real (the recording site's Azure OpenAI connection); no other outside service is contacted.

1. Site: `Blank` setup recipe (`newsite crmai Blank`), then the **Omnichannel CRM starter** and **Help desk starter** recipes. Code: CrestApps.OrchardCore `de69f2ee7`.
2. Features: **AI Services** (`CrestApps.OrchardCore.AI`), **Azure OpenAI** (`CrestApps.OrchardCore.OpenAI.Azure`), **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`), **AI Chat** (`CrestApps.OrchardCore.AI.Chat`), **AI Chat Admin Widget** (`CrestApps.OrchardCore.AI.Chat.AdminWidget`), **Roles** (`OrchardCore.Roles`), **Omnichannel Management** (`CrestApps.OrchardCore.Omnichannel.Managements`), **Omnichannel CRM** (`CrestApps.OrchardCore.Omnichannel.Crm`), **Omnichannel Messaging Workspace** (`CrestApps.OrchardCore.Omnichannel.Messaging`), **Service Desk tickets** (`CrestApps.OrchardCore.Tickets`), **Knowledge Base** (`CrestApps.OrchardCore.KnowledgeBase`).
3. Seed (see `shots.md`): the campaign Renewals with three dispositions, the contacts Jamie Chen and Priya Patel with a call activity each due today, the lead Marcus Hill, two tickets on the Support desk, the AI profile **Contoso CRM assistant**, the role **Sales agent**.
4. Record in order: `03-agents`, `04-crm`, `05-setup`, `06-service`. Restore the seeded snapshot before each full take: the conversations change records.

## What the recording session did

- Recorded on the Blank site with the Omnichannel CRM starter and Help desk starter recipes, one subject (Renewal call, with the actions Reached, No Answer and Call Back), two contacts with an open call each, one lead, two tickets on the Support desk and a Sales agent role. Live answers from the model; the three agents are ticked on camera on **Contoso CRM assistant**.
- The model has no sense of today's date, so the activities prompt names the day (Monday 14 December 2026). "Open" tickets is a status category that no seeded ticket has, so the ticket prompt asks to **show the tickets on the Support desk**, and the service level prompt asks how much time is left on each ticket's timers.
- The take uses a build with the changes of CrestApps.OrchardCore PR #1536 (the CRM Agent finds a contact or lead by name with `listContentItems`, a disposition's ID with `listRecords` and a contact's phone number with `getContentItemById`; without them it asks for IDs or numbers or guesses one) and PR #1537 (the ticket search names the status, priority and desk; without it a High ticket was listed as Urgent).
- The seeded tickets are new, so the service level answer says every ticket is on track. The messaging workspace has no channel, so the inbox answer says there are no conversations. No call, text or message is sent.

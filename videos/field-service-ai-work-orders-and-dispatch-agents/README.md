# Field Service AI Agents: Work Orders and Dispatch in the Admin Chat

**Feature:** `CrestApps.OrchardCore.Dispatch` (with `CrestApps.OrchardCore.WorkOrders`, `CrestApps.OrchardCore.Assets`
and `CrestApps.OrchardCore.AI.Agent`)

Why an assistant with the field service agents saves lookups, how agents, tools and permissions fit together, ticking
**Work Orders Agent** and **Dispatch Agent** on the Capabilities tab of an AI profile, real conversations in the admin
chat widget that list, create, hold and complete work orders, record a meter reading, show a day's board, find a
technician, move a visit, propose a better day and give the KPIs, and the per-agent permissions on a role. The
title, description, tags and chapters YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso, the sample's technicians Ana Field, Ben Ortega and Cam Doyle, Priya Patel at example.com,
555 numbers). The AI answers are real (the recording site's Azure OpenAI connection); no other outside service is
contacted, and customer notices stay off.

1. Site: `Blank` recipe, then run the **Field service sample** recipe (Configuration, Recipes; `FieldServiceSample`).
   Code: CrestApps.OrchardCore `de69f2ee7`.
2. Features: the sample turns on Work Orders, Dispatch, Assets, Fleet, Geo, Workforce and Shift Planning. Add
   **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`), **AI Chat** (`CrestApps.OrchardCore.AI.Chat`) and
   **AI Chat Admin Widget** (`CrestApps.OrchardCore.AI.Chat.AdminWidget`), with the site's AI connection and a chat
   deployment that supports tool calling.
3. Seed (see `shots.md`): a published schedule with day shifts for the three technicians today and tomorrow, four
   work orders with visits, the AI profile **Field service assistant** chosen in the Admin Widget settings, and the
   role **Dispatcher**.
4. Record in order: `03-agents`, `04-work-orders`, `05-dispatch`, `06-permissions`. Restore the seeded snapshot
   before each full take: the conversations change work orders and visits.

## What the recording session did

- Built the Field Service site from nothing: a fresh Blank site (Contoso, Blue admin scheme, time zone America/New_York), the **Field service sample** recipe, then **Orchard Core AI Agent**, **AI Chat**, **AI Chat Admin Widget**, **Service Agreements**, **Workflows** and the Azure OpenAI feature, with the live model connection as the default chat deployment. The AI profile **Field service assistant** (no agents ticked) is shown in a side panel; `restore seeded` before the take.
- Seeded through the admin screens: the three technicians have the **Technician** capability; one published two-week schedule with a **Field day** shift for Ana Field, Ben Ortega and Cam Doyle (today and tomorrow); WO-000001 to WO-000004 as the shot list says (V-000001 Ana Field today 09:00, V-000002 Ben Ortega tomorrow 09:00, V-000003 unscheduled, V-000004 Cam Doyle tomorrow 13:00); the role **Dispatcher** (View and Manage work orders, View and Dispatch visits).
- The answers are live and differ between takes. Each take waited off camera for the answer, printed it, and the narration says what kind of answer it is.
- Prompts changed from the shot list so the model acts: `wo-2` names the type, the contact, the summary and says to create it without confirming; `wo-3` names WO-000005 and the sub-status; `wo-5` names the **Run hours** meter; the dispatch prompts carry tomorrow's date written out (the model has no sense of today's date).
- **Complete work order** and **Set visit status** ask "Allow this action?" first (so `ai/tools.md` is right about completing); the recording clicks **Allow** and `wo-4` says so.
- The raw result of a tool card is code: its box is blurred when a card is opened. No key, connection or deployment name shows.

# Field Service Setup Agent: Types, Agreements and Territories by Asking

**Feature:** `CrestApps.OrchardCore.WorkOrders` (with `CrestApps.OrchardCore.WorkOrders.Agreements`,
`CrestApps.OrchardCore.Geo`, `CrestApps.OrchardCore.Assets` and `CrestApps.OrchardCore.AI.Agent`)

Why a setup agent helps, how the agent and the Field Service and Geo tool groups are organized, the agent and its
tools on the Capabilities tab of an AI profile, and real conversations in the admin chat that list work order types,
add a checklist and a type, refuse to delete a checklist in use, create, activate and run a service agreement with
approval, find and add a territory, read asset types, and the agent's permission on a role. The title, description,
tags and chapters YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso, the account Fabrikam Apartments, the sample's records). The AI answers are real (the
recording site's Azure OpenAI connection); no other outside service is contacted.

1. Site: `Blank` recipe, then the **Field service sample** recipe (Configuration, Recipes; `FieldServiceSample`); the
   site of `field-service-ai-work-orders-and-dispatch-agents`. Code: CrestApps.OrchardCore `de69f2ee7`.
2. Features: add **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`), **AI Chat**
   (`CrestApps.OrchardCore.AI.Chat`), **AI Chat Admin Widget** (`CrestApps.OrchardCore.AI.Chat.AdminWidget`) and
   **Service Agreements** (`CrestApps.OrchardCore.WorkOrders.Agreements`).
3. Seed (see `shots.md`): the account **Fabrikam Apartments**, the AI profile **Field service assistant** chosen in
   the Admin Widget settings with nothing ticked, and the role **Service manager**.
4. Record in order: `03-capabilities`, `04-settings`, `05-agreements`, `06-territories`, `07-permissions`. Restore the
   snapshot before each full take: the conversations create records.

## What the recording session did

- Same site as the work orders and dispatch video (Blank recipe, **Field service sample** recipe, the AI features, the live model connection as the default chat deployment), plus the account **Fabrikam Apartments** and the role **Service manager** (Manage work order types, checklists and service levels; Manage agreements with accounts; Manage service territories). The AI profile **Field service assistant** starts with no agents; the video ticks the **Field Service Setup Agent** and the **Find Service Territory** tool in the first clip, and the later clips use them.
- The agreement needs an account id, so the assistant looks the account up first: the profile also carries **List Accounts** and **Get Account**, and the agreement clip shows two **Allow** cards (the lookup of the save and, in `sa-2`, the run). The narration of `sa-1` says to click Allow on each.
- The answers are live and differ between takes. The recording used a chat deployment that calls tools reliably; the prompts say to create it now without asking, name the types and dates written out (the model has no sense of today's date), and ask the assistant to answer in plain words without ids.
- The delete of the **Boiler safety check** checklist is refused by the product because the Boiler service type uses it; the clip shows the refusal and the narration says so.
- Tool cards ask **Allow this action?** for the saves, the delete and the run; the raw values in them (schedules, ids) are blurred, as are code spans in the chat. No key, connection or deployment name shows.

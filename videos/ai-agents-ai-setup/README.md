# AI Agents That Set Up the AI

**Feature:** `CrestApps.OrchardCore.AI.Agent` (with `CrestApps.OrchardCore.AI`, `CrestApps.OrchardCore.AI.Chat`,
`CrestApps.OrchardCore.AI.Chat.AdminWidget`, `CrestApps.OrchardCore.AI.Mcp`, `CrestApps.OrchardCore.AI.Chat.Analytics`
and `CrestApps.OrchardCore.AI.DataSources`)

The five built-in agents that manage the AI features: **AI Profiles Agent**, **AI Models Agent**, **AI Integrations
Agent**, **AI Operations Agent** and **AI Knowledge Agent**. Ticking them on the admin assistant's **Capabilities**
tab, then real conversations in the admin chat that create and check the profile **Returns helper** (with **Allow this
action?**), list the deployments and price **Contoso chat**, add the MCP connection **Contoso docs** (with **Allow this
action?**), and list conversations and chat figures, each followed by the admin page that shows the change: the
profile list, Capabilities and Versions, the deployment's Pricing card, MCP Hosts, and the AI Chat Session Analytics
report. The AI Knowledge Agent (it needs a search service the recording site does not have) and the kinds of steps
that ask first are on slides; the per-agent permissions on a role close the video. Agents in general (`ai-agents`),
the approvals cards (`ai-chat-approvals-and-page-context`) and the side panel (`ai-admin-assistant-side-panel`) are
named in one clause. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only (Contoso, example.com, made-up prices). The AI answers are real (the recording site's Azure OpenAI
connection); the MCP address is never contacted, and no key, model, deployment or connection name of the site's
connection is shown (blur them).

1. Site: the site `ai-admin-assistant-side-panel` left (`newsite aiadmin Blank` plus that folder's
   `seed.recipe.json`), after its takes, so its chats exist. Code: CrestApps.OrchardCore `de69f2ee7`.
2. Seed (see `shots.md`): the deployment **Contoso chat**, the profile **Contoso admin assistant** (Content Agent,
   session metrics), the side panel as the widget's display style, the role **AI managers**, a few chats.
3. `snap agents-seeded`; restore it before each full take (the takes create a profile, a price and a connection).
4. Record in order: `03-agents`, `04-profiles`, `05-models`, `06-integrations`, `07-operations`, `09-permissions`.

## What the recording session did

- Recorded on the Blank site Contoso (the same site as the side panel video), after turning on AI Data Sources (and with it the PostgreSQL source and Web Crawlers) so that the **AI Knowledge Agent** is listed next to the other four AI agents; without a knowledge feature it is not listed. The deployment Contoso chat was added in the admin so it has a Pricing card, the Contoso docs address is never called, and every model, deployment and connection name except Contoso chat is blurred.
- The AI Operations Agent can only filter by profile id, which the model does not know, so the prompts do not name the profile; the second one gives the dates (8 to 15 December 2026), because the agent does not know today's date. The answer (4 chats, 1 message each) matches the report's 4 sessions and 1.0 messages per session.
- The side panel is the Display style of the admin widget; the clips run in the side panel. The first take of the diagnosis often says it cannot find the profile: it is asked as "the chat profile Returns helper that you just created", and the takes were repeated until it answered.
- The AI Knowledge Agent chapter is slides (no search service on the site).

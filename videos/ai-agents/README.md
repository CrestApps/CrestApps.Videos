# AI Agents

**Feature:** `CrestApps.OrchardCore.AI.Agent` (Orchard Core AI Agent) and AI profiles of type **Agent** (`CrestApps.OrchardCore.AI`)

Next version of the published video. What an agent is, creating an **Agent** profile (**Description**,
**Availability**, **Let this agent use its tools**), ticking it on an assistant's **Capabilities** tab, the agents
that come with the site's features and how ticking one hides its tools in the **Tools** list, the per-agent
permissions (**Access any AI agent**, **Access AI agent - *name***), and trying an agent with **Invoke Profile**.
The video shows the admin only: no code or configuration files. The tour of every built-in agent, and the admin chat
that uses them, are in the videos of batches `2-27` and `2-28`; this one names three of them where the list shows them.

## Recording it again

Fake data only (Contoso). The full shot list is in `shots.md`.

1. `newsite aiagents Blank` (site name **Contoso**, Blue admin scheme). The same site records
   `ai-tools-and-tool-instances` afterwards.
2. Enable: `CrestApps.OrchardCore.AI`, `CrestApps.OrchardCore.OpenAI.Azure`, `CrestApps.OrchardCore.AI.Chat`,
   `CrestApps.OrchardCore.AI.Agent`, `OrchardCore.Contents`, `OrchardCore.ContentTypes`, `OrchardCore.Media`,
   `OrchardCore.Seo`, `OrchardCore.Roles`. Choose the Azure OpenAI chat deployment as default chat and utility
   deployment under Settings, Artificial Intelligence.
3. Seed: the chat profile **Support assistant** (no agent, no tool ticked) and the role **Support staff**.
4. Record in order: `02-create` (creates **Research agent**), `03-use` (ticks it on Support assistant and saves),
   `04-builtin` (same page; ticks Content Agent, not saved), `05-roles`, `06-invoke` (a real answer from the model).
5. To record again: delete **Research agent**, untick it on **Support assistant**, or `restore seeded`.

This is version 2 of a published video: `video.json` on `public/main` holds the `youtube` block (v1,
`jXRlmWtw-00`); keep it when copying this package, the release makes the recording the next version.

## What the recording session did

- Built a Blank site named Contoso and enabled the features above plus `CrestApps.OrchardCore.AI.ToolInstances` and
  `OrchardCore.Users` (the tools video records on the same site). The site's Azure OpenAI connection supplies the
  default chat and utility deployments, so nothing was chosen by hand and the settings page is not shown.
- Seeded the chat profiles **Support assistant** and **Contoso website assistant**, and the roles **Support staff** and
  **Editors helper** (a recipe with only **Access admin panel**).
- The **Technical name** fills itself from the Title (`ResearchAgent`); the clip types `research-agent` over it.
- On the Capabilities tab an agent's label is not linked to its checkbox (the label's `for` names an id the checkbox
  does not have), so the clips click the box itself.
- Ticking **Content Agent** hides 18 tools in the Tools list; the note reads "18 tools are hidden because an agent you
  ticked already has them." The agents list holds sixteen agents once the Agent feature, Contents, Media and SEO are on.
- `06-invoke` is the one live answer of the video, from the model.

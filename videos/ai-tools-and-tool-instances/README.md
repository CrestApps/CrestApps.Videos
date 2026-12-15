# AI Tools and Tool Instances

**Feature:** `CrestApps.OrchardCore.AI.ToolInstances` (AI Tool Instances) and `CrestApps.OrchardCore.AI.Agent` (Orchard Core AI Agent)

Next version of the published video. What a tool is, how a profile gets built-in tools on its **Capabilities** tab
(**Search tools...**, **Select All Tools**, the categories, the tools a ticked agent hides), who can use a tool
depending on where it is ticked, the permissions **Access any AI tool** and **Access AI tool - *name***, creating an
**HTTP API Request** tool instance under **Artificial Intelligence, Tool Instances** (the **General**, **Request**
and **Authentication** cards), giving it to a profile, the kinds of tool instances, and sharing with the MCP server.
The video shows the admin only: no code or configuration files. The **Parameters** card is the subject of
`ai-tool-instance-parameters`; agents are the subject of `ai-agents`.

## Recording it again

Fake data only (Contoso; the made-up address `https://orders.example.com` is never contacted). No step shows a
model's answer. The full shot list is in `shots.md`.

1. Reuse the site of `ai-agents` (`newsite aiagents Blank`, Blue admin scheme), or a fresh Blank site.
2. Enable: `CrestApps.OrchardCore.AI`, `CrestApps.OrchardCore.OpenAI.Azure`, `CrestApps.OrchardCore.AI.Chat`,
   `CrestApps.OrchardCore.AI.Agent`, `CrestApps.OrchardCore.AI.ToolInstances`, `OrchardCore.Contents`,
   `OrchardCore.ContentTypes`, `OrchardCore.Media`, `OrchardCore.Users`, `OrchardCore.Roles`.
3. Seed: the chat profile **Contoso website assistant** (no tool ticked) and the role **Editors helper**.
4. Record in order: `02-tools`, `04-roles`, `05-instance` (creates **order_lookup**), `06-use` (ticks it).
5. To record again: delete the tool instance and untick the tools, or `restore seeded`.

This is version 2 of a published video: `video.json` on `public/main` holds the `youtube` block (v1,
`nJI61orbkyM`); keep it when copying this package, the release makes the recording the next version.

## What the recording session did

- Recorded on the site of `ai-agents` (a Blank site named Contoso with the same features, restored to its seeded copy
  first): the chat profiles **Support assistant** and **Contoso website assistant**, the roles **Support staff** and
  **Editors helper** (only **Access admin panel**). No step calls the model.
- Permissions of tools are named after the tool's technical name: **Access AI tool - searchForContentItems**, and for
  the instance **Access AI tool - tool_instance_order_lookup**. The clip ticks the first one.
- `05-instance` empties the Headers box's placeholder (a data format) before the shot, and jumps past that box instead
  of scrolling over it; the API key is typed into a password field and shows only dots.
- Not checked live: `who-2` (a built-in site tool refusing someone without the admin page's permission, or a visitor
  not signed in) and `who-3` (whether a tool instance on a profile is withheld from a person without its permission):
  the narration follows the code (`AgentToolAuthorization.cs`) and avoids a claim about the second.
- Ticking **Content Agent** hides 18 tools in the Tools list (the note says so); the agent's label is not tied to its
  checkbox, so the clips click the box itself.

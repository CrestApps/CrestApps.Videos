# Shot list: Supervise Live AI Calls

Source paths are relative to `C:\cavideo\r4\oc-main\src`. Three clips are recorded; chapters `04`, `05` and `06` are
slides because their buttons exist only on the row of a call in progress, and the recording site cannot place a call.
If a later recording site has a telephony provider and an AI voice agent, record those three chapters on a real call
with the same narration.

## Site

- **Setup recipe:** Blank, site name **Contoso**, SQLite, `admin`, Blue admin scheme. In batch `1-15-ai-quality` this
  video records last, on the `newsite quality Blank` site of the three AI quality videos (it already has AI Chat, the
  Orchard Core AI Agent feature and the Azure OpenAI connection). On a site of its own: `newsite livecalls Blank`.
- **Features** (Tools, Features):
  - **Contact Center Supervision & Live Dashboard** (`CrestApps.OrchardCore.ContactCenter.Supervision`): the Live
    Dashboard page and its Live AI calls panel. It turns on **Contact Center Voice** and **Contact Center Real-Time**
    and what they need.
  - **Contact Center Work Distribution** (`CrestApps.OrchardCore.ContactCenter.Queues`) and **Contact Center Agent
    Entitlements** (`CrestApps.OrchardCore.ContactCenter.AgentEntitlements`): one queue and an entitlement record for
    `admin`, so the dashboard is not empty (as in the README of `contact-center-live-dashboard` on `public/main`).
  - **AI Chat** (`CrestApps.OrchardCore.AI.Chat`) and **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`):
    the chat and the three live AI call tools of chapter `07` (`SupervisionAIToolsStartup` in
    `Modules/CrestApps.OrchardCore.ContactCenter/AIToolsStartup.cs` needs both the Agent and the Supervision feature).
  - **Roles** (`OrchardCore.Roles`).
- **AI deployment:** `ast-3` uses the site's Azure OpenAI chat deployment as the default chat deployment; the answer
  on screen is real. No telephony: no call is placed.

## Seed data

| Record | Values |
| --- | --- |
| Queue | **Support**. |
| Agent entitlement record | For `admin`, with the queue Support, so the dashboard shows tiles and one agent card. |
| Role | **Supervisor**, with both permissions of chapter `08` ticked. Create the role if the site has none (the Contact Center only gives its default permissions to a role of that name). |
| AI profile | Title **Contoso supervisor assistant**, type Chat, shown on the admin menu, instructions "You help Contoso's contact center supervisors watch the calls the AI voice agent is on. Answer from your tools.", no tool ticked (the clip ticks them). On the shared batch site the **Contoso quality assistant** exists too; use the supervisor assistant here. |
| Live AI calls | None: the panel shows "The AI is not on any call right now." |

Record order: `03-panel`, `07-assistant`, `08-permissions`.

## Clips

### 03-panel (Find the panel)

View: `Modules/CrestApps.OrchardCore.ContactCenter/Views/SupervisorDashboard/Index.cshtml` (page title **Live
Dashboard**; the block marked `data-cc-ai-calls-panel`: header **Live AI calls**, columns **Customer**, **AI profile**,
**Direction**, **Duration**, **Actions**, the empty line, the transcript box with **Close** and **Message the AI**).
Menu: `Services/ContactCenterSupervisionAdminMenu.cs` (**Live Dashboard**). Data:
`Endpoints/SupervisorAICallsEndpoints.cs` (`Admin/contact-center/dashboard/ai-calls`).

| Step | Screen and action | End frame |
| --- | --- | --- |
| `pan-1` | Interaction Center, Live Dashboard. Scroll past the tiles, the Queues panel and "Why isn't this dialing?" to **Live AI calls**. | The panel with its header. |
| `pan-2` | Highlight the column headers one by one: Customer, AI profile, Direction, Duration. | The header row. |
| `pan-3` | Highlight the line "The AI is not on any call right now." | The empty panel. |

### 07-assistant (Ask an assistant)

Views: the AI profile editor's **Capabilities** tab, card **Agents & Tools**, field **Tools**
(`Modules/CrestApps.OrchardCore.AI/Views/EditProfileTools.Edit.cshtml`: the **Search tools...** box, group headings,
each tool with its description). Tools: `Modules/CrestApps.OrchardCore.ContactCenter/AIToolsStartup.cs`
(`SupervisionAIToolsStartup`, category **Contact Center**): **List Live AI Voice Calls**
(`AI/ListLiveAIVoiceCallsTool.cs`, needs Monitor the Contact Center in real time), **Get Live AI Voice Call
Transcript** (`AI/GetLiveAIVoiceCallTranscriptTool.cs`, same permission), **Send Note to Live AI Voice Call**
(`AI/SendNoteToLiveAIVoiceCallTool.cs`, needs the permission to take over, end, transfer and record calls, and sends
only words the user typed in the chat).

| Step | Screen and action | End frame |
| --- | --- | --- |
| `ast-1` | Artificial Intelligence, Profiles, Edit **Contoso supervisor assistant**. Click the **Capabilities** tab, scroll to **Tools**, type `live AI voice` in **Search tools...**. | The three tools under the **Contact Center** heading. |
| `ast-2` | Highlight List Live AI Voice Calls and Get Live AI Voice Call Transcript with their descriptions, then Send Note to Live AI Voice Call and its description. | The three tools, the third highlighted. |
| `ast-3` | Tick the three tools, click **Save**. Open a chat with the profile (Profiles, the row's actions, **New Chat**) and send `Which calls is the AI on right now?`. Wait for the answer. | The answer, which says the AI is on no call (the site has none). Do not send a note: there is no call to send it to. |
| `ast-4` | Stay on the answer; highlight nothing. A pointer step for chapter `08`. | The chat. |

### 08-permissions (Who can do what)

Screen: Orchard Core's role editor. Permissions: `Core/CrestApps.OrchardCore.ContactCenter.Core/ContactCenterPermissions.cs`
(`MonitorContactCenter`: "Monitor the Contact Center in real time"; `ContactCenterInterveneInCalls`: "Take over, end,
transfer and record live Contact Center calls, and set agents' state"). Checks: `SupervisorAICallsEndpoints.cs` (list,
transcript and listen need Monitor; note, take over and end need the second permission).

| Step | Screen and action | End frame |
| --- | --- | --- |
| `who-1` | Access Control, Roles, Edit **Supervisor**. Search the permissions for `Monitor the Contact Center` and highlight it. | The permission ticked. |
| `who-2` | Search for `Take over` and highlight **Take over, end, transfer and record live Contact Center calls, and set agents' state**. | The permission ticked. |

## Slides

- `04-follow` (`fol-1`, `fol-2`), `05-message` (`msg-1`, `msg-2`), `06-takeover` (`tko-1` to `tko-3`): drawn by
  `slides.py`. Labels: **Follow**, **Listen**, **Close**, **Message the AI**, **Take over**, **End call** from the
  view's localized strings; the placeholder of the note box is "Tell the AI what to do, for example: offer the 10%
  retention discount".

## Verify on screen

- The menu path **Interaction Center, Live Dashboard** (the entry and the page title are in Title Case; the panel
  header **Live AI calls** is not).
- Where the panel sits: the code renders it after **Queues** and **Why isn't this dialing?** and before **Agents**;
  `how-1` says "above the agent board".
- Whether the empty line shows without any call (`data-cc-ai-calls-empty` starts hidden and the script shows it).
- The button labels on a call's row (**Follow**, **Listen**, **Take over**, **End call**): they are built by the
  page's script from the view's strings and could not be seen without a call.
- `ast-1`: that typing `live AI voice` in **Search tools...** leaves the three tools, under a **Contact Center**
  group heading, and the tool titles as written. If the group holds many more Contact Center tools, the search is what
  keeps the frame readable.
- `ast-3`: the entry **New Chat** in the profile row's actions, that List Live AI Voice Calls runs without an approval
  prompt, and what the assistant says when there is no call. If the chat asks to approve the tool, approve it on
  camera.
- `ast-4`: that a person without **Monitor the Contact Center in real time** gets a refusal from the tools (read in
  the code: each tool's `Permission`; not seen live, and `admin` has every permission).
- **Access Control, Roles** as the menu path of the role editor, the exact permission descriptions, and that a
  **Supervisor** role exists (`who-2` says "The Supervisor role has both": true when the role exists, because
  `Services/ContactCenterPermissionProvider.cs` gives both to a role of that name by default).
- `tko-3`: the **Redis** feature for sites on several servers is from `user-manual/live-dashboard.md`; not checked
  in code.

## Docs fixes

- `user-manual/live-dashboard.md`, "Who can do what": the table lists the agent card's actions only. The Live AI
  calls actions are missing: Follow and Listen need **Monitor the Contact Center in real time**; **Message the
  AI**, **Take over** and **End call** need **Take over, end, transfer and record live Contact Center calls, and
  set agents' state** (`SupervisorAICallsEndpoints.cs`). Note that Message… to an agent needs only Monitor, while
  Message the AI needs the second permission.
- Same page, "Live AI calls": does not mention the three AI tools (List Live AI Voice Calls, Get Live AI Voice Call
  Transcript, Send Note to Live AI Voice Call) that the Orchard Core AI Agent feature offers on an AI profile, with
  the same two permissions.
- Same page: menu and page names in the text should read **Live Dashboard** (Title Case), as the menu does.
- Same page: the note "About the screencast" speaks of "the demo site"; the Live AI calls section has no video.
- Same page, line 23: the silent reel `contact-center-agent-walkthroughs` (770 to 799) is still embedded under the
  introduction; the reels batch (`1-18`) replaces it.

## Possible bugs

- A supervisor who may listen to an AI call and message an agent (Monitor) cannot message the AI, which needs the
  take-over permission. It may be intended (a note changes what the AI does), but the two "message" actions behave
  differently and the user manual does not say so.
- `Views/SupervisorDashboard/Index.cshtml`: the panel header **Live AI calls** and the row buttons **Take over** and
  **End call** stayed in sentence case when page titles, buttons and cards moved to Title Case; the menu entry and
  breadcrumb read **Live Dashboard**.

## Docs embeds

- `user-manual/live-dashboard.md`: the whole video on "Live AI calls"; chapter `07` (`assistant`) after the list of
  actions in the same section; chapter `08` (`permissions`) on "Who can do what", next to the existing embed.

# The Workforce Requests AI Agent: shot list

Written against CrestApps.OrchardCore `origin/main` at `de69f2ee7` (`C:\cavideo\r4\oc-main`). `W/` is
`src/Modules/CrestApps.OrchardCore.Workforce/`, `WC/` is `src/Core/CrestApps.OrchardCore.Workforce.Core/`. Admin
routes are relative to the site root.

The **Workforce Requests Agent** that Workforce registers for AI assistants (`W/AIAgentStartup.cs`), used in real
conversations in the admin chat, with the tools behind it: the time-off administration tools (`W/AIToolsStartup.cs`,
class `TimeOffAdminAIToolsStartup`; `W/AI/ListTimeOffRequestsTool.cs`, `DecideTimeOffRequestTool.cs`,
`GetWorkerTimeOffTool.cs`, `AdjustTimeOffBalanceTool.cs`, `AssignTimeOffPolicyTool.cs`), the shift trade tools
(`W/OpenShiftAIToolsStartup.cs`; `ListShiftTradesTool.cs`, `CreateShiftTradeTool.cs`, `DecideShiftTradeTool.cs`),
**Find cover** (`W/AIToolsStartup.cs`, `ShiftPlanningAIToolsStartup`), and the read-only record kinds
(`W/WorkforceRecordKindsStartup.cs`). AI profiles, the chat widget and tool approvals in general are taught by the AI
videos; this one names them in a clause. The Workforce Scheduling Agent is `workforce-scheduling-agent`; a worker's
own time off through the My Work Agent is `workforce-my-work-agent`.

## Site

- **Setup recipe:** `Blank` (`newsite wfshifts2 Blank`), site name **Contoso**, user `admin`, Blue admin scheme. The
  four videos `workforce-open-shift-rules-and-swaps`, `workforce-time-off-outcomes`, `workforce-scheduling-agent` and
  `workforce-requests-agent` share one site and one base seed, and are recorded in that order; each starts from the
  base snapshot (`restore base`) plus its own "For this video" records, so they can also be recorded alone.
- **Time zone:** Settings, General, the site's time zone is Pacific (`America/Los_Angeles`); record with the browser
  in that time zone.
- **Features of the base** (Tools, Features; `enable` with the ids), turned on **before** any team is made:
  - **Workforce** `CrestApps.OrchardCore.Workforce` (turns on Calendars, Skills, Staff and Teams).
  - **Workforce Shift Planning** `CrestApps.OrchardCore.Workforce.ShiftPlanning` (the trade tools and Find cover).
  - **Workforce Time Off** `CrestApps.OrchardCore.Workforce.TimeOff`.
  - Keep **off**: **Workforce Labor Rules**, **Workforce Time Clock**, **Workforce My Work Portal**, **OR-Tools Shift
    Scheduling**, Payroll, Time Tracker.
- **Features added for this video**, after `restore base` (id, then the name under Tools, Features):
  - `CrestApps.OrchardCore.AI.Agent` **Orchard Core AI Agent**: the agent and its tools register only while it is on.
  - `CrestApps.OrchardCore.AI.Chat` **AI Chat** and `CrestApps.OrchardCore.AI.Chat.AdminWidget` **AI Chat Admin
    Widget**, with the recording site's Azure OpenAI connection and a chat deployment that supports tool calling, set
    as the default chat deployment.
- **Settings:** Settings, Artificial Intelligence, card **Admin Widget**: **Chat profile** = Workforce assistant,
  display as the side panel.
- **Outside services:** only the AI connection. Never show the connection's key field; mask the deployment name if a
  frame shows it.
- **Sample recipe:** none.

## Seed data

### Base records (made once, then `snap base`)

"Next Monday" is the Monday after the recording day; "week 1" and "week 2" are the two weeks of the published
schedule, which starts next Monday.

Teams (Content, Teams, **Add Team**; card **General**), in this order: **Contoso** (Kind Organization, top level),
**West Region** (Region, part of Contoso, Time zone Pacific), **Seattle Depot** (Site, part of West Region),
**Service Desk** (Team, part of Seattle Depot). Leave every **Shift Planning** card on "As the parent team ...".

Staff members (Staff, All Staff, **Add Staff Member**; cards **Person**, **Employment**, **Teams**, **Workforce
Shifts**), all Status Active, Employment Full time, no user account:

| Name | Employee number | Job title | Hire date | Teams card (Team, Role) | Workforce Shifts card |
| --- | --- | --- | --- | --- | --- |
| Priya Patel | 1001 | Operations manager | 1 March, six years back | Seattle Depot, Manager | empty |
| Jamie Chen | 1002 | Service agent | 1 June, three years back | Service Desk, Member | Most hours a week `40` |
| Sofia Reyes | 1004 | Service agent | 1 September, two years back | Service Desk, Member | empty |
| Daniel Okafor | 1005 | Service agent | 1 February, five years back | Service Desk, Member | empty |

Shift templates (Calendars, Shift Templates): **Day**, Hours `09:00` to `17:00`, Breaks and activities
`13:00-13:30 Meal`, green; **Late**, Hours `12:00` to `20:00`, Breaks and activities `16:30-17:00 Meal`, blue.

Coverage requirement **Phones** (Calendars, Coverage, team Service Desk): Rows `Monday 09:00-17:00 1 2` and the same
line for Tuesday to Friday.

Schedule (Calendars, Shift Schedules, **Start a Schedule**): Team Service Desk, First day next Monday, Weeks `2`,
Name empty. Add these shifts with the board's **Add** link (Template, **Use Its Times**, **Save**), then **Publish**:

| Worker | Week 1 | Week 2 |
| --- | --- | --- |
| Jamie Chen | Day, Monday to Thursday | Day, Monday to Friday |
| Sofia Reyes | Day, Tuesday to Friday | Day, Monday to Friday |
| Daniel Okafor | Late, Monday to Friday | Late, Monday to Wednesday |

Time off (Workforce, Time Management): type **Vacation** (Counted in Hours, Hours in a day `8`, Paid, every Request
Rules box as proposed); type **Sick time** (the same, with **Needs a balance** and **Takes a place in allotments** unticked, so it needs no policy and waits for a manager); policy
**Vacation** (Time-off type Vacation, Workers earn "Nothing; balances change only by hand", Teams Seattle Depot). On
the Time Off page of Jamie Chen, Sofia Reyes and Daniel Okafor (Staff, All Staff, Actions, **Time Off**), **Change a
balance**: Policy Vacation, Kind **Opening balance**, Amount `40`, **Change the Balance**.

### For this video

Dates: **W1** is next Monday (the first day of the published schedule), **W2** the Monday after it; **W2 Thu** and
**W2 Fri** are the Thursday and Friday of week 2.

| Record | Values |
| --- | --- |
| AI profile (Artificial Intelligence, Profiles, **Add Profile**) | **Workforce assistant**, type Chat, the tool calling deployment, no agents or tools ticked (`tools-2` ticks the agent on camera). System message: `You help the managers of Contoso with time off and shift trades. Use your agents. Answer briefly, with names, days and hours.` |
| Admin Widget settings | **Chat profile** Workforce assistant (see Site). |
| Time-off type (Workforce, Time Management, Time-Off Types) | **Floating holiday**: Counted in **Hours**, Hours in a day `8`, Paid; **Needs a balance** ticked, **Takes a place in allotments** unticked; the rest as proposed. |
| Time-off policy (Workforce, Time Management, Time-Off Policies) | **Floating holiday**: Time-off type Floating holiday, Workers earn "Nothing; balances change only by hand", **Teams** empty (it applies to nobody until it is assigned in `bal-3`). |
| Request 1 (Workforce, Time Management, Time-Off Requests, **Request Time Off**) | Worker **Jamie Chen**, Type Vacation, Days **W2 Thu** to **W2 Fri**, Reason `Family visit.` **Submit**: "The request has been submitted and waits for a decision." (no allotment exists, so it is **Pending**). |
| Request 2 (same) | Worker **Daniel Okafor**, Type Vacation, Days **W2** to the Wednesday of week 2, Reason `Short trip.` **Submit**: **Pending**. |
| Role (Access Control, Roles, **Add Role**) | **Team lead**, with **Approve time off** and **Approve shift trades**; no AI agent permission yet (ticked on camera in `perm-1`). |

Service Desk's **Shift Planning** card stays on "As the parent team" for every setting: approved time off keeps the
shifts, flagged for cover; trades need a manager.

`snap agent2` after seeding. `admin` manages every team (it has **Manage the whole workforce**).

Made on camera: Jamie's request approved and Daniel's declined, an 8-hour adjustment on Sofia Reyes's Vacation
balance, the Floating holiday policy assigned to Sofia, and Jamie Chen's W1 Monday shift given to Sofia Reyes by a
trade.

## Prompts

Type these exactly; the answers are the model's and differ between takes. Keep a take when the answer names the
records the narration names. Each prompt continues the same chat unless the row says **New Chat**. Type dates as
"Thursday, January 7" (the weekday, the month and the day).

| Step | Prompt |
| --- | --- |
| `req-1` | **New Chat.** `What time-off requests are waiting for me?` |
| `req-2` | `How much vacation does Jamie Chen have?` |
| `req-3` | `Approve Jamie Chen's request. Decline Daniel Okafor's with the note: Week 2 is short-staffed, please choose other days.` |
| `req-4` | `Who can cover Jamie Chen's shift on <W2 Thu>?` |
| `bal-1` | **New Chat.** `Show me Sofia Reyes's time-off balances.` |
| `bal-2` | `Add 8 hours to Sofia Reyes's Vacation balance as an adjustment, note: worked the holiday.` |
| `bal-3` | `Which time-off policies are there? Give Sofia Reyes the Floating holiday policy from today.` |
| `trade-1` | **New Chat.** `Jamie Chen called: he wants to give his shift on <W1> to Sofia Reyes. Offer it for him.` |
| `trade-2` | `Sofia agreed by phone. Accept the trade for her, then approve it.` |

## Clips

### 03-agent: Give an assistant the agent

Screen: the AI profile editor, **Capabilities** tab: `src/Modules/CrestApps.OrchardCore.AI/Views/EditProfileAgents.Edit.cshtml`
(section **Agents**, search box "Search agents...") and `EditProfileTools.Edit.cshtml` (section **Tools**, group
**Workforce**, the note "{0} tools are hidden because an agent you ticked already has them."). Agent name and
description: `W/AIAgentStartup.cs`; tool titles: `W/AIToolsStartup.cs` (`TimeOffAdminAIToolsStartup`),
`W/OpenShiftAIToolsStartup.cs`. Menu: Artificial Intelligence, Profiles
(`src/Modules/CrestApps.OrchardCore.AI/Services/AIProfileAdminMenu.cs`).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `tools-1` | Menu Artificial Intelligence, Profiles; **Edit** on **Workforce assistant**; tab **Capabilities** | Scroll to **Agents**, type `requests` in the agent search box: **Workforce Requests Agent** and its description ("Works with the time-off requests and shift trades of the teams the user manages: lists the requests and approves, declines or cancels them, reads a worker's time-off balances and ledger, adjusts a balance, assigns or removes time-off policies, and lists, offers and decides shift trades and giveaways. ..."). Point along the description. | The description. |
| `tools-2` | Same | Before ticking, scroll to **Tools**, group **Workforce**: point at **List time-off requests**, **Decide time-off request**, **Get worker time off**, **Adjust time-off balance**, **Assign time-off policy**, **List shift trades**. Scroll back and tick **Workforce Requests Agent**: the hidden-tools note appears under Tools and those rows are gone. Click **Save**. | The note, then the saved profile. |

### 04-requests: Decide time-off requests

Screen: the admin chat widget as a side panel (`src/Modules/CrestApps.OrchardCore.AI.Chat/Views/AIChatAdminWidget.cshtml`,
button **Open AI Assistant**), opened on Workforce, Time Management, Time-Off Requests (`W/Views/TimeOff/Index.cshtml`,
page title "Time Off", status filter on **Waiting**). Tools: `ListTimeOffRequestsTool.cs` (Waiting by default),
`GetWorkerTimeOffTool.cs`, `DecideTimeOffRequestTool.cs` (`.AsExternal()`, so it asks), `FindCoverTool.cs`. The
approval card's texts: `src/Modules/CrestApps.OrchardCore.AI.Chat/Services/AIChatUIConfiguration.cs`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `req-1` | Menu Workforce, Time Management, Time-Off Requests (two **Pending** rows) | Click **Open AI Assistant**; the panel opens. Type the `req-1` prompt. A step card shows the hand-off to the agent; expand it for a second, collapse it. The answer lists Jamie Chen (Vacation, W2 Thu to W2 Fri) and Daniel Okafor (Vacation, W2 to Wednesday), each with the hours and the balance left. | The answer beside the list. |
| `req-2` | Same chat | Type the `req-2` prompt. The answer gives the policy **Vacation**: the opening balance of 40 hours, the hours waiting for a decision (Jamie's request), and what is available. | The answer. |
| `req-3` | Same chat | Type the `req-3` prompt. The card **Allow this action?** shows (once, or once per decision); click **Allow** each time. The answer confirms both. Set the list's status filter to **Approved** (Jamie's row), then **Declined** (Daniel's row). | The list on Declined. |
| `req-4` | Same chat | Click **View** on Jamie's approved request first (status filter **Approved**): the card **Shifts on these days** shows his Thursday and Friday shifts with **Needs cover**. Type the `req-4` prompt. The answer names **Daniel Okafor** as able to cover (no shift on W2 Thu after the decline) and **Sofia Reyes** as unable (she works then). | The answer beside the request page. |

### 05-balances: Balances and policies

Screen: the chat panel on Sofia Reyes's time-off page (Staff, All Staff, **Actions**, **Time Off**;
`W/Views/TimeOff/Worker.cshtml`, title "Sofia Reyes's Time Off", sections **Balances**, **Policies of their own**,
**Ledger**; ledger rows `W/Views/Items/TimeOffLedgerEntry.*.SummaryAdmin.cshtml`). Tools: `GetWorkerTimeOffTool.cs`,
`AdjustTimeOffBalanceTool.cs` (`.AsDestructive()`, so it asks), `listRecords` with the kind `timeOffPolicy`,
`AssignTimeOffPolicyTool.cs` (no approval mark).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `bal-1` | Sofia Reyes's Time Off page; open the assistant, **New Chat** | Type the `bal-1` prompt. The answer gives the policy Vacation with 40 hours and the ledger entry **Opening balance** 40. | The answer beside the page. |
| `bal-2` | Same chat | Type the `bal-2` prompt. The card **Allow this action?** shows; click **Allow**. Reload the page: the Vacation balance reads 48, and the **Ledger** has a row **Adjusted** +8 with the note `worked the holiday`. | The ledger with the row. |
| `bal-3` | Same chat | Type the `bal-3` prompt. The answer lists the policies (Vacation, Floating holiday) and says Sofia has the Floating holiday policy. Reload: **Policies of their own** lists **Floating holiday** from today, with **Remove**; under Balances, Floating holiday shows 0. | The page with the policy. |

### 06-trades: Shift trades

Screen: the chat panel on Calendars, Shift Trades (`W/Views/ShiftTrades/Index.cshtml`), then the trade's page
(`W/Views/ShiftTrades/Details.cshtml`, `W/Views/Shared/_ShiftTradeSummary.cshtml`, `_ShiftTradeStatus.cshtml`).
Tools: `CreateShiftTradeTool.cs` (giveaway; without a shift it first returns the worker's shifts of the next 60 days;
`.AsExternal()`), `ListShiftTradesTool.cs`, `DecideShiftTradeTool.cs` (Accept, then Approve; `.AsExternal()`).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `trade-1` | Menu Calendars, Shift Trades (empty: "There are no shift trades."); open the assistant, **New Chat** | Type the `trade-1` prompt. The model may first list Jamie's shifts, then offer the W1 one. The card **Allow this action?** shows; click **Allow**. Reload the list: one row, "Jamie Chen gives Mon ... to Sofia Reyes", **Offered**. | The list with the row. |
| `trade-2` | Same chat | Type the `trade-2` prompt. **Allow** the accept (the trade reads **Waiting for approval**), then **Allow** the approval. Click **View** on the row: the status **Approved**, the line "Accepted by Sofia Reyes", and the badge **A manager approves it**. | The approved trade. |

### 07-permissions: Who may use the agent

Screen: Access Control, Roles, the role editor (Orchard Core Roles). Permissions:
`src/Core/CrestApps.OrchardCore.AI.Core/AIPermissions.cs` ("Access AI agent - {0}"),
`src/Abstractions/CrestApps.OrchardCore.Workforce.Abstractions/WorkforcePermissions.cs` ("Approve time off", "Adjust
time-off balances", "Manage time-off policies", "Approve shift trades").

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `perm-1` | Menu Access Control, Roles; **Edit** on **Team lead** | Type `Access AI agent` in the permission search; highlight **Access AI agent - Workforce Requests Agent** and tick it. | The permission ticked. |
| `perm-2` | Same | Clear the search and type `time off`: highlight **Approve time off** (ticked), **Adjust time-off balances** and **Manage time-off policies** (not ticked); then `shift trades`: **Approve shift trades** (ticked). Click **Save**. | The role saved. |

## Verify on screen

- `tools-1`, `tools-2`: the menu path and tab name; that **Workforce Requests Agent** is listed under **Agents** with its
  description; the group heading **Workforce** and the rows **List time-off requests**, **Decide time-off request**,
  **Get worker time off**, **Adjust time-off balance**, **Assign time-off policy**, **List shift trades**, **Create
  shift trade**, **Decide shift trade**, **List shift schedules**, **Get shift schedule**, **Find cover**; the
  hidden-tools note.
- `req-1`, `req-2`: the answers' wording is the model's; the lane matches the narration to the live answer (the
  narration names only what kind of answer it is). Vacation days on shift days count the shift's paid time (7.5
  hours for a Day shift with its 30-minute meal), so the hours are not multiples of 8.
- `req-3`: whether one card covers both decisions (the tool takes up to 20 requests, but one decision per call) or
  two cards show; the narration says "a card asks". That Daniel's request carries the note on its page ("Note: ...").
- `req-4`: Jamie's Thursday shift is still on the schedule, flagged **Needs cover** (Service Desk keeps shifts under
  approved time off). **Find cover** needs that published shift; if the tool says he has no shift that day, check the
  team's **Shifts under approved time off** setting.
- `bal-2`: **Adjust time-off balance** is registered `.AsDestructive()` and asks; the ledger row's kind reads
  **Adjusted** (`W/Views/Items/TimeOffLedgerEntry.Tags.SummaryAdmin.cshtml`); the Balances table's **Available**.
- `bal-3`: that a policy with no team can be saved; that the model reads the policies with `listRecords` (kind
  **Time-off policy**); the message the page would show ("Sofia Reyes now has the 'Floating holiday' policy.") is
  not shown, since the tool assigns it.
- `trade-1`: **Create shift trade** asks; the summary text and that the trade offers Jamie's W1 Monday 09:00-17:00
  (Sofia has no shift that day). The trade carries **A manager approves it** (Service Desk inherits "As the parent
  team (a manager approves)").
- `trade-2`: two approvals; the status after Accept is **Waiting for approval**, after Approve **Approved**; the
  published schedule's Change Log gets a row "Reassigned Sofia Reyes (was Jamie Chen)" with the reason "Shift given
  away" (not shown).
- `perm-1`: the exact permission name and its group heading; that the role editor has a search box.

## Docs fixes

- `user-manual/workforce/reports-and-automation.md`, "The AI assistant": lists six tools only and says "With **AI**
  on"; it does not mention the **Workforce Requests Agent**, the time-off administration tools or the shift trade
  tools, and they need **Orchard Core AI Agent**.
- `user-manual/workforce/time-off.md` does not mention the assistant: a short "Ask an assistant" section (the agent,
  what it does, that it asks before it decides a request or changes a balance) with this video would fit.
- `user-manual/ai/tools-and-agents.md`, "Agents that come with the site's features": the row "Operations and
  workforce" names the agent "Workforce Requests"; on screen it is **Workforce Requests Agent**.
- `ai/tools.md`, "Workforce time-off administration tools": says "asking for time off on a worker's behalf is done on
  the Time-Off Requests page" (right) but does not say that the agent gets **Find cover**, **List shift schedules**
  and **Get shift schedule** as well (they are in the agent's tool list, `W/AIAgentStartup.cs`).

## Possible bugs

- **Decide time-off request** accepts up to 20 request IDs but one decision per call, so "approve one, decline the
  other" takes two calls and two approval cards; not a bug, but the model may try one call first.
- The agent is registered with the **Workforce** feature (`W/AIAgentStartup.cs`): with **Workforce Time Off** off,
  **Workforce Requests Agent** is still listed with none of its time-off tools, and with Shift Planning off it has
  no trade tools; its instructions still name them.
- **Assign time-off policy** has no approval mark, while assigning a policy alone replaces the worker's team policy
  of that type and can change their balance at once (`W/AIToolsStartup.cs`).
- Tool titles are sentence case ("List time-off requests") while the agents and the rest of the admin are Title Case.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/workforce/time-off.md`: the whole video in a closing section "Ask an
  assistant"; `workforce-requests-agent-requests` on "Deciding on requests"; `-balances` on "Balances".
- `src/CrestApps.Docs/docs/user-manual/workforce/reports-and-automation.md`: the whole video on "The AI assistant",
  after `workforce-scheduling-agent`; `-trades` is linked from `user-manual/workforce/shift-planning.md`, "Shift
  trades", if the lane adds a sentence there.

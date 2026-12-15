# The Workforce Scheduling AI Agent: shot list

Written against CrestApps.OrchardCore `origin/main` at `de69f2ee7` (`C:\cavideo\r4\oc-main`). `W/` is
`src/Modules/CrestApps.OrchardCore.Workforce/`, `WC/` is `src/Core/CrestApps.OrchardCore.Workforce.Core/`. Admin
routes are relative to the site root.

The **Workforce Scheduling Agent** that Workforce registers for AI assistants (`W/AIAgentStartup.cs`), used in real
conversations in the admin chat, with the tools behind it: the shift schedule tools (`W/ShiftScheduleAIToolsStartup.cs`,
`W/AI/*ShiftSchedule*Tool.cs`, `SaveDraftShiftTool.cs`, `DeleteDraftShiftTool.cs`, `ChangePublishedShiftTool.cs`),
**Find cover** and **Explain schedule problems** (`W/AIToolsStartup.cs`, class `ShiftPlanningAIToolsStartup`),
**Who is working** (`W/AIToolsStartup.cs`, `W/AI/WhoIsWorkingTool.cs`; asked in `cover-4`), the open shift tools (`W/OpenShiftAIToolsStartup.cs`) and the read-only
record kinds (`W/WorkforceRecordKindsStartup.cs`). AI profiles, the chat widget and tool approvals in general are
taught by the AI videos; this one names them in a clause. The Workforce Requests Agent is `workforce-requests-agent`;
the Time and Attendance and My Work agents have their own videos.

## Site

- **Setup recipe:** `Blank` (`newsite wfshifts2 Blank`), site name **Contoso**, user `admin`, Blue admin scheme. The
  four videos `workforce-open-shift-rules-and-swaps`, `workforce-time-off-outcomes`, `workforce-scheduling-agent` and
  `workforce-requests-agent` share one site and one base seed, and are recorded in that order; each starts from the
  base snapshot (`restore base`) plus its own "For this video" records, so they can also be recorded alone.
- **Time zone:** Settings, General, the site's time zone is Pacific (`America/Los_Angeles`); record with the browser
  in that time zone.
- **Features of the base** (Tools, Features; `enable` with the ids), turned on **before** any team is made:
  - **Workforce** `CrestApps.OrchardCore.Workforce` (turns on Calendars, Skills, Staff and Teams).
  - **Workforce Shift Planning** `CrestApps.OrchardCore.Workforce.ShiftPlanning`.
  - **Workforce Time Off** `CrestApps.OrchardCore.Workforce.TimeOff`.
  - Keep **off**: **Workforce Labor Rules** (so **Explain schedule problems** finds nothing and Publish is never held
    back), **Workforce Time Clock**, **Workforce My Work Portal**, **OR-Tools Shift Scheduling** (the auto-scheduler
    uses the built-in solver), Payroll, Time Tracker.
- **Features added for this video**, after `restore base` (id, then the name under Tools, Features):
  - `CrestApps.OrchardCore.AI.Agent` **Orchard Core AI Agent**: the agent and its tools register only while it is on
    (`[RequireFeatures(AIFeatureIds.Agent)]` on every startup named above).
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

| Record | Values |
| --- | --- |
| AI profile (Artificial Intelligence, Profiles, **Add Profile**) | **Workforce assistant**, type Chat, the tool calling deployment, no agents or tools ticked (`tools-2` ticks the agent on camera). System message: `You help the managers of Contoso plan shifts. Use your agents. Answer briefly, with names, days and times.` |
| Admin Widget settings | **Chat profile** Workforce assistant (see Site). |
| Role (Access Control, Roles, **Add Role**) | **Shift lead**, with **Plan team schedules** and **Manage open shifts**, not Publish team schedules; no AI agent permission yet (ticked on camera in `perm-1`). |

`snap agent` after seeding. `admin` manages every team (it has **Manage the whole workforce**), so the tools see
Service Desk (`W/AI/WorkforceAdminToolBase.cs`, `IWorkforceScopeService`).

Dates in the prompts: **W1** is next Monday (the first day of the published schedule), **W3** is the Monday two
weeks after it, **Sat1** is the Saturday of week 1. Type them as "Monday, December 28" (the weekday, the month and
the day); the model works out the year.

Made on camera: the draft "Service Desk, week of" W3 with its shifts, its publish, Jamie Chen's W1 Monday shift
given to Sofia Reyes, and an open shift on Sat1 given to Daniel Okafor.

## Prompts

Type these exactly; the answers are the model's and differ between takes. Keep a take when the answer names the
records the narration names. Each prompt continues the same chat unless the row says **New Chat**.

| Step | Prompt |
| --- | --- |
| `draft-1` | **New Chat.** `Which schedules does Service Desk have, and which shift templates and coverage requirements does it use?` |
| `draft-2` | `Start a one-week schedule for Service Desk from <W3>. Give Jamie Chen a Day shift every weekday, with the template's times.` |
| `draft-3` | `Fill the rest of that draft with the auto-scheduler against the coverage.` |
| `pub-1` | `Does the draft break any labor rules?` |
| `pub-2` | `Publish it.` |
| `cover-1` | **New Chat.** `Jamie Chen can't work on <W1>. Who can cover his shift?` |
| `cover-2` | `Give the shift to Sofia Reyes. Jamie asked for it; the reason is a family emergency.` |
| `cover-4` | `Who is working on <W1> at 13:00?` |
| `open-1` | **New Chat.** `Post an open shift for Service Desk on <Sat1> from 10:00 to 14:00, with the note: Saturday phone line.` |
| `open-2` | `Who can take it? Give it to Daniel Okafor.` |

## Clips

### 03-agent: Give an assistant the agent

Screen: the AI profile editor, **Capabilities** tab: `src/Modules/CrestApps.OrchardCore.AI/Views/EditProfileAgents.Edit.cshtml`
(section **Agents**, search box "Search agents...", **Select All Agents**) and `EditProfileTools.Edit.cshtml`
(section **Tools**, group **Workforce**, the note "{0} tools are hidden because an agent you ticked already has
them."). Agent name and description: `W/AIAgentStartup.cs`; tool titles: `W/ShiftScheduleAIToolsStartup.cs`,
`W/OpenShiftAIToolsStartup.cs`, `W/AIToolsStartup.cs`. Menu: `src/Modules/CrestApps.OrchardCore.AI/Services/AIProfileAdminMenu.cs`
(Artificial Intelligence, Profiles).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `tools-1` | Menu Artificial Intelligence, Profiles; **Edit** on **Workforce assistant**; tab **Capabilities** | Scroll to the section **Agents**; type `workforce` in the agent search box: **Workforce Scheduling Agent** and **Workforce Requests Agent** show (with My Work Agent and Time and Attendance Agent near them). Point along the description of Workforce Scheduling Agent: "Works with the shift schedules of the teams the user manages: lists and reads schedule periods, starts draft schedules, adds, changes and removes draft shifts, fills a draft from rotations, another period or the auto-scheduler, ... publishes it, changes published shifts and deletes drafts. It also says who is working, finds cover for a shift, ... and posts, gives out and cancels open shifts. ..." | The description. |
| `tools-2` | Same | Before ticking, scroll to **Tools**, group **Workforce**: point at **List shift schedules**, **Create shift schedule**, **Fill shift schedule**, **Publish shift schedule**, **Find cover**, **Post open shift**. Scroll back, tick **Workforce Scheduling Agent**; under Tools the hidden-tools note appears and those rows are gone. Click **Save**. | The note, then the saved profile. |

### 04-draft: Draft a schedule

Screen: the admin chat widget as a side panel (`src/Modules/CrestApps.OrchardCore.AI.Chat/Views/AIChatAdminWidget.cshtml`,
button **Open AI Assistant**), opened on Calendars, Shift Schedules (`W/Views/Schedules/Index.cshtml`), then the
planner board (`W/Views/Schedules/Plan.cshtml`). Tools: `W/AI/ListShiftSchedulesTool.cs`, the generic `listRecords`
with the kinds `shiftTemplate` and `coverageRequirement`, `CreateShiftScheduleTool.cs`, `SaveDraftShiftTool.cs`,
`FillShiftScheduleTool.cs` (method AutoSchedule, 20 seconds by default), `GetShiftScheduleTool.cs`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `draft-1` | Menu Calendars, Shift Schedules (one row: "Service Desk, week of" W1, **Published, version 1**) | Click **Open AI Assistant**; the panel opens. Type the `draft-1` prompt, press Enter. A step card shows the hand-off to the agent and its tools; expand it for a second, collapse it. The answer names the published two-week schedule, the templates **Day** (09:00-17:00) and **Late** (12:00-20:00), and the requirement **Phones** (Monday to Friday, 09:00-17:00, at least 1, 2 wanted). | The answer beside the list. |
| `draft-2` | Same chat | Type the `draft-2` prompt. The answer says the draft was started and five Day shifts were added for Jamie Chen. Reload the list behind the panel: a second row, the W3 schedule, **Draft**. | The answer and the Draft row. |
| `draft-3` | Same chat | Type the `draft-3` prompt (the run takes up to 20 seconds: cut the wait). The answer gives the number of shifts added, the scores, and the days or half-hours still short (if any). | The answer. |
| `draft-4` | Click **Plan** on the W3 row | The board "Service Desk, week of" W3: Jamie Chen's Day shifts Monday to Friday and the added shifts of Sofia Reyes and Daniel Okafor; highlight the badge **Draft** in the bar, then the **Coverage** row under the board. Keep the panel open beside it. | The board with Draft. |

### 05-publish: Check and publish

Screen: the chat panel on the W3 board. Tools: `W/AI/ExplainViolationsTool.cs` (**Explain schedule problems**),
`PublishShiftScheduleTool.cs` (registered `.AsExternal()`, so it asks). The approval card's texts:
`src/Modules/CrestApps.OrchardCore.AI.Chat/Services/AIChatUIConfiguration.cs` ("Allow this action?", **Allow**,
**Deny**).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `pub-1` | The W3 board, same chat | Type the `pub-1` prompt. The answer says the schedule has no labor rule problems. | The answer. |
| `pub-2` | Same | Type the `pub-2` prompt. The card **Allow this action?** shows with **Allow** and **Deny**; hold on it, point at **Deny**, then click **Allow**. The answer says the schedule is published (shifts added, open shifts posted). | The card, then the answer. |
| `pub-3` | Same | Reload the board: the bar reads **Published, version 1** and the button **Publish Changes**. Click **Team Calendar** and page forward to the W3 week: the shifts show by name. | The calendar on W3. |

### 06-cover: Find cover

Screen: the chat panel on Calendars, Shift Schedules, then the published W1 schedule's **Change Log**
(`W/Views/Schedules/Changes.cshtml`, `W/Views/Items/ScheduleChange.Fields.SummaryAdmin.cshtml`,
`ScheduleChange.Tags.SummaryAdmin.cshtml`). Tools: `W/AI/FindCoverTool.cs` (**Find cover**; it needs a published
shift), `ChangePublishedShiftTool.cs` (operation Reassign, `.AsExternal()`).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `cover-1` | Menu Calendars, Shift Schedules; open the assistant, **New Chat** | Type the `cover-1` prompt. The answer gives Jamie's shift (W1, 09:00-17:00), **Sofia Reyes** among those who can cover (she has no shift that Monday), and **Daniel Okafor** among those who can't, with the reason (he already works 12:00-20:00). | The answer. |
| `cover-2` | Same chat | Type the `cover-2` prompt. The card **Allow this action?** shows; click **Allow**. The answer confirms the shift is Sofia's. | The answer. |
| `cover-3` | Open the **Actions** menu of the W1 schedule, **Change Log** | The newest row: "**Reassigned** Sofia Reyes (was Jamie Chen)" with W1 09:00-17:00 and the badges **Version 1**, `admin`, the time, **Worker's request** and `family emergency` (the reason as the model wrote it). | The Change Log. |
| `cover-4` | Same chat, the Change Log behind it | Type the `cover-4` prompt. The answer lists **Sofia Reyes** (Service Desk, 09:00-17:00) and **Daniel Okafor** (Service Desk, 12:00-20:00); Jamie Chen is not on it. | The answer. |

### 07-open: Post and fill an open shift

Screen: the chat panel on Calendars, Open Shifts (`W/Views/OpenShifts/Index.cshtml`,
`W/Views/Items/OpenShift.Tags.SummaryAdmin.cshtml`), then the shift's page (`W/Views/OpenShifts/Details.cshtml`).
Tools: `W/AI/PostOpenShiftTool.cs` (`.AsWrite().RequireApproval()`), `ListOpenShiftsTool.cs` (with eligible workers),
`DecideOpenShiftClaimTool.cs` (decision Assign, `.AsExternal()`), `CancelOpenShiftTool.cs` (named only).

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `open-1` | Menu Calendars, Open Shifts (the list has the open shifts the W3 publish posted, if any); open the assistant, **New Chat** | Type the `open-1` prompt. The card **Allow this action?** shows; click **Allow**. The answer confirms the shift is posted. Reload the list: the Sat1 10:00-14:00 row with the badges **Service Desk**, **Open**, **Manager approves** and **Posted on its own**. | The list with the row. |
| `open-2` | Same chat | Type the `open-2` prompt. The answer lists the workers who can take it (Jamie Chen, Sofia Reyes, Daniel Okafor, or the ones the checks allow). The card **Allow this action?** shows; click **Allow**. Click **View** on the Sat1 row: the bar reads **Filled** and "Given to Daniel Okafor". | The filled shift. |

### 08-permissions: Who may use the agent

Screen: Access Control, Roles, the role editor (Orchard Core Roles). Permissions:
`src/Core/CrestApps.OrchardCore.AI.Core/AIPermissions.cs` ("Access AI agent - {0}", "Access any AI agent"),
`src/Abstractions/CrestApps.OrchardCore.Workforce.Abstractions/WorkforcePermissions.cs` ("Plan team schedules",
"Publish team schedules", "Manage open shifts").

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `perm-1` | Menu Access Control, Roles; **Edit** on **Shift lead** | Type `Access AI agent` in the permission search; highlight **Access AI agent - Workforce Scheduling Agent** and tick it. | The permission ticked. |
| `perm-2` | Same | Clear the search and type `team schedules`: highlight **Plan team schedules** (ticked) and **Publish team schedules** (not ticked); then `open shifts`: **Manage open shifts** (ticked). Click **Save**. | The role saved. |

## Verify on screen

- `tools-1`: the menu path, the tab name **Capabilities**, and that **Workforce Scheduling Agent** is listed under
  **Agents** with its description.
- `tools-2`: the group heading **Workforce** and the tool rows **List shift schedules**, **Get shift schedule**,
  **Create shift schedule**, **Save draft shift**, **Delete draft shift**, **Fill shift schedule**, **Publish shift
  schedule**, **Change published shift**, **Delete shift schedule**, **Find cover**, **Explain schedule problems**,
  **Who is working**, **List open shifts**, **Post open shift**, **Decide open shift claim**, **Cancel open shift**;
  the exact text and number of the hidden-tools note (the agent also names `listLaborRuleOverrides`, which is not
  registered while Labor Rules is off).
- `draft-1`: that the step card shows for agent hand-offs; that the agent reads templates and coverage through the
  record tools (`listRecords` with the kinds **Shift template** and **Coverage requirement**). The answer's wording
  is the model's: the lane matches the narration to the live answer.
- `draft-2`: that the schedule's name is "Service Desk, week of" and the date, and five Day shifts are added (the
  model may call **Save draft shift** five times). Jamie has Most hours a week 40: five Day shifts are 37.5 paid hours.
- `draft-3`: what the auto-scheduler adds is not fixed; the narration says only that it adds shifts where coverage is
  short and reports how many. The board may also show "Last auto-schedule: ... shifts added by ..." under the bar.
- `pub-1`: with **Workforce Labor Rules** off, the answer is "no problems" (the tool calls the publish check, which has
  no rule sets).
- `pub-2`: **Publish shift schedule** is registered `.AsExternal()` and asks; the card text and its two buttons.
- `cover-1`: Daniel Okafor's reason as the tool gives it (the first problem of the assignment check, such as an
  overlapping shift); that Sofia Reyes can cover.
- `cover-2`: the model must pass `workerAsked`; if the Change Log row lacks **Worker's request**, retake with the
  prompt saying "at Jamie's request" again. That the row's kind reads **Reassigned**.
- `cover-4`: **Who is working** reads the published shifts at that local time; with Workforce Time Clock off the answer
  says nothing about clocking in (the tool's "whether they are clocked in" stays empty).
- `open-1`: **Post open shift** asks (`RequireApproval()`); the badge **Manager approves** (Service Desk inherits "As
  the parent team (a manager approves)").
- `open-2`: that the answer lists eligible workers (the tool needs a page size of 10 or less for them); that
  **Decide open shift claim** asks; the bar's **Filled** and "Given to Daniel Okafor".
- `perm-1`: the exact permission name and the group heading it sits under; that the role editor has a search box.
- `perm-2`: a person with **Plan team schedules** only gets "The user isn't allowed to do this: it needs the
  'PublishWorkforceSchedules' permission." (or similar) relayed by the assistant; not recorded, the narration says it.

## Docs fixes

- `user-manual/workforce/reports-and-automation.md`, "The AI assistant": lists six tools only (Who is working, My
  schedule, My time-off balance, Request time off, Find cover, Explain schedule problems) and says "With **AI** on";
  the tools need **Orchard Core AI Agent**, and the page does not mention the **Workforce Scheduling Agent**, the
  shift schedule tools or the open shift tools.
- `user-manual/workforce/shift-planning.md` does not mention the assistant: a short "Ask an assistant" section (the
  agent, what it does, that it asks before it publishes, changes a published shift or posts an open shift) with this
  video would fit.
- `user-manual/ai/tools-and-agents.md`, "Agents that come with the site's features": the row "Operations and
  workforce" names the agent "Workforce Scheduling"; on screen it is **Workforce Scheduling Agent**.
- `ai/tools.md`, "Workforce shift schedule tools": says "The existing `workforceFindCover` and
  `workforceExplainViolations` are unchanged" (dated wording) and has no row for either; **Who is working**
  (`workforceWhoIsWorking`) has no row on the page.

## Possible bugs

- The agent's tool list and instructions name `listLaborRuleOverrides`, which is registered only with **Workforce
  Labor Rules** (`W/ShiftScheduleAIToolsStartup.cs`, `LaborRulesAIToolsStartup`); with Labor Rules off the agent
  keeps the instruction for a tool it does not have.
- The agent is registered with the **Workforce** feature (`W/AIAgentStartup.cs`), not with Shift Planning: with
  **Workforce Shift Planning** off, **Workforce Scheduling Agent** is still listed and can be ticked, with none of its
  schedule, cover or open shift tools.
- **Cancel open shift** has no approval mark while **Post open shift** asks; canceling ends the workers' claims
  (`W/OpenShiftAIToolsStartup.cs`).
- Tool titles are sentence case ("List shift schedules", "Find cover") while the agents and the rest of the admin
  are Title Case ("Workforce Scheduling Agent").

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/workforce/shift-planning.md`: the whole video in a closing section "Ask an
  assistant"; `workforce-scheduling-agent-cover` on "Publish" beside the paragraph on changing published shifts;
  `-open-shifts` on "Open shifts".
- `src/CrestApps.Docs/docs/user-manual/workforce/reports-and-automation.md`: the whole video on "The AI assistant";
  `-agent` beside the tool table.

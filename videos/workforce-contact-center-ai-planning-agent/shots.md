# Shot list: workforce-contact-center-ai-planning-agent

Written against CrestApps.OrchardCore `origin/main` at `de69f2ee7` (`C:\cavideo\r4\oc-main`). `WCC/` is
`src/Modules/CrestApps.OrchardCore.Workforce.ContactCenter`. Admin routes are under `/Admin/`.

The AI agent and tools that Workforce for Contact Center registers for the admin: the **Workforce Planning Agent**
(`WCC/AIAgentStartup.cs`) and its tools (`WCC/ContactCenterWorkforceAIToolsStartup.cs`, `WCC/Startup.cs`,
`WCC/AI/*.cs`), used in real conversations. The pages the answers come from are taught by
`workforce-contact-center-forecasting`, `-intraday` and `-adherence`; the two older tools ticked one by one are in
`workforce-contact-center-reports-and-automation`. AI profiles and the chat widget in general belong to the AI videos.

## Site

- **Setup recipe:** `Blank`, site name **Contoso**, time zone America/New_York, user `admin`: the site of batch
  `1-07-wf-cc` after `workforce-contact-center-intraday` and `workforce-contact-center-adherence` are seeded (their
  `shots.md`, Seed data), so it has the sample recipe's records, eight weeks of queue history, an active forecast
  that covers today and tomorrow, today's actual work, published shifts and agents with states.
- **Features** (id, then the name under Tools, Features), beside those of the three videos above
  (**Workforce Forecasting**, **Workforce Intraday**, **Workforce Adherence**, **Workforce My Work Portal**):
  - `CrestApps.OrchardCore.AI.Agent` **Orchard Core AI Agent**: the agent and every tool register only while it is on
    (`[RequireFeatures(AIFeatureIds.Agent)]` on each startup class).
  - `CrestApps.OrchardCore.AI.Chat` **AI Chat** and `CrestApps.OrchardCore.AI.Chat.AdminWidget` **AI Chat Admin
    Widget**, with the recording site's Azure OpenAI connection and a chat deployment that supports tool calling.
  - `CrestApps.OrchardCore.Workforce.ContactCenter.TimeTracker` **Contact Center Time Tracker** (for `07-setup`; it
    brings Time Tracker).
- **Settings:** Settings, Artificial Intelligence, card **Admin Widget**: **Chat profile** = Workforce assistant,
  **Display style** = Side panel (offcanvas) (`CrestApps.OrchardCore.AI.Chat/Views/AIChatAdminWidgetSettings.Edit.cshtml`).
- **When to record:** `05-day` needs the middle of the team's day, as `workforce-contact-center-intraday` does
  (between 11:00 and 14:00 in the team's time zone, or the team's time zone moved), because an offer whose end has
  passed is refused and a reforecast needs elapsed intervals with work.
- **Outside services:** only the AI connection. Never show the connection's key field.

## Seed data

| Record | Values |
| --- | --- |
| Team, queue, planning group, rule set | **Customer Care**, **Support**, **Support voice** (80% within 20 seconds), rule set **Customer Care**, from the recipe **Workforce for Contact Center sample** |
| Capacity plan | **Support voice 2027** with the sample recipe's values (First week 2027-01-04, 52 weeks, two hiring classes); keep it, or add it again as `workforce-contact-center-intraday` `08-capacity-edit` does. It needs **Handle hours a week** entered (600) so the projection has work |
| People | **Marcus Hill** (manager of Customer Care), **Jamie Chen**, **Priya Patel**, **Sofia Garcia**, **Daniel Kim**: staff members with user accounts in Customer Care, each an agent with a worker |
| An agent without a worker, for `stage-3` | Agent **Riley Brooks** (`riley.brooks`, `riley.brooks@example.com`), created as in `workforce-contact-center-adherence` `03-agents`: the agent record must exist from before Workforce for Contact Center was turned on, so the page Workforce, Contact Center Agents shows one **No worker** badge. If the site can't be prepared that way, record `stage-3` with the answer "0 created" and say so in `DONE.md` |
| Forecasts | One **Active** forecast of Support voice from this week's Monday, 2 weeks, Weighted history (covers today and tomorrow), and one older **Superseded** or **Draft** forecast, so `fc-2` lists two |
| Today | Actual queue intervals about 20% over the forecast and agent intervals, as in the intraday seed; published shifts today for the four agents (Jamie Chen's shift ends 17:00 exactly); no offer yet |
| Adherence | Priya Patel has a saved day for **yesterday** with a stretch out of adherence between 14:00 and 14:30 (on Break during Work), as in the adherence seed; at recording time Priya Patel is on a Break during Work, so `adh-1` names her; no exception exists yet |
| Time Tracker | The default stages of Time Tracker; on Time Tracker, Contact Center Stages every state has its default stage. Note the names of two stages before recording, and use one of them in the `stage-2` prompt |
| AI profile | **Workforce assistant**, type Chat, the tool calling deployment, no agents or tools ticked yet. System message: `You help the workforce planners of Contoso. Use your agents for forecasts, the day and adherence. Answer briefly.` |
| Role | **Planner** (Access Control, Roles) with **Manage forecasts** and **View adherence**; no AI agent permission yet |

`snap seeded` after seeding. Created on camera: the offer (`day-3`), the exception (`adh-3`), the stage change
(`stage-2`) and the worker (`stage-3`).

## Prompts

Type these exactly; the answers are the model's and differ between takes. Keep a take when the answer names the
records the narration names. Each prompt continues the same chat unless the row says **New Chat**.

| Step | Prompt |
| --- | --- |
| `fc-1` | `What is the forecast for Support voice tomorrow?` |
| `fc-2` | `Which forecasts does Support voice have?` then `Show me the intervals of the active one for tomorrow morning.` |
| `fc-3` | `When does the capacity plan Support voice 2027 run short?` |
| `fc-4` | `What is the service goal of the Support voice planning group?` |
| `day-1` | **New Chat.** `How is today going for Support voice?` |
| `day-2` | `Reforecast the rest of today.` |
| `day-3` | `Offer extra hours today from 17:00 to 19:00 for 2 people, with the note: Busy afternoon.` |
| `day-4` | `Close that offer.` |
| `adh-1` | **New Chat.** `Who is out of adherence right now?` |
| `adh-2` | `How was Priya Patel's adherence yesterday?` |
| `adh-3` | `Record a coaching exception for Priya Patel yesterday from 14:00 to 14:30, note: coaching with Marcus, and compute her day again.` |
| `adh-4` | `Which adherence exceptions does Customer Care have this week?` |
| `stage-1` | **New Chat.** `Which Time Tracker stage is each agent state kept in?` |
| `stage-2` | `Keep Wrap-up in the stage <name of an existing stage>.` |
| `stage-3` | `Create workers for the agents that have none, in the Customer Care team.` |

## Clips

### 03-agent

Screen: the AI profile editor, **Capabilities** tab, card **Agents & Tools**:
`src/Modules/CrestApps.OrchardCore.AI/Views/EditProfileAgents.Edit.cshtml` (section **Agents**, **Select All
Agents**) and `EditProfileTools.Edit.cshtml` (section **Tools**, the hidden-tools note). Agent name and description:
`WCC/AIAgentStartup.cs`.

| Step | Page and actions | End frame |
| --- | --- | --- |
| `agent-1` | Menu Artificial Intelligence, Profiles; **Edit** on **Workforce assistant**; open the **Capabilities** tab, scroll to **Agents**. Highlight the row **Workforce Planning Agent** and its description ("Works with contact center workforce planning: summarizes and reads forecasts and capacity plan projections, compares the day as it happens with the forecast, ..."). Other agents of the site's features are listed too. | The agent row with its description. |
| `agent-2` | Scroll to **Tools**, open the category **Workforce**. Highlight **Get forecast**, **Get intraday status**, then let the list show **List forecasts**, **Get capacity plan projection**, **Reforecast intraday**, **Post intraday offer**, **Close intraday offer**, **Get adherence day**, **List adherence exceptions**, **Add adherence exception**, **Delete adherence exception**, **Forecast summary**, **Who's out of adherence**. Tick none. | The Workforce tools. |
| `agent-3` | Scroll back to **Agents**, tick **Workforce Planning Agent**. Scroll to **Tools**: the note "N tools are hidden because an agent you ticked already has them." Click **Save**. | The note, then the saved profile. |

### 04-forecasts

Screen: the admin chat widget as a side panel (`CrestApps.OrchardCore.AI.Chat/Views/AIChatAdminWidget.cshtml`),
opened on Workforce, Forecasting, Forecasts (`WCC/Views/Forecasts/Index.cshtml`), so the list is behind the panel.
Tools: `WCC/AI/ForecastSummaryTool.cs`, `ListForecastsTool.cs`, `GetForecastTool.cs`,
`GetCapacityPlanProjectionTool.cs`; the record kinds Planning group, Forecast event, Capacity plan and Adherence rule
set (`WCC/ContactCenterWorkforceAIToolsStartup.cs`, read with the shared list and get record tools).

| Step | Page and actions | End frame |
| --- | --- | --- |
| `fc-1` | Menu Workforce, Forecasting, Forecasts. Click the round button **Open AI Assistant**; the panel opens. Type the `fc-1` prompt and press Enter. A step card shows the hand-off to the agent and its tool; expand it for a second, collapse it. The answer gives tomorrow's contacts, handle time and busiest stretch. | The answer beside the Forecasts list. |
| `fc-2` | Type the first `fc-2` prompt: the answer lists the two forecasts with dates, model, status and error. Type the second: the answer lists morning intervals with contacts, handle time and agents. | The interval answer. |
| `fc-3` | Type the `fc-3` prompt. The answer names the first short week and by how many agents (or says no week is short). | The projection answer. |
| `fc-4` | Type the `fc-4` prompt. The answer reads 80% within 20 seconds, the occupancy and the shrinkage. | The answer with the service goal. |

### 05-day

Screen: the chat panel opened on Workforce, Forecasting, Intraday (`WCC/Views/Intraday/Index.cshtml`), Support voice,
today. Tools: `WCC/AI/GetIntradayStatusTool.cs`, `ReforecastIntradayTool.cs`, `PostIntradayOfferTool.cs` (registered
with `.RequireApproval()`), `CloseIntradayOfferTool.cs`.

| Step | Page and actions | End frame |
| --- | --- | --- |
| `day-1` | Menu Workforce, Forecasting, Intraday. Open the assistant, click **New Chat**, type the `day-1` prompt. The answer gives the work so far against the forecast and the short intervals to come; no offers. | The answer beside the intraday table. |
| `day-2` | Type the `day-2` prompt. The answer gives the factor (about 10% more). Reload the page behind the panel: the **Needed** numbers of the coming rows are higher. | The answer and the table. |
| `day-3` | Type the `day-3` prompt. A card asks **Allow this action?**; click **Allow**. The answer confirms the offer. Reload the page: under **Offer Extra Hours or Time Off** the offer is listed **Open**, 0 of 2 taken. | The offer on the page. |
| `day-4` | Type the `day-4` prompt. The answer confirms. Reload: the offer reads **Closed**. | The closed offer. |

### 06-adherence

Screen: the chat panel opened on Workforce, Adherence, Real-Time (`WCC/Views/Adherence/Index.cshtml`). Tools:
`WCC/AI/OutOfAdherenceTool.cs`, `GetAdherenceDayTool.cs`, `AddAdherenceExceptionTool.cs`,
`ListAdherenceExceptionsTool.cs`, `DeleteAdherenceExceptionTool.cs`.

| Step | Page and actions | End frame |
| --- | --- | --- |
| `adh-1` | Menu Workforce, Adherence, Real-Time (Priya Patel's card reads Out). Open the assistant, **New Chat**, type the `adh-1` prompt. The answer names Priya Patel, Customer Care, Work, Break and the minutes. | The answer beside the board. |
| `adh-2` | Type the `adh-2` prompt. The answer gives adherence and conformance percent and the stretch 14:00 to 14:30 out. | The day answer. |
| `adh-3` | Type the `adh-3` prompt. If a card asks **Allow this action?**, click **Allow**. The answer confirms the exception and the higher adherence. Click Priya Patel's name on the board and choose yesterday in **Day**: the stretch is grey and marked **Exception**. | Priya's day with the exception. |
| `adh-4` | Back in the panel, type the `adh-4` prompt. The answer lists the Coaching exception with its note and "admin". Do not delete it on camera. | The list answer. |

### 07-setup

Screen: the chat panel opened on Time Tracker, Contact Center Stages
(`WCC/Views/ContactCenterTimeStages/Index.cshtml`), then on Workforce, Contact Center Agents
(`WCC/Views/Agents/Index.cshtml`). Tools: `WCC/AI/GetContactCenterTimeStagesTool.cs`,
`SaveContactCenterTimeStagesTool.cs`, `CreateWorkersForAgentsTool.cs`.

| Step | Page and actions | End frame |
| --- | --- | --- |
| `stage-1` | Menu Time Tracker, Contact Center Stages. Open the assistant, **New Chat**, type the `stage-1` prompt. The answer lists each state with its stage, as the card **Agent States** behind it. | The answer beside the page. |
| `stage-2` | Type the `stage-2` prompt with the stage name noted while seeding. The answer confirms. Reload the page: the list beside **Wrap-up** shows that stage. | The page with the changed stage. |
| `stage-3` | Menu Workforce, Contact Center Agents (Riley Brooks has the **No worker** badge). Type the `stage-3` prompt. The answer says 1 worker was created. Reload: the badge is gone and the row shows the worker. | The list without the badge. |

### 08-permissions

Screen: Access Control, Roles, the role editor (Orchard Core Roles). Permissions:
`src/Core/CrestApps.OrchardCore.AI.Core/AIPermissions.cs` ("Access AI agent - {0}", "Access any AI agent"),
`WCC/ForecastingPermissionsProvider.cs`, `WCC/AdherencePermissionsProvider.cs`; each tool's `Permission` property in
`WCC/AI/*.cs`.

| Step | Page and actions | End frame |
| --- | --- | --- |
| `perm-1` | Menu Access Control, Roles; **Edit** on **Planner**. Type `Access AI agent` in the permission search: highlight **Access AI agent - Workforce Planning Agent**; tick it. | The permission ticked. |
| `perm-2` | Clear the search and type `forecasts`: highlight **Manage forecasts**. Type `adherence`: highlight **View adherence** and **Manage adherence rules and exceptions**. Click **Save**. | The role saved. |

## Verify on screen

- `agent-1`: the menu path and tab name of the profile editor; that the agent is listed as **Workforce Planning
  Agent** with its description shown.
- `agent-2`: how a category is opened inside **Tools**, and the tool titles as listed (from `.WithTitle(...)`:
  sentence case, such as "Get intraday status"). The Intraday tools show only with Workforce Intraday on, the
  adherence tools with Workforce Adherence, the stage tools with Contact Center Time Tracker.
- `agent-3`: whether the hidden-tools note appears as soon as the agent is ticked or after saving; its number. If it
  only shows after saving, open the profile again to show it and keep the narration.
- `fc-1`: the name of the widget's button (**Open AI Assistant**), that step cards show for agent hand-offs, and that
  `admin` may use the agent (the administrator has **Access any AI agent**).
- `fc-2`: the tool gives a chosen day's intervals; "tomorrow morning" may return the whole day. Any interval list
  with contacts and agents fits the narration.
- `fc-4`: the shared record tools (`listRecords`, `getRecord`) are registered by the AI Agent feature; if the agent
  can't read the planning group, tell the content author and drop `fc-4`'s first sentence to what the answer shows.
- `day-2`: with the work within half a percent of the forecast the tool changes nothing; the intraday seed makes it
  about 20% over.
- `day-3`: **Post intraday offer** is registered with `.RequireApproval()`, so the card **Allow this action?** with
  **Allow** is expected; if the widget words it differently, change "Click Allow" to the button's text.
- `adh-3`: whether **Add adherence exception** asks for approval (it is not registered with `RequireApproval`); the
  narration doesn't mention a question. The reason is matched to **Coaching**.
- `stage-2`: the names of the Time Tracker stages on the site; the state label **Wrap-up** on the Contact Center
  Stages page (the label comes from the Contact Center's state names).
- `perm-1`: the permission's text, **Access AI agent - Workforce Planning Agent**, in the role editor.
- `perm-2`: Create workers for agents needs **Manage workers** and the stage tools need the Time Tracker settings
  permission; the narration names only the three workforce permissions.

## Docs fixes

- `user-manual/workforce/contact-center-forecasting.md`, "Ask the AI assistant": names only the tools **Forecast
  summary** and **Who's out of adherence**. It does not mention the **Workforce Planning Agent**, the tools for
  forecasts, capacity plans, intraday status, reforecasting, offers, adherence days and exceptions, time stages and
  workers for agents, that posting an offer asks for approval, or the permission **Access AI agent - Workforce
  Planning Agent**.
- `user-manual/workforce/contact-center-adherence.md` has no AI section at all; add a short one that points to the
  same agent.
- `modules/workforce-contact-center.md`: check that the tool list matches `WCC/ContactCenterWorkforceAIToolsStartup.cs`.

## Possible bugs

- `WCC/ContactCenterWorkforceAIToolsStartup.cs`: of the tools that change records, only **Post intraday offer** is
  registered with `.RequireApproval()`. **Reforecast intraday** (rewrites the active forecast and the team's
  coverage), **Close intraday offer**, **Add** and **Delete adherence exception**, **Save contact center time
  stages** and **Create workers for agents** run without a question. Probably intended for some, but deleting an
  exception and reforecasting look like they should ask.
- `WCC/AIAgentStartup.cs`: the agent is registered with the feature Workforce for Contact Center alone, and its tool
  list names tools of Forecasting, Intraday, Adherence and Time Tracker. With only the base feature on, the agent is
  offered with one tool (Create workers for agents) while its description promises forecasts and adherence.
- The agent's description shown on the profile is one very long paragraph that ends with instructions for the
  model ("Pass the planning group, team or agent names..."), which reads oddly to an administrator.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/workforce/contact-center-forecasting.md`: the whole video under "Ask the AI
  assistant"; chapter `forecasts` (04) and `intraday` (05) can replace it there if the section is split.
- `src/CrestApps.Docs/docs/user-manual/workforce/contact-center-adherence.md`: chapter `adherence` (06) in the new AI
  section (see Docs fixes).

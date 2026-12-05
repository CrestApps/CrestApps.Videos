# Shot list: AI Quality in Workflows, Assistant Tools and Reports

Views are under `src/Modules/CrestApps.OrchardCore.AI/` of CrestApps.OrchardCore unless another module is named.
Routes are relative to the admin prefix (`/Admin/`). This video records on the seeded site of
`ai-conversation-scoring`, with the additions below.

## Site

- **Setup recipe:** the `newsite quality Blank` site of `ai-conversation-testing` and `ai-conversation-scoring`
  (site name **Contoso**, SQLite, user `admin`, Blue admin scheme, the live Azure OpenAI connection), recorded third
  in batch `1-15-ai-quality`.
- **Features** (Tools, Features):
  - **AI Services** (`CrestApps.OrchardCore.AI`) with **Workflows** (`OrchardCore.Workflows`): Check AI Conversation
    Metric, AI Alert Triggered, AI Alert Resolved (`WorkflowsStartup`).
  - **AI Chat** (`CrestApps.OrchardCore.AI.Chat`), which turns on **AI Chat Services**
    (`CrestApps.OrchardCore.AI.Chat.Core`): Simulate AI Conversation (`ChatWorkflowsStartup`), and the chat of `06-tools`.
  - **AI Quality** (`CrestApps.OrchardCore.AI.Quality`): the alert rules that raise the events, the tests the tools
    list and run, and the permission of `08-permission`.
  - **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`): the tools. The **AI Conversations** group
    (`Startup`) comes with the feature; the **AI Quality** group (`QualityToolsStartup`) also needs AI Quality.
  - **AI Chat Session Analytics** (`CrestApps.OrchardCore.AI.Chat.Analytics`): registers the Conversation evaluations
    data set (`ChatAnalyticsDataSourcesStartup`) and feeds the conversation metrics.
  - **Reports** (`CrestApps.OrchardCore.Reports`) and **Report Builder** (`CrestApps.OrchardCore.Reports.Builder`).
  - The Timer workflow activities (`OrchardCore.Workflows.Timers`, if the Timer event is a separate feature).
  - **Roles** (`OrchardCore.Roles`) for `08-permission`.
- **AI deployment:** `tool-4` and `tool-5` use the site's Azure OpenAI chat deployment (it supports tool calling), set
  as the default chat deployment: the answers on screen are real. No other step calls a model: the workflows are
  shown in the editor and never run.
- **Mask:** the **Customer model** and **Judge model** lists of Simulate AI Conversation (`sim-4`) list deployment
  names. Leave both on **Utility deployment** and do not open them, or mask the names.

## Seed data

| What | Values |
| --- | --- |
| From `ai-conversation-scoring` | The **Contoso support assistant** profile, about a dozen scored conversations of the last week, the alert rules **Support QA failures** and **Slow answers**. |
| From `ai-conversation-testing` | The test cases **Double charge refund**, **Reschedule a delivery** and **Where is my order** (so List AI Test Cases has rows). The profile needs at least two saved versions with test runs on each, so `rep-4` shows more than one row: run "Double charge refund" once with Version 3 and once with Version empty. |
| AI profile for supervisors | Title **Contoso quality assistant**, type Chat, shown on the admin menu, instructions "You help Contoso's support supervisors review how the AI assistants are doing. Answer from your tools.", no tool ticked (the clip ticks them). |
| Workflow "Release tests" | One start event, **Timer** (any schedule, such as every night). The clip adds the task. Seed a **Notify** task on the canvas, not connected. Disabled. |
| Workflow "QA failure alert" | **Timer**, then **Check AI Conversation Metric** already on the canvas with Metric **QA failures (%)**, Profile **Contoso support assistant**, Alert when the value **Is above the threshold**, Threshold 20, Window (minutes) 60, Fewest samples 10; **Alert started** and **Resolved** each connected to a Notify task. Disabled. |
| Workflow "Alert follow-up" | Empty canvas (the clip adds AI Alert Triggered). A second seeded workflow **Alert cleared** that starts with **AI Alert Resolved** and a Notify task. Both disabled. |
| Role | **AI quality lead**, no permission ticked. |

Typed on camera in `03-simulate`: Customer "You are Jamie Chen. You were charged twice for order 1042 and you are
annoyed. You want a refund today.", Criteria "Confirms the order number" and "Offers a refund for the duplicate
charge", Variables `first_name: Jamie`, Label `Release tests`.

## Clips

### 03-simulate

Views: the task editor's two cards, **Scenario** (`Views/Items/SimulateConversationTask.Fields.Edit.cshtml`: Profile,
Customer, Variables) and **Evaluation** (`Views/Items/SimulateConversationTaskEvaluation.Fields.Edit.cshtml`: Criteria, Most
customer turns, Passing score, Label, Customer model, Judge model), `.Fields.Design.cshtml`; activity
`Workflows/Models/SimulateConversationTask.cs` (category "AI Conversations", outcomes Passed, Failed, Error).

- **sim-1**: Design, Workflows, Edit **Release tests**. Highlight the Timer start event. Click **Add Task**, choose
  the **AI Conversations** category, click Add on **Simulate AI Conversation**. End frame: the empty task editor.
- **sim-2**: In the **Scenario** card choose **Contoso support assistant** in **Profile**, type the **Customer**, and
  type `first_name: Jamie` in **Variables**.
- **sim-3**: In the **Evaluation** card type the two **Criteria** lines. Highlight **Most customer turns** and
  **Passing score** (leave the defaults).
- **sim-4**: Type `Release tests` in **Label**. Highlight **Customer model** and **Judge model**, both on
  **Utility deployment**, lists closed.
- **sim-5**: Click **Save**. On the canvas connect the Timer to the task, then **Failed** and **Error** to the Notify
  task. End frame: the workflow with the three outcomes visible.

### 04-metric

Views: `Views/Items/CheckConversationMetricTask.Fields.Edit.cshtml` (card **Metric**: Metric, Profile) and
`Views/Items/CheckConversationMetricTaskCondition.Fields.Edit.cshtml` (card **Condition**: Alert when the value,
Threshold, Window (minutes), Fewest samples); option labels in
`Workflows/Drivers/CheckConversationMetricTaskDisplayDriver.cs`; activity `Workflows/Models/CheckConversationMetricTask.cs`
(outcomes Alert started, Still alerting, Resolved, Normal).

- **met-1**: Design, Workflows, Edit **QA failure alert**. Highlight the Timer, then open **Check AI Conversation
  Metric**. Highlight **Metric**.
- **met-2**: Open the **Metric** list and keep it open while the narration names the three families. The options, in
  order: Conversations started, Resolution rate (%), Average conversation length (seconds), Average response time
  (ms), Rated down (%), Average QA score, QA failures (%), Tool failures (%), Unsupported answers (%), AI calls, AI
  calls handed to a person (%), AI calls that failed (%), Average time to the AI's first words (ms). Highlight
  Resolution rate (%) and Rated down (%), then QA failures (%) and Unsupported answers (%), then AI calls handed to a
  person (%). Close on QA failures (%). The hint under the list is readable.
- **met-3**: Open **Profile** (All profiles, Contoso support assistant). Open **Alert when the value**: Is above the
  threshold, Is below the threshold, Rises by more than the threshold, in % of the window before, Falls by more than
  the threshold, in % of the window before. Highlight **Threshold** (20).
- **met-4**: Highlight **Window (minutes)** (60) and **Fewest samples** (10).
- **met-5**: Close the editor. On the canvas highlight the four outcomes, first **Alert started** and **Resolved** with
  their connections to Notify, then **Still alerting** and **Normal**.

### 05-alert-events

Views: `Views/Items/AIAlertTriggeredEvent.Fields.Design.cshtml`, `AIAlertResolvedEvent.Fields.Design.cshtml` (the
events have no edit view of their own); activities `Workflows/Models/AIAlertTriggeredEvent.cs`,
`AIAlertResolvedEvent.cs` (category "AI Conversations", outcome Done). Raised by `Services/AIAlertRuleNotifier.cs`
with RuleName, Metric, Condition, Threshold, Value, SampleSize, WindowMinutes, ProfileId and Status.

- **evt-1**: Start on Artificial Intelligence, Alert Rules (two seconds: the rules **Support QA failures** and **Slow
  answers**). Then Design, Workflows, Edit **Alert follow-up**. Click **Add Event**, choose **AI Conversations**, click
  Add on **AI Alert Triggered**. Its editor has only the activity's title: click **Save**. End frame: the event on the
  canvas.
- **evt-2**: Add a Notify task from the picker and connect the event's **Done** outcome to it (the narration speaks of
  a condition: do not open an expression editor). Then open the workflow **Alert cleared** and highlight its
  **AI Alert Resolved** start event.
- **evt-3**: Artificial Intelligence, Alert Rules, Edit **Support QA failures**. Scroll to the **Notifications** card,
  **Email** (`qa@example.com`), and hold on its hint. View: `Views/AIAlertRuleNotifications.Edit.cshtml`. No email is sent on camera.

### 06-tools

Views: the profile's Capabilities tab, card **Agents & Tools**, field **Tools** (`Views/EditProfileTools.Edit.cshtml`:
the **Search tools...** box, **Select All Tools**, one heading and one **Select All in {group}** box per group, each
tool with its description). Tools registered in `CrestApps.OrchardCore.AI.Agent/`: `Startup.cs` (category
"AI Conversations": List AI Conversations, View AI Conversation, Get AI Contact Memory),
`AIChatSessionsToolsStartup.cs` (same category, with AI Chat: Delete AI Conversation), `QualityToolsStartup.cs`
(category "AI Quality": Summarize AI Quality, List AI Test Cases, Run AI Tests, List AI Alerts) and
`AIQualityManagementToolsStartup.cs` (same category: List AI Test Runs, Create AI Test Case From Conversation); tool
code in `CrestApps.OrchardCore.AI.Agent/Quality/`.

- **tool-1**: Artificial Intelligence, Profiles, Edit **Contoso quality assistant**. Click the **Capabilities** tab and
  scroll to **Tools** in the **Agents & Tools** card. The list is long (the Orchard Core AI Agent feature offers tools
  for most of the admin): type `AI quality` in **Search tools...** so only the matching tools stay.
- **tool-2**: Highlight the **AI Quality** group and its six tools, each with its description (Summarize AI Quality,
  List AI Test Cases, Run AI Tests, List AI Alerts, List AI Test Runs, Create AI Test Case From Conversation). Then
  type `AI conversation` in the search box and highlight the **AI Conversations** group: List AI Conversations, View
  AI Conversation, Get AI Contact Memory, Delete AI Conversation. If the search does not match group names, clear it
  and scroll to each group heading instead.
- **tool-3**: Tick **Select All in AI Quality**, and List AI Conversations and View AI Conversation (not Delete AI
  Conversation). Click **Save**.
- **tool-4** (needs the chat deployment): open a chat with Contoso quality assistant (Profiles, the row's actions,
  **New chat**, as in the `ai-chat` video). Send `How did the Contoso support assistant do this week?`. End frame:
  the answer, which sums up scores and issues. Check on the contact sheet that it used the tool (its numbers match
  the QA dashboard); the narration reads none.
- **tool-5** (needs the chat deployment): send `List the test cases, then run "Double charge refund".` When the answer
  says the run is queued, open Artificial Intelligence, Tests, click **All Runs** and highlight the newest run (Queued
  or Running). End frame: the All test runs list. Off camera, once the run has finished, check that asking
  `How did that run go?` makes the assistant report the result (List AI Test Runs); it is narrated ("report the
  results once they finish") but need not be recorded.

### 07-reports

Views: the Report Builder's own (see the `report-builder` package of this round for selectors). Data set:
`CrestApps.OrchardCore.AI.Chat/Reports/AIConversationEvaluationsReportDataSet.cs` (data source "AI chat", data set
"Conversation evaluations", field groups Evaluation, Result, Issues).

- **rep-1**: Reports, Report Builder. Click **New Report**; on the Settings tab type the title `Scores by profile
  version`. Open the **Design** tab, click **Add data set**, pick **AI chat**, click Add on **Conversation
  evaluations**.
- **rep-2**: In the Data pane open the **Evaluation** group and highlight **Profile**, **Profile version**, **Label**,
  **Evaluated** and **Simulated**.
- **rep-3**: Open the **Result** group: **Score**, **Passing score**, **Passed**, **Resolved**, **Sentiment**,
  **Summary**, **Criteria met**, **Criteria**. Then the **Issues** group: **Issues** and one field per kind of issue.
- **rep-4**: Drag **Profile version** onto Columns, then **Score**; click the Score column and set **Aggregate** to
  average. Then click **Add data set** again, pick **AI chat**, highlight **Chat sessions** in the list, and close
  the picker without adding (it has a **Profile version** field among its session fields, `AIChatSessionsReportDataSet.cs`). End frame: the Preview with one
  row per version. Do not save the report (or save and delete it after the take).

### 08-permission

Views: Orchard Core's role editor. Permission: `ManageAIQuality`, "Manage AI tests, QA cohorts and alert rules"
(`Services/AIQualityPermissionsProvider.cs`); `ManageAIProfiles`, "Manage AI profiles" (checked by
`Controllers/AIProfileVersionsController.cs`).

- **perm-1**: Access Control, Roles, Edit **AI quality lead**. Scroll to (or search for) **Manage AI tests, QA cohorts
  and alert rules** and tick it.
- **perm-2**: Find and tick **Manage AI profiles**. Click **Save**. End frame: the Roles list with the success message.

The slide chapters `01` and `02` need nothing from the site.

## Verify on screen

- Orchard Core's own workflow labels, not checked in this repository: **Design, Workflows**, **Add Task**,
  **Add Event**, the **Timer** event, the **Notify** task, and that the picker groups activities by category
  (**AI Conversations**).
- That the editor of **AI Alert Triggered** shows no field besides the activity's title (`evt-1` says "It has no
  settings").
- The option labels of Check AI Conversation Metric (`met-2`, `met-3`): the narration says "Resolution rate",
  "Rated down", "QA failures", "Unsupported answers" and "AI calls handed to a person" without the units in brackets.
- The model lists of the task read **Utility deployment** (`sim-4`); the test case editor says "Default utility
  model".
- The profile's Capabilities tab: the card **Agents & Tools**, the field **Tools** with its **Search tools...** box
  (and whether the search matches group names or only tool names and descriptions), and the group names
  **AI Quality** and **AI Conversations** with the ten tool titles listed in `06-tools`.
- **List AI Test Runs** and **Create AI Test Case From Conversation** answer only for a person with **Manage AI tests,
  QA cohorts and alert rules** (`AgentToolAuthorization`); `admin` has it. The four older AI Quality tools and the
  conversation tools check nothing themselves (see Possible bugs).
- Whether a tool call asks for approval in the chat before it runs (Run AI Tests, Delete AI Conversation): if an
  approval prompt appears in `tool-5`, approve it on camera; the narration does not mention it.
- `tool-3`: whether a person also needs **Access any AI tool** or the tool's own permission. The audit of this round
  (`_audit/gaps.md`, row 19) says that on a profile everyone who can chat with it gets every ticked tool; the tools
  themselves check no quality permission. If the live site refuses the tools to a user without the permission,
  reword `tool-3`.
- `tool-5`: that Run AI Tests queues without asking for approval, and that the run shows under All runs.
- Report Builder labels (`rep-1`, `rep-4`): **New Report**, **Settings**, **Design**, **Add data set**, **Columns**,
  **Aggregate**, as the `report-builder` package of this round has them; the data source's name **AI chat**; the
  field group names **Evaluation**, **Result**, **Issues**.
- The role editor: the menu path **Access Control, Roles** (as the published AI videos say), and the group the
  permission sits in.

## Docs fixes

- `user-manual/ai/conversation-quality.md` does not mention the AI tools for quality (the **AI Quality** group:
  Summarize AI Quality, List AI Test Cases, Run AI Tests, List AI Alerts, List AI Test Runs, Create AI Test Case From
  Conversation; the **AI Conversations** group: List AI Conversations, View AI Conversation, Get AI Contact Memory,
  Delete AI Conversation), which the Orchard Core AI Agent feature offers on a profile's Capabilities tab, nor that
  the Records tools can add and change test cases, QA cohorts and alert rules for a person with the permission.
- Same page, "Alerts in a workflow": names only **Alert started** and **Resolved**; the task also has **Still
  alerting** and **Normal**. It does not say that the **AI Alert Triggered** and **AI Alert Resolved** events start
  for every alert rule, with no filter of their own.
- Same page, "Reports": the data set is under the data source **AI chat**, and its fields are grouped as Evaluation,
  Result and Issues, with **Simulated** telling test runs from real conversations.

## Possible bugs

- `Views/Items/CheckConversationMetricTask.Fields.Edit.cshtml`: the hint says "QA metrics need Evaluate AI Conversation
  workflows". A QA cohort and a test run score conversations too, so the hint is narrower than what the code counts.
- The AI Alert Triggered and AI Alert Resolved events have no rule or profile filter, unlike the other AI events
  (which filter on Profile), so every workflow that starts with them needs its own condition to tell rules apart.
- The alert email (`Services/AIAlertRuleNotifier.cs`) prints the metric and the condition as enum names
  ("QAFailureRate is 25 (Above 20, ...)"), like the Alert rules list.
- The AI Quality tools are uneven: List AI Test Runs and Create AI Test Case From Conversation
  (`Quality/ListAITestRunsTool.cs`, `CreateAITestCaseFromConversationTool.cs`) require **Manage AI tests, QA cohorts
  and alert rules**, while Summarize AI Quality, List AI Test Cases, Run AI Tests and List AI Alerts
  (`Quality/AIQualityCopilotTools.cs`) check nothing, so a person without the permission can queue test runs through a
  chat but not read their results.
- The older quality and conversation tools (`CrestApps.OrchardCore.AI.Agent/Quality/AIQualityCopilotTools.cs`,
  `AIConversationCopilotTools.cs`) check no permission of their own:
  List AI Conversations and View AI Conversation return any conversation's transcript to whoever can chat with a
  profile that has them ticked. The narration warns about it (`tool-3`); worth a product decision.

## Docs embeds

- `user-manual/ai/conversation-quality.md`: "Test a change with simulated customers" gets `simulate`; "Alerts in a
  workflow" gets `metric`; "Alert rules" gets `alert-events` after the `alerts` chapter of `ai-conversation-scoring`;
  "Reports" gets `reports`. The whole video goes after the two others under the introduction, introduced as the
  workflow, tools and reports part.

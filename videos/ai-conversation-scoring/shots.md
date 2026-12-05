# Shot list: AI Conversation Scoring

Views are under `src/Modules/CrestApps.OrchardCore.AI/` of CrestApps.OrchardCore unless another module is named.
Routes are relative to the admin prefix (`/Admin/`).

## Site

- **Setup recipe:** `newsite quality Blank` (`source C:/cavideo/r4/env.sh <lane> <port>` first): site name **Contoso**,
  SQLite, user `admin`, Blue admin scheme, and the live Azure OpenAI connection (chat and embedding deployments).
  It is the site of `ai-conversation-testing`: the four videos of batch `1-15-ai-quality` record on this one site, in the order of the batch notes.
- **Features** (Tools, Features):
  - **AI Chat** (`CrestApps.OrchardCore.AI.Chat`): the chats that are scored, and with Workflows the Evaluate AI
    Conversation and Rerun AI Conversation Analysis tasks (`ChatWorkflowsStartup`).
  - **AI Quality** (`CrestApps.OrchardCore.AI.Quality`): Artificial Intelligence, QA and Alert Rules.
  - **Reports** (`CrestApps.OrchardCore.Reports`): the **AI QA Dashboard** report and the **QA Dashboard** and **Dashboard**
    buttons (both are hidden without it).
  - **Report Builder** (`CrestApps.OrchardCore.Reports.Builder`): only for the data set named in `dash-5` (it is
    walked through in `ai-quality-workflows-and-tools`, `07-reports`).
  - **AI Chat Session Analytics** (`CrestApps.OrchardCore.AI.Chat.Analytics`): the conversation metrics of alert rules.
  - **Workflows** (`OrchardCore.Workflows`): Split Traffic, Evaluate AI Conversation, the AI Chat events.
  - Email is not needed: the alert rule only stores the address.
- **AI deployment (required for the seed data):** the recording site's Azure OpenAI connection, with a default chat
  deployment and a default utility deployment chosen under Settings, Artificial Intelligence. The assistant answers the seeded chats with the chat deployment, and the
  judge scores them with the utility deployment (it falls back to the chat deployment). Nothing recorded on camera
  calls a model: the scores on the dashboard are made while seeding.
- **Mask:** the **Judge model** list of the cohort editor (`coh-5`) lists deployment names. Leave it on
  **Default utility model** and do not open it, or mask the names.
- **Permission:** record as `admin`. The pages and the report need **Manage AI tests, QA cohorts and alert rules**
  (`ManageAIQuality`).

## Seed data

| What | Values |
| --- | --- |
| AI profile | Title **Contoso support assistant**, technical name `contoso-support`, type Chat, shown on the admin menu, with instructions for Contoso's order support and one post-session task (for `07-rerun`). |
| Paused cohort (seeded, for `coh-6`) | Name **Returns QA**, Score conversations **cleared**, AI profiles Contoso support assistant, Sample 10. |
| Seeding cohort | Name **All support conversations**, AI profiles Contoso support assistant, Sample **100**, Success criteria "Confirms the order number before giving its status", Passing score 70. Save it **before** the chats below are closed. |
| Scored conversations | About a dozen chats with the assistant, closed, spread over at least three days of the last week (so Scored by day has several bars), some of which go badly: a question the instructions cannot answer, a customer who leaves annoyed. Opening questions repeat ("Where is my order?", "Can I get a refund?") so Top questions has rows above one. Wait for the **AI QA Cohorts** background task (every ten minutes) to score them, and check the dashboard shows Scored, Average score, Issues found and Lowest scores with data. |
| Cohort made on camera (`03-cohort`) | Name **Support weekly QA**, Score conversations ticked, AI profiles **Contoso support assistant**, Sample **20** (the default), Success criteria "Confirms the order number before giving its status" and "Offers a next step before ending" (two lines), Passing score 70 (the default), Check answers against the knowledge base ticked. |
| Alert rule made on camera (`05-alerts`) | Name **Support QA failures**, Metric the QA failure rate (the option reads `QAFailureRate`, see Possible bugs), AI profile **Contoso support assistant**, Alert when the value **is above the threshold**, Threshold **20**, Window 60 minutes, Minimum samples 10, Check every 5 minutes (the three defaults), Email `qa@example.com`. |
| A second alert rule (seeded) | Name **Slow answers**, Metric the average response time, AI profile Every profile, Check this rule cleared, so the list shows a **Paused** badge beside the rule made on camera. |
| Workflow "Weekly QA" (seeded, opened in `06-workflow`) | AI Chat Session Closed, Split Traffic with Outcomes `Evaluate: 20` and `Skip: 80`, Evaluate connected to Evaluate AI Conversation (Criteria as the cohort, Passing score 70, Label **Weekly QA**), Failed connected to a Notify task. A second start in its own workflow **QA failed**: AI Conversation Evaluated with Only conversations that failed ticked, then Notify. Both disabled. |
| Workflow "Analyze again" (seeded, opened in `07-rerun`) | A For Each task over a list of sessions, then Rerun AI Conversation Analysis with the loop's item in Conversation. Disabled. |

## Clips

### 03-cohort

Views: `Views/AIQACohorts/Index.cshtml`, `Views/AIQACohorts/Create.cshtml`, and the three cards of the form placed by
`Drivers/AIQACohortDisplayDriver.cs`: **General** (`Views/AIQACohortFields.Edit.cshtml`: Name, Score conversations),
**Sampling** (`Views/AIQACohortSampling.Edit.cshtml`: AI profiles, Sample) and **Scoring**
(`Views/AIQACohortScoring.Edit.cshtml`: Success criteria, Passing score, Check answers against the knowledge base, Judge
model); `Views/Items/AIQACohort.DefaultTags.SummaryAdmin.cshtml`.

- **coh-1**: Artificial Intelligence, QA (`ai/qa/cohorts`; the page title is "QA Cohorts"). Click **Add Cohort**. Type
  the Name "Support weekly QA". Highlight the ticked **Score conversations** box and its hint.
- **coh-2**: In the **Sampling** card, open **AI profiles** and tick Contoso support assistant. Highlight **Sample** (20, with the % sign) and
  its hint.
- **coh-3**: In the **Scoring** card, type the two **Success criteria** lines; highlight the hint, then **Passing score** (70).
- **coh-4**: Tick **Check answers against the knowledge base**; highlight its hint.
- **coh-5**: Highlight **Judge model** (Default utility model, list closed). Click **Save**. End frame: the QA Cohorts
  list with "Support weekly QA" and its badges: **Scoring**, 20, 1 and **Knowledge check**.
- **coh-6**: On the QA Cohorts list highlight the badges of the new cohort one by one. Seed a second cohort, **Returns
  QA**, with Score conversations cleared, so a **Paused** badge is on screen too. Open the actions menu of a row and
  highlight **Delete**; click it to show the confirmation ("Its evaluations are kept.") and click **Cancel**.
  Views: `Views/Items/AIQACohort.DefaultTags.SummaryAdmin.cshtml`, `AIQACohort.ActionsMenu.SummaryAdmin.cshtml`.

### 04-dashboard

Views: the report `Reports/AIQualityReport.cs` (name `ai-qa-dashboard`, display name "AI QA Dashboard", category
"Artificial Intelligence Reports"), rendered by the Reports module; filter `Views/AIQACohortReportFilter.Edit.cshtml`;
buttons in `Views/AIQACohorts/Index.cshtml` and `Views/Items/AIQACohort.Buttons.SummaryAdmin.cshtml`.

Needs the scored conversations of the seed data. No model is called on camera.

- **dash-1**: On the QA Cohorts list highlight **Dashboard** on the "All support conversations" row, then click
  **QA Dashboard** above the list. The AI QA Dashboard report opens on the last 7 days, for every scored conversation.
- **dash-2**: Highlight the **Summary** metrics one by one (**Scored**, **Average score**, **Passed**, **Resolved**),
  then the **Scored by day** chart and the **By day** table under it (Day, Scored, Average, Passed). The narration
  reads no number.
- **dash-3**: Scroll to **Issues found** and **Sentiment at the end**; highlight each.
- **dash-4**: Scroll to **Top questions** (columns Question, Asked, Resolved), then **Lowest scores**; highlight the
  **Session** link of the first row (do not follow it).
- **dash-5**: Scroll to the top; open the **QA cohort** filter to show **Every scored conversation** and the cohort
  names, and close it. Then open the Report Builder's data set picker and highlight **Conversation evaluations** under
  the **AI Chat** data source, with the fields **Profile version**, **Score** and **Passed** visible. End frame: the
  data set's field list. Building a report is the `report-builder` video's subject: do not build one.

### 05-alerts

Views: `Views/AIAlertRules/Index.cshtml`, `Views/AIAlertRules/Create.cshtml`, and the three cards of the form placed by
`Drivers/AIAlertRuleDisplayDriver.cs`: **General** (`Views/AIAlertRuleFields.Edit.cshtml`: Name, Check this rule),
**Condition** (`Views/AIAlertRuleCondition.Edit.cshtml`: Metric, AI profile, Alert when the value, Threshold, Window,
Minimum samples, Check every) and **Notifications** (`Views/AIAlertRuleNotifications.Edit.cshtml`: Email);
`Views/Items/AIAlertRule.DefaultTags.SummaryAdmin.cshtml`, `Views/Items/AIAlertRule.Description.SummaryAdmin.cshtml`.

- **alert-1**: Artificial Intelligence, Alert Rules (`ai/alerts`). Click **Add Alert Rule**. Type the Name
  "Support QA failures" and highlight the ticked **Check this rule** box under it (General card). In the **Condition**
  card open **Metric** and choose the QA failure rate (`QAFailureRate` in the list as the code stands). Highlight the
  hint under it.
- **alert-2**: Choose Contoso support assistant in **AI profile** (the empty option reads **Every profile**). Open
  **Alert when the value** to show its four options, choose **is above the threshold**, type **20** in **Threshold**.
- **alert-3**: Highlight **Window** (60 minutes), **Minimum samples** (10) with its hint, and **Check every** (5 minutes).
- **alert-4**: In the **Notifications** card type `qa@example.com` in **Email** and highlight its hint. Click **Save**.
- **alert-5**: The Alert Rules list: highlight the **OK** badge of "Support QA failures" and the **Paused** badge of
  "Slow answers", then the line under the name. **Alerting** and the latest value badge appear only after a check
  measured enough samples; do not wait for them. Open the actions menu of a row, highlight **Delete**, and close
  the menu (`Views/Items/AIAlertRule.ActionsMenu.SummaryAdmin.cshtml`).

### 06-workflow

Views: `Views/Items/SplitTrafficTask.Fields.Edit.cshtml`, `Views/Items/EvaluateConversationTask.Fields.Edit.cshtml`,
`Views/Items/AIConversationEvaluatedEvent.Fields.Edit.cshtml`;
activities in `Workflows/Models/` (category "AI Conversations"; AI Chat Session Closed is under "AI Chat").

Shown in the workflow editor only; no workflow runs on camera.

- **wf-1**: Design, Workflows, open **Weekly QA**. Highlight the **AI Chat Session Closed** start event, then
  **Split Traffic** and its two outcomes **Evaluate** and **Skip**.
- **wf-2**: Open **Evaluate AI Conversation**: highlight **Criteria**, **Passing score** and **Label** (Weekly QA),
  then the **Conversation** field as a whole (label and hint; it holds a Liquid expression, do not zoom on it). Back on the canvas
  highlight the outcomes **Passed**, **Failed**, **Not evaluated** and the connection from Failed to Notify.
- **wf-3**: Open the workflow **QA failed**, open its **AI Conversation Evaluated** event, open the **Profile** list
  (**Any profile**, Contoso support assistant) and highlight the ticked **Only conversations that failed** box.
- **wf-4**: Back on the Design, Workflows list, showing the workflows **Weekly QA** and **QA failed**. A pointer
  step: Check AI Conversation Metric and the AI Alert Triggered and AI Alert Resolved events are walked through in
  `ai-quality-workflows-and-tools`.

### 07-rerun

Views: `Views/Items/RerunConversationAnalysisTask.Fields.Edit.cshtml`; activity
`Workflows/Models/RerunConversationAnalysisTask.cs` (outcomes Done, Nothing to analyze, Not found).

- **re-1**: Design, Workflows, open **Analyze again**. Click **Add Task**, highlight **Rerun AI Conversation Analysis**
  under AI Conversations (it is already on the canvas: close the picker without adding).
- **re-2**: Open the task and highlight **Conversation**. Back on the canvas highlight the three outcomes and the
  For Each task before it. End frame: the whole workflow.

## Verify on screen

- The menu entries are **QA** and **Alert Rules**; the page titles are **QA Cohorts** and **Alert Rules**. The
  narration uses the menu paths.
- The card titles of the two forms (General, Sampling, Scoring; General, Condition, Notifications), which the
  narration names in `coh-2`, `coh-3`, `alert-1` and `alert-4`.
- **Alert rule Metric options:** the editor fills the list from the enum, so the options should read
  `Conversations`, `ResolutionRate`, `QAFailureRate`, ... (see Possible bugs). The narration describes the metric
  ("the share of scored conversations that failed") and does not read the option. If the screen shows friendly
  names, nothing changes.
- That a cohort scores only conversations that close after it is saved (the docs say so; not confirmed in the code),
  and that the cohort task runs every ten minutes (`Services/AIQACohortBackgroundTask.cs`, schedule `*/10 * * * *`).
- The dashboard's date range control and its default (the report declares the last 7 days), and that the report sits
  under Reports, Artificial Intelligence Reports as **AI QA Dashboard**.
- The kinds listed under **Issues found** (they come from the judge; the narration gives two as examples), and that
  a **Session** value in Lowest scores is a link that opens the conversation.
- The Report Builder labels: data source **AI Chat**, data set **Conversation evaluations**
  (`CrestApps.OrchardCore.AI.Chat/Reports/AIConversationEvaluationsReportDataSet.cs`), fields **Profile version**,
  **Score**, **Passed**.
- That a rule saved with Check this rule ticked shows **OK** before its first check.
- **Design, Workflows**, **Add Task**, **Timer**, **Notify**, **Send Email** and **For Each** as the workflow editor
  of the recording site names them.

## Docs fixes

- `user-manual/ai/conversation-quality.md`, "Score a sample of real conversations": says "Open Artificial
  Intelligence > QA, click **QA cohorts**, then **Add cohort**". QA opens the QA Cohorts list directly; there is no
  QA cohorts button, and the button reads **Add Cohort**. The page's other button and menu names need the same check
  against the Title Case labels (**QA Dashboard**, **Alert Rules**, **Add Alert Rule**). The same section ends with "Artificial Intelligence > QA now opens the cohorts list", which
  contradicts the first sentence and is dated wording.
- Same page, "Alert rules": names the field **Check**; the label is **Check every**, and the box that turns a rule on
  is **Check this rule**. It says the list shows each rule as OK or Alerting; a rule with the box cleared shows
  **Paused**.
- Same page, "Alert rules": "The metrics are the ones the task below measures". The rule's Metric list shows the
  enum names, not the task's labels (see Possible bugs).
- Same page, "Score conversations for quality": mentions only the **Failed** outcome of Evaluate AI Conversation;
  the task has **Passed**, **Failed** and **Not evaluated**.
- Same page, the table at the top: the Permission row does not name **Manage AI tests, QA cohorts and alert rules**,
  which QA, Alert Rules and the AI QA Dashboard report need; the Feature row does not name **AI Quality**.
- Same page, "The QA dashboard": lists what the report shows but not the QA cohort filter's
  **Every scored conversation** option by name; fine, but "now" in the last sentence should go.

## Possible bugs

- `Views/AIAlertRuleCondition.Edit.cshtml`: the Metric list uses `Html.GetEnumSelectList<AIConversationMetric>()` and the
  enum has no display names, so the options read `QAFailureRate`, `AverageResponseLatencyMs`, and so on. The
  workflow task's driver (`Workflows/Drivers/CheckConversationMetricTaskDisplayDriver.cs`) has the friendly labels
  ("QA failures (%)", "Average response time (ms)").
- `Views/Items/AIAlertRule.DefaultTags.SummaryAdmin.cshtml` and `AIAlertRule.Description.SummaryAdmin.cshtml`: the
  list prints `Metric` and `Condition` as enum names, so a row reads "QAFailureRate Above 20 over the last 60 minutes".
- The two editors word the same choices differently: the rule says "is above the threshold" (lower case) and
  "rose by more than the threshold, in percent, from the window before"; the task says "Is above the threshold" and
  "Rises by more than the threshold, in % of the window before". The rule says **Minimum samples**, the task
  **Fewest samples**; the rule's empty profile is **Every profile**, the task's **All profiles**.
- `Views/Items/CheckConversationMetricTask.Fields.Edit.cshtml`: the hint says QA metrics "need Evaluate AI
  Conversation workflows"; QA cohorts and tests feed them too.

## Docs embeds

- `user-manual/ai/conversation-quality.md`: the whole video under the introduction, after the
  `ai-conversation-testing` video (which covers the first half of the page). Chapter embeds: "Score a sample of real
  conversations" gets `cohort`; "The QA dashboard" (and "Reports") gets `dashboard`; "Alert rules" gets `alerts`;
  "Score conversations for quality" gets `workflow`; "Alerts in a workflow" gets the `metric` chapter of
  `ai-quality-workflows-and-tools`; "Analyze a conversation again" gets `rerun`.
- `ai/conversation-quality.md` (technical): the whole video under the introduction.

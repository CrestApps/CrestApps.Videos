# AI Quality in Workflows, Assistant Tools and Reports

**Feature:** `CrestApps.OrchardCore.AI.Quality` (AI Quality), with the AI Conversations workflow activities of `CrestApps.OrchardCore.AI`, the quality tools of `CrestApps.OrchardCore.AI.Agent` and the Report Builder data set of `CrestApps.OrchardCore.AI.Chat.Analytics`

What AI Quality offers outside its own pages, and how to use each screen: the Simulate AI Conversation task that runs a
test on a schedule, the Check AI Conversation Metric task, the AI Alert Triggered and AI Alert Resolved workflow
events, the AI Quality and AI Conversations tools on a profile's Capabilities tab, the Conversation evaluations data
set in the Report Builder, and the permission that tests, QA cohorts and alert rules share. Test cases, runs and
profile versions are in `ai-conversation-testing`; QA cohorts, the dashboard and alert rules are in
`ai-conversation-scoring`. The video shows the admin and the workflow editor only: no code or configuration files.
The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only ("Contoso", the customers Jamie Chen, Priya Patel and Marcus Hill). It records on the site of
`ai-conversation-scoring` (scored conversations, alert rules, the Contoso support assistant), with three additions:
the **Orchard Core AI Agent** feature, a supervisor profile, and two workflows. Two steps, `tool-4` and `tool-5`,
call a model with tool calling; everything else only shows editors. The shot list is in `shots.md`.

1. Start from the seeded site of `ai-conversation-scoring` (Blank recipe, site **Contoso**, Blue admin scheme, the
   site's AI connection with default chat and utility deployments, about a dozen scored conversations).
2. Also enable **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`), and check that **Report Builder**,
   **AI Chat Session Analytics**, **Workflows** and the Timer workflow activities are on.
3. Seed the data listed in `shots.md`: the **Contoso quality assistant** profile, the test cases of
   `ai-conversation-testing`, the workflows **Release tests**, **QA failure alert** and **Alert follow-up**, and the
   role **AI quality lead**.
4. Record the clips in order: `03-simulate`, `04-metric`, `05-alert-events`, `06-tools`, `07-reports`,
   `08-permission`. `06-tools` saves the tools the chat of `tool-4` uses. The model's wording differs from take to
   take: the narration quotes no answer and names no score.

### What the December 2026 recording did

- The site is the one the four videos of the AI quality batch share (`newsite quality Blank`) with the Azure OpenAI
  connection of the recording machine (`gpt-4.1-mini` for chat and utility). It already held the scored conversations,
  cohorts and alert rules of `ai-conversation-scoring`; seven evaluations were moved to profile version 3 so the
  **Profile version** grouping of chapter `07` has more than one value.
- Seeded off camera by recipe: the **Contoso quality assistant** profile; the workflows **Release tests** (a timer start
  and an unconnected Notify, disabled), **QA failure alert** (a timer, the Check Conversation Metric task, and two
  Notify tasks on its Alert started and Alert resolved outcomes), **Alert follow-up** (empty) and **Alert cleared** (an
  AI Alert Resolved event and a Notify); the alert rules **Support QA failures** and **Slow answers**; and the role
  **AI quality lead**. The Notifications, Workflows, Roles and Report Builder features are on. The workflows are
  shown in the editor and never run.
- The assistant's tool answers on screen are real, from `gpt-4.1-mini`. The first takes showed the model passing a
  label or profile id to **Summarize AI Quality** and getting "no evaluations", so the profile's system message tells it
  to leave the optional arguments empty (dates empty for this week, no assistant name in a label); with that the
  answers read correctly. **Run AI Tests** queues a real run without asking for approval.
- Report chapter `07` sets the report's Profile version aggregate to **None** and the score aggregate to **Average**
  before the chart is read; the default grouped a sum of the version numbers.
- Possible bugs, not fixed here (all in `shots.md`): the alert rule editor's **Metric** list and the alert email show
  enum names (`QAFailureRate`, ...); the Check AI Conversation Metric hint is narrower than what the code counts; the AI
  Alert events have no rule or profile filter; and the AI Quality tools are uneven (Run AI Tests checks no permission,
  List AI Test Runs requires **Manage AI tests, QA cohorts and alert rules**).

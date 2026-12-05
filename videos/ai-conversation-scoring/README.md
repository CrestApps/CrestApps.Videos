# AI Conversation Scoring

**Feature:** `CrestApps.OrchardCore.AI.Quality` (AI Quality), with `CrestApps.OrchardCore.Reports` for the AI QA Dashboard and the AI Conversations workflow tasks

Why real AI conversations need scoring, how QA cohorts, the AI QA Dashboard, alert rules and the workflow tasks fit
together, and how to add a QA cohort, read the dashboard, add an alert rule, score from a workflow with
Evaluate AI Conversation, and analyze a finished conversation again. The video shows
the admin and the workflow editor only: no code or configuration files. Profile versions, test cases and live
comparisons are in `ai-conversation-testing`. The title, description, tags and chapters YouTube shows are in
`video.json`.

## Recording it again

Record on a **fresh site** with fake data only (the company "Contoso", made-up customer questions, `qa@example.com`).
The dashboard needs scored conversations, and a score needs a real model, as in `videos/ai-chat`: the connection comes
from the recording site's own `App_Data/appsettings.json` (never committed), and a mask script hides the deployment
names if a page shows them (the cohort editor's Judge model list does).

1. Run the shared build on a fresh site set up with the **Blank** recipe (site name **Contoso**, SQLite, user
   `admin`, Blue admin scheme), behind the dead proxy with only the model provider's host reachable. The site of
   `ai-conversation-testing` is the right one to continue on.
2. The site's AI connection provides a chat deployment; choose the default chat and utility deployments under
   Settings, Artificial Intelligence.
3. Enable **AI Chat** (`CrestApps.OrchardCore.AI.Chat`), **AI Quality** (`CrestApps.OrchardCore.AI.Quality`),
   **AI Chat Session Analytics** (`CrestApps.OrchardCore.AI.Chat.Analytics`), **Reports** (`CrestApps.OrchardCore.Reports`),
   **Report Builder** (`CrestApps.OrchardCore.Reports.Builder`), **Workflows** (`OrchardCore.Workflows`) and the Timer
   workflow activities.
4. Seed the data listed in `shots.md` ("Seed data"): the **Contoso support assistant** profile, a seeding cohort at
   100 percent, a dozen closed conversations spread over several days and scored by the cohort task (it runs every ten
   minutes), one alert rule, and the two workflows.
5. Copy the site's `App_Data` aside, narrate, and record the clips in order: `03-cohort`, `04-dashboard`, `05-alerts`,
   `06-workflow`, `07-rerun`. `03-cohort` adds the **Support weekly QA** cohort on camera; the dashboard of
   `04-dashboard` is opened on every scored conversation, so it does not wait for that cohort. The scores differ from
   take to take: the narration names none.

### What the December 2026 recording did

- The site is the one the four videos of the AI quality batch share (`newsite quality Blank`), with the Azure OpenAI
  connection of the recording machine; the default chat and utility deployments are both `gpt-4.1-mini`. The Judge
  model list of the cohort editor stays closed and reads **Default utility model**, so no deployment name is shown.
- Seeded off camera: about fifteen closed conversations of the **Contoso support assistant** and the cohorts
  **Returns QA** and **All support conversations**, which scored them for real (a cohort scores only conversations
  that closed after its cursor, so the cursor was reset once and the scores were then spread over the last five days
  by editing their evaluation dates); the alert rule **Slow answers** (paused); and the workflows **Weekly QA**
  (Chat Session Closed, Split Traffic, Evaluate AI Conversation, Notify), **QA failed** (AI Conversation Evaluated,
  Notify) and **Analyze again** (Signal, For Each, Rerun AI Conversation Analysis), seeded by recipe with the Notifications
  and Workflows HTTP features on. The workflows are shown in the editor and never run.
- On the editor's task list, **Events** and **Tasks** are tabs and the AI Conversations group opens with its button;
  `05-alerts` ends on the saved rule listed as **OK**.
- In the Alert rules editor the **Metric** list shows the enum names (`QAFailureRate`, `AverageResponseLatencyMs`), as
  the list of rules does. The narration does not read them; it is listed in `shots.md` as a possible bug.
- Bugs found while recording `ai-conversation-testing` that also affect the QA lists: searching cohorts returns an error
  page (fix: CrestApps/CrestApps.OrchardCore#1453), and test runs are saved twice (fix: CrestApps/CrestApps.OrchardCore#1454). The recorder avoids both.

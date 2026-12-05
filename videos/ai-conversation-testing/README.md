# AI Conversation Testing

**Feature:** `CrestApps.OrchardCore.AI.Quality` (AI Quality), with the profile versions of `CrestApps.OrchardCore.AI` and the AI Conversations workflow tasks

Why a change to an AI profile needs testing, how profile versions, the Tests catalog and the workflow tasks fit
together, and how to compare and restore a version, add a test case with a simulated customer, run tests and read a
run, make a test from a real conversation, and send part of
the live conversations to one version with Split Traffic and Use AI Profile. The video shows the admin and the
workflow editor only: no code or configuration files. Scoring real conversations, the QA dashboard and alert rules
are in `ai-conversation-scoring`; running tests from a workflow is in `ai-quality-workflows-and-tools`. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Record on a **fresh site** with fake data only (the company "Contoso", the customers Jamie Chen, Priya Patel and
Marcus Hill). The test runs and the conversation in Chat History need a real model, as in `videos/ai-chat`: the
connection comes from the recording site's own `App_Data/appsettings.json` (never committed), and a mask script hides
the deployment names if a page shows them (the test case editor's Customer model and Judge model lists do).

1. Run the shared build on a fresh site set up with the **Blank** recipe (site name **Contoso**, SQLite, user
   `admin`, Blue admin scheme), behind the dead proxy with only the model provider's host reachable.
2. The site's AI connection provides a chat deployment; choose the default chat and utility deployments under
   Settings, Artificial Intelligence.
3. Enable **AI Chat** (`CrestApps.OrchardCore.AI.Chat`), **AI Quality** (`CrestApps.OrchardCore.AI.Quality`),
   **AI Chat Session Analytics** (`CrestApps.OrchardCore.AI.Chat.Analytics`), **Workflows** (`OrchardCore.Workflows`)
   and the Timer workflow activities.
4. Seed the data listed in `shots.md` ("Seed data"): the **Contoso support assistant** profile saved four times, three
   test cases with finished runs, one closed conversation in the profile's Chat History, and the **Compare versions** workflow.
5. Copy the site's `App_Data` aside, narrate, and record the clips in order: `03-versions`, `04-test-case`, `05-run`,
   `06-from-conversation`, `07-split`. `04-test-case` creates the test `05-run` runs; `05-run` waits off
   camera for the queued run to finish (up to a minute plus the conversation) before the reload. The model's wording
   and scores differ from take to take: the narration names no score and quotes no answer.

### What the December 2026 recording did

- The site is the one the four videos of the AI quality batch share (`newsite quality Blank`), with the Azure OpenAI
  connection of the recording machine; the default chat and utility deployments are both `gpt-4.1-mini`. The Customer
  model and Judge model lists of the test case editor stay closed and read **Default utility model**, so no
  deployment name is shown.
- Seeded off camera by recipe: the profile **Contoso support assistant** saved four times (the welcome message changes
  in version 4, the instructions in version 3), the test cases **Reschedule a delivery** and **Where is my order**
  (each run for real, so the list shows a result), **Change the delivery address** (never run, for the **Not run yet**
  badge), about a dozen chats, and the workflow **Compare versions** (Split Traffic with Version 3 on the Candidate
  branch, disabled again after one chat made the **Contoso support assistant (version 3)** copy). The chat the test
  case of `06-from-conversation` is made from is the oldest ("charged twice for order 1042"); its creation time is
  moved to the newest so the first page of Chat History lists it.
- In the workflow designer the `07-split` clip collapses the activity list and
  the side panel, fits the canvas and opens each task with the pencil of its card. It saves itself (**Saved**).
- The test runs are real model calls and finish in under a minute; `05-run` reloads off camera until the run shows
  **Passed**, **Failed** or **Error**.
- Searching the Tests list by name returns an error page on this build (the catalog queries a table named after the
  `INameAwareIndex` interface), so the `run-5` narration does not mention Search; the same happens in QA cohorts.
- Each finished run is saved twice by this build, leaving a copy at **Running**; the recorder removes such copies
  off camera when `FIXRUNS_CMD` names a command for it. Fixes for both bugs are open as pull requests of CrestApps.OrchardCore (the search error: CrestApps/CrestApps.OrchardCore#1453, the duplicate runs: CrestApps/CrestApps.OrchardCore#1454).
- Possible bugs left as they are are listed in `shots.md`.

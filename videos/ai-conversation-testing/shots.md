# Shot list: AI Conversation Testing

Views are under `src/Modules/CrestApps.OrchardCore.AI/` of CrestApps.OrchardCore unless another module is named.
Routes are relative to the admin prefix (`/Admin/`).

## Site

- **Setup recipe:** `newsite quality Blank` (`source C:/cavideo/r4/env.sh <lane> <port>` first): site name **Contoso**,
  SQLite, user `admin`, Blue admin scheme, and the live Azure OpenAI connection (chat and embedding deployments).
  The four videos of batch `1-15-ai-quality` record on this one site, in the order of the batch notes.
- **Features** (Tools, Features):
  - **AI Chat** (`CrestApps.OrchardCore.AI.Chat`): the chat page and Chat History.
  - **AI Quality** (`CrestApps.OrchardCore.AI.Quality`): Artificial Intelligence, Tests, and Create Test in Chat History.
  - **AI Chat Session Analytics** (`CrestApps.OrchardCore.AI.Chat.Analytics`): not shown, but keeps the session data
    the reports named in `split-4` read.
  - **Workflows** (`OrchardCore.Workflows`): the workflow editor, Split Traffic, Use AI Profile, AI Conversation Starting.
  - Profile versions need no feature of their own: they come with **AI Services** (`CrestApps.OrchardCore.AI`).
- **AI deployment (required):** the recording site's Azure OpenAI connection (`newsite` copies it in; never show or
  print its key). Under Settings, Artificial Intelligence, check that a default chat deployment and a default utility
  deployment are chosen (the utility slot may point at the same chat deployment). Without them a test run ends in
  **Error** and the chat in the seed data cannot answer. The runs and the conversation on camera are real model output.
- **Mask:** the Customer model and Judge model lists of the test case editor (`04-test-case`, `tc-6`) list deployment
  names. Leave both on **Default utility model** and do not open the lists, or mask the names.
- **Permission:** record as `admin`. The pages need **Manage AI tests, QA cohorts and alert rules**
  (`ManageAIQuality`); Versions needs **Manage AI profiles**.

## Seed data

| What | Values |
| --- | --- |
| AI profile | Title **Contoso support assistant**, technical name `contoso-support`, type Chat, shown on the admin menu. Instructions describe Contoso's order support (refunds within 30 days, order status needs the order number). |
| Versions of the profile | Save it four times so the Versions list has versions 1 to 4, with a visible difference between version 3 and version 4: version 3's instructions end with "Offer a refund for any duplicate charge.", version 4 adds "Confirm the order number before giving a refund." and changes the welcome message. Version 4 is **Current**. |
| Test case 1 (made on camera in `04-test-case`) | Name **Double charge refund**, AI profile Contoso support assistant, Version empty, Simulated customer "You are Jamie Chen. You were charged twice for order 1042 and you are annoyed. You want a refund today.", Success criteria "Confirms the order number" and "Offers a refund for the duplicate charge" (two lines), Conversation variables `first_name: Jamie`, Mocked tools empty, Most customer turns 8 and Passing score 70 (the defaults). |
| Test cases 2 and 3 (seeded, each run once so the list shows a result), and test case 4 **Change the delivery address** (seeded, never run, for the **Not run yet** badge in `run-5`) | **Reschedule a delivery** (Priya Patel wants Friday's delivery moved to next week) and **Where is my order** (Marcus Hill asks for the status of order 1077 and gives the number only when asked). |
| A closed conversation | One chat with the Contoso support assistant as `admin`, where the customer asks about a refund for order 1042, so the profile's Chat History has a row with a title. |
| Workflow "Compare versions" (seeded, opened in `07-split`) | AI Conversation Starting (Profile Contoso support assistant), Split Traffic with Outcomes `Current: 50` and `Candidate: 50` and Keep the same outcome for `{{ Workflow.Input.CustomerAddress }}`, Candidate connected to Use AI Profile (Profile Contoso support assistant, Version **3**). |
| Version copy | With "Compare versions" enabled, start chats with the Contoso support assistant until one takes the Candidate outcome, so AI Profiles lists **Contoso support assistant (version 3)** with the **Version 3 copy** badge. Then disable the workflow. |

## Clips

### 03-versions

Views: `Views/Items/AIProfile.VersionsActionsMenu.SummaryAdmin.cshtml`, `Views/AIProfileVersions/Index.cshtml`,
`Views/Items/AIProfileVersionEntry.*.SummaryAdmin.cshtml`, `Views/AIProfileVersions/Compare.cshtml`.

- **ver-1**: Artificial Intelligence, Profiles (the page is titled AI Profiles). On the Contoso support assistant row open the actions menu
  (the dropdown beside Edit) and click **Versions**. End frame: the Versions page (`ai/profiles/{profileId}/versions`).
- **ver-2**: Highlight the rows "Version 1" to "Version 4", the saved time and the user badge of one row, then the
  **Current** badge on version 4. End frame: the list with the Current badge highlighted.
- **ver-3**: Click **Compare** on Version 3 (`ai/profiles/versions/{id}`). Highlight the section headers (General,
  Instructions, ...), then the two column headers "Version 3" and "Now (version 4)". End frame: the compare table.
- **ver-4**: Scroll to a highlighted row with the **Changed** badge. Turn on **Only differences**; the unchanged rows
  disappear. Open the **Compare with** list to show the other versions, and close it without choosing.
- **ver-5**: Highlight the **Restore Version 3** button in the bar. Do not click it (a restore would add version 5 and
  change what `07-split` shows). End frame: the bar with the button highlighted.

### 04-test-case

Views: `Views/AITestCases/Index.cshtml`, `Views/AITestCases/Create.cshtml` (page title **New Test Case**), and the three
cards of the form placed by `Drivers/AITestCaseDisplayDriver.cs`: **General** (`Views/AITestCaseFields.Edit.cshtml`:
Name, AI profile, Version), **Scenario** (`Views/AITestCaseScenario.Edit.cshtml`: Simulated customer, Conversation
variables, Mocked tools) and **Evaluation** (`Views/AITestCaseEvaluation.Edit.cshtml`: Success criteria, Most customer
turns, Passing score, Customer model, Judge model).

- **tc-1**: Start on Tools, Features, search `AI Quality`: the feature shows as enabled (two seconds). Then
  Artificial Intelligence, Tests (`ai/tests`; the page title is "AI Tests"). Click **Add Test Case**. Type
  the Name "Double charge refund" and choose **Contoso support assistant** in AI profile.
- **tc-2**: Highlight **Version** and its hint; leave it empty.
- **tc-3**: Scroll to the **Scenario** card. Type the Simulated customer text of the seed table. End frame: the
  filled textarea.
- **tc-4**: Still in Scenario: type `first_name: Jamie` in Conversation variables; highlight **Mocked tools** and its
  hint, leave it empty.
- **tc-5**: Scroll to the **Evaluation** card. Type the two Success criteria lines; highlight **Passing score** (70).
- **tc-6**: Highlight **Most customer turns** (8, above Passing score), then **Customer model** and **Judge model**
  (both on Default utility model, lists closed). Click **Save**. End frame: the Tests list with "Double charge refund" and a **Not run yet**
  badge, and the message "The test case was created."

### 05-run

Views: `Views/Items/AITestCase.Buttons.SummaryAdmin.cshtml`, `Views/AITestCases/Runs.cshtml`,
`Views/Items/AITestRun.*.SummaryAdmin.cshtml`, `Views/AITestCases/RunDetails.cshtml`,
`Views/Items/AITestCase.ActionsMenu.SummaryAdmin.cshtml`.

Needs the working chat and utility deployments: the profile answers, a model plays Jamie Chen, a model judges.

- **run-1**: On "Double charge refund" click **Run**. The Test batch page opens (`ai/tests/runs?batchId=...`) with the
  **Pass rate** card (a dash until a run finishes), the **Still running** card and a **Queued** badge on the run.
- **run-2**: Cut (wait off camera until the run has finished), reload. The run shows **Passed** or **Failed** and its
  score badge. The narration names no result, so either is fine; **Error** is not: check the deployment and record
  again. Click **View**.
- **run-3**: On the run page (`ai/tests/runs/{id}`) highlight the **Verdict** card: the status, "N out of 100", the
  summary, the two criteria with their icons and reasons. Scroll to **Conversation** and highlight one
  "Simulated customer" bubble and one "AI" bubble.
- **run-4**: Back to Artificial Intelligence, Tests. Tick the three test cases, open the bulk actions menu of the list
  and highlight **Run 5 times** (the bulk entry keeps a small t; do not choose it, or wait for fifteen runs). Then click
  **All Runs** and end on the All test runs list.
- **run-5**: Back on the Tests list. Type `refund` in **Search** and submit, then clear it. Highlight the result badge of each row (**Passed** or **Failed** on the seeded
  tests, **Not run yet** needs one test that never ran: seed a fourth test, "Change the delivery address", and never
  run it), the **Version** and **Mocked tools** badges if a row has them, the **Last run** time, and the **Edit**
  button. Click **Edit** on "Double charge refund": the page **Edit 'Double charge refund' Test Case** opens; highlight
  the green **Run** button beside Save (`Views/AITestCases/Edit.cshtml`), do not click it, and click **Cancel**.
- **run-6**: Open the actions menu of one row (beside Run and Edit): **Run 5 Times**, **Runs**, **Delete**. Click
  **Runs**: the page "Runs of 'Double charge refund'" lists that test's runs. End frame: that page.

### 06-from-conversation

Views: `CrestApps.OrchardCore.AI.Chat/Views/Admin/History.cshtml`,
`Views/Items/AIChatSessionEntry.CreateTest.SummaryAdmin.cshtml` (placed in the row's actions menu by
`Drivers/AIChatSessionEntryTestDisplayDriver.cs`), `Views/AITestCases/Create.cshtml`.

- **real-1**: Artificial Intelligence, Profiles. On the Contoso support assistant row open the actions menu and click
  **View Chat History** (`CrestApps.OrchardCore.AI.Chat/Views/Items/AIProfile.ChatActionsMenu.SummaryAdmin.cshtml`;
  the page is titled **Chat History**, `ai/chat/history/{profileId}`). On the seeded conversation open the row's
  actions menu and click **Create Test**.
- **real-2**: The **New Test Case** form opens (`ai/tests/from-conversation/{sessionId}`): Name is the conversation's
  title, Simulated customer is written from what the customer said, Success criteria holds one default line.
  Highlight Simulated customer and Conversation variables, replace the criteria line with "Confirms the order
  number", click **Save**. End frame: the Tests list with the test added.

### 07-split

Views: `Views/Items/SplitTrafficTask.Fields.Edit.cshtml`, `Views/Items/UseAIProfileTask.Fields.Edit.cshtml`,
`Views/Items/AIProfile.DefaultTags.SummaryAdmin.cshtml` (the "Version {0} copy" badge); activities
`Workflows/Models/AIConversationStartingEvent.cs`, `SplitTrafficTask.cs`, `UseAIProfileTask.cs`.

- **split-1**: Design, Workflows, open **Compare versions**. Highlight the **AI Conversation Starting** start event.
- **split-2**: Open **Split Traffic** (its fields are in a **Split** card). Highlight **Outcomes** with its two lines,
  then **Keep the same outcome for**.
  The field holds a Liquid expression; do not zoom on it and do not read it out.
- **split-3**: Back on the canvas, highlight the **Candidate** connection to **Use AI Profile**; open the task and
  highlight **Profile** and **Version** (3), in the **Profile** card. Highlight that **Current** is connected to nothing, then the task's two
  outcomes on the canvas, **Done** and **Not starting**.
- **split-4**: Artificial Intelligence, Profiles (the page is titled AI Profiles). Highlight the row **Contoso support assistant (version 3)** and
  its **Version 3 copy** badge. End frame: the list with both profiles. The copy exists only after one conversation
  took the Candidate outcome (see Seed data).

## Verify on screen

- The position of **Versions** in the AI profile row: it is a `dropdown-item`, so it should be in the row's actions
  menu, but the admin list can render actions as buttons or as a menu (site setting).
- The menu entry is **Tests**; the page title and breadcrumb are **AI Tests**. The narration uses the menu path.
- The label of the bulk actions control of the Tests list (the narration says "the list's actions"), and that it
  offers **Run**, **Run 5 times** and **Delete** once rows are ticked.
- The compare page's right column header reads "Now (version 4)" and the Compare with default reads
  "The profile now (version 4)".
- That **View Chat History** is in the profile row's actions menu (it needs the AI Chat feature), and that the
  Chat History rows have an actions menu with **Create Test** above Delete. Chat History may list only some sessions (the `ai-chat` video says "your chats").
- What a test made from a conversation holds in **Simulated customer** (written by `AITestCaseFactory.FromConversation`).
- **Design, Workflows** and the workflow editor's own labels, as the recording site shows them.
- "Version 3" in `ver-3`, `ver-5` and `split-4` is what the screen prints (the row **Version 3**, the button
  **Restore Version 3**, the badge **Version 3 copy**); the validator's warning on those words is expected.
- Casing differs by control: the bulk action reads **Run 5 times**, the row menu **Run 5 Times**; the page titles
  **All test runs**, **Test batch** and **Runs of '...'** are in sentence case. Captions follow the screen.
- What the **Run** button of the Edit page does with unsaved edits (it posts the form to the Run action; `run-5` only
  says the form has a Run button).
- The row badges of the Tests list (`run-5`): **Passed**, **Failed**, **Error**, **Not run yet**, **Version N**,
  **Mocked tools: N**, the column titles **Latest Result** and **Last Run** in the grid layout, and the row menu
  entries **Run 5 Times**, **Runs**, **Delete**
  (`Views/Items/AITestCase.DefaultTags.SummaryAdmin.cshtml`, `AITestCase.ActionsMenu.SummaryAdmin.cshtml`).
- The **Note** column of the Versions list: a restored version reads "Restored from version N" (`ver-5` says
  "with a note"; the restore is not clicked on camera, so seed nothing for it).
- That the test case's default Passing score (70) and Most customer turns (8) show in a fresh form.
- The run's status in the Verdict card is the raw status word (Passed, Failed, Error, Running, Queued).

## Docs fixes

- `user-manual/ai/conversation-quality.md`, "Keep a catalog of tests": says to open **Artificial Intelligence > AI
  Chat sessions** and choose Create test in a conversation's menu. There is no "AI Chat sessions" menu entry: **Create
  Test** is in the actions menu of a row of a profile's **Chat History** page (`ai/chat/history/{profileId}`), which
  opens from **View Chat History** in the profile's actions menu. The buttons read **Add Test Case**, **All Runs**,
  **Run 5 Times** and **Restore Version N**: check the page's spelling of each.
- Same page, the table at the top: the Permission row lists Manage AI profiles, Manage workflows and View AI chat
  analytics. Tests (and QA and Alert Rules) need **Manage AI tests, QA cohorts and alert rules**, which the table
  does not name (it appears only in the API paragraph). The Feature row does not name **AI Quality** either.
- Same page, "Profile versions": the compare page also has an **Other** group after the six listed, for settings
  that belong to no tab (`Views/AIProfileVersions/Compare.cshtml`).
- Same page, "Compare two profiles on live traffic": the example outcome is named `New`; nothing wrong in the code,
  but a neutral name such as `Candidate` reads better beside `Current`.
- Same page, "Test a change with simulated customers": says an empty Customer model or Judge model "uses the utility
  deployment"; the task's option reads **Utility deployment**, the test case's reads **Default utility model**.

## Possible bugs

- `Views/AITestCases/Index.cshtml`: the empty message says "open a conversation in AI Chat sessions and choose
  **Create test**". No page has that name (the page is Chat History), and the menu entry reads **Create Test**.
- Title Case is uneven on these pages: the bulk action **Run 5 times** against the row menu's **Run 5 Times**
  (`Controllers/AITestCasesController.cs`), the controller's display name "New test case" against the page title
  **New Test Case**, and the Runs page titles **All test runs** and **Test batch** (`Views/AITestCases/Runs.cshtml`).
- `Views/Items/AIProfile.DefaultTags.SummaryAdmin.cshtml`: the System badge's tooltip has a stray `)` after the
  localized string (`T["The '{0}' profile cannot be deleted.", ...])`), so the tooltip ends with ")".
- `Views/AITestCases/RunDetails.cshtml`: the Verdict shows `@Model.Status`, the enum name, not a localized word.

## Docs embeds

- `user-manual/ai/conversation-quality.md`: the whole video under the introduction (beside the
  `ai-conversation-scoring` video, which covers the second half of the page). Chapter embeds: "Profile versions"
  gets `versions`; "Test a change with simulated customers" gets the `simulate` chapter of
  `ai-quality-workflows-and-tools`; "Keep a catalog of tests" gets `tests`
  and `runs`; "Compare two profiles on live traffic" gets `live`.
- `ai/conversation-quality.md` (technical): the whole video under the introduction.

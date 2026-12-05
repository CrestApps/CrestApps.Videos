# Shot list: Workforce Reports and Automation

Written against CrestApps.OrchardCore `origin/main` (`de69f2ee7`). Paths are from the repository root; `WF` stands for
`src/Modules/CrestApps.OrchardCore.Workforce`.

## Site

- **Setup recipe:** Blank. Site name **Contoso**, SQLite, user `admin`.
- **Features to enable before recording** (Tools, Features):

  | Name shown | Id | Needed for |
  | --- | --- | --- |
  | Workforce | `CrestApps.OrchardCore.Workforce` | the Get Started page (it turns on Calendars, Skills, Staff and Teams) |
  | Recipes | `OrchardCore.Recipes` | Tools, Recipes; the Get Started page shows its sample sentence only when this exact feature is on (`WorkforceSetupController`: `HasRecipes`) |
  | Report Builder | `CrestApps.OrchardCore.Reports.Builder` | `04-reports`; it turns on Reports and `OrchardCore.DataPipelines.Core`, which the Workforce data source needs (`WF/ReportsStartup.cs`) |
  | Workflows | `OrchardCore.Workflows` | `05-workflows` (`WF/WorkflowsStartup.cs`) |
  | Email | `OrchardCore.Email` | the email task of `05-workflows`; nothing is sent (dead proxy, and the workflow is not triggered) |
  | Deployment | `OrchardCore.Deployment` | `07-deployment` |
  | Orchard Core AI Agent | `CrestApps.OrchardCore.AI.Agent` | `06-ai`: the Workforce tools register only with it (`[RequireFeatures(AIFeatureIds.Agent)]` in `WF/AIToolsStartup.cs`); it brings AI Services; add the AI chat feature the profile editor needs. The site's Azure OpenAI connection is already there (`newsite`) |

- **Turned on by the sample recipe, on camera in `03-start`:** Workforce Shift Planning
  (`CrestApps.OrchardCore.Workforce.ShiftPlanning`), Workforce Time Off (`.TimeOff`), Workforce Labor Rules
  (`.LaborRules`), Workforce Time Clock (`.TimeClock`, which turns on Time Tracker and the Payroll feature **Pay Setup**
  `CrestApps.OrchardCore.Payroll.PaySetup`, which holds pay schedules and pay codes) and Workforce My Work Portal
  (`.Portal`). Leave them off before `03-start`, so the checklist shows **Feature off** badges first.
- **Sample recipe:** `WF/Recipes/workforce-sample.recipe.json`, listed as **Workforce sample** under Tools, Recipes.
  It adds North Region, Riverside Clinic, the teams Front Desk and Nursing, the staff members Avery Brooks, Jordan
  Lee, Sam Rivera, Casey Morgan, Riley Chen and Taylor Kim, the shift templates Early and Late, Vacation and Sick
  time, the rule set and the time clock policy "Clinic hourly staff", and pay periods "Every two weeks".
- The chat itself is shown as the slide clip `06-ask`: the Workforce agents have their own videos, which record real
  answers (`workforce-my-work-agent`, `workforce-scheduling-agent`, `workforce-requests-agent`, and the Time Tracker
  tools in `time-tracker-ai-tools`). Never show a key field of an AI connection.

## Seed data

Before `03-start`: nothing. No team and no staff member, so the first steps of the checklist read "Teams: 0" and
"Workers: 0 · Linked to a user: 0".

After `03-start` (the sample is in), add:

| Record | Values |
| --- | --- |
| User | `marcus.hill`, Marcus Hill, marcus.hill@example.com |
| Team (Content, Teams) | **Customer Support**, with Marcus Hill as its manager |
| Staff members (Staff, All Staff) | Marcus Hill (linked to `marcus.hill`), Jamie Chen and Priya Patel, all in Customer Support; with the sample's six that makes rows for three main teams in `04-reports` |
| AI profile (Artificial Intelligence, Profiles) | **Workforce assistant**, any chat kind; it needs no working connection, only to open in the editor |

`04-reports` uses the **Workers** data set, which has rows as soon as staff members exist (`WorkersReportDataSet`
reads the staff members of the teams the reader manages; `admin` sees all). No punches, timesheets or published
schedules are needed. To show more data sets with rows, publish a schedule and clock a day for Jamie Chen (shifts
09:00 to 17:00) and Priya Patel (12:00 to 20:00), as the `workforce-time-clock` package seeds them; not required.

## Clips

### 03-start: Get started and the sample

Source views: `WF/Views/WorkforceSetup/Index.cshtml` (controller `WF/Controllers/WorkforceSetupController.cs`, route
`/Admin/workforce/get-started`). The recipes page is OrchardCore's (`/Admin/Recipes`). Signed in as `admin`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| start-1 | `/Admin/workforce/get-started` (title "Get Started With Workforce"); no menu item or button leads here, navigate by URL off camera | Move down the numbered list: Build the team tree, Add workers, Plan shifts, Set up time off, Choose labor rules, Turn on the time clock, Open My Work | The whole checklist, with **Feature off** on the steps whose feature is off |
| start-2 | Same page | Highlight the status line "Teams: 0" and the button **Teams** of the first step; then a **Feature off** badge and its **Features** button | The first step and one Feature off step in frame |
| start-3 | Tools, Recipes | Click the link in the page's intro sentence, or open Tools, Recipes; find **Workforce sample** (type `Workforce` in the search if the list has one); click **Run** and confirm "Are you sure you want to run the recipe?" | The message "The recipe 'Workforce sample' has been run successfully." |
| start-4 | `/Admin/workforce/get-started` again | Highlight the green **Done** badges on Build the team tree (Teams: 4), Add workers (Workers: 6 · Linked to a user: 0), Set up time off, Choose labor rules and Turn on the time clock; Plan shifts (no schedule yet) and Open My Work (nobody linked) stay without one | The checklist with five Done badges |

### 04-reports: Reports

Source views: the Report Builder's own (`src/Modules/CrestApps.OrchardCore.Reports/Views/ReportDesigns/Index.cshtml`,
`Views/ReportDesigner/Designer.cshtml`); the data source and data sets are `WF/Reports/WorkforceReportDataSource.cs`
and `WF/Reports/*ReportDataSet.cs`. Signed in as `admin`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| rep-1 | Reports, Report Builder, then **New Report** | Open the menu path, click New Report, open the **Design** tab, open the add-a-data-set picker | The data set picker open |
| rep-2 | The data set picker | Scroll to the group **Workforce** and move down its data sets: Workers, Schedule changes, Punches, Timesheet lines, Attendance exceptions, Time-off requests, Predictability pay | The Workforce group with its seven data sets |
| rep-3 | The designer | Pick **Workers**; drag **Main team** and **Employment** onto Columns; add **Number of rows** | The preview: a row per main team and employment (Front Desk, Nursing, Customer Support, ...) with its count |
| rep-4 | The designer | Highlight the Worker and Main team fields in the Data pane; stay on the preview | The preview table |

Do not save the report (or save it as "Workers by team" and leave it; nothing later depends on it).

### 05-workflows: Workflows

Source views: `WF/Views/Items/WorkforceAttendanceExceptionRaisedEvent.Fields.Edit.cshtml`, `.Fields.Design.cshtml`,
`.Fields.Thumbnail.cshtml`, `WF/Views/Shared/_WorkforceEventActivityFields.cshtml`; the events are
`WF/Workflows/Workforce*Event.cs` (category "Workforce" from
`src/Core/CrestApps.OrchardCore.Workforce.Core/Workflows/WorkforceEventActivity.cs`). The editor is OrchardCore's.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| wf-1 | Design, Workflows, **Create Workflow** (name `Tell the manager about a no-show`), then **Add Event** | Create the workflow, click Add Event, go to the **Workforce** group and move over its cards: Time Off Requested, Schedule Published, Punched In, Timesheet Submitted, Shift Assigned, ... | The event picker on the Workforce group |
| wf-1b | The same picker | Move slowly down the rest of the **Workforce** group so every event name is readable: Time Off Requested, Approved, Declined, Canceled, Time Off Waitlist Promoted, Schedule Published, Punched In, Punched Out, Attendance Exception Raised, Attendance Points Threshold Reached, Timesheet Submitted, Timesheet Approved, Shift Assigned, Shift Changed, Shift Removed, Open Shift Posted | The end of the Workforce group |
| wf-2 | The event picker, then the event's editor | Add **Attendance Exception Raised** (its card reads "Starts when a late start, missed punch, no-show or other attendance exception is raised."); in **Teams** choose **Customer Support**; highlight the hint "Optional. Start the workflow only for these teams. Choose none for every team; a parent team doesn't include its sub-teams here."; save | The event on the canvas |
| wf-3 | The workflow editor | Click **Add Task**, add the email task of the Email feature (To `marcus.hill@example.com`, Subject `Attendance exception in Customer Support`); connect the event's outcome **Done** to it | The event connected to the email task |
| wf-4 | The workflow editor | Hold on the connected canvas; save the workflow | The saved workflow with its two activities |

### 06-ai: The AI assistant

Source: the tools are registered in `WF/AIToolsStartup.cs` (category "Workforce"); the profile editor is the AI
module's. Signed in as `admin`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| ai-1 | Artificial Intelligence, Profiles, edit **Workforce assistant**, tab **Capabilities** | Open the profile, open Capabilities. In the section **Agents** highlight the four agents Workforce registers (`WF/AIAgentStartup.cs`): **Workforce Scheduling Agent**, **Workforce Requests Agent**, **Time and Attendance Agent**, **My Work Agent**; tick none. Scroll the section **Tools** to the category **Workforce** | The Workforce category with its tools |
| ai-2 | Same tab | Move over the tools in the order spoken: Who is working, My schedule, My time-off balance, Request time off; then Find cover, **Decide time-off request** and **Prepare timesheets** among the manager's tools (the category is long: List time-off requests, Get worker time off, Adjust time-off balance, Assign time-off policy, List timesheets, Get timesheet, Decide timesheet, Save timesheet punch, List attendance exceptions, ... and the open shift and shift schedule tools); tick Who is working, My schedule and Request time off; click **Save** | The profile saved, or the ticked tools just before Save |

`06-ask` is a slide clip (`slides.py`, the `ASK` cards): no chat is recorded.

### 07-deployment: Move settings between sites

Source views: `WF/Views/WorkforceSettingsDeploymentStep.Fields.Edit.cshtml`, `.Summary.cshtml`, `.Thumbnail.cshtml`,
`WF/Views/WorkforceDeploymentStep.Fields.Edit.cshtml`, `.Summary.cshtml`, `.Thumbnail.cshtml`; steps in
`WF/Deployments/`. The plan pages are OrchardCore's.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| dep-1 | Tools, Deployments, Plans, **Add Deployment Plan** (name `Workforce setup`), then **Add Step** | Create the plan, click Add Step, find the two cards of the **Workforce** category: Workforce settings, Workforce teams and workers | The step picker with both Workforce cards |
| dep-2 | Add **Workforce settings** | Add the step; highlight its text ("Exports shift templates, rotations and coverage requirements, time-off types, policies, allotments and blackout dates, the time clock's pay periods, pay codes, policies, kiosks and payroll CSV columns, and the labor rule sets, for the features that are on. Teams, activities, templates, skills and types are written by name. ...") | The step's editor |
| dep-3 | Add Step, **Workforce teams and workers** | Add the step; tick **Include the workers**; highlight the hint "Sensitive details, such as the date of birth, are left out."; save | The plan with its two steps: "Workforce settings" and "Workforce teams and workers", the second with ", with the workers" |

Do not execute the plan on camera and never open the exported file.

## Verify on screen

- **start-1:** nothing in the admin links to the Get Started page (see "Possible bugs"). If a link exists on the
  recorded build, open the page through it and name the path in the narration.
- **start-3:** the Run button and its confirmation come from OrchardCore.Recipes ("Run", "Are you sure you want to
  run the recipe?"); the menu path Tools, Recipes was taken from the OrchardCore 4 package and the published
  Recipes video, not from this repository. The page's own sentence still says "Configuration > Recipes".
- **start-4:** which steps turn Done after the sample: by the code, teams, workers, time off, labor rules and the
  time clock (the sample's policy is given to Riverside Clinic; the step's status line reads "Pay schedules: 1 ·
  Policies: 1 · Teams with a policy: ...", and its description names the pay schedule's place as "Payroll >
  Management"); Plan shifts needs a schedule, Open My Work a staff
  member linked to a user. If the screen differs, keep the narration ("the steps the sample covers").
- **rep-1 to rep-3:** the Report Builder's labels (New Report, the Design tab, the data set picker grouped by
  source, Columns, Number of rows) follow the published Report Builder video; only "New Report" and "Report
  Builder" were read in this checkout. Check the Workforce group's name and the order of the data sets.
- **rep-2:** a data set is listed only when its feature is on: Schedule changes with Shift Planning, Time-off
  requests with Time Off, Predictability pay with Labor Rules, Punches, Timesheet lines and Attendance exceptions
  with the Time Clock. All are on after the sample.
- **rep-4:** "each data set asks for the permission of its screens" follows the docs table (View workers, Plan
  team schedules, Approve timesheets, Approve time off, Approve predictability pay); not opened on screen.
- **wf-1 to wf-3:** the workflow editor's labels (Create Workflow, Add Event, Add Task, the name of the email
  task) are OrchardCore's and follow the published AI workflows video; the OrchardCore 4 editor may name them
  differently. The event names, the Workforce group, the Teams field and the outcome Done are confirmed in the code.
- **ai-1:** the path Artificial Intelligence, Profiles, the Capabilities tab and its sections **Agents** and **Tools**
  (`src/Modules/CrestApps.OrchardCore.AI/Views/EditProfileAgents.Edit.cshtml`, `EditProfileTools.Edit.cshtml`); other
  modules' agents are listed too. With no agent ticked every Workforce tool is listed under Tools; a ticked agent hides
  its tools there ("N tools are hidden because an agent you ticked already has them."). The tool titles named and the category Workforce are confirmed in the code
  (`WF/AIToolsStartup.cs`). Find cover and Explain schedule problems register with Shift Planning, My time-off balance,
  Request time off and Decide time-off request with Time Off, Prepare timesheets with the Time Clock; all are on after
  the sample. Check whether the open shift and shift schedule tools (`WF/OpenShiftAIToolsStartup.cs`,
  `WF/ShiftScheduleAIToolsStartup.cs`) are listed under the same category.
- **dep-1:** Tools, Deployments, Plans, Add Deployment Plan and Add Step are OrchardCore's (strings found in the
  OrchardCore 4 Deployment package).
- `spoken`: "AI" is read "A.I."; check "Artificial Intelligence, Profiles" is unaffected.

## Docs fixes

- `user-manual/workforce/reports-and-automation.md`, menu table and "Get started": "Workforce > Workers > Get
  started" and "Open Workforce > Workers and choose Get started". There is no Workers item in the Workforce menu
  (staff members are under **Staff, All Staff**), and no page has a Get started button; the page exists at
  `/Admin/workforce/get-started` only. The same page says "Link the sample workers to user accounts under
  Workforce > Workers": it is Staff, All Staff.
- Same page: "Configuration > Recipes" and "Configuration > Import/Export > Deployment Plans". On this OrchardCore
  the menus are **Tools, Recipes** and **Tools, Deployments, Plans**.
- Same page, "Moving settings between sites": the Workforce settings step is said to export "shift templates,
  time-off types, policies, allotments and blackout dates, and the time clock's pay periods, pay codes and
  policies". The step also exports rotations and coverage requirements, kiosks (without their addresses), the
  payroll CSV columns and the labor rule sets (`WorkforceSettingsDeploymentStep.Fields.Edit.cshtml`).
- Same page, "Reports": the example "a report of Timesheet lines grouped by team and pay code" cannot show the
  pay code by name: the data set has **Pay code ID** and **Activity ID** fields only
  (`TimesheetLinesReportDataSet.cs`); Time-off requests likewise has **Type ID**.
- Same page, "Reports": "With Reports on, the report builder has a Workforce data source": it needs the **Report
  Builder** feature (and Data Pipelines core), not Reports alone.
- Same page, "Workflows": the events are listed with their real names; worth adding that the Teams filter does not
  include sub-teams ("a parent team doesn't include its sub-teams here"), unlike most team settings of Workforce.
- The docs say "worker" throughout; the menu and the Get Started button say **Staff**, while the checklist's own
  text ("Add workers", "Workers: 6"), the data sets and the deployment steps say worker. The video uses each
  label as its screen shows it.
- The brief asked for "the Workforce reports" and "workflow events and tasks": the module has no coded report of
  the Reports feature (only Report Builder data sets), and no workflow task (only events).

## Possible bugs

- **The Get Started page is orphaned.** `WorkforceSetupController.Index` (`/Admin/workforce/get-started`) is not in
  any admin menu, and no view in Workforce, Staff or Teams links to it; the docs promise a "Get started" button.
- `WF/Views/WorkforceSetup/Index.cshtml` prints the link text "Configuration > Recipes" (the same text is in
  `workforce-sample.recipe.json`'s description, with "Workforce > Workers"); the menus are Tools, Recipes and
  Staff, All Staff.
- `WorkforceReportDataSource.Description` lists "Punches, timesheet lines, attendance exceptions, time-off requests
  and predictability pay" and leaves out Workers and Schedule changes.
- Timesheet lines and Time-off requests expose ids (Pay code ID, Activity ID, Type ID) with no name field, so a
  report grouped by pay code or time-off type shows ids.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/workforce/reports-and-automation.md`: the whole video under the
  introduction; `workforce-reports-and-automation-get-started` on "Get started";
  `workforce-reports-and-automation-reports` on "Reports"; `workforce-reports-and-automation-workflows` on
  "Workflows"; `workforce-reports-and-automation-ai` on "The AI assistant";
  `workforce-reports-and-automation-deployment` on "Moving settings between sites".
- `src/CrestApps.Docs/docs/modules/workforce.md`: the whole video on "Events, workflows and AI tools" (the page's
  introduction belongs to the Workforce overview video of the other package group).

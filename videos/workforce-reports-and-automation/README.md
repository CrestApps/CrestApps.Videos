# Workforce Reports and Automation

**Feature:** `CrestApps.OrchardCore.Workforce`

What helps you set Workforce up and use what it records: the Get Started with Workforce checklist and the Workforce
sample recipe, the Workforce data source and its data sets in the Report Builder, the Workforce events that start a
workflow (limited to the teams you choose), the Workforce tools of an AI profile with what to ask in a chat, and the
two deployment plan steps that move the setup to another site. The video shows the admin only: no code, no recipe
or plan file is opened. The title, description and tags YouTube shows are in `video.json`; the shot list is in
`shots.md`.

## Recording it again

Fake data only (Contoso, Marcus Hill, Jamie Chen, Priya Patel, and the people of the Workforce sample recipe); the
site runs with a dead proxy, so no email leaves and no AI model answers. It needs no mask script.

1. Run CrestApps.OrchardCore's `src/Startup/CrestApps.OrchardCore.Cms.Web` with `ORCHARD_APP_DATA` pointing at an
   empty folder outside both repositories and `HTTP_PROXY`/`HTTPS_PROXY` set to `http://127.0.0.1:9`.
2. Set the site up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`.
3. Enable **Workforce** (`CrestApps.OrchardCore.Workforce`), **Recipes** (`OrchardCore.Recipes`), **Report Builder**
   (`CrestApps.OrchardCore.Reports.Builder`), **Workflows** (`OrchardCore.Workflows`), **Email**
   (`OrchardCore.Email`), **Deployment** (`OrchardCore.Deployment`), **Orchard Core AI Agent**
   (`CrestApps.OrchardCore.AI.Agent`) and **AI Chat** (`CrestApps.OrchardCore.AI.Chat`), which gives the profile editor
   its Capabilities tab. Leave the other Workforce features **off**: the Workforce sample recipe turns them on in
   `03-start`. Take a snapshot of the site here.
4. Record `03-start` first, on the site with no team and no staff member: it runs the **Workforce sample** recipe on
   camera (open the menu Tools, then Recipes; the link in the page's own sentence is two lines long and cannot be
   clicked by its centre). Then seed, with the site running: the user `marcus.hill` (no roles); a recipe with the team
   **Customer Support**, the workers Marcus Hill (linked to `marcus.hill`, the team's manager), Jamie Chen and Priya
   Patel, and an AI profile **Workforce assistant** (Azure, chat) of the `AIProfile` step. Take a second snapshot.
5. Record the rest in order, each from the second snapshot: `04-reports`, `05-workflows`, `06-ai`, `07-deployment`.
   The chapters `01` and `02` and the clip `06-ask` are slides. `05-workflows` ends by publishing the workflow
   "Tell the manager about a no-show" (it is enabled but never fires); `07-deployment` creates the plan "Workforce
   setup" and never runs it.
6. The workflow designer's tasks list calls the email task **Send Email**; its card is added from the **Tasks** tab.
   Connect the event's **Done** port to the task by dragging the port's dot onto the task.

# Learning Record Store: Find and Read Learning Statements

**Feature:** `CrestApps.OrchardCore.Learning.Xapi`

Why a site keeps a learning record store, how the feature, the Learning Statements list and the clients fit
together, and how to use them: reading the list and its badges, searching by actor, filtering by verb, activity,
registration and day, a statement's page with its registration and the statement as stored, voided statements, the
role and the OpenID application that let a tool send statements, the Learning Statement Stored workflow event, the
Learning statements deployment step and the Report Builder data set. Importing and running a cmi5 course is the
`learning-cmi5-packages` video. The video shows the admin only: no code or configuration files, and the raw text
of a statement stays out of frame. The title, description and tags YouTube shows are in `video.json`; the shot list
is in `shots.md`.

## Recording it again

The video is recorded on the site of the SCORM and cmi5 videos, after them, with fake data only (the company
Contoso and made-up people), so it needs no mask script.

1. Build CrestApps.OrchardCore's `src/Startup/CrestApps.OrchardCore.Cms.Web` and run it with `ORCHARD_APP_DATA`
   pointing at an empty folder outside both repositories, with `HTTP_PROXY`/`HTTPS_PROXY` set to
   `http://127.0.0.1:9` and `NO_PROXY=localhost,127.0.0.1`, so nothing reaches a provider.
2. Set the site up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`, and run the **Learning
   setup** recipe.
3. Enable **Learning Record Store** (`CrestApps.OrchardCore.Learning.Xapi`) and **Learning cmi5 Packages**
   (`CrestApps.OrchardCore.Learning.Packages.Cmi5`); for the last chapter also Workflows, Deployment and the Report
   Builder.
4. Seed the data of `shots.md`, "Seed data": the people, the course and Jamie Chen's finished cmi5 run (the end
   state of `learning-cmi5-packages`), the role **LRS Client**, the OpenID application **Warehouse Simulator**, the
   simulator's statements with one voided, an empty workflow and an empty deployment plan.
5. Copy the site's `App_Data` aside, narrate, and record the clips in order: `03-list`, `04-statement`,
   `05-clients`, `06-automation`.

The recording session completes this section with what it actually did.

### What the recording did

- The site is the base of batch `2-15` with the cmi5 run of Jamie Chen left by `learning-cmi5-packages`, **Learning
  Record Store** (with OpenID Core Components and the OpenID Management Interface it needs), **Workflows**, **Deployment**
  and the **Report Builder** on. In the admin menu the roles and the OpenID Connect pages are under **Access Control**
  (not "Security").
- Seeded off camera: the role **LRS Client** (write statements and read the statements the client stored), the OpenID
  application **Warehouse Simulator** (confidential, client credentials flow, role LRS Client; the secret is never on
  screen), the empty workflow **Statement Alerts** and the empty deployment plan **Learner Records**, and the six
  statements of the simulator, posted to the site's own xAPI address by a script of the lane. The script gives each
  actor the account of the person (the user's id as the account name, the user name as the actor name): the search
  box and the row text then work with the user name, as they do for the cmi5 statements.
- `03-list`: the first row of the list is the voiding statement itself, so the **Voided** badge is on the completed
  row below it. The date boxes are set to today and **Filter** is clicked; the list returns at once because the
  statements were all stored today.
- `04-statement`: the card **Statement as stored** shows its header and hint only; its body (the statement's raw
  text) is hidden by a style rule applied to the pages of the clip, so it is never drawn. On Jamie Chen's passed row
  the **Object** is the unit's identifier, not its title, and **Stored by** is `launch:cmi5`. The page of a
  registration lists more than ten statements; the pointer follows the first six, oldest first.
- `05-clients`: the permissions are found by scrolling to the group **Learning Record Store** in the role editor
  (the search box of the editor hides the permissions whose names do not contain the typed text, so it is not used).
  Nothing is saved; the secret field and the application's secret are not shown.
- `06-automation`: the event **Learning Statement Stored** gets the verb `http://adlnet.gov/expapi/verbs/failed`
  typed, and the editor's hint is shown; the deployment step **Learning statements** and the data set **Learning
  statements** (its fields in the report designer) are added without saving the plan or the report.
- Length 5.5 minutes.

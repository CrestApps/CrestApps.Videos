# Time Tracker

**Feature:** `CrestApps.OrchardCore.TimeTracker`

Why a working day needs recording as it happens, how time entries, stages, categories and the Hours by Category
report fit together, and how to add categories and stages, clock in, switch stage and clock out on My Time, read
Today and This week, correct someone's time with a reason, recognize the time that comes from the Workforce time
clock, approved time off and the Contact Center, run the report, and give people the right permission. The video
shows the admin only: no code or configuration files. The title, description and tags YouTube shows are in
`video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso, Marcus Hill, Jamie Chen, Priya Patel, `name@example.com` addresses); no provider is
contacted, so the video needs no mask script.

1. Run CrestApps.OrchardCore's `src/Startup/CrestApps.OrchardCore.Cms.Web` with `ORCHARD_APP_DATA` pointing at an
   empty folder outside both repositories and `HTTP_PROXY`/`HTTPS_PROXY` set to `http://127.0.0.1:9`.
2. Set the site up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`.
3. Enable **Users** (`OrchardCore.Users`), **Roles**, **Time Tracker** (`CrestApps.OrchardCore.TimeTracker`),
   **Reports** (`CrestApps.OrchardCore.Reports`) and **Audit Trail** (`OrchardCore.AuditTrail`) first, then import
   `seed.recipe.json`: it sets the site time zone to Europe/London (the times are shown in it), adds the roles Time
   Manager and Time Tracker User, the categories Billable and Break and the stages Lunch and Training.
4. Create the users through **Security > Users > Add User** (the recipe `Users` step does not set a password): `marcus.hill`
   (Time Manager), `jamie.chen` and `priya.patel` (Time Tracker User), password `Password1!`.
5. For the clip `06-clocks` also enable **Workforce Time Clock** (`CrestApps.OrchardCore.Workforce.TimeClock`),
   **Workforce My Work Portal** (`.Workforce.Portal`), **Workforce Time Off** (`.Workforce.TimeOff`) and **Contact
   Center Time Tracker** (`.Workforce.ContactCenter.TimeTracker`), and import a `Workforce` and `WorkforceTimeClock`
   recipe: the team Customer Support, the worker Priya Patel linked to her user, and a time-clock policy, then punch
   Priya in and out.
6. Narrate, then record the clips in order: `03-setup` (adds Payable with Add Category and Work with Add Stage on
   camera), `04-clock` (Jamie clocks in, switches and clocks out), then remove the three entries `04-clock` made and
   seed Jamie's week through **Time Entries > Add Time** (Reason "Time sheet"; the `TimeTracker` recipe step could not
   read date strings), `04-day`, `05-correct`, `06-clocks`, `07-report`. The chapters `01`, `02` and `08` are slides.

# Staff, Teams and Skills: Reports, Workflows and Deployment

**Feature:** `CrestApps.OrchardCore.Staff` (with `CrestApps.OrchardCore.Skills` and `CrestApps.OrchardCore.Teams`)

What Staff, Teams and Skills add to other features: the Staff data source of the Report Builder with its Staff
members and Staff history data sets, the Skills data source (Certifications, Certificates) and the Skill holders
report, the workflow events Staff Member Hired, Staff Member Left and Staff Manager
Changed, the Skills events (Certificate Expiring, Certificate Expired, Certificate Issued, Renewed and Revoked, Skills
Changed) with the Assign Skill task,
the Staff, Teams and Skills tools of an AI profile (the agents that use them are the
`staff-and-skills-ai-agents` video), and the deployment steps Staff, Teams, and Skills and
certifications. The Workforce counterparts are the `workforce-reports-and-automation` video. The video shows the
admin only: no code or configuration files. The title, description and tags YouTube shows are in `video.json`; the
shot list is in `shots.md`.

## Recording it again

The video is recorded on the site the Staff, Teams, Skills and Workforce videos share, with fake data only (the
company Contoso and made-up people), so it needs no mask script. The AI clip only shows a profile's tool list; no chat is opened.

1. Start a fresh site that reaches no outside provider (in the December 2026 round: `newsite staff Blank`).
2. The site is set up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`, Blue admin scheme.
3. Enable the features **Staff**, **Teams**, **Skills**, **Report Builder**, **Workflows**, **Deployment**, **AI
   Services** and **Orchard Core AI Agent** (`CrestApps.OrchardCore.Staff`, `CrestApps.OrchardCore.Teams`,
   `CrestApps.OrchardCore.Skills`, `CrestApps.OrchardCore.Reports.Builder`, `OrchardCore.Workflows`,
   `OrchardCore.Deployment`, `CrestApps.OrchardCore.AI`, `CrestApps.OrchardCore.AI.Agent`).
4. Seed the data of `shots.md`, "Seed data": the team tree, the staff members with their history, the skills and
   certification types, and one AI profile.
5. Copy the site's `App_Data` aside, narrate, and record the clips in order: `03-reports`, `04-staff-events`,
   `05-skills-events`, `06-ai`, `07-deployment`.

### What the December 2026 recording did

- The site is the one shared by the Staff group (`newsite staff Blank`), recorded last, after the Staff, Teams, Skills
  and Workforce videos. Besides their features it has **Report Builder** (which turns on Reports), **Workflows**,
  **Deployment**, **AI Services**, **Orchard Core AI Agent** and the Azure OpenAI connection feature, all switched on
  before the first record was made.
- Seeded off camera by recipe: Tom Becker and Rosa Diaz (Rosa Terminated with a last day worked on 30 November 2026),
  Elena Rossi's manager changed from Priya Patel to Marcus Hill (so Staff history has Status and Manager changes), the
  skills Spanish, Boiler servicing and Heat pump installation (categories Languages and Heating), the certification
  types First aid and Gas safety, the skills people hold (Sofia Reyes and Jamie Chen Spanish, Marcus Hill Boiler
  servicing and Heat pump installation), and the AI profile **Staff assistant** (type Chat, source Azure, chat
  deployment `gpt-4.1-mini`) with no tool ticked. No workflow, no report and no deployment plan exist before the clips.
- The report designer saves a draft of an unpublished report by itself as soon as a data set is added, so the three
  reports of `03-reports` stay as drafts ("Draft saved") and are never published; the video does not save them.
- The workflow designer has no **Add Event** or **Add Task** button: activities are added from the **Activities**
  list on the left (its **Events** and **Tasks** tabs, one group per category), and a click on a card adds the activity
  and opens its panel below the canvas (the recorder pulls the panel up by its handle). The workflow saves itself
  (**Saved**); a panel's **Apply** keeps its settings. The narration of `ev-1` says "in its Activities list" instead
  of "click Add Event", and `ai-1` says "Agents and Tools". The staff events' panel shows only a **Title** box: the
  hint that lists what the workflow receives is not shown (the Skills events show theirs).
- The AI profile editor's section is **Agents & Tools** on the **Capabilities** tab, with one heading per group in
  alphabetical order (Skills with twelve tools, Staff with nine, Teams with one). The clip ticks **Find staff** and
  **Reporting line** and saves the profile.
- The Skill holders report prints the content item id in **Person** for skills held by staff members (it resolves
  names for user accounts only), so the **Holders** table shows ids; the clip keeps its eyes on the numbers and the
  **Skills** table. The Staff and Certificates data sets print **Employment**, **Status** and certificate status as
  stored names (`FullTime`, `PendingVerification`).
- The deployment plan **People setup** gets the steps Teams, Staff (**Include sensitive data** left off) and Skills and
  certifications (both **Include the skills people hold** and **Include the certificates people hold** ticked). The
  page-load waits of the create forms are cut out of the video.
- Possible bugs left as they are (see `shots.md`): the data set list of the Skills data source has no skills-held data
  set; **Assign Skill** says "User or Worker" under **Held by** and "User or worker id".

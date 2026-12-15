# External Tools: Activities in a Course

**Feature:** `CrestApps.OrchardCore.Learning.Lti`

Why a tool's activity belongs in the course outline, how the item, the Deep Linking picker and the tool's services
fit together, and how course staff use them: the External tool course item field by field with its completion and
grade, the card Content from external tools on the course editor, the learner's panel with Launch, a tool that is
turned off, slides on what passes between the site and the tool (launches, rosters, grades, personal data), the
External Score Received workflow event and the External tools deployment step. Registering a tool is the
`learning-external-tools` video. The video shows the site only: no code or configuration files. The title,
description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

The video is recorded on the site of `learning-external-tools`, right after it, with fake data only (the company
Contoso, made-up people and a fictional tool), so it needs no mask script. The tool does not exist: nothing is
launched while it is turned on.

1. Build CrestApps.OrchardCore's `src/Startup/CrestApps.OrchardCore.Cms.Web` and run it with `ORCHARD_APP_DATA`
   pointing at an empty folder outside both repositories, with `HTTP_PROXY`/`HTTPS_PROXY` set to
   `http://127.0.0.1:9` and `NO_PROXY=localhost,127.0.0.1`, so nothing reaches a provider.
2. Set the site up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`, and run the **Learning
   setup** recipe.
3. Enable **External Tools** (`CrestApps.OrchardCore.Learning.Lti`), Workflows and Deployment.
4. Seed the data of `shots.md`, "Seed data": the people, the course Workplace Safety Basics with Jamie Chen
   enrolled, the two registered tools, an empty workflow and an empty deployment plan.
5. Narrate, and record the clips in order: `03-item`, `04-pick`, then place the item in the outline and publish
   the course off camera, `05-learner` as `jamie.chen` (turning the tool off in another session before its last
   step), and `07-automation` as `admin`.

The recording session completes this section with what it actually did.

### What the recording did

- The site is the one of `learning-external-tools` (External Tools on, **Virtual Warehouse Lab** and **Publisher
  Exercises** registered), plus Workflows and Deployment. The empty workflow **Lab Scores** and the plan **Learning
  Setup** were made off camera.
- `03-item`: the introduction is pasted in whole (the editor drops typed text), everything else is typed. The Tool
  select is shown open as a list box and lists both tools. The item is published and the course list shows it.
  Between `03-item` and `05-learner` the item was put into the section **On the Floor** off camera (the Outline card),
  and the course published.
- `04-pick`: the button **Pick From Virtual Warehouse Lab** is pointed at and never clicked (the tool does not exist);
  the return from Deep Linking is a slide.
- `05-learner`: as `jamie.chen`. **Launch** is pointed at, not clicked while the tool is on. For `ln-3` an
  administrator session off camera unticks **Enabled** on the tool while the learner's page stays open; the click on
  **Launch** then lands on the site's own warning page (the recorder follows the link in the same tab) with
  "This activity is not available right now." and **Back to my learning**; the item then shows the same sentence and no
  button. The tool is turned on again off camera after the clip. The tick is called **Enabled** on the tool's form in
  this build; the shot list says "Can be launched".
- `07-automation`: the External Score Received event shows only part of its hint, because the editor panel is short; the
  deployment step's hint is fully on screen. Only one External tools card showed.
- Length 5.3 minutes.

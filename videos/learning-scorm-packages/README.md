# Learning Packages: SCORM Lessons in a Course

**Feature:** `CrestApps.OrchardCore.Learning.Packages.Scorm`

Why training content arrives as SCORM packages and how the Learning package course item plays them: adding the item
to a course, importing the zip file, what the editor reads from the manifest, the settings of the card How learners
run it (a window of its own, attempts, which attempt gives the score), when the lesson counts as done, what a learner
sees in the course player before and after a run, the result on the learner's enrollment, IMS content packages, the
package content host under Settings, Learning Packages, the two permissions and the deployment step. cmi5 courses are
the `learning-cmi5-packages` video. The video shows the admin and the learner pages only: no code or configuration
files. The title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the Learning standards site (batch `2-15`), with fake data only (Contoso and made-up people), so it needs
no mask script.

1. `newsite learning Blank` (site name **Contoso**, user `admin`), then run the recipe **Learning setup** (Tools,
   Recipes).
2. Enable **Learning SCORM Packages** (`CrestApps.OrchardCore.Learning.Packages.Scorm`). Leave **Learning cmi5
   Packages** off for this video, so the import page names SCORM only.
3. Seed the people, the course **Workplace Safety Basics** with its five lessons and Jamie Chen's enrollment, as in
   `shots.md`, "Seed data".
4. Write the two packages of `shots.md` ("The packages the lane makes"): `fire-extinguisher-basics.zip` (SCORM 1.2)
   and `evacuation-map.zip` (an IMS content package). They are made from files written by hand; nothing is
   downloaded.
5. Snapshot, narrate, and record the clips in order: `03-import`, `04-settings`, `05-learner`, `06-record`,
   `07-host`, `08-admin`. Keep the end state: `learning-cmi5-packages` builds on it.

The recording session completes this section with what it actually did.

### What the recording did

- The site is the base of batch `2-15` (Learning setup, the six people, **Workplace Safety Basics** with its five
  lessons and Jamie Chen's enrollment) with **Learning SCORM Packages** and **Deployment** on, and **The Default Theme**
  made the current site theme (Design, Themes): without a front-end theme the course player has no styling.
- The two packages are made by a script from the files of `shots.md` and are uploaded by setting the file field, so
  no file dialog is on screen. Their names, `fire-extinguisher-basics.zip` and `evacuation-map.zip`, show in the field.
- `03-import` creates the item from the course's **List Items** page with **Save Draft and continue** (the editor
  stays open, which is where the import button is), and types the title and the introduction on camera.
- Off camera between `04-settings` and `05-learner`: in the course's **Outline** card the item went into the section
  **On the Floor**, and the course was published again. Between `06-record` and `07-host` a deployment plan **Learner
  records** was created, and `07-host` creates the draft item **Evacuation Map** before the capture starts.
- A headless browser draws no open drop-down list, so **Score from** and **Completed** are shown as list boxes with the
  page's own options; the option under the pointer is the selected one.
- The learner's panel changes to Passed by itself when the package finishes, so there is no reload step in `05-learner`.
- `07-host` and `08-admin` do not save: the content host settings page, the role editor and the deployment step form
  are left as they are. The plan keeps no step.
- Keep the end state: `learning-cmi5-packages` builds on it (the course with the published SCORM item, Jamie Chen's
  passed attempt, the draft Evacuation Map).

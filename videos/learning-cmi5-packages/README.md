# cmi5 Courses: Packaged Lessons That Report Statements

**Feature:** `CrestApps.OrchardCore.Learning.Packages.Cmi5`

Why cmi5 and how it differs from SCORM, and how the Learning package course item handles a cmi5 course: importing the
zip file, the course id and the assignable units on the editor with their badges, what a learner sees in the course
player (one row and one Launch button for each unit, Satisfied, Launch Again, abandoned sessions), and the statements
the site and the units leave under Learning, Learning Statements. SCORM packages, the settings of the item and the
package content host are the `learning-scorm-packages` video; the statements list itself is `learning-record-store`.
The video shows the admin and the learner pages only: no code or configuration files. The title, description and
tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the Learning standards site (batch `2-15`), after `learning-scorm-packages`, with fake data only.

1. The site of `learning-scorm-packages` (Blank, **Learning setup**, **Learning SCORM Packages**, the people, the
   course **Workplace Safety Basics**, Jamie Chen's enrollment).
2. Enable **Learning cmi5 Packages** (`CrestApps.OrchardCore.Learning.Packages.Cmi5`); it turns on **Learning Record
   Store** (`CrestApps.OrchardCore.Learning.Xapi`) and OrchardCore's OpenID features.
3. Write the cmi5 course `spill-response.zip` of `shots.md` ("The package the lane makes") by hand; nothing is
   downloaded. Try it once off camera (import, launch both units as Jamie Chen) before recording, then restore.
4. Record the clips in order: `03-import`, `04-learner`, `05-statements`. Keep the end state: `learning-record-store`
   uses the statements this video leaves.

The recording session completes this section with what it actually did.

### What the recording did

- The site is the base of batch `2-15` with **Learning SCORM Packages**, **Learning cmi5 Packages** and, as the feature
  requires, the Learning Record Store (**Learning xAPI**) and **OpenID** on. The Learning Record Store is empty when the
  recording starts.
- The package `spill-response.zip` is made by a script from the unit list of `shots.md` and is uploaded by setting the
  file field, so no file dialog is on screen. `03-import` creates the item from the course's **List Items** page with
  **Save Draft and continue**, types the title and imports the package.
- Off camera between `03-import` and `04-learner`: in the course's **Outline** card the item went into the section
  **On the Floor**, and the course was published again.
- `04-learner` signs in as Jamie Chen, launches the first unit in the frame and the second in its own window; the unit
  in its own window is finished off camera. After the last unit an abandoned session was started and left off camera so
  that the statements list has an **abandoned** row.
- `05-statements`: the list holds more than ten rows, so the page shown is filtered by the learner and the **passed**
  row is on page 2. The statement page shows the **Verb**, **Object**, **Registration** and **Stored by** rows; the card
  with the stored statement as JSON is hidden because videos show no code. The object column shows the unit's
  identifier, not its title.
- Length 4.4 minutes.

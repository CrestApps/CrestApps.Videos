# Learning Gradebook and Grade Scales

**Feature:** `CrestApps.OrchardCore.Learning.Assessments.Gradebook`

The grades of a course in one place: making a grade scale with its bands, the list of scales, the gradebook of
a course with its learners, graded items, grade categories, dropped scores and the course grade, showing the
grades through a scale, who sees which courses, what makes an item count, the Surveys reports **Quiz Results** and
**Item Analysis** for a course quiz, and the deployment step **Learning grade scales**. Grading the work is the
`learning-grading` and `learning-coursework-grading` videos; grade categories are set on the course editor. No
code or configuration files are shown. The title, description and tags YouTube shows are in `video.json`; the shot
list is in `shots.md`.

## Recording it again

Recorded last in batch `2-13`, on the same site, with fake data only.

1. The site of batch `2-13` with **Learning Gradebook** on (Learning Coursework turns it on), plus **Reports**
   and **Deployment** (`OrchardCore.Deployment`) for chapter 06.
2. Seed of `shots.md`, "Seed data": the graded quizzes and coursework of the earlier videos, the course's two
   grade categories, and the grade scale **Pass or Fail**. The scale **Letter Grades** is made on camera.
3. Snapshot, narrate, and record the clips in order: `03-scales`, `04-gradebook`, `05-counts`, `06-reports`, all
   as `admin`.

The recording session completes this section with what it actually did.

### What the December 2026 recording did

Recorded on the Learning site of batch `2-13` (port 5503) as the last of the eight Learning videos, from the end state of
`learning-grading`, with fake data only. Everything is recorded as `admin`.

- Seed done off camera with the browser, as `shots.md` lists: the **Grade categories** card of the course (`Quizzes` weight
  `60`, Drop lowest `1`; `Coursework` weight `40`, Drop lowest `0`), the **Grade category** of **Safety Basics Quiz** and
  **Incident Response Quiz** (Quizzes) and of **Hazard Walk Report** (Coursework), the attempts of Sofia Reyes (3 of 3) and
  Daniel Okafor (2 of 3, not passed) on **Safety Basics Quiz**, and the grade scale **Pass or Fail** (`50` Pass, passes;
  `0` Fail). The **Grade category** list of an item appears only once the course has categories. **Extinguisher Practical**
  (the sign-off coursework of the coursework video) was set not to count toward the course grade, so the gradebook shows the
  three items of the shot list. **Incident Response Quiz** counts toward the grade with Weight `1`.
- The gradebook after that seed (percentages): Marcus Hill's Safety Basics Quiz score is red (0%: the attempt voided in
  `learning-grading` no longer counts), a dash stands for no result, a quiz score of Sofia Reyes and Daniel Okafor is struck
  through and tagged **dropped**, and each scale reads like "A (100%)" or "Pass (66.67%)".
- The score-spread, pass-rate and item-analysis numbers of `06-reports` come from the four attempts of Safety Basics Quiz
  that count (Marcus Hill's voided one is left out).
- The Reports menu groups the survey reports under **Reports**, **Surveys**; **Quiz Results** and **Item Analysis** are there.
  The deployment plan used for the last step is `Learner Records` (Tools, Deployments, Plans), to which the clip adds the step
  **Learning grade scales**; its card reads "Exports the grade scales used by quizzes and the gradebook." and the step in the
  plan reads "Every grade scale with its bands."
- Checked the finished video with OCR (the on-screen text of every frame): only fake names and example addresses appear;
  no key, token or secret.

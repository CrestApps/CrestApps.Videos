# Learning Coursework: Grading and Returning Work

**Feature:** `CrestApps.OrchardCore.Learning.Coursework`

How handed-in coursework is graded: the Submissions list of a coursework with its states, grading a hand-in against
a rubric with feedback, how late work loses its penalty, what the learner sees, returning work for resubmission,
grading again with a reason and the earlier grades, signing off a learner on coursework with nothing handed in, the
workflow events **Coursework Submitted** and **Coursework Graded** and the task **Return Coursework For
Resubmission**, the deployment step **Learning coursework submissions**, and the Report Builder data source
**Learning coursework**. Setting the coursework and the rubric up is the `learning-coursework` video; the Grading
list under Learning is covered with quizzes. No code or configuration files are shown. The title, description and
tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded right after `learning-coursework`, on the same site, with fake data only.

1. The site of `learning-coursework` with **Learning Coursework** on, plus **Workflows** (`OrchardCore.Workflows`),
   **Deployment** (`OrchardCore.Deployment`) and the Report Builder (`CrestApps.OrchardCore.Reports.Builder`) for
   chapter 07.
2. Seed of `shots.md`, "Seed data": the rubric, **Hazard Walk Report** with a due date that has passed for one
   hand-in, the hand-ins of Jamie Chen (on time), Marcus Hill (late) and Sofia Reyes (on time), and the sign-off
   coursework **Extinguisher Practical**.
3. Snapshot, narrate, and record the clips in order: `03-submissions`, `04-grade` (as `priya.patel`, then
   `jamie.chen` for the last step), `05-return` (as `admin`, who has Override grades), `06-signoff`, `07-automation`.

The recording session completes this section with what it actually did.

### What the December 2026 recording did

Recorded on the Learning site of batch `2-13` (port 5503) as the fourth of the eight Learning videos, from the end state
of `learning-coursework`, with fake data only.

- Seed done off camera with the browser, exactly as `shots.md` lists: the due date moved to one week ahead and Sofia Reyes
  handed in, then the due date moved to 36 hours in the past and Marcus Hill handed in (the list marks him **Late**, 2 days,
  20%), then **Extinguisher Practical** (Learners hand in **Nothing: a grader signs it off**, 10 points), the workflow
  **Coursework Follow-Up** and the deployment plan **Learner Records**. Jamie Chen's hand-in is the one from the earlier video.
- Features enabled for the last chapter: **Workflows**, **Deployment**, **Remote Deployment** (already on) and **Reports Builder**.
- `03-submissions` and `04-grade` are recorded as `priya.patel`, an Instructor on the course staff: she opens the course from
  Learning, Courses and grades without any other permission. `05-return` and `06-signoff` are recorded as `admin` (Override
  grades). The last step of `04-grade` signs the same browser in as `jamie.chen` off camera.
- The Submissions list shows the newest hand-in first (Marcus, Sofia, Jamie). The grading page shows the rubric as radio
  groups; **Grade** saves and stays on the same page with its notice.
- The workflow designer of this version has a toolbox on the left instead of **Add Event** and **Add Task** buttons: the clip
  opens the **Learning** category, points at **Coursework Submitted** and **Coursework Graded** and clicks the card to add it;
  the same for **Return Coursework For Resubmission** (a task). The hint under **Coursework** in the event editor lists the
  workflow input names; the clip does not hold on it.
- Deployment plans are under Tools, Deployments, Plans; **Add Step** opens a modal with a filter, where the clip types
  `coursework` and clicks **Add** on **Learning coursework submissions**. The step's **Coursework** select is a native list.
- The Report Builder is under Reports, Report Builder, **New Report**, **Add data set**: the category **Learning coursework**
  holds the card **Submissions** ("One row per hand-in of coursework, with its state and grade."); the clip adds it and shows
  its fields (Latest attempt, Status, Late, Handed in, Files, Grade, Late penalty, Days late, Points, Out of, Grader, Graded,
  Regrades).
- The bell of Jamie's learner pages also lists older notices from the class videos (for example a cancelled session).
- Checked the finished video with OCR (the on-screen text of every frame): only fake names and example addresses appear;
  no key, token or secret.

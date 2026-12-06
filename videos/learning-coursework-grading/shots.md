# Learning Coursework: Grading and Returning Work: shot list

Source paths are relative to `src/Modules/CrestApps.OrchardCore.Learning.Coursework/` of CrestApps.OrchardCore.
Admin routes are relative to the site root.

## Site

- **Setup recipe:** Blank, site name **Contoso**, time zone Pacific: the same site as `learning-coursework`, in the
  state that video leaves (recipe **Learning setup** run).
- **Features** (Tools, Features):
  - **Learning Coursework** (`CrestApps.OrchardCore.Learning.Coursework`), with **Learning Gradebook** and
    **Learning Assessments** it turns on (Learning, Grading).
  - For chapter 07: **Workflows** (`OrchardCore.Workflows`), **Deployment** (`OrchardCore.Deployment`), and the
    Report Builder (`CrestApps.OrchardCore.Reports.Builder`, with Data Pipelines Core it turns on).
  - Notifications from **Learning setup** ("Coursework graded", "Coursework returned").
  - Learning AI off, so the grading page has no scoring-help panel.
- Permissions: `admin` has everything. Priya Patel grades as an instructor of the course (Instructor role, on the
  course's staff). **Override grades** is needed to return or regrade graded work: record `05-return` as `admin`.

## Seed data

Everything of `learning-coursework/shots.md` "Seed data" and what that video made:

- Rubric **Report Rubric**, published: criterion **Hazards Found** ("Names at least three hazards, with where each
  one is.") and criterion **Actions Proposed** ("Says what to do about each hazard, and who should do it."), each
  with the levels Excellent `4`, Good `2`, Missing `0` (best total 8 points).
- Coursework **Hazard Walk Report** in Workplace Safety Basics, published: Learners hand in "Text or files, or
  both", resubmission ticked, Late penalty a day `10`, Largest late penalty `50`, Stop taking work after `7`, File
  types `.pdf, .docx, .jpg`, Largest file `10`, Most files `3`, Rubric Report Rubric, Completed "When the work is
  graded".
- Hand-ins, in this order (each signed in as the learner, on the item in the course player):
  1. **Jamie Chen**, made on camera in `learning-coursework`, on time: the three-hazards text and
     `hazard-walk-photos.pdf`.
  2. As `admin`, set **Due** to one week after the recording day. **Sofia Reyes** hands in on time: `Two hazards
     near the loading dock: a pallet stacked too high and a wet floor with no sign.`
  3. As `admin`, set **Due** to 36 hours before the moment Marcus hands in (so he is 2 days late) and save.
     **Marcus Hill** hands in: `Blocked exit at dock 4, frayed cable at the packing bench, empty spill kit, and a
     loose handrail on the mezzanine stairs. Facilities to fix all four this week; the shift lead checks on
     Friday.` It is marked **Late**.
- A second coursework **Extinguisher Practical** in Workplace Safety Basics, published: Instructions `Put out a
  practice fire with the right extinguisher while your instructor watches.`, Learners hand in **Nothing: a grader
  signs it off**, no due date, Rubric "No rubric: grade out of points", Out of (points) `10`.
- For chapter 07: a workflow **Coursework Follow-Up** (Workflows) with nothing in it yet, and a deployment plan
  **Learner Records** (Tools, Deployments) with no steps.

Expected grades: Jamie Excellent + Good = 6 of 8 = 75%; Marcus Excellent + Excellent = 100% raw, late penalty 20%,
final 80%; Jamie regraded to 100%; Sofia returned; Daniel Okafor signed off with 9 of 10 = 90%.

## 03-submissions

Renders: `Views/CourseworkPart.Edit.cshtml` (the Submissions button), `Views/CourseworkGrading/Index.cshtml`,
`Views/Items/SubmissionRow.Fields.SummaryAdmin.cshtml`, `...Submitted...`, `...Status...`, `...Buttons...`.

- **sub-1** Signed in as `priya.patel`: **Learning**, **Courses**, **Workplace Safety Basics**, open **Hazard Walk
  Report**; on the Coursework card click **Submissions** ("The work learners handed in, to grade or return.")
  (`/Admin/learning/coursework/{courseworkId}/submissions`, title "Submissions", breadcrumb Hazard Walk Report).
  Columns **Learner**, **Handed In**, **Status**, **Actions**: Jamie Chen, Marcus Hill and Sofia Reyes, each with
  "Attempt 1" under the name, the time, the badge **Late** on Marcus, and the badge **Waits for a grader**. End
  frame: the three rows.
- **sub-2** Point at the **Grade** button of each row. End frame: the list with the Grade buttons. (View appears
  after grading; it shows in `05-return`.)

## 04-grade

Renders: `Views/CourseworkGrading/Submission.cshtml`, `Views/SubmissionGrade.Edit.cshtml`
(`Drivers/SubmissionGradingDisplayDriver.cs`: card **Grade** or **Grade Again**),
`Views/CourseworkPart.Learner.cshtml`.

- **g-1** Click **Grade** on Jamie Chen's row (`/Admin/learning/coursework/submissions/{id}`, title "Jamie Chen,
  Attempt 1", breadcrumb Grading, Hazard Walk Report). The card **Handed in** shows the time, the text in a box and
  the file `hazard-walk-photos.pdf` with its size. End frame: that card.
- **g-2** Card **Grade**: under **Hazards Found** (with its description as a hint) choose **Excellent (4
  points)**; under **Actions Proposed** choose **Good (2 points)**. End frame: both chosen.
- **g-3** **Feedback**: `All three hazards are clear. Say who should fix the cable and the spill kit.` (hint "The
  learner sees it with the grade, or with the work when you return it."). Click **Grade**. End frame: the notice
  "The grade is saved. It counts in the course grade." and the badge **Graded: 75%**.
- **g-4** Back on Submissions, click **Grade** on Marcus Hill's row: the Handed in card has the badge **Late**; the
  Grade card starts with "Handed in late (days late: 2): the grade you give loses a late penalty of 20%." Choose
  **Excellent** twice, Feedback `Thorough. Hand it in on time next time.`, click **Grade**. End frame: the page
  with "Raw score 100%, late penalty 20% (days late: 2), final score 80%." and **Graded: 80%**.
- **g-5** Signed in as `jamie.chen`: the bell shows "Hazard Walk Report is graded"; open the item: the green box
  "Your work is graded: 75%.", **Feedback** with the text, **Rubric** with "Hazards Found: Excellent (4 points)"
  and "Actions Proposed: Good (2 points)", and **What You Handed In**. End frame: the panel.

## 05-return

Renders: `Views/CourseworkGrading/Submission.cshtml`, `Views/SubmissionGrade.Edit.cshtml`.

- **ret-1** Signed in as `admin`: the Submissions page of Hazard Walk Report (Jamie and Marcus show **Graded** and
  **View**; Sofia **Waits for a grader**). Click **Grade** on Sofia Reyes's row. **Feedback**: `Good start. Add
  what should be done about each hazard, then hand it in again.` Click **Return for Resubmission**. End frame: "The
  work was returned to the learner to hand in again." and the badge **Returned to hand in again** on her row.
- **ret-2** Click **View** on Jamie Chen's row: the card is **Grade Again**, with the earlier choices ticked.
  Change **Actions Proposed** to **Excellent (4 points)**. In **Why grade again** type `The actions were on the
  second page of the file.` (hint "Needed to change a grade. The earlier grade is kept with it."). End frame: the
  Grade Again card filled.
- **ret-3** Click **Grade Again**. End frame: **Graded: 100%** and the card **Earlier grades** with "75% by Priya
  Patel" and "Replaced by admin: The actions were on the second page of the file."

## 06-signoff

Renders: `Views/CourseworkGrading/Index.cshtml` (card **Sign off a learner**),
`Views/CourseworkGrading/Submission.cshtml`, `Views/SubmissionGrade.Edit.cshtml`.

- **so-1** Open the coursework **Extinguisher Practical**: on the Coursework card **Learners hand in** reads
  "Nothing: a grader signs it off". Click **Submissions**: the card **Sign off a learner** with **Learner**
  ("Choose a learner", search "Search learners") and the hint "Learners hand nothing in for this coursework. Choose
  a learner to grade their work; a learner already started opens again."; the list is empty ("Nothing here! No work
  was handed in yet."). Choose **Daniel Okafor** and click **Sign Off**. End frame: the grading page "Daniel
  Okafor, Attempt 1".
- **so-2** The first card is **Sign-off**, with "A sign-off: the learner hands nothing in. Grade the work you saw
  them do." On the **Grade** card: **Points** `9` (hint "Out of 10."), **Feedback** `Right extinguisher, good
  stance. Aim lower at the base of the fire.` Click **Grade**. End frame: "The grade is saved. It counts in the
  course grade." and **Graded: 90%**; there is no Return for Resubmission button.

## 07-automation

Renders: `Views/Items/CourseworkSubmittedEvent.Fields.Edit.cshtml`, `Views/Items/CourseworkGradedEvent.Fields.Edit.cshtml`,
`Views/Shared/CourseworkEventFields.cshtml`, `Views/Items/ReturnCourseworkTask.Fields.Edit.cshtml`
(`Workflows/CourseworkWorkflowActivities.cs`, category **Learning**),
`Views/LearningSubmissionsDeploymentStep.Fields.Edit.cshtml`, `Reports/LearningCourseworkDataSource.cs`.

- **wf-1** Open the workflow **Coursework Follow-Up**, click **Add Event**, category **Learning**: point at
  **Coursework Submitted** and **Coursework Graded**; add **Coursework Graded**. Its editor has the field
  **Coursework** (a multi-select of coursework items). Keep the long hint about the workflow input out of the
  frame, or scrolled past: it lists property names. End frame: the Coursework select open with Hazard Walk Report
  and Extinguisher Practical.
- **wf-2** Click **Add Task**, category **Learning**, **Return Coursework For Resubmission**: the fields
  **Submission id** and **Feedback** ("What the learner should change. Supports Liquid."). Type the Feedback
  `Please add the missing section and hand it in again.`; leave Submission id as the lane must (it takes a Liquid
  value: keep the field out of focus). End frame: the task editor with Feedback filled.
- **dep-1** **Tools**, **Deployments**, open the plan **Learner Records**, **Add Step**, choose **Learning
  coursework submissions** ("Exports coursework submissions and their grades. Learner records hold personal
  data."). The step editor has the hint about the Export learner records permission and the select **Coursework**
  with "Every coursework item" first. End frame: the step editor with the select open.
- **rep-1** Open the Report Builder (Reports), start a report and open its data source list: point at **Learning
  coursework** ("The coursework learners handed in, when, and how it was graded."), choose it and show its fields
  (Learner, Coursework title, Attempt, Status, Late, Handed in, Grade (%), Late penalty (%), Grader, Graded,
  Regrades). End frame: the field list. Building a report is the Report Builder videos.

## Verify on screen

- **how-3**: the permission names under Security, Roles: **Grade the work of every course**, **Override grades**,
  **Export learner records**; and that an Instructor on the course's staff can open Submissions and grade
  (`Controllers/CourseworkGradingController.cs`). If Priya Patel is refused, record `03` and `04` as `admin`
  (then the Earlier grades line reads "75% by admin").
- **sub-1**: seed step 3: the days late are counted from the due date at the time of the hand-in; check Marcus is
  2 days late (20%) and Jamie and Sofia are not marked Late after the due date was moved.
- **g-3**: the percentage shown (6 of 8 points = 75%).
- **g-4**: the wording of the late hint and of the raw-score line; the final score is 80%.
- **g-5**: the notification's subject in the bell, and the Rubric list on the learner's panel.
- **ret-1**: returning ungraded work does not need Override grades; the row's button afterwards (**View**).
- **ret-3**: the names in Earlier grades are display names ("Priya Patel") or user names.
- **so-1**: the Learner list shows active learners of the course by name; **Sign Off** opens the grading page.
- **wf-1**, **wf-2**: the workflow designer's button labels (**Add Event**, **Add Task**) and the activity names
  as listed. The event editor's hint lists input property names (SubmissionId, UserId, ...): do not hold on it.
- **dep-1**: the menu path to deployment plans and the **Add Step** label.
- **rep-1**: the path to the Report Builder's data source list and the feature that offers this data source (it is
  registered with Data Pipelines Core, `Startup.cs` `DataSourcesStartup`). If the list cannot be shown cleanly, make
  this step a slide.

## Docs fixes

- `user-manual/learning/coursework.md`, "Return work or grade it again" and "Sign off work with nothing handed in":
  the buttons read **Return for Resubmission**, **Grade Again** and **Sign Off** on screen (the page has "Return for
  resubmission", "Grade again", "Sign off").
- Same page, Permission row: "Grade assessments" is the permission **Grade the work of every course**
  (`AssessmentPermissions.GradeAssessments`).
- Same page, "Grade work": does not mention the **AI-assisted** badge, the "Other attempts of the learner" card or
  that a returned hand-in cannot be graded until the learner hands in again.
- `modules/learning-coursework.md` / the manual: the workflow events' **Coursework** filter, the task **Return
  Coursework For Resubmission**, the deployment step **Learning coursework submissions** and the data source
  **Learning coursework** should be named in the user manual page (check whether they are; the manual page has no
  section for them).

## Possible bugs

- `Views/CourseworkGrading/Submission.cshtml`: the card "Other attempts of the learner" prints the raw status
  (`@other.Status`: "Submitted", "Graded", "Returned") without localization or the badge wording of the list.
- `Views/Shared/CourseworkEventFields.cshtml`: the hint under **Coursework** lists the workflow input property
  names in running text; a shorter hint with the names in a details block would read better to an administrator.
- `Views/Items/SubmissionRow.Buttons.SummaryAdmin.cshtml`: a returned hand-in shows **View** while the page it
  opens has no form at all (CanGrade is false for Returned): fine, but the Submissions list has no way to see that
  the learner has been notified.
- `Views/CourseworkGrading/Submission.cshtml`: the breadcrumb always starts with **Grading** (Learning.Assessments)
  even when the grader came from the coursework's Submissions page.

## Docs embeds

- `user-manual/learning/coursework.md`: chapters `03` and `04` (`submissions`, `grade`) on "Grade work"; chapter
  `05` (`return`) on "Return work or grade it again"; chapter `06` (`sign-off`) on "Sign off work with nothing
  handed in". The whole-video embed under the introduction is `learning-coursework`.
- `user-manual/learning/grading.md`: chapter `06` (`sign-off`) on "Sign off coursework with nothing handed in".
- `modules/learning-coursework.md`: the whole video after the `learning-coursework` embed; chapter `07`
  (`automation`) on its workflows or deployment section.

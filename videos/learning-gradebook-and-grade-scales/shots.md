# Learning Gradebook and Grade Scales: shot list

Source paths are relative to `src/Modules/CrestApps.OrchardCore.Learning.Assessments/` of CrestApps.OrchardCore
unless they start with another module's name. Routes are relative to the site root. Everything is recorded as
`admin`.

## Site

- **Setup recipe:** Blank, site name **Contoso**, SQLite, user `admin`, time zone Pacific: the Learning site of
  batch `2-13` (`_coverage/W8-seed.md`). Run the recipe **Learning setup** (Tools, Recipes).
- **Features** (Tools, Features):
  - **Learning Assessments** (`CrestApps.OrchardCore.Learning.Assessments`): the Quiz content type, the quiz panel
    of the player, Learning, Grading. It turns on **Surveys** (`CrestApps.OrchardCore.Surveys`), which holds the
    questions, the attempts and the grading page.
  - **Learning Gradebook** (`CrestApps.OrchardCore.Learning.Assessments.Gradebook`): Learning, Gradebook and
    Learning, Grade Scales.
  - On the batch site both are already on: **Learning Coursework** turns them on.
  - Keep **Learning AI** (`CrestApps.OrchardCore.Learning.AI`) and **Surveys AI** off: with them the grading page
    has an AI panel and the checkbox "I used AI help to grade this answer", which belong to other videos.
- No sample recipe seeds a course quiz.
- For chapter 06: **Reports** (the CrestApps reports feature that lists **Quiz Results** and **Item Analysis** of
  Surveys under the Reports menu) and **Deployment** (`OrchardCore.Deployment`).

## Seed data

- **People** (Security, Users; password `Password1!`, email `<user name>@example.com`): Priya Patel `priya.patel`
  (Instructor), Elena Novak `elena.novak` (Training Manager), Jamie Chen `jamie.chen`, Marcus Hill `marcus.hill`,
  Sofia Reyes `sofia.reyes`, Daniel Okafor `daniel.okafor` (Learner).
- **Course** **Workplace Safety Basics** (`SAFE-101`, Open, published) with sections **Getting Started** and **On
  the Floor**, its five lessons (Welcome to the Course, Lifting Safely, Safety Handbook, Report a Hazard, Safety
  Policy) and, from the earlier videos of the batch, the class **Hands-On Fire Drill** and the coursework **Hazard
  Walk Report**. Course staff: Priya Patel under **Instructors**.
- **Enrollments**: Jamie Chen, Marcus Hill, Sofia Reyes and Daniel Okafor, active in Workplace Safety Basics.
- **Safety Basics Quiz** (a Quiz item of Workplace Safety Basics, section On the Floor, published; made on
  camera in `learning-quizzes`). Body: `Three questions on what you learned in this course. You need 70% to pass.`
  Its survey, published as version 1, scoring on, **Pass mark** `70`, **Default points** `1`, **Time to finish**
  `15` minutes, What Respondents See as the Quiz template sets it (score and answers right after, everything after
  the survey closes). Questions, all required, 1 point each:
  1. Single choice `What do you do first when you find a spill on the floor?`: `Walk around it`, `Mark it and
     report it` (right), `Wait for the cleaning crew`, `Cover it with a box`.
  2. Multiple choice `Which of these are part of lifting safely?`: `Bend your knees` (right), `Keep the load close
     to your body` (right), `Twist while you lift`, `Hold your breath`. No partial credit.
  3. Single choice `Where do you find the Safety Handbook?`: `In the break room`, `In the Safety Handbook lesson of
     this course` (right), `At the front desk`.
  Access and Settings: Limits, **In total** `2`, Count **Completed responses**, **Recognize respondents by** Their
  user account; no Opens or Closes. Quiz card: no access code, **Honor statement** `I will take this quiz on my
  own.`, **The quiz grade is** The highest score. Course item card: **Completed** When the learner passes,
  **Counts toward the course grade** ticked, **Weight** `1`.
- **Incident Response Quiz** as in `learning-grading/shots.md`, counting toward the course grade, Weight `1`.
- **Hazard Walk Report** (coursework) counting toward the course grade, Weight `1`.
- **Grade categories** on the course editor of Workplace Safety Basics (card **Grade categories**): `Quizzes`,
  Weight `60`, Drop lowest `1`; `Coursework`, Weight `40`, Drop lowest `0`. On each quiz's Course item card choose
  **Grade category** Quizzes; on Hazard Walk Report choose Coursework. Publish the course and the items.
- **Results** when recording (from the earlier videos; add what is missing off camera):

  | Learner | Safety Basics Quiz | Incident Response Quiz | Hazard Walk Report |
  | --- | --- | --- | --- |
  | Jamie Chen | 100%, passed | no attempt | graded |
  | Marcus Hill | not passed (his best attempt) | no attempt | graded, late |
  | Sofia Reyes | attempt it off camera: 100% | 100%, passed | graded |
  | Daniel Okafor | attempt it off camera: 66.7%, not passed | 60%, passed | waits or graded |

  The exact percentages need not match: the narration names no number.
- **Grade scale** **Pass or Fail** (Learning, Grade Scales): bands `50` Pass (Passes ticked) and `0` Fail (not
  ticked).

Made on camera: the grade scale **Letter Grades** with the bands the form proposes.

## 03-scales

Renders: `Views/GradeScales/Index.cshtml`, `Views/GradeScales/Edit.cshtml`, `Views/GradeScaleGeneral.Edit.cshtml`,
`Views/GradeScaleBands.Edit.cshtml`, `Views/Items/GradeScale.*.cshtml` (`Controllers/GradeScalesController.cs`,
`Drivers/GradeScaleEditDisplayDriver.cs`: cards **General** and **Bands**).

- **gs-1** Click **Learning**, **Grade Scales** (`/Admin/learning/grade-scales`): Pass or Fail is listed. Click
  **Add a Grade Scale** (`/Admin/learning/grade-scales/new`, title "New Grade Scale"). Card **General**, **Name**:
  `Letter Grades`. End frame: the name typed.
- **gs-2** Card **Bands**: the columns **From (%)**, **Grade**, **Passes** with the rows 90 A, 80 B, 70 C, 60 D
  (ticked) and 0 F (not ticked), then an empty row. Untick **Passes** on the D row. End frame: the table.
- **gs-3** Highlight the hint "Each band runs from its percentage up to the next band. The lowest band starts at
  0%. Leave a row empty to remove it." Click **Save**. End frame: the list with "The grade scale is saved."
- **gs-4** On the list (columns **Name**, **Bands**, **Actions**): Letter Grades with the band tags "A 90%+" to "F
  0%+" (D and F greyed), Pass or Fail with "Pass 50%+" and "Fail 0%+". Point at **Edit** and **Delete** of a row;
  click Delete to show "Delete this grade scale?" and cancel. End frame: the list.

## 04-gradebook

Renders: `Views/Gradebook/Index.cshtml` (`Controllers/GradebookController.cs`, `ViewModels/GradebookViewModels.cs`).

- **gb-1** Click **Learning**, **Gradebook** (`/Admin/learning/gradebook`): "Choose a course to see its learners
  and their grades." Open the first select (**Choose a course**) and choose **Workplace Safety Basics**. The table:
  **Learner** with the enrollment number under each name; a column for Safety Basics Quiz, Incident Response Quiz
  and Hazard Walk Report, each with "weight 1" and its category. End frame: the table.
- **gb-2** Highlight Marcus Hill's Safety Basics Quiz score in red and a dash in the Incident Response Quiz column.
  End frame: those cells.
- **gb-3** Move to the columns **Quizzes** ("weight 60") and **Coursework** ("weight 40"), then **Course grade**.
  End frame: the right side of the table.
- **gb-4** Highlight a struck-through quiz score with the tag **dropped** (a learner with two quiz scores: Sofia
  Reyes or Daniel Okafor); hover it for the tooltip "One of the lowest scores of its category, left out of the
  category score." End frame: the cell.
- **gb-5** Open the second select (it reads **Percentages**) and choose **Letter Grades**: the cells read like "A
  (100%)". Then choose **Pass or Fail** for a moment, and back to Letter Grades. End frame: the table in letters.
- **gb-6** Hold on the whole table. End frame: the gradebook.

## 05-counts

Renders: `CrestApps.OrchardCore.Learning/Views/CourseItemPart.Edit.cshtml`, `Views/Shared/GradeCategoryRow.cshtml`
(the course editor's Grade categories card).

- **ct-1** Click **Learning**, **Courses**, **Workplace Safety Basics**, edit **Safety Basics Quiz**. On the
  **Course item** card highlight **Counts toward the course grade** (ticked), **Weight** `1` and **Grade category**
  Quizzes with its hint. End frame: the Grade part of the card.
- **ct-2** Go back to the course editor and scroll to the **Grade categories** card: the rows Quizzes 60, drop 1,
  and Coursework 40. End frame: the card.

## 06-reports

Renders: `CrestApps.OrchardCore.Surveys/Reports/SurveyScoresReport.cs` ("Quiz Results"),
`SurveyItemAnalysisReport.cs` ("Item Analysis"), `Views/SurveyReportFilter.Edit.cshtml`;
`Views/LearningGradeScalesDeploymentStep.Fields.Edit.cshtml`, `.Summary.cshtml`, `.Thumbnail.cshtml`
(`Deployments/LearningGradeScalesDeploymentStepDisplayDriver.cs`).

- **rp-1** Click **Reports**, **Quiz Results**. In the filter choose **Survey** Safety Basics Quiz and run the
  report: the spread of scores, the passed count, and the rows per person. End frame: the report.
- **rp-2** Click **Reports**, **Item Analysis**, the same survey: one row per question with its difficulty and
  discrimination. End frame: the report.
- **rp-3** Open the deployment plans (Tools, Deployments), open or create the plan `Learning setup`, click **Add
  Step** and point at the tile **Learning grade scales** ("Exports the grade scales used by quizzes and the
  gradebook."). Add it: the step reads "Every grade scale with its bands."; its editor has only the hint "Exports
  every grade scale with its bands. A scale keeps its id, so importing it again updates it." End frame: the plan
  with the step.

## Verify on screen

- **gs-2**: that an empty row follows the five bands (the editor keeps at least six rows).
- **gb-1**: the enrollment number under each name and the order of the item columns (the outline's order).
- **gb-2**: an item with no result shows a dash, though an unfinished item counts as 0 in the course grade.
- **gb-4**: which score is dropped with **Drop lowest** `1` on Quizzes. If no learner has two quiz scores when
  recording, add the missing attempt off camera first.
- **ct-1**, **ct-2**: the labels of the course editor's Grade categories card (**Category**, **Weight**, **Drop
  lowest**) belong to the course videos; check them.
- **rp-1**, **rp-2**: the Reports menu path, the feature that must be on, that a course quiz's survey can be chosen
  in the **Survey** filter ("Choose a survey"), and the column names of both reports (W9's screens).
- **rp-3**: the menu path of deployment plans and the **Add Step** label.

## Docs fixes

- `user-manual/learning/grading.md`, "Gradebook and grade scales": two sentences only. It does not describe the
  bands (**From (%)**, **Grade**, **Passes**), the proposed A to F bands, the rule that bands must reach 0%, the
  gradebook's columns (items with weight and category, category columns, **Course grade**), the **dropped** tag,
  the scale select (**Percentages** or a scale), who sees which courses, or the limit of 500 enrollments.
- `grading.md` says a category's score is "the mean of its items"; `courses.md` says "the weighted mean". The
  gradebook shows item weights, so the second is right.
- `grading.md` and `modules/learning-assessments.md`: the deployment step **Learning grade scales** has no
  user-facing mention.

## Possible bugs

- The gradebook shows only the first 500 enrollments of a course, with no paging, search or export.
- The scale chosen in the gradebook is not remembered, and a course has no scale of its own: every visit starts on
  **Percentages**.
- Column sub-labels and the tag are lower case ("weight 1", "dropped") against Title Case elsewhere in the admin.
- A learner with no result shows a dash while the course grade counts the item as 0; the table gives no hint.
- Deleting a grade scale asks only "Delete this grade scale?".
- The proposed bands tick **Passes** for D (60%), whatever the course's pass mark is.

## Docs embeds

- `user-manual/learning/grading.md`: chapters `scales` and `gradebook` on "Gradebook and grade scales"; chapter
  `reports` on "Quiz reports".
- `modules/learning-assessments.md`: the whole video on the section about the gradebook.

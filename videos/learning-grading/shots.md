# Learning Grading: Grade Quiz Answers and Change Scores: shot list

Source paths are relative to `src/Modules/CrestApps.OrchardCore.Learning.Assessments/` of CrestApps.OrchardCore
unless they start with another module's name. Routes are relative to the site root.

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
- **Permissions** (`AssessmentsPermissionsProvider.cs`): **Grade the work of every course**, **Override grades**,
  **Manage grade scales**; Administrators hold all three. Priya Patel grades as an **Instructor** of the course
  (the menu item then asks for **Manage the courses you teach**, which the Instructor role of the **Learning
  roles** recipe holds).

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
- From `learning-quiz-attempts-and-accommodations`: the attempts of Jamie Chen (100%, passed) and Marcus Hill (two,
  not passed) on Safety Basics Quiz.
- **Incident Response Quiz** (a second Quiz item of Workplace Safety Basics, section On the Floor, published;
  made off camera the way `learning-quizzes` shows). Its survey, published: **Pass mark** `60`, no time limit,
  **In total** `1` attempt. Questions:
  1. Single choice `Who do you tell first about an injury at work?`: `A coworker`, `Your supervisor` (right),
     `Nobody, if it is small`; 1 point.
  2. Long text `Describe what you do when you find a blocked fire exit.`; **Points** `4`; **Guidance for graders**
     `Looks for three actions: clear it if that is safe, report it, check it again later. 4 points for all three,
     2 for two.`
  Quiz card: no access code, no honor statement, The highest score. Course item: When the learner passes, Counts
  toward the course grade, Weight `1`.
- **Attempts that wait** (off camera, each signed in as the learner): **Sofia Reyes**: question 1 `Your
  supervisor`; essay `I move the boxes out of the way if I can do it safely, tell my supervisor, and come back
  later to check that the exit is still clear.` **Daniel Okafor**: question 1 `Your supervisor`; essay `I report
  it to my supervisor.` Both panels then read **Waiting for a grader**.
- **One coursework hand-in that waits**: Daniel Okafor's hand-in of **Hazard Walk Report** (hand it in off camera
  if the coursework videos left none waiting), so the Grading list shows both kinds of work.

## 03-list

Renders: `Views/Grading/Index.cshtml`, `Views/GradingQueueRow.SummaryAdmin.cshtml`,
`Views/Items/GradingQueueRow.*.cshtml` (`Controllers/GradingController.cs`, `Navigation/AssessmentsAdminMenu.cs`;
rows come from `QuizResponseGradingQueueSource` and Coursework's `SubmissionGradingQueueSource`). Signed in as
`priya.patel`.

- **ls-1** Click **Learning**, **Grading** (`/Admin/learning/grading`). Three rows: Sofia Reyes and Daniel Okafor
  with the work **Incident Response Quiz**, and Daniel Okafor with **Hazard Walk Report**. Move across the columns
  **Learner**, **Work**, **Submitted**, **Actions**. End frame: the list.
- **ls-2** Highlight the number under Sofia Reyes's name and the **Grade** button of her row; click it. End frame:
  the grading page.

## 04-grade

Renders: `CrestApps.OrchardCore.Surveys/Views/SurveyGrading/Grade.cshtml`
(`Controllers/SurveyGradingController.cs`, route `/Admin/surveys/grading/{responseId}`).

- **gr-1** The title reads "Grade ..." with the response's number. Highlight the **Response** card: **Survey**
  Incident Response Quiz, **Respondent** Sofia Reyes, **Completed**, **Score**. End frame: the card.
- **gr-2** Scroll to the essay question: the badge **Needs grading**, the **Answer**, the **Guidance**. **Points**:
  `4` (beside it "of 4"). **Comment**: `All three actions, in the right order.` End frame: the question filled.
- **gr-3** Scroll to question 1: its **Points** box shows `1` and is read-only for Priya Patel. End frame: that
  question.
- **gr-4** Card **Feedback**, **Overall feedback**: `Clear and complete. Well done.` Click **Save Grades**. The
  page that follows says "The response has been graded." End frame: that page.
- **gr-5** Sign in as `sofia.reyes`, open **Incident Response Quiz** in the player: the attempt row reads "100%"
  with the badge **Passed**, and the outline marks the quiz done. End frame: the panel.

## 05-change

Renders: `CrestApps.OrchardCore.Surveys/Views/SurveyGrading/Grade.cshtml` (cards **Change the Total Score**, the
score-again card, **Score History**). Signed in as `admin`.

- **ch-1** Click **Learning**, **Grading**, **Grade** on Daniel Okafor's Incident Response Quiz row. Scroll past the
  questions: the cards **Change the Total Score** and the one with the **Score Again** button show because `admin`
  has Override grades; the Points box of question 1 is editable. End frame: the two cards.
- **ch-2** In **Change the Total Score**: the score field (label "New score") `3`, **Reason** `Half credit for the
  essay after a second reading.`; highlight "The reason is kept in the score history." Click **Change Score**
  ("The score has been changed."). End frame: the page with the notice.
- **ch-3** In the other card highlight "Scores the response again with the key of its version. Grader scores are
  kept.", type the **Reason** `Checked against the key.` and click **Score Again** ("The response has been scored
  again."). End frame: the page with the notice.
- **ch-4** Scroll to **Score History**: the rows of the two changes with their reasons. End frame: the card.
  (The Needs review flag is described, not shown: it is in `learning-enrollment-changes`.)

## 06-void

Renders: `CrestApps.OrchardCore.Surveys/Views/SurveyResponses/Index.cshtml`,
`Views/Items/SurveyResponse.ActionsMenu.SummaryAdmin.cshtml`, `Views/Items/SurveyResponse.Status.SummaryAdmin.cshtml`.
Signed in as `admin`.

- **vd-1** Click **Learning**, **Courses**, **Workplace Safety Basics**, edit **Safety Basics Quiz**, click
  **Attempts**. Open the **Actions** menu of Marcus Hill's first attempt and click **Void**: the dialog **Void
  Response**, "Void this response? It stays in the list but is left out of results." Confirm with **Void**. End
  frame: the list with the row tagged **Voided**.
- **vd-2** Open the Actions menu of the same row again and point at **Delete** (dialog "Delete this response? This
  cannot be undone."); cancel. End frame: the list, nothing deleted.

## Verify on screen

- **ls-1**: that Priya Patel (Instructor on the course staff, role Instructor) sees **Learning**, **Grading** and
  the three rows; the order is oldest first.
- **gr-3**: the read-only Points box for a grader without Override grades. If Priya Patel cannot open the page at
  all (it may also ask for **Grade survey responses**), record `03-list` and `04-grade` as `admin` and say in
  `DONE.md` that the box was editable.
- **gr-4**: where **Save Grades** lands: the code redirects to the Surveys list "Grading: Incident Response Quiz",
  whose empty text says course quiz attempts are not listed there (see "Possible bugs").
- **gr-5**: the essay at 4 of 4 plus question 1 gives 5 of 5, 100%.
- **ch-1**: that the two cards show on an attempt that is not graded yet. Otherwise grade Daniel Okafor's essay
  first (2 points) and open the page again by its address `/Admin/surveys/grading/{responseId}`: no link leads to
  the grading page of a graded attempt.
- **ch-2**: whether Change Score on an attempt that still waits marks it graded; the label of the score field
  ("New score"). **ch-3**: Score Again keeps the changed total or restores the computed one; narrate what shows.
- **vd-1**: the menu item reads **Void** and the tag **Voided**; whether Marcus Hill's panel then counts the
  attempt.

## Docs fixes

- `user-manual/learning/grading.md`: buttons are Title Case on screen: **Save Grades**, **Score Again**, **Change
  Score**.
- `grading.md` says to void an attempt "with a reason": the Void dialog asks for no reason.
- `grading.md` says "open the survey's **Responses**": from a course the way there is the quiz's **Attempts**
  button.
- `grading.md` names "**Regrade versions** (in the survey's menu)": the page is titled **Score Versions Again**.
- `grading.md` does not describe the columns of the Grading list (Learner, Work, Submitted) or that a grader never
  sees their own work.
- `grading.md`, Permission row: "Grade survey responses to grade quiz answers" and "a course's graders,
  instructors and assistants grade the quizzes of their own course without it" read as a contradiction; say which
  applies when.

## Possible bugs

- After **Save Grades** on a course quiz attempt, the grader lands on the Surveys list "Grading: <quiz>", not on
  Learning, Grading; that list's empty text says "Responses another module grades on its own page, such as course
  quiz attempts, are not listed here."
- The breadcrumb of the grading page leads to Surveys' Grading, which course staff may not be allowed to open.
- No link leads to the grading page of an attempt that is already graded (the Responses list and a response's
  page have only **View**), so **Change the Total Score** and **Score Again** can be reached only while the attempt
  waits, or by its address.
- The Grading list has no filter by course or by kind of work, and no search.
- The Void dialog takes no reason, while every other grade change asks for one.

## Docs embeds

- `user-manual/learning/grading.md`: the whole video under the introduction; chapter `grade` on "Grade a quiz
  attempt"; chapters `change` and `void` on "Regrade or void a quiz attempt".
- `modules/learning-assessments.md`: chapter `list` on the section about the grading list.

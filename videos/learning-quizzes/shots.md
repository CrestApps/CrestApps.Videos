# Learning Quizzes: Add a Quiz to a Course: shot list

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

## Seed data

- **People** (Security, Users; password `Password1!`, email `<user name>@example.com`): Priya Patel `priya.patel`
  (Instructor), Elena Novak `elena.novak` (Training Manager), Jamie Chen `jamie.chen`, Marcus Hill `marcus.hill`,
  Sofia Reyes `sofia.reyes`, Daniel Okafor `daniel.okafor` (Learner).
- **Course** **Workplace Safety Basics** (`SAFE-101`, Open, published) with sections **Getting Started** and **On
  the Floor**, its five lessons (Welcome to the Course, Lifting Safely, Safety Handbook, Report a Hazard, Safety
  Policy) and, from the earlier videos of the batch, the class **Hands-On Fire Drill** and the coursework **Hazard
  Walk Report**. Course staff: Priya Patel under **Instructors**.
- **Enrollments**: Jamie Chen, Marcus Hill, Sofia Reyes and Daniel Okafor, active in Workplace Safety Basics.

Made on camera: the quiz **Safety Basics Quiz** with these values (the next videos rely on them):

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

## 03-add

Renders: `Views/QuizPart.Edit.cshtml` (`Drivers/QuizPartDisplayDriver.cs`); the content type is defined in
`Migrations/AssessmentsMigrations.cs` (display name "Quiz", parts Title, HtmlBody, Quiz, Course item).

- **add-1** Click **Learning**, **Courses**, open **Workplace Safety Basics**; in its list of items create a
  **Quiz** (the same create control the coursework video uses). **Title**: `Safety Basics Quiz`. Body: `Three
  questions on what you learned in this course. You need 70% to pass.` End frame: title and body typed.
- **add-2** Scroll to the **Quiz** card: it shows only the hint "Save the quiz first: saving creates its survey,
  where you add the questions, the time limit, the attempts and the pass mark." and the select **The quiz grade
  is**. Click **Save Draft**. End frame: the editor after saving.
- **add-3** On the **Quiz** card highlight the **Questions** row: the status badge (Draft), the badge "2 questions"
  and the warning "Learners can attempt the quiz once its survey is published. Add the questions, then publish them
  in the designer." Then the four buttons **Edit Questions**, **Attempts and Window**, **Accommodations**,
  **Attempts** and the hint under them. End frame: the Quiz card.

## 04-questions

Renders: `CrestApps.OrchardCore.Surveys/Views/SurveyDesigner/Design.cshtml`, `_SurveyOutline.cshtml`,
`_SurveyQuestionEditor.cshtml`, `Views/SurveyQuestionCommon.Edit.cshtml`, `Views/SurveyScoring.Edit.cshtml`
(route `/Admin/surveys/{id}/design`). The starting questions come from the **Quiz** survey template
(`CrestApps.OrchardCore.Surveys/Migrations/survey-templates.recipe.json`): "Which planet is known as the red
planet?" (single choice) and "Which of these are prime numbers?" (multiple choice), pass mark 70.

- **q-1** Click **Edit Questions**. In the **Pages and Questions** outline click the first question. In the
  **Editor**, replace **Text** with `What do you do first when you find a spill on the floor?` and the four choices
  with `Walk around it`, `Mark it and report it`, `Wait for the cleaning crew`, `Cover it with a box`. End frame:
  the question with its choices.
- **q-2** On the question's **Scoring** card, under **Right answers**, tick `Mark it and report it`. Click **Save
  Question** ("Saved." shows). Point at the second sample question and at **Delete** in its menu without deleting.
  End frame: the saved question.
- **q-3** Click **Add a Question**: the picker shows the groups Choice, Text, Number, Rating, Grid, Date, Content,
  Files, Quiz, Advanced. Point at a choice type and at the long text type, then **Close** the picker. End frame:
  the designer.
- **q-4** Point at the plus menu of the page in the outline where a question pool is added (see "Verify on
  screen"). Do not add one. End frame: the outline.
- Off camera before `05-scoring`: change the second question into `Which of these are part of lifting safely?`
  with its four choices and two right answers, add the third question, and **Save Draft**.

## 05-scoring

Renders: `CrestApps.OrchardCore.Surveys/Views/SurveyDefinitionScoring.Edit.cshtml`,
`SurveyDefinitionReview.Edit.cshtml`, `SurveyDefinitionTimeLimit.Edit.cshtml`
(`Drivers/SurveyDefinitionScoringDisplayDriver.cs`: tab **Scoring**, cards **Scoring**, **What Respondents See**,
**Time Limit**), `Views/SurveyDesigner/Publish.cshtml`.

- **sc-1** In the designer scroll to **Survey Settings**, open the **Scoring** tab. Highlight **Score responses**
  (ticked) and **Pass mark** (`70`). End frame: the Scoring card.
- **sc-2** Scroll to **What Respondents See**: the rows Score, Their answers, Right answers, Answer feedback,
  General feedback against the columns While answering, Right after, Later, while open, After the survey closes.
  Leave them. End frame: the grid.
- **sc-3** In **Time Limit**, **Time to finish**: `15` (minutes). Highlight **Submit unfinished responses when
  time runs out** (ticked). End frame: the card.
- **sc-4** Click **Save and Publish**. On the **Publish** page point at **First Version** ("Publishing makes the
  first version. ..."), then click **Publish Version 1**. End frame: the page after publishing.

## 06-quiz

Renders: `Views/QuizPart.Edit.cshtml`; `CrestApps.OrchardCore.Learning/Views/CourseItemPart.Edit.cshtml`.

- **set-1** Click **Learning**, **Courses**, **Workplace Safety Basics**, edit **Safety Basics Quiz**. On the
  **Quiz** card the badges read Open, "3 questions", "Version 1". Highlight **Access code** and its hint "A code
  learners enter to start an attempt, such as one given out in an exam room. After five wrong codes in fifteen
  minutes, a learner waits fifteen minutes." Leave it empty. End frame: the field.
- **set-2** **Honor statement**: `I will take this quiz on my own.` Highlight "The access code and honor statement
  apply as soon as you save, even when you save a draft." End frame: the statement typed.
- **set-3** Open **The quiz grade is** and point at **The highest score**, **The average score**, **The first
  attempt**, **The latest attempt**; leave the first. End frame: the open select.
- **set-4** On the **Course item** card: **Completed** shows **When the learner passes**. Tick **Counts toward the
  course grade**, **Weight** `1`. End frame: the Grade part of the card.
- **set-5** Scroll back to the Quiz card (no warning shows for this quiz; the narration describes the two
  warnings). Place the quiz in section **On the Floor** as the course videos show, and click **Publish**. End
  frame: the published quiz.

## 07-attempts

Renders: `CrestApps.OrchardCore.Surveys/Views/Surveys/Access.cshtml`, `SurveyAccessLimits.Edit.cshtml`,
`SurveyAccessSchedule.Edit.cshtml`, `SurveyAccessAnonymity.Edit.cshtml`;
`CrestApps.OrchardCore.Learning/Views/SurveyCourseGrade.Edit.cshtml` (`Drivers/SurveyCourseGradeDisplayDriver.cs`).

- **att-1** Edit the quiz again and click **Attempts and Window** (`/Admin/surveys/{id}/access`, title **Access
  and Settings**). In the **Limits** card, **In total**: `2` (hint "For quizzes, the number of attempts."). End
  frame: the field.
- **att-2** Highlight **Wait between responses** (minutes; leave empty). Scroll to the **When** card: **Opens**
  and **Closes**; leave both empty. End frame: the When card.
- **att-3** Scroll to the **Anonymity** card: the blue notice "The course item of this survey counts toward the
  course grade. If you make the survey anonymous, it records only that the learner completed it, with no score,
  and the item leaves the course grade." Click **Save**. End frame: the saved page.

## Verify on screen

- **add-1**: the create control of the course's list of items and that **Quiz** is offered there; the label of the
  body field.
- **add-3**: the status badge prints the survey's status as stored (expected `Draft`, then `Open` after
  publishing); whether "Unpublished changes" shows right after the first save.
- **q-1**, **q-2**: how choices are edited in the designer and that the Scoring card lists them under **Right
  answers**; the designer is W9's (`surveys-designer-pages-and-questions`, `surveys-quizzes`).
- **q-4**: where a question pool is added (the outline shows "Question pools" on a page and "In a question pool"
  on a question; the question editor has a **Question pool** select). If no control adds a pool from the outline,
  show the **Question pool** select of a question instead.
- **sc-4**: that **Save and Publish** leads to the Publish page and the button reads "Publish Version 1".
- **set-4**: which completion options a quiz offers besides **When the learner passes**, and that the Course item
  card of a quiz has no **Pass mark (%)** field (it is hidden when the item decides passing itself).
- **att-3**: the notice shows only when the quiz already counts toward the course grade (set in `06-quiz`).

## Docs fixes

- `user-manual/learning/quizzes.md`: buttons are Title Case on screen: **Edit Questions**, **Attempts and
  Window**, **Accommodations**, **Attempts**, **Start the Quiz**, **Attempt Again**.
- `quizzes.md` does not mention the **Access code** and **Honor statement** fields of the Quiz card, the
  **Attempts and Window** and **Attempts** buttons, or that the designer starts with the two sample questions of
  the Quiz template, which must be replaced.
- `quizzes.md` step 4 says "In the designer's settings, set the Scoring ... and when learners may review": name
  the **Scoring** tab and its cards **What Respondents See** and **Time Limit**.
- `quizzes.md` says the quiz is added from "the course outline"; it is created in the course's list of items and
  then placed in the outline.

## Possible bugs

- The quiz card prints "{0} questions" for every count ("1 questions").
- The status badge on the quiz card prints the stored status value, not a localized label.
- A quiz starts with two sample questions about planets and prime numbers; an author who publishes without
  looking gives learners those questions. A quiz made from a course might start empty.
- The Quiz card's hint says "the time limit, pass mark, review options and question pools are the survey's own
  settings", but no button leads to those settings: they are at the bottom of the designer behind **Edit
  Questions**.

## Docs embeds

- `user-manual/learning/quizzes.md`: the whole video under the introduction; chapter `add` to `settings` on "Add
  a quiz to a course".
- `modules/learning-assessments.md`: the whole video under the introduction.

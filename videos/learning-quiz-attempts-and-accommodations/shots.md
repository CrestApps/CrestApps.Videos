# Learning Quizzes: Attempts, Review and Accommodations: shot list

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
- **Audit Trail** is not needed; the docs say an accommodation is recorded there (not shown).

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
- **Marcus Hill's first attempt** (off camera, signed in as `marcus.hill`): start Safety Basics Quiz, accept the
  statement, answer question 1 right and questions 2 and 3 wrong, submit: 33.3%, Not passed. He has 1 attempt left.
- Jamie Chen has not attempted the quiz and has completed the lessons before it, so the outline lets him open it.

## 03-start

Renders: `Views/QuizPart.Learner.cshtml` (`Drivers/QuizPartLearnerDisplayDriver.cs`), inside the course player
`CrestApps.OrchardCore.Learning/Views/Learner/Play.cshtml`. Signed in as `jamie.chen`.

- **st-1** Open **My learning**, the course **Workplace Safety Basics**, and in the player the item **Safety Basics
  Quiz** (`/learning/courses/{courseId}/play/{itemId}`). Highlight the line above the form: "15 minutes", "Pass
  mark 70%", "2 attempts left". End frame: the quiz panel.
- **st-2** Highlight the statement "I will take this quiz on my own." and tick **I accept this statement**. Click
  **Start the Quiz**. End frame: the first page of questions (`/s/r/{responseId}`).

## 04-take

Renders: `CrestApps.OrchardCore.Surveys/Views/SurveyRunner/Respond.cshtml`, `Views/SurveyPage.Respond.cshtml`,
`Views/SurveyRunner/Done.cshtml`.

- **tk-1** Highlight the timer "Time left:" with the minutes counting down, and the three questions. End frame:
  the page with the timer.
- **tk-2** Choose `Mark it and report it`; tick `Bend your knees` and `Keep the load close to your body`; choose
  `In the Safety Handbook lesson of this course`. Click **Submit**. End frame: the last page.
- **tk-3** Highlight "Your score: 3 of 3 (100%)" and the **Passed** badge, then the button that leads back (label
  **Continue** unless the course gives it another text). Click it. End frame: the course player on the quiz.

## 05-review

Renders: `Views/QuizPart.Learner.cshtml`; `CrestApps.OrchardCore.Surveys/Views/SurveyRunner/Review.cshtml`,
`Views/SurveyControl.Review-*.cshtml`.

- **rv-1** As `jamie.chen`, on the quiz in the player: the table with the columns **Attempt**, **Ended**,
  **Score** and the **Review** link: row 1, the date and time, "100%" with the badge **Passed**. Highlight the
  quiz marked done in the outline and "1 attempts left". End frame: the panel and the outline.
- **rv-2** Click **Review** (`/s/r/{responseId}/review`): "Your score: 3 of 3 (100%)" and his answers. End frame:
  the review page.
- **rv-3** Sign in as `marcus.hill`, open the quiz in the player: row 1 "33.3%" with the badge **Not passed**, "1
  attempts left", the statement and the button **Attempt Again**. End frame: the panel.
- **rv-4** Tick **I accept this statement**, click **Attempt Again**, then go back to the course without
  answering (the browser's back, or My learning and the course): the table has a second row **In progress** and
  the button reads **Continue Your Attempt**. End frame: the panel with the open attempt.
- Off camera before `06-accommodations`: as `marcus.hill`, **Continue Your Attempt**, answer two questions wrong
  and submit (not passed). The panel then has two rows, no attempts left and no button.

## 06-accommodations

Renders: `CrestApps.OrchardCore.Surveys/Views/SurveyOverrides/Index.cshtml`, `Grant.cshtml`,
`Views/Items/SurveyOverrideListItem.*.cshtml` (routes `/Admin/surveys/{surveyId}/overrides` and `.../grant`).

- **ac-1** As `marcus.hill`, show the panel for a moment: two attempts, "0 attempts left", no button. Then as
  `admin`: **Learning**, **Courses**, **Workplace Safety Basics**, edit **Safety Basics Quiz**, click
  **Accommodations** on the Quiz card (title "Accommodations: Safety Basics Quiz", empty: "Nothing here! No
  accommodation has been granted for this survey."). End frame: the empty list.
- **ac-2** Click **Grant Accommodation**. Card **Who**: **User name** `marcus.hill` (hint "The person it applies
  to. Leave empty to grant it to an audience."); point at **Audience**. Leave **Limited to record kind** and
  **Record id** empty. End frame: the Who card.
- **ac-3** Card **Accommodation**: **Extra minutes** `10`, **Extra attempts** `1`; point at **Opens** and
  **Closes**, leave them empty. End frame: the card.
- **ac-4** **Reason**: `Fire alarm during the second attempt.` Click **Grant**. The list shows one row with the
  columns **Applies To**, **Accommodation** (tags **Extra time**, **Extra attempts**), **Granted** (when, and
  Granted by `admin`), and the **Revoke** button; point at it, do not click. End frame: the list with the row.
- **ac-5** As `marcus.hill`, open the quiz in the player: "25 minutes" or "15 minutes" as the panel shows it, "1
  attempts left", and **Attempt Again**. End frame: the panel.

## 07-staff

Renders: `CrestApps.OrchardCore.Surveys/Views/SurveyResponses/Index.cshtml`, `Views/SurveyResponsesFilters.cshtml`,
`Views/Items/SurveyResponse.*.cshtml`, `Views/SurveyResponses/Details.cshtml`.

- **al-1** As `admin`, on the quiz editor click **Attempts** (`/Admin/surveys/{id}/responses`, title
  **Responses**): three rows (Jamie Chen's and Marcus Hill's two) with the columns **Response**, **Status**,
  **Started**, the tags Completed, the score, **Passed** or **Not passed** and the version. Open the status filter
  and point at the search box "Search by number". End frame: the list.
- **al-2** Click **View** on Jamie Chen's row (title "Response ..."): the **Summary** card with Survey and
  version, Status, Respondent, Started, Completed, **Statement accepted**, Score and **Passed**; then the
  **Answers** card. End frame: the Summary card.

## Verify on screen

- **st-1**: that the player lets Jamie open the quiz (its section's earlier lessons are complete or the course
  does not force the order); the exact panel line.
- **tk-1**: where the timer sits and how it reads; **tk-3**: the button's label on the last page and that it
  returns to the player.
- **rv-1**: "1 attempts left" after a pass (the count stays while the limit allows another attempt), and the
  outline's done mark.
- **rv-2**: what the review shows right after an attempt with the Quiz template's review settings (score and own
  answers; right answers only after the survey closes).
- **rv-4**: that leaving an attempt keeps it **In progress** and the button reads **Continue Your Attempt**.
- **ac-1**: whether the panel prints "0 attempts left" or drops the line when none is left.
- **ac-5**: whether extra minutes change the "15 minutes" of the panel (the panel prints the survey's time limit;
  the extra minutes may show only on the attempt's timer).
- **al-1**, **al-2**: the Responses list and details are W9's screens; check the column and tag labels.

## Docs fixes

- `user-manual/learning/quizzes.md`: **Start the Quiz** and **Attempt Again** are Title Case on screen;
  **Continue Your Attempt** and the **In progress** state are not mentioned.
- `quizzes.md`, "Give a learner an accommodation": the button is **Grant Accommodation**; the form also has
  **Audience**, **Limited to record kind** and **Record id**, and **Revoke** on the list; none is described.
- `quizzes.md` does not say that the quiz panel asks for the access code and the honor statement, or that the
  **Attempts** button opens the list of attempts.

## Possible bugs

- The panel prints "{0} attempts left" for every count ("1 attempts left").
- Grant Accommodation, opened from a quiz, shows **Limited to record kind** with the hint "Optional, such as
  LearningEnrollment, with the record's id below.": an internal name and a raw id in a form for course staff.
- The accommodation form takes a typed **User name** where the rest of Learning has a people picker.
- The last page of an attempt and the review page are the public survey pages: their only way back to the course
  is the one button of the last page; the review page has no link back to the course.

## Docs embeds

- `user-manual/learning/quizzes.md`: chapters `start` to `review` on "Taking a quiz"; chapter `accommodations` on
  "Give a learner an accommodation".

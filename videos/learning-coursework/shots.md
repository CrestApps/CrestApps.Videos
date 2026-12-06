# Learning Coursework: Work Learners Hand In: shot list

Source paths are relative to `src/Modules/CrestApps.OrchardCore.Learning.Coursework/` of CrestApps.OrchardCore.
Routes are relative to the site root.

## Site

- **Setup recipe:** Blank, site name **Contoso**, SQLite, user `admin`, time zone Pacific: the Learning site of
  batch `2-13` (`_coverage/W8-seed.md`). Run the recipe **Learning setup** (Tools, Recipes).
- **Features for this video** (Tools, Features):
  - **Learning Coursework** (`CrestApps.OrchardCore.Learning.Coursework`): the Coursework and Rubric content types,
    the hand-in panel, the Submissions pages. It turns on **Learning Gradebook** and **Learning Assessments**
    (`CrestApps.OrchardCore.Learning.Assessments` and its Gradebook feature), which add Learning, Grading.
  - **Learner Pages** and Notifications from **Learning setup**.
- No sample recipe seeds coursework.

## Seed data

- **People** (Security, Users; password `Password1!`, email `<user name>@example.com`): Priya Patel `priya.patel`
  (Instructor), Elena Novak `elena.novak` (Training Manager), Jamie Chen `jamie.chen`, Marcus Hill `marcus.hill`,
  Sofia Reyes `sofia.reyes`, Daniel Okafor `daniel.okafor` (Learner).
- **Course** **Workplace Safety Basics** (`SAFE-101`, Open, published) with sections **Getting Started** and **On
  the Floor**, its five lessons (Welcome to the Course, Lifting Safely, Safety Handbook, Report a Hazard, Safety
  Policy) and, from the class videos, the class **Hands-On Fire Drill**. Course staff: Priya Patel under
  **Instructors**.
- **Enrollments**: Jamie Chen, Marcus Hill, Sofia Reyes and Daniel Okafor, active in Workplace Safety Basics.
- A small file for the hand-in, written by the lane: `hazard-walk-photos.pdf` (any one-page PDF the lane makes,
  for example printed from a blank page with the text "Hazard walk, Building 2").

Made on camera: the rubric **Report Rubric**, the coursework **Hazard Walk Report**, Jamie Chen's hand-in.

## 03-rubric

Renders: `Views/RubricPart.Edit.cshtml`, `Views/Shared/RubricCriterionRow.cshtml`
(`Drivers/RubricPartDisplayDriver.cs`).

- **rub-1** Click **Content**, **Content Items**, use the create button and choose **Rubric**. **Title**: `Report
  Rubric`. End frame: the title typed and the **Criteria** card with one empty criterion.
- **rub-2** In the first criterion: **Criterion** `Hazards Found`; **What the grader looks for** `Names at least
  three hazards, with where each one is.` Highlight the hint at the top of the card ("The grader picks one level of
  each criterion. ... Rows without a title are left out."). End frame: both fields filled.
- **rub-3** In the level row type `Excellent` (placeholder "Level, such as Excellent") and **Points** `4`. Click
  **Add a Level** twice: `Good` `2`, `Missing` `0`. Point at the x button of a level (tooltip "Remove the Level").
  End frame: three levels.
- **rub-4** Click **Add a Criterion**: **Criterion** `Actions Proposed`, **What the grader looks for** `Says what
  to do about each hazard, and who should do it.`, levels `Excellent` `4`, `Good` `2`, `Missing` `0`. Point at the
  bin button (tooltip "Remove the Criterion"). Click **Publish**. End frame: the published rubric (or the content
  items list with Report Rubric).

## 04-coursework

Renders: `Views/CourseworkPart.Edit.cshtml` (`Drivers/CourseworkPartDisplayDriver.cs`).

- **cw-1** Click **Learning**, **Courses**, open **Workplace Safety Basics**; in its list of items create a
  **Coursework**. **Title**: `Hazard Walk Report`. **Instructions** (the body): `Walk through your work area and
  write up the hazards you find. Say where each one is and what should be done about it. Add photos if you have
  them.` The Coursework card shows "Save the coursework first; then its submissions are listed here." End frame:
  title and instructions.
- **cw-2** On the **Coursework** card set **Due** to 5:00 PM one week after the recording day. Highlight the hint
  "In your time zone. Work handed in after it is marked late and loses the late penalty below. Empty means no due
  date." End frame: the Due field.
- **cw-3** Open **Learners hand in** and point at "Text or files, or both", "Text only", "Files only", "Nothing: a
  grader signs it off"; leave the first. Highlight the hint about "Nothing". End frame: the open select.
- **cw-4** Tick **Learners may hand the work in again until it is graded**; highlight its hint "The newest hand-in
  replaces the earlier one. A grader can always return work to hand in again." End frame: the ticked box.

## 05-rules

Renders: `Views/CourseworkPart.Edit.cshtml` (cards **Late work** and **Files**).

- **late-1** Card **Late work**: highlight the line "Applies only when the coursework has a due date. A part of a
  day late counts as a whole day." **Late penalty a day (%)**: `10` (hint "The share of the grade late work loses
  for each day late. 0 takes nothing off."). End frame: the field.
- **late-2** **Largest late penalty (%)**: `50`. **Stop taking work after (days)**: `7`; highlight its hint "Whole
  days after the due date; 0 takes no late work. Empty takes late work at any time. Work a grader returns can still
  be handed in again." End frame: the Late work card filled.
- **file-1** Card **Files**: **File types** `.pdf, .docx, .jpg` (hint "Extensions separated by commas, such as
  .pdf, .docx. Empty takes any type."); **Largest file (MB)** `10` (hint "Up to 50 MB on this site."); **Most
  files** `3` (hint "Up to 20 files on this site."). End frame: the Files card.

## 06-grading

Renders: `Views/CourseworkPart.Edit.cshtml` (card **Grading**),
`../CrestApps.OrchardCore.Learning/Views/CourseItemPart.Edit.cshtml`.

- **grade-1** Card **Grading**: open **Rubric** (first option "No rubric: grade out of points") and choose
  **Report Rubric**; highlight the hint "A published rubric the grader picks a level of each criterion from." and
  the field **Out of (points)** with "The points the work is graded out of when it has no rubric." End frame: the
  Grading card.
- **grade-2** Scroll to **Course item: Coursework**: **Completed** reads **When the work is graded**; open it to
  show **When the learner hands in work** and close it unchanged. In the **Grade** card, **Counts toward the
  course grade** is ticked. Click **Publish**. End frame: the saved coursework.

## 07-handin

Renders: `Views/CourseworkPart.Learner.cshtml` (`Drivers/CourseworkPartLearnerDisplayDriver.cs`),
`Controllers/CourseworkSubmissionController.cs`.

- **hand-1** Signed in as `jamie.chen`: `/learning`, open **Workplace Safety Basics** and the item **Hazard Walk
  Report** (`/learning/courses/{courseId}/play/{itemId}`). Under the instructions the panel lists "Due {date}",
  "Late work loses 10% a day, up to 50%", "Closes {date}" and "Up to 3 files, 10 MB each (.pdf,.docx,.jpg)". End
  frame: the panel with the list and the empty form.
- **hand-2** In **Your answer** type `Three hazards in Building 2: a blocked fire exit by dock 4, a frayed cable
  at the packing bench, and a spill kit that is empty. Facilities should clear the exit today.` Under **Files**
  choose `hazard-walk-photos.pdf`. Click **Hand In**. End frame: the notice "Your work was handed in."
- **hand-3** The blue box "Your work is handed in and waits for a grader." with "Handed in {date and time}", the
  heading **What You Handed In** with the text and the file link, and under it the form again with the button
  **Hand In Again**. End frame: all three.
- **hand-4** Off camera cut: as `admin` set the coursework's **Due** to yesterday and save. Signed in as
  `daniel.okafor`, open the item: the list shows the passed due date and, above the form, "The due date has passed.
  Work handed in now is marked late and loses the late penalty." End frame: that warning. (The closed state, "This
  coursework no longer takes work.", is narrated only.)

Off camera afterwards, for `learning-coursework-grading`: follow the order in that package's `shots.md`, "Seed
data" (hand-ins of Sofia Reyes and Marcus Hill, the due date, the sign-off coursework).

## Verify on screen

- **rub-1**, **cw-1**: how the content items list and the course's list of items name their create buttons, and
  that **Rubric** and **Coursework** are offered there.
- **rub-3**: **Add a Level** copies an empty level row under the criterion.
- **file-1**: the site limits read 50 MB and 20 files (`CourseworkOptions`; the hints print the configured values).
- **grade-2**: the card headers "Course item: Coursework" and **Grade**, the preset **When the work is graded**, and
  **Counts toward the course grade** ticked for coursework.
- **hand-1**: the order and wording of the rule list; the file types print without spaces after the commas.
- **hand-3**: with resubmission allowed the form stays under the hand-in with **Hand In Again**.
- **hand-4**: a learner with no hand-in sees the late warning once the due date has passed.
- **how-1**: the Late work, Files and Grading cards are separate cards under the Coursework card.

## Docs fixes

- `user-manual/learning/coursework.md`, "Rubrics": "add its criteria with **Add a criterion**": the buttons read
  **Add a Criterion** and **Add a Level**; the page does not name **Add a Level** or the field **What the grader
  looks for**.
- Same page, "How learners hand in work": "select **Hand in**" and "**Hand in again**" are **Hand In** and **Hand
  In Again** on screen.
- Same page, the Menu row reads "**Content** → **Content Items for rubrics**": the bold runs over "for rubrics";
  it should be **Content** → **Content Items**, for rubrics.

## Possible bugs

- `Views/CourseworkPart.Edit.cshtml`: with **Learners hand in** set to "Nothing: a grader signs it off", the
  **Files** card, the **Late work** card, **Due** and the resubmission checkbox stay editable although nothing is
  handed in. A hint or hiding them would help.
- `Views/CourseworkPart.Learner.cshtml`: the file rule prints the extensions joined by "," with no space
  ("(.pdf,.docx,.jpg)").
- `Views/CourseworkPart.Edit.cshtml`: **Out of (points)** stays editable when a rubric is chosen, where it has no
  effect on the grade.

## Docs embeds

- `user-manual/learning/coursework.md`: the whole video under the introduction; chapter `03` (`rubric`) on
  "Rubrics"; chapters `04` and `06` (`coursework`, `grading-setup`) on "Add coursework"; chapter `05`
  (`late-work`) on "Late work"; chapter `07` (`hand-in`) on "How learners hand in work".
- `modules/learning-coursework.md`: the whole video under the introduction.

# Learning Quizzes: Add a Quiz to a Course

**Feature:** `CrestApps.OrchardCore.Learning.Assessments`

Why a quiz belongs in the course, how the Quiz course item, its scored survey and the Course item card fit
together, and how to set one up: add a Quiz to a course, write its questions in the survey designer, set the pass
mark, what learners may review and the time limit, publish the questions, set the access code, the honor statement
and how attempts combine into the grade, and limit the attempts and the dates. Taking the quiz and accommodations
are the `learning-quiz-attempts-and-accommodations` video; grading is `learning-grading`. The question types and
their answer keys are the Surveys videos (`surveys-quizzes`). No code or configuration files are shown. The title,
description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the Learning site of batch `2-13`, after the class and coursework videos, with fake data only.

1. Blank recipe, site name **Contoso**, the recipe **Learning setup**, then the feature **Learning Assessments**
   (`CrestApps.OrchardCore.Learning.Assessments`; it turns on Surveys). Learning AI and Surveys AI off.
2. Seed of `shots.md`, "Seed data": the six people, the course **Workplace Safety Basics** with its lessons, the
   four enrollments. No quiz exists yet.
3. Snapshot, narrate, and record the clips in order: `03-add`, `04-questions`, `05-scoring`, `06-quiz`,
   `07-attempts`. Between `04-questions` and `05-scoring`, finish the three questions off camera. Keep the end
   state: the next three videos build on it.

The recording session completes this section with what it actually did.

### What the December 2026 recording did

Recorded on the Learning site of batch `2-13` (port 5503) as the fifth of the eight Learning videos, from the end state
of `learning-coursework-grading`, with fake data only. Everything is recorded as `admin`.

- `03-add` adds the Quiz **Safety Basics Quiz** to **Workplace Safety Basics**; `04-questions` opens **Edit Questions** (the
  survey designer), writes question 1 (a single choice, right answer **Mark it and report it**), adds question 2 (multiple
  choice) and opens the page editor. The clip clicks **Save Question** before it ticks the right answer of question 1: the
  **Right answers** list of the question editor keeps showing the old choice names until the question is saved, and an
  answer ticked before that save is not kept (the **Publish** page then warns that the question has no right answer).
- Off camera between `04-questions` and `05-scoring`: question 2 is changed to **Which of these are part of lifting
  safely?** with four choices (the first two right) and question 3 **Where do you find the Safety Handbook?** is added, then
  **Save Draft**. The outline of the designer shows only the type badge of a question (its text is cut off), so the clip
  does not try to read the questions there.
- `05-scoring` turns scoring on (**Pass mark** `70`, **Default points** `1`), shows the card **What Respondents See**, sets
  **Time to finish** `15`, then **Save and Publish** and **Publish Version 1**. The quiz is placed in the section **On the
  Floor** of the outline off camera at the end of the clip (a new item is not in the outline until it is placed).
- `06-quiz` sets the **Honor statement** (`I will take this quiz on my own.`), keeps **The quiz grade is** The highest score,
  **Completed** When the learner passes and **Weight** `1`; `07-attempts` sets **In total** `2` on the Access and Settings page.
- End state kept for the next three videos: the quiz published as version 1, honor statement, 15 minutes, pass mark 70, two
  attempts, counted toward the course grade.
- Checked the finished video with OCR (the on-screen text of every frame): only fake names and example addresses appear;
  no key, token or secret.

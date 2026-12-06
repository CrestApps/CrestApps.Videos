# Learning Grading: Grade Quiz Answers and Change Scores

**Feature:** `CrestApps.OrchardCore.Learning.Assessments`

How work that needs a person is graded: who sees Learning, Grading, the list with quiz attempts and coursework
hand-ins that wait, grading a quiz attempt on the Surveys grading page (answer, guidance for graders, points,
comment, overall feedback), what the learner sees afterwards, changing the total score and scoring an attempt
again with Override grades, the score history, the Needs review flag of an enrollment, and voiding or deleting an
attempt. The coursework grading page is the `learning-coursework-grading` video; the gradebook is
`learning-gradebook-and-grade-scales`. No code or configuration files are shown. The title, description and tags
YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded after `learning-quiz-attempts-and-accommodations`, on the same site, with fake data only.

1. The site of batch `2-13` with **Learning Assessments** and **Learning Coursework** on; Learning AI and Surveys
   AI off.
2. Seed of `shots.md`, "Seed data": the quiz **Incident Response Quiz** with an essay question, the attempts of
   Sofia Reyes and Daniel Okafor that wait for a grader, and one coursework hand-in that waits.
3. Snapshot, narrate, and record the clips in order: `03-list` and `04-grade` as `priya.patel` (the last step of
   `04-grade` as `sofia.reyes`), `05-change` and `06-void` as `admin`, who has Override grades.

The recording session completes this section with what it actually did.

### What the December 2026 recording did

Recorded on the Learning site of batch `2-13` (port 5503) as the seventh of the eight Learning videos, from the end state of
`learning-quiz-attempts-and-accommodations`, with fake data only.

- Seed done off camera with the browser, as `shots.md` lists: **Incident Response Quiz** (question 1 a single choice with
  the right answer **Your supervisor**; question 2 a long text, **Points** `4`, with the **Guidance for graders** of the shot
  list; **Pass mark** `60`; **In total** `1`; no time limit), placed in the section **On the Floor** and counted toward the
  course grade (Weight `1`); the attempts of Sofia Reyes and Daniel Okafor, each signed in as the learner (their panels read
  **0 attempts left**); and Daniel Okafor's hand-in of **Hazard Walk Report**.
- `03-list` and `04-grade` are recorded as `priya.patel`, an Instructor on the course staff; the Grading list shows three rows
  (Sofia Reyes and Daniel Okafor on the quiz, Daniel Okafor on the coursework) and the Points box of the question the site
  already scored (question 1) is read-only for her. `05-change` and `06-void` are recorded as `admin`.
- The grading page also has a checkbox **I used AI help to grade this answer** under each answer, although Learning AI and
  Surveys AI are off; the narration does not mention it.
- **Save Grades** lands on the Surveys list **Grading: Incident Response Quiz** with the notice "The response has been
  graded."; the quiz panel of Sofia Reyes then reads 100% with **Passed**, and the outline marks the quiz done.
- `05-change`: **Change Score** keeps the grading page with a notice; the **Score History** then lists the change. **Score
  Again** restores the computed total, and the history shows it as **ChangeReverted** (3 to 1), so the manual score is lost;
  the clip shows both rows.
- `06-void`: the row menu offers **Void** and **Delete**. **Void** opens the dialog **Void Response**; confirming it opens
  the response's own page, whose Summary reads **Status Voided**; the clip goes back to the list (the **Responses** link of
  the breadcrumb), where the row is tagged **Voided**, and its menu then offers only **Delete**. The clip opens the **Delete
  Response** dialog and cancels it.
- Checked the finished video with OCR (the on-screen text of every frame): only fake names and example addresses appear;
  no key, token or secret.

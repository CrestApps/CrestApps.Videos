# Learning Quizzes: Attempts, Review and Accommodations

**Feature:** `CrestApps.OrchardCore.Learning.Assessments`

What a learner sees of a quiz and how staff change its terms for one person: the quiz panel of the course
player with the time limit, the pass mark and the attempts left, the honor statement and the access code,
answering on the survey page against the clock, the score, the attempts table with Review and Attempt Again, the
states of an attempt, granting and revoking an accommodation (extra minutes, extra attempts, another window), and
the Attempts list and one attempt's page for staff. Setting the quiz up is `learning-quizzes`; grading answers,
changing a score and voiding an attempt are `learning-grading`. No code or configuration files are shown. The
title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded right after `learning-quizzes`, on the same site, with fake data only.

1. The site of `learning-quizzes` with **Safety Basics Quiz** published (15 minutes, pass mark 70, 2 attempts,
   honor statement).
2. Seed of `shots.md`, "Seed data": Marcus Hill's first attempt, not passed, taken off camera.
3. Snapshot, narrate, and record the clips in order: `03-start` and `04-take` as `jamie.chen`, `05-review` as
   `jamie.chen` then `marcus.hill`, `06-accommodations` as `admin` then `marcus.hill`, `07-staff` as `admin`.
   Between `05-review` and `06-accommodations`, finish Marcus Hill's second attempt off camera, not passed.

The recording session completes this section with what it actually did.

### What the December 2026 recording did

Recorded on the Learning site of batch `2-13` (port 5503) as the sixth of the eight Learning videos, from the end state of
`learning-quizzes`, with fake data only.

- Seed done off camera with the browser: Marcus Hill's first attempt (question 1 right, 2 and 3 wrong: 1 of 3, 33.3%, Not
  passed). Between `05-review` and `06-accommodations` his second attempt (the one `05-review` leaves open) was finished with
  every answer wrong (0%, Not passed), so his panel then reads **0 attempts left** with no button.
- `03-start` and `04-take` are recorded as `jamie.chen` (he started the quiz and answered all three questions right: 3 of 3,
  100%, Passed); `05-review` as `jamie.chen`, then `marcus.hill` (cut off camera); `06-accommodations` as `marcus.hill`, then
  `admin`, then `marcus.hill` again; `07-staff` as `admin`.
- The panel prints "1 attempts left" for every count, as the shot list noted. The last page of an attempt has the buttons
  **Safety Basics Quiz** (back to the course, named after the quiz) and **Review Your Answers**; the clip highlights the first.
- Leaving an open attempt: `05-review` clicks **Attempt Again**, then goes back to the course; the panel then lists the attempt
  as **In progress** and the button reads **Continue Your Attempt**.
- The accommodation form is as `shots.md` describes (User name, Audience, Limited to record kind, Record id; Extra minutes,
  Extra attempts, Opens, Closes; Reason). After **Grant** the list shows `marcus.hill`, "10 minutes", "1 attempt", the date,
  `admin` and **Revoke**; the panel of Marcus then counts "1 attempts left" and shows **Attempt Again**. The extra minutes do
  not change the "15 minutes" of the panel.
- The Attempts list (**Responses**) has the three attempts of the quiz at that point; **View** on Jamie Chen's row opens the
  **Summary** card (Survey, Status, Respondent, Started, Completed, Statement accepted, Score) and the **Answers** card.
- Checked the finished video with OCR (the on-screen text of every frame): only fake names and example addresses appear;
  no key, token or secret.

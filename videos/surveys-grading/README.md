# Surveys: grade responses

**Feature:** `CrestApps.OrchardCore.Surveys`

The grading queue under **Surveys > Grading** (and **Grading** in a survey's row menu), the grade page (**Response**, a card per question with **Answer**, **Guidance**, **Points**, **Comment** and **I used AI help to grade this answer**, **Overall feedback**, **Save Grades**), the card **Change the Total Score** (**New score**, **Reason**, **Change Score**, **Score Again**) and **Score History**; notices, permissions and anonymous surveys as slides. Setting points and guidance on a question is in `surveys-quizzes`; **Regrade Versions** and the quiz reports are in `surveys-quiz-results-and-regrading`; the AI score suggestion is in the Surveys AI video. The video shows the admin only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Features: **Surveys** (the rest of the batch also needs Reports and the features listed in `shots.md`).
Recipes: **Surveys: samples**, then `seed-surveys.recipe.json` of the `surveys-responses` package.

Seed data (exact values in `shots.md` of the content package): the users Jamie Chen, Priya Patel, Marcus Hill and Dana Lee each answered **Product knowledge quiz** once, signed in; all four wait in the queue with one question to grade.

Clips, in order: `03-queue`, `04-grade` (grades Jamie Chen: 6 points), `05-change` (on Marcus Hill's response). `restore seeded` before another take: the clips grade and change responses.

### What the December 2026 recording did

- Site: setup recipe **Blank**, site name **Contoso**, Blue admin scheme; features **Surveys**, **Reports**, **Reports (OpenXml)**, **Report Builder**, **User Audiences**, **Admin Dashboard**, **Notifications**; the recipe **Surveys: samples**, then the batch seed `seed-surveys.recipe.json`. The four people (Jamie Chen, Priya Patel, Marcus Hill, Dana Lee, all `@example.com`) signed in and answered the Product knowledge quiz once each, so four responses wait under **Surveys > Grading**.
- `04-grade` grades Jamie Chen's greeting answer (6 points, a comment and an overall feedback) and clicks **Save Grades**; the queue then lists three responses. `05-change` opens Marcus Hill's response (not graded), changes the total from 3 to 4 with a reason, shows the **Score Again** part without clicking it, and ends on **Score History** (its date is the day of the recording, the answers are dated earlier).
- After **Save Grades** the page lands on the grading list of the quiz, not on the grade page.
- Checked the finished video with OCR (the on-screen text of every frame): only fake names, example addresses and the public docs address appear; no key, token or secret.

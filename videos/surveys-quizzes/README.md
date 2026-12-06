# Surveys: build a quiz

**Feature:** `CrestApps.OrchardCore.Surveys`

Why quizzes, where scoring lives, turning it on in **Survey Settings**, **Scoring** (**Score responses**, **Pass mark**, **Default points**, penalties, **Decimals**, **Total score formula**), the **Scoring** card of a question for every kind of key (**Right answers**, **Accepted answers**, **Right number**, **Right pairs**, **Guidance for graders**), attempts in **Access and Settings**, **Limits**, and the score with **Passed** or **Not passed** on the last page. Feedback, the review settings, time limits, score categories and bands are in `surveys-quiz-feedback-time-and-bands`; grading by a person is in the results videos. The video shows the admin and the respondent's pages only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Features: **Surveys**. Run the recipe **Surveys: samples** so the lists are not empty.

Seed data (the exact values are in `shots.md` of the content package): the draft survey **Safety quiz** with six questions and no scoring. Scoring is turned on and the keys are set on camera.

Clips, in order: `03-scoring`, `04-choices`, `05-text`, `06-attempts`, `07-take`. Copy the site's `App_Data` aside after seeding (`snap`) and restore it before another take. `surveys-quiz-feedback-time-and-bands` continues on the quiz as this video leaves it (scored, keys set, published): snap again after the last clip.

What the recording did:

- The site has the **Surveys** feature, the **Surveys: samples** recipe, and the front end in **TheTheme** (the respondent's pages are styled). Before the clips (off camera) the draft **Safety quiz** was made from a recipe: one page **Safety basics** and six questions (single choice, multiple choice, short text, number, matching, long text), scoring off.
- `03-scoring` opens the designer, the **Scoring** tab of **Survey Settings**, ticks **Score responses**, saves the draft, types **Pass mark** `70` and **Default points** `1`, ticks **Take points away for wrong choices**, and points at **Show respondents their score when the review allows**, **Answers are checked**, **Decimals** and **Total score formula**.
- `04-choices` sets question 1's right choice and points at the **Points** boxes of a choice, then question 2: three right choices, **Give part of the points for partly right answers** and a **Penalty for each wrong choice** of `0.5`.
- `05-text` sets the **Accepted answers** of the short text, the **Right number** (`1` with `0` tolerance), the **Right pairs** of the matching question and the **Guidance for graders** of the long text question. Question 6 had its **Points** set to `0` off camera so that the preview response is graded in full and shows a score; this is not narrated.
- `06-attempts` opens **Access and Settings**, **Limits**: **In total** `2` (attempts), **Wait between responses** `10` minutes and **Recognize respondents by** **Their user account**.
- `07-take` clicks **Preview** and answers every question (the answers are right), **Submit**, shows the last page with the score and **Passed**, then **Save and Publish** and **Publish Version 1**. The preview response is left out of results. The quiz stays published (Version 1) for the next video.

# Surveys: quiz feedback, time limits and bands

**Feature:** `CrestApps.OrchardCore.Surveys`

The **Feedback** card of a question (**When right**, **When wrong**, **For any answer**, feedback of a choice), the **What Respondents See** card (five boxes at four moments, and **Totals of all responses**), **Answers are checked** with **One at a time, then locked** and the **Check Answer** button, the **Time Limit** card and **Time on the page**, **Score Categories** and **Score Bands**, and the respondent's review page and **My Surveys**. Turning scoring on and the right answers are in `surveys-quizzes`. The video shows the admin and the respondent's pages only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Features: **Surveys**. Run the recipe **Surveys: samples** so the lists are not empty.

Seed data (the exact values are in `shots.md` of the content package): the quiz **Safety quiz** as `surveys-quizzes` leaves it (scoring on, keys set, published once), or made from the table in `shots.md` when this video is recorded alone.

Clips, in order: `03-feedback`, `04-review`, `05-immediate`, `06-time`, `07-bands`, `08-reviewpage`. Copy the site's `App_Data` aside after seeding (`snap`) and restore it before another take: the clips change the quiz.

## What the recording did

Site: the shared Surveys site left by `surveys-quizzes`, with the front-end theme **TheTheme** enabled so the respondent's pages have their scripts (Check Answer and the timer need them).
Feedback was typed on the first question (**When right**, **When wrong**, **For any answer**) and on one choice; the **What Respondents See** boxes were shown at all four moments. The **Right after** switch was turned on and back off off camera. Time limit: 15 minutes, grace 30 seconds, time on a page 300 seconds. Categories **Fire safety** (`fire`) and **First aid** (`aid`) were added; the second category and the category of the second question were set off camera. Score bands: 90 Excellent, 70 Passed, 0 Try again (bands two and three typed off camera). The quiz was saved with **Save and Publish**, ticking the confirmation for changes that affect answers, which made Version 2.
The response shown on the review page was made off camera through the collector's web link, as `admin`, with the first question wrong (4 of 5, 80%). The band label and message are not displayed to respondents on the review page in this build.

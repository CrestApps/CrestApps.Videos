# Surveys: quiz results and scoring again

**Feature:** `CrestApps.OrchardCore.Surveys` (with `CrestApps.OrchardCore.Reports`)

The **Quiz Results** report (figures, **How scores spread**, **Score categories**, **People**), the **Item Analysis** report (**Difficulty**, **Discrimination**), and **Regrade Versions** in a survey's row menu (page **Score Versions Again**: **Score the responses of**, **With the key of**, **Reason**, **Score Again**), then the result in the report and in a response's **Score History**. Grading single responses is in `surveys-grading`; setting up scoring and the key is in `surveys-quizzes`; publishing versions is in `surveys-publish-and-versions`. The video shows the admin only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Features: **Surveys**, **Reports**.
Recipes: **Surveys: samples**, then `seed-surveys.recipe.json` of the `surveys-responses` package.

Seed data (exact values in `shots.md` of the content package): Jamie Chen, Priya Patel, Marcus Hill and Dana Lee answered version 1 of **Product knowledge quiz** (whose key wrongly marks "One year"); version 2, with the key corrected to "Two years", is published; all four responses are graded (6, 4, 1 and 6 points for the greeting question).

Clips, in order: `03-scores`, `04-items`, `05-regrade`, `06-check`. `05-regrade` changes the scores, so restore the snapshot taken after grading before another take.

### What the December 2026 recording did

- Site: setup recipe **Blank**, site name **Contoso**, Blue admin scheme; features **Surveys**, **Reports**, **Reports (OpenXml)**, **Report Builder**, **User Audiences**, **Admin Dashboard**, **Notifications**; the recipe **Surveys: samples**, then the batch seed `seed-surveys.recipe.json`. Four people signed in and answered the Product knowledge quiz once each (version 1 has the wrong key on the warranty question; version 2 fixes it).
- Off camera, before the clips: the four greeting answers were graded under **Surveys > Grading** (Jamie Chen 6, Priya Patel 4, Marcus Hill 1, Dana Lee 6) with **Save Grades**; no total was changed. Scores with the key of version 1: Jamie and Dana 90%, Priya 63.3%, Marcus 40%.
- `03-scores`: with **Published version** the report shows no scored response (the four responses are on version 1 and version 2 is published), so the clip switches **Versions** to **All versions**. `04-items` uses **All versions** too.
- `05-regrade`: ticks **Version 1**, keeps **With the key of** on **Version 2**, types the reason and clicks **Score Again**; the message "4 responses have been scored again." shows on the quiz's grading list. After it Jamie and Dana read 100%, Priya 73.3%, Marcus 30%.
- `06-check`: the **Score History** of Jamie Chen's response lists the grading line and the regrade line (9 → 10) with its reason. The history dates are the day of the recording. Note that the **Answers** card above it still marks "Two years" as incorrect with the right answer "One year": it prints the key of the response's own version (1), while the score uses the key of version 2.
- Checked the finished video with OCR (the on-screen text of every frame): only fake names, example addresses and the public docs address appear; no key, token or secret.

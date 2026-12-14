# Surveys: read the results

**Feature:** `CrestApps.OrchardCore.Surveys` (with `CrestApps.OrchardCore.Reports`)

The **Results** link of a survey and the **Survey Results** report: the summary figures, the section of each question type (choices, ratings with Net Promoter Score and CSAT, text), the filters and **Compare by**; then **Satisfaction Trend**, **Completion Funnel**, the public **Results** page of a poll, and what an anonymous survey hides. Single responses are in `surveys-responses`; quiz reports in `surveys-quiz-results-and-regrading`; the Survey Responses report and exports in `surveys-responses-report-and-export`. The video shows the admin and one public page: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Features: **Surveys**, **Reports**.
Recipes: **Surveys: samples**, then `seed-surveys.recipe.json` of the `surveys-responses` package.

Seed data (exact values in `shots.md` of the content package): 12 completed and 1 unfinished response to **Store visit survey** (Net Promoter Score 25, CSAT 66.7%), 8 responses to **Lunch poll**, 2 responses to the anonymous sample **Customer satisfaction**.

Clips, in order: `03-open`, `04-questions`, `05-filter`, `06-trend`, `07-funnel`, `08-public`, `09-anonymous`. Nothing is changed on camera, so no restore is needed between takes.

### What the December 2026 recording did

- Site: setup recipe **Blank**, site name **Contoso**, Blue admin scheme; features **Surveys**, **Reports**, **Reports (OpenXml)**, **Report Builder**, **User Audiences**, **Admin Dashboard**, **Notifications**; the recipe **Surveys: samples**, then the batch seed `seed-surveys.recipe.json` (see the folder of `surveys-responses`). The answers are the ones of the shot list: Store visit survey 12 completed responses (Net Promoter Score 25, CSAT 66.7%), one left **In progress** and one **Test** response made with **Preview**; Lunch poll 8 answers (Pizza 4, Tacos 3, Sushi 1); Customer satisfaction 2 answers.
- `05-filter`: with **Published version** the box **Include test responses** adds nothing (the Preview response is stored as version 0); with **All versions** and the box ticked **Started** goes from 13 to 14 and **Completed responses** stays 12. The clip shows both, then restores the defaults. The **Compare by** table is the one for "What did you like?" by store.
- `08-public`: the clip opens the poll's designer, the card **What Respondents See** (changes nothing), then opens the poll's public link in the same window, signed in as `admin`, so the page shows the admin bar; a visitor sees the same page without it.
- In this build the poll's title on the public page is "Team lunch" (the title respondents see), while the designer calls the survey Lunch poll.
- Checked the finished video with OCR (the on-screen text of every frame): only fake names, example addresses and the public docs address appear; no key, token or secret.

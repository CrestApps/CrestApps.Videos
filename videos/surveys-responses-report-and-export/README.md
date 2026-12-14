# Surveys: the responses report and export

**Feature:** `CrestApps.OrchardCore.Surveys` (with `CrestApps.OrchardCore.Reports`)

The **Survey Responses** report (columns, colors, the **Status** and **Page** filters), **Export CSV** and **Export Excel (.xlsx)**, the **Survey Participation** report with its **Audience** filter, the **Survey Activity** report and its dashboard widget, and the **Surveys** data source in the Report Builder (the data sets and the per-survey data set), with data pipelines named. The Report Builder itself, report widgets and data pipelines have their own videos; single responses are in `surveys-responses`, charts in `surveys-results`. The video shows the admin only: no code or configuration files, and the exported file is not opened.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Features: **Surveys**, **Reports**, **Reports (OpenXml)**, **Report Builder**, **User Audiences**, **Admin Dashboard**.
Recipes: **Surveys: samples**, then `seed-surveys.recipe.json` of the `surveys-responses` package.

Seed data (exact values in `shots.md` of the content package): 12 completed and 1 unfinished response to **Store visit survey**; the audience **Store staff** (five people) on **Product knowledge quiz**, answered by four of them; a **Survey Activity** widget on the admin dashboard.

Clips, in order: `03-report`, `04-export`, `05-participation`, `06-activity`, `07-builder`. Nothing is changed on camera except a report draft in `07-builder`, which is discarded.

### What the December 2026 recording did

- Site: setup recipe **Blank**, site name **Contoso**, Blue admin scheme; features **Surveys**, **Reports**, **Reports (OpenXml)**, **Report Builder**, **User Audiences**, **Admin Dashboard**; the recipe **Surveys: samples**, then the batch seed. Four quiz answers were graded and a **Survey Activity** widget (Last 90 days, figures and tables) was put on the dashboard off camera. Widget width 4 and height 3: at the default size (width 2, height 1) the widget card cuts off the table of surveys.
- `03-report` shows the 12 completed responses of **Store visit survey** (13th unfinished), the columns, the coloured Net Promoter Score cells, the **Status** and **Page** filters. `04-export` opens the **Export** menu (**Export CSV**, **Export Excel (.xlsx)**) and does not open the file; the anonymous survey shows the message that fewer than 5 responses match. `05-participation` uses **Store staff** on the quiz: 5 members, 4 completed, 80.0%. `06-activity` shows 26 completed responses, 0 waiting for a grader.
- `07-builder` is a **slide**, not a recording. The Report Builder's **Add data set** picker did not list any data set of the **Surveys** source in this build (category **Surveys**, count 0), and the data-set request for the source (`/Admin/reports/builder/api/datasets?source=Surveys`) answers 500 with "A suitable constructor for type `CrestApps.OrchardCore.Surveys.DataSources.SurveysDataSource` could not be located". The Users source answers 200. Record it again once that is fixed and the narration (data sets for surveys, versions, questions, responses, answers, one data set per published survey) can be shown.
- Product observations: the Survey Activity widget at its default size hides the table rows; the Survey Activity report shows "No survey was answered in these days." on its default **Last 7 Days** until the range is widened.
- Checked the finished video with OCR (the on-screen text of every frame): only fake names, example addresses and the public docs address appear; no key, token or secret.

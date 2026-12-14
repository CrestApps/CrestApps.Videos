# Surveys: read and manage responses

**Feature:** `CrestApps.OrchardCore.Surveys`

The **Responses** page of a survey: the rows and their badges, the search box and the four filters (status, version, collector, test responses) with the **Preview** button, one response (**Summary**, **Answers**, **Page Visits**, **Score by Category**, **Variables**, **Score History**), **Void** and **Delete** from the row menu, the bulk actions and the response page, what an anonymous survey hides, and (as slides) the **Upkeep stopped** warning. The totals are in `surveys-results`, grading in `surveys-grading`. The video shows the admin only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Features: **Surveys**, **Reports** (the rest of the batch also needs Reports (OpenXml), Report Builder, User Audiences, Admin Dashboard and Notifications).
Recipes: **Surveys: samples**, then `seed-surveys.recipe.json` of this folder (Store visit survey, Lunch poll, Product knowledge quiz).

Seed data (exact values in `shots.md` of the content package): 12 completed, 1 unfinished and 1 test response to **Store visit survey**; 2 responses to the anonymous sample **Customer satisfaction**; 4 responses to **Product knowledge quiz** by Jamie Chen, Priya Patel, Marcus Hill and Dana Lee. All are given off camera through the public links.

Clips, in order: `03-open`, `04-filter`, `05-read`, `06-remove`, `07-anonymous`. `06-remove` voids response 6 and deletes two responses of a throwaway survey, so `restore seeded` afterwards. `08-upkeep` is slides.

### What the December 2026 recording did

- Site: setup recipe **Blank**, site name **Contoso**, Blue admin scheme; features **Surveys**, **Reports**, **Reports (OpenXml)**, **Report Builder**, **User Audiences**, **Admin Dashboard**, **Notifications**; the recipe **Surveys: samples**, then `seed-surveys.recipe.json` of this folder. Four people (Jamie Chen, Priya Patel, Marcus Hill, Dana Lee, all `@example.com`) in the role **Store staff**, plus Sam Rivera who never answers.
- Responses, given off camera through each survey's **Public link**, signed out except the quiz: Store visit survey 12 completed (R0000001 to R0000012), one left **In progress** at the second page (R0000013) and one **Test** response made with **Preview**; Lunch poll 8 (Pizza 4, Tacos 3, Sushi 1) plus 3 more for the removal clip; Customer satisfaction 2 (below the minimum group size of 5); Product knowledge quiz 4, one per person.
- `06-remove` shows **Void** and **Delete** in the row menu of one response each (both ask for a confirmation), then ticks two rows and opens the bulk **Actions** menu (**Void**, **Delete**). The bulk menu is **not confirmed on camera**: in this build the bulk action reaches the server with an empty name (the list script posts `Options.BulkAction`, the Responses page names its field `BulkAction`), so a confirmed bulk Void or Delete answers "0 responses were changed" and nothing happens. The last step shows the bottom bar (**Back**, **Void**, **Delete**) of the response page.
- Rows are searched by number (`R0000006`); the page's per-row **Void** lands on the response page.
- Checked the finished video with OCR (the on-screen text of every frame): only fake names and example addresses appear; no key, token or secret.

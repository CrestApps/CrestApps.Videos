# Search Optimization and SEO Audits

**Feature:** `CrestApps.OrchardCore.Seo`

Why tell the audit what a page targets; how the Search Optimization part, the **Audits** settings tab and the **SEO
page audits** background task fit together; adding the **Search Optimization** part to a content type (Design,
Content definition, Content types, **Add parts**); filling it in on the editor's **SEO** tab (**Focus keyphrase**,
**Related keyphrases**, **Questions this page answers**, **Cornerstone page**, **Do not offer this page to AI
agents**, **Do not audit this page**); how the report's checks change (keyphrase placement, title, meta description,
density, question headings, cornerstone length); breadcrumbs in the structured data (the check and **Describe
breadcrumbs**); the **Audits** tab (**Audit pages after they are published**, **Audit again after (days)**, **Pages per
run**, **Content types**, **Checks that run** and the content limits); the background task (**Run now**, **Disable**);
and the permissions that show the scores (**View the SEO scores and reports of pages**, **Audit pages for SEO on
demand**, **Manage the advanced SEO settings**). Admin screens only. The scores, the overview and the reports
themselves are in `seo-page-scores`.

## Recording it again

Fake data only (the made-up Contoso Garden Centre). No outside service and no AI call.

1. Site: `newsite seo Blank` (site name **Contoso**), Blue admin scheme, then import `seed.recipe.json` (the same seed
   as `seo-page-scores` and `seo-ai-visibility`). Code: CrestApps.OrchardCore `1ed4ec8c20`.
2. Settings, General: **Base URL** = `http://localhost:<your port>`.
3. Tools, Background tasks, **SEO page audits**, **Run now**, until Content, SEO, Overview shows 8 pages audited.
   `snap seeded`.
4. Clips in order: `03-part`, `04-fill`, `05-checks`, `06-breadcrumbs`, `07-settings`, `08-task`, `09-roles` (one
   session: `04` needs the part from `03`, `05` needs the values from `04`). Chapters `01` and `02` are slides.
   `restore seeded` before each full take. If `seo-page-scores` was recorded first on the same site, restore
   `seeded` first: its fix changes Watering tomatoes but nothing used here.

What the recording did (Dec 2026, lane L6, port 5506, CrestApps.OrchardCore `1ed4ec8c20`, Release build):

- `newsite seo Blank`, then the seed recipe off camera. **Editor** was in the Blank site's roles already.
  Settings, General, **Base URL** = the lane's address; Tools, Background tasks, **SEO page audits**, Actions,
  **Run now** gave "8 pages audited". `snap seeded`.
- One clip per take, each restored from the snapshot the previous clip left: `03-part` from `seeded`, then
  `04-fill`, `05-checks`, `06-breadcrumbs`, `07-settings`, `08-task`, `09-roles`.
- The menu path to the SEO pages is **Content**, **SEO**, **Pages** (SEO is under Content). **Run now** is in the
  task row's **Actions** menu, beside **Details**; **Disable** is a button on the row. **Content types** on the
  Audits tab is a Bootstrap picker (Select All, Deselect All, a search box).
- The part is added by **Add parts**, ticking the part and **Add selected parts**: the notice says it was added
  and it needs no **Save**. The narration says so.
- The report after **Audit now** read: keyphrase "missing from: the main heading, the URL", the title "It does not
  hold the focus keyphrase", density 1.7% (2 uses), "One target question has no heading of its own" with "How
  long does compost take?", "241 words; pages like it usually need at least 900", breadcrumbs passed.

## Notes from the take

- Narration changed from the package in two sentences: `part-1` (no Save: **Add selected parts**) and `set-4`
  (names the check that is unticked: The text quotes people).
- The cornerstone hint on the field says "more text and more links to it"; the narration says only "more text",
  which is what the audit does.


## Notes for the lane

- **Build first**: the shared build in `C:\cavideo\r4\oc-main` (3 December) predates PR #1609 and has none of
  these screens; rebuild at `1ed4ec8c20` (Orchard Core 4.0.0-preview-19266, sentence-case labels) before recording.
- Doc-vs-code mismatches (details in `shots.md`, "Docs fixes"): the manual's permission names (**View SEO reports**,
  **Run SEO audits**) are not what the roles editor shows; **Related keyphrases** and **Describe breadcrumbs** are
  missing from the user manual; the Audits tab's fields and the Base URL requirement are not named.
- Suspected bugs (details in `shots.md`, "Possible bugs"): the **Cornerstone page** hint promises "more links to it"
  (only the word minimum changes); **Related keyphrases** are saved and never used; **Do not audit this page** keeps
  the old audit and scores until the background task next picks the page, and **Audit now** ignores it; the
  permission **Ask AI to review pages and suggest SEO improvements** is checked nowhere.

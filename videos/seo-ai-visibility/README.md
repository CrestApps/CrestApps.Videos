# SEO and AI Visibility

**Feature:** `CrestApps.OrchardCore.Seo`

An explainer and short tour. Why being found by AI answers matters; SEO, AEO, GEO, AIO and LLMO in plain words
(slides); enabling **Advanced SEO** (Tools, Features) and its five settings tabs (**Structured data**, **llms.txt**,
**AI crawlers**, **Audits**, **IndexNow**), what works from the start and what waits; the page scores (Content, SEO);
the **Search Optimization** part on a page's **SEO** tab; turning on **Serve /llms.txt** for the Guide content type and
its **Preview**; the AI crawler preset **Allow AI search, block training** and the **Robots.txt** card; the IndexNow
tab; and the **SEO Expert** profile template (slides, no AI on screen). It points to `seo-page-scores`,
`seo-search-optimization-and-audits`, `seo-llms-txt-and-markdown`, `seo-ai-crawlers-and-indexnow` and `seo-expert`
for depth. Admin screens only.

## Recording it again

Fake data only (the made-up Contoso Garden Centre). No outside service and no AI call.

1. Site: `newsite seo Blank` (site name **Contoso**), Blue admin scheme, import `seed.recipe.json` (shared with the
   two other WS1 SEO videos). Code: CrestApps.OrchardCore `1ed4ec8c20`.
2. Settings, General: **Base URL** = `http://localhost:<your port>`. Tools, Background tasks, **SEO page audits**,
   **Run now** until 8 pages are audited. `snap seeded`.
3. Prepare (`shots.md`, Site): add the Search Optimization part to Guide, fill in the tomatoes guide and audit it,
   then disable **Advanced SEO**. `snap ai-visibility`.
4. Clips in order: `03-on`, `04-scores`, `05-part`, `06-ai`. Chapters `01`, `02` and `07` are slides.
   `restore ai-visibility` before each full take.

Facts from the recording (CrestApps.OrchardCore `origin/main`, built at `cf331b4066`, which contains PR #1609):

- The **Features** screen has no per-feature **Enable** button: each feature has a switch, then **Apply** at the bottom opens "Apply changes" with **Apply and restart**. The search box also matches "Purchase Orders" for `SEO`, so the clip searches `Advanced SEO`.
- The Guide editor shows the **Search Optimization** fields on the **SEO** tab, under the page's SEO meta fields; the audit score panel is the first thing on that tab.
- The settings page keeps no tab after **Save**: it reopens on **Structured data**.
- **Content types** on the llms.txt tab is a drop-down list (Guide, Page); only Guide is picked.
- Seed steps were done with a script that drives the admin screens (same clicks as `shots.md`), then `snap ai-visibility`.

## What the recording did

Site: Contoso on port 5507 (Blank, Blue admin scheme), the seed recipe, Base URL `http://localhost:5507`, the eight pages audited (Overview: "8 pages audited"), the **Search Optimization** part on **Guide**, the tomatoes guide with the focus keyphrase `tomatoes in containers` and the two questions, audited again (A, 93), then **Advanced SEO** switched off.
`03-on`: **Tools**, **Features**, types `Advanced SEO` in the search box, highlights the row, switches it on, **Apply**, the "Apply changes" box, **Apply and restart** (the restart is cut), then **Settings**, **Search**, **Search engine optimization**, **Advanced SEO** with the five tabs highlighted left to right; then the **Structured data** options, **Audits** ("Audit pages after they are published") and **llms.txt** ("Serve /llms.txt", unticked).
`04-scores`: **Content**, **SEO**, **Overview** (five score cards, **Top issues**), **All pages**, **Report** on **Watering tomatoes**, scrolling two groups of checks.
`05-part`: the editor of **How to grow tomatoes in containers**, **SEO** tab: the score panel, **Focus keyphrase**, **Questions this page answers**, then **Cornerstone page**, **Do not offer this page to AI agents** and **Do not audit this page**, none ticked, nothing saved.
`06-ai`: **llms.txt**: ticks **Serve /llms.txt**, opens **Content types**, picks **Guide**, **Save**; the **Preview** card lists the five guides under "Guide"; **Serve Markdown versions of pages** is highlighted and left unticked; **AI crawlers**: **Preset** **Allow AI search, block training**, **Save**, the **Robots.txt** card; **IndexNow**: the notice about the base URL and **Send changed pages to IndexNow** (unticked, nothing changed).
Differences from the shot list: the feature switch and **Apply and restart** replace **Enable**; the search is `Advanced SEO`. The slides (chapters 01, 02 and 07) are made from `slides.py`.


## Notes for the lane

- **Build first**: the shared build in `C:\cavideo\r4\oc-main` (3 December) predates PR #1609 and has none of
  these screens; rebuild at `1ed4ec8c20` (Orchard Core 4.0.0-preview-19266, sentence-case labels) before recording.
- Doc-vs-code mismatch: the feature's description on Tools, Features speaks only of structured data; the user manual
  never defines the five terms in plain words or says the AI crawler rules need Orchard Core's SEO feature.
- Suspected bugs: none new on this tour; see the two other WS1 packages.

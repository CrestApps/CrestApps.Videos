# SEO Page Scores

**Feature:** `CrestApps.OrchardCore.Seo`

Why page scores, what the five scores mean (SEO, AEO, GEO, AIO, LLMO) and how they are made (checks, severity, the
critical cap at 40, grades A to F); the **Overview** under Content, SEO (averages, **Pages by SEO grade**, **Top
issues**, **Audit all pages**); the **Pages** list (rows, lowest score first, search, content type and grade filters,
an issue from the overview); a page's **report** (score cards, the check groups, severity and score badges, what was
found and how to fix it, the source of each check, checks that don't apply); the score panel on the editor's **SEO**
tab; and raising a page's score (a meta description, a question subheading with a short answer, a list, **Publish**,
**Audit now**, the history). Admin screens only: no code, recipes or settings files on screen. The Search
Optimization part, the audit settings, the background task and the permissions are in
`seo-search-optimization-and-audits`.

## Recording it again

Fake data only (the made-up Contoso Garden Centre, Priya Patel). No outside service and no AI call.

1. Site: `newsite seo Blank` (site name **Contoso**), Blue admin scheme, then import `seed.recipe.json` (features,
   The Theme, the Guide and Page content types, eight published items). Code: CrestApps.OrchardCore `1ed4ec8c20`.
   The same seed serves `seo-search-optimization-and-audits` and `seo-ai-visibility`.
2. Settings, General: **Base URL** = `http://localhost:<your port>` (required by the background audit).
3. Tools, Background tasks, **SEO page audits**, **Run now**; Content, SEO, Overview shows 8 pages audited and none
   waiting. `snap seeded` (a day before recording, if possible, so the report's History shows).
4. Clips in order: `03-overview`, `04-pages`, `05-report`, `06-editor`, `07-fix` (one session; `07-fix` edits
   **Watering tomatoes** and audits it again). Chapters `01` and `02` are slides. `03` and `07` change data:
   `restore seeded` before each full take.

The recording session completes this section with what it actually did.

### What the recording did

- Code: CrestApps.OrchardCore `origin/main` at `cf331b4066` (it holds PR #1609). Site: `newsite seo Blank`, Blue admin
  scheme, then `seed.recipe.json` imported off camera and **Base URL** set to the site's own address by a recipe.
  **SEO page audits** ran from the schedule (the background task audits the eight pages within five minutes), and the
  overview then said "8 pages audited". The seed was snapshotted and restored before the clips that change data.
- Scores as seen: **Holiday opening hours** is first with every score at 40 (one critical check failed, grade D); the
  others are B or A. **Watering tomatoes** starts at SEO 86 (AEO 81, GEO 79, AIO 87, LLMO 88) and ends at SEO 94
  (AEO 100, GEO 91, AIO 96, LLMO 91).
- Narration changed in `fix-5`: **AEO and GEO** rise the most (AEO by 19, GEO by 12, AIO by 9), not AEO and AIO, and the
  list check does not apply to a two-line list, so the sentence now names only the question heading and the short
  answer.
- `fix-6`: the report has no **History** table because the seed and the take are on the same day, so the narration is
  the fallback sentence of the shot list ("from a page's second day of audits...") and the clip ends on the last check
  cards.
- `ov-4`: **Audit all pages** posts and the notice is a toast; the badge "8 pages waiting" shows in the action bar.
- `pg-3`: the search for `tomatoes` shows two rows; the box is cleared off camera by reloading the list, then **Guide**
  is picked in the content type filter. The grade list is shown open as a list box (a headless browser draws no open
  drop-down).
- `07-fix`: the text is typed with the keyboard into the Markdown body (a plain text area in this build), at the end of
  the body; **Publish** returns to the report (the `returnUrl` is honored).
- Length 6.5 minutes.

## Notes for the lane

- **Build first**: the shared build in `C:\cavideo\r4\oc-main` (3 December) predates PR #1609 and has none of
  these screens; rebuild at `1ed4ec8c20` (Orchard Core 4.0.0-preview-19266, sentence-case labels) before recording.
- Doc-vs-code mismatches (details in `shots.md`, "Docs fixes"): the manual names the permissions **View SEO
  reports** / **Run SEO audits**, the screen says **View the SEO scores and reports of pages** / **Audit pages for
  SEO on demand**; the manual promises a problem filter on Pages (it is only reachable from Top issues), a history
  that is always there (it needs two days), and audits after publish without saying they need the site's Base URL.
- Suspected bugs (details in `shots.md`, "Possible bugs"): the Pages list shows the content type's technical name;
  severity badges are not localized; one check message prints raw schema.org property names; the permission
  **Ask AI to review pages and suggest SEO improvements** is checked nowhere.

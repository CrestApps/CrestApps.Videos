# Shot list: Search optimization and SEO audits

Written against CrestApps.OrchardCore `origin/main` at `1ed4ec8c20` (PR #1609, `C:\cavideo\r4\oc-main`, read only).
`S` is `src/Modules/CrestApps.OrchardCore.Seo/`. Labels are spelled as the views render them on that commit
(sentence case). Orchard Core's own labels are those of `OrchardCore.*` 4.0.0-preview-19266, the version
`Directory.Packages.props` pins at that commit (sentence case too: **Add parts**, **Background tasks**, **Access
control**, **Meta description**). Admin routes are under `/Admin/`.

**Build first.** The shared Release build in `C:\cavideo\r4\oc-main` (`build.log`, 3 December) predates PR #1609:
its `CrestApps.OrchardCore.Seo.dll` has none of these screens, and it runs Orchard Core 4.0.0-preview-19250 (Title
Case labels). The coordinator must rebuild `oc-main` at `1ed4ec8c20` (or the lane runs its own Release build of that
commit) before anything here can be recorded.

This video shares its site and seed with `seo-page-scores` and `seo-ai-visibility` (same `seed.recipe.json` in each
package): one lane can record the three from one `seeded` snapshot.

## Site

- **Setup recipe:** `newsite seo Blank` (site name **Contoso**, user `admin`, Blue admin scheme, the dead proxy).
  Before importing the seed, check that Access control, Roles lists **Editor** (the Blank recipe creates it). If it
  does not, add a role named `Editor` first: Advanced SEO grants its default permissions to a role of that name when
  the feature is enabled (`S/Services/AdvancedSeoPermissionsProvider.cs`, `GetDefaultStereotypes`).
- **Seed recipe:** import `seed.recipe.json` (this package) with `recipe seed.recipe.json`, or Configuration,
  Import/Export, **Import JSON** (off camera; never on screen). It enables `OrchardCore.Contents`,
  `OrchardCore.ContentTypes`, `OrchardCore.Title`, `OrchardCore.Autoroute`, `OrchardCore.Markdown`,
  `OrchardCore.Liquid`, `OrchardCore.Seo`, `OrchardCore.BackgroundTasks`, `OrchardCore.Roles` and
  `CrestApps.OrchardCore.Seo` (**Advanced SEO**); makes **The Theme** the site theme; creates the content types
  **Guide** (Title, Autoroute `guides/<title>`, Markdown Body, SEO, Schema.org as Article) and **Page** (Title,
  Autoroute, Markdown Body, SEO), **without** the Search Optimization part (`03-part` adds it on camera); and
  publishes the eight items of "Seed data".
- **Base URL (required):** Settings, General, **Base URL** = `$VIDEO_BASE_URL` (`http://localhost:<your port>`),
  Save. The background audit needs it to open the pages. Never another lane's port.
- **Audit the seed:** Tools, Background tasks, **SEO page audits**, **Run now** (or wait up to five minutes). Content,
  SEO, Overview must say "8 pages audited" with no "pages waiting" badge.
- **Settings:** Advanced SEO at its defaults (structured data and **Describe breadcrumbs** on; audits after publish,
  every 7 days, 20 pages per run, every content type, every check; llms.txt, AI crawler rules and IndexNow off).
- **AI:** none.
- `snap seeded`. Every clip from `03` to `07` changes data: `restore seeded` before each full take.

## Seed data

Created by `seed.recipe.json`; full table in `seo-page-scores/shots.md`. What this video uses:

| Item | Address | Why |
| --- | --- | --- |
| **Composting at home** (Guide, `seoguidecompost000000001`) | `/guides/composting-at-home` | The page filled in on camera. Its first paragraph and the subheading "What can go in a compost bin?" hold "compost bin"; its title, main heading and address do not. About 260 words (under 300, and far under the 900 a cornerstone page needs). Its meta description holds "compost bin". |
| **Garden guides** (Page, `seopagegardenguides0000001`) | `/guides` | The parent in the guide's breadcrumb trail (`06-breadcrumbs`) |
| Role **Editor** | | Has **View the SEO scores and reports of pages** and **Audit pages for SEO on demand** (and **Ask AI to review pages and suggest SEO improvements**) by default, not **Manage the advanced SEO settings** |

Typed on camera (`04-fill`), on **Composting at home**, SEO tab:

| Field | Value |
| --- | --- |
| **Focus keyphrase** | `compost bin` |
| **Related keyphrases** | `compost heap` (Enter) `composter` |
| **Questions this page answers** | `What can go in a compost bin?` (Enter) `How long does compost take?` |
| **Cornerstone page** | ticked |
| **Do not offer this page to AI agents**, **Do not audit this page** | left unticked |

## Clips

### 03-part (Add the part)

Pages: Design, Content definition, Content types (`/Admin/ContentTypes/List`), **Edit** on Guide
(`/Admin/ContentTypes/Edit/Guide`), **Add parts** (`/Admin/ContentTypes/AddPartsTo/Guide`). The part's name and
description: `S/Migrations/SearchOptimizationPartMigrations.cs`.

- **part-1**: open Design, Content definition, Content types; click **Edit** next to **Guide**; click **Add parts**;
  find **Search Optimization** (description "The keyphrase and questions a page targets, for the SEO audit and the AI
  review, and whether the page is offered to AI agents and audited."), tick it, click **Save**. End frame: the Guide
  type's page listing the Search Optimization part.
- **part-2**: no new action: hold on the Guide type's parts (Title, Autoroute, Markdown Body, SEO, Schema.org,
  Search Optimization). End frame: the same.

### 04-fill (Fill it in)

Page: Content, Content items, **Edit** on **Composting at home**
(`/Admin/Contents/ContentItems/seoguidecompost000000001/Edit`), tab **SEO**. View
`S/Views/SearchOptimizationPart.Edit.cshtml`, driver `S/Drivers/SearchOptimizationPartDisplayDriver.cs` (zone
Parts, tab SEO, position 10; the score panel is at 0).

- **fill-1**: open the item, click the **SEO** tab. Point at the score panel at the top (**SEO score**, the badges,
  **Open the report**), then Orchard Core's SEO part fields, then scroll to **Focus keyphrase**. End frame: the
  Search Optimization fields.
- **fill-2**: type `compost bin` in **Focus keyphrase** (its hint "The phrase people search for that this page should
  be found for..."); type the two lines in **Related keyphrases** (hint "Other phrases, synonyms or variants, one
  per line."). End frame: both filled.
- **fill-3**: type the two questions in **Questions this page answers** (hint "One per line, as people ask them...").
  End frame: the field filled.
- **fill-4**: tick **Cornerstone page** (hint "One of the site's most important pages..."); highlight **Do not offer
  this page to AI agents** and its hint ("Leaves the page out of llms.txt, serves no Markdown version of it, and does
  not send it to IndexNow."), leave it unticked. End frame: Cornerstone page ticked.
- **fill-5**: highlight **Do not audit this page** (unticked). Click **Publish**. End frame: the success notice.

### 05-checks (How the checks change)

Page: Content, SEO, Pages, **Report** on Composting at home (`/Admin/seo/pages/seoguidecompost000000001`). View
`S/Views/SeoAdmin/Report.cshtml`; checks `S/Audits/Checks/ContentChecks.cs` and `AnswerChecks.cs`.

- **chk-1**: open Content, SEO, Pages, click **Report** on **Composting at home**, click **Audit now**: the notice
  "'Composting at home' was audited: NN for SEO.". In the **Content** card, highlight **The focus keyphrase is in the
  right places**: "The focus keyphrase is missing from: the main heading, the URL." with its recommendation. End
  frame: that check.
- **chk-2**: highlight **The title is clear and of the right length** ("... It does not hold the focus keyphrase."),
  then **The page has a meta description** (passed: the description holds the phrase), then **The focus keyphrase is
  not overused** ("The focus keyphrase makes up N% of the text (N uses)."). End frame: the three checks.
- **chk-3**: scroll to **Answers**: **Subheadings ask the readers' questions**: "One target question has no heading
  of its own." with the evidence line "How long does compost take?". End frame: that check.
- **chk-4**: back in **Content**: **The page has enough text**: "The page has N words; pages like it usually need at
  least 900." End frame: that check.

### 06-breadcrumbs (Breadcrumbs)

Same report, then Settings, Search, Search engine optimization, **Advanced SEO** (`/Admin/Settings/advanced-seo`),
tab **Structured data**, card **Pages**. Views `S/Views/StructuredDataSettings.Edit.cshtml`; check
`BreadcrumbCheck` in `S/Audits/Checks/StructuredDataChecks.cs`; trail `S/Providers/BreadcrumbStructuredDataProvider.cs`.

- **bc-1**: on the report, scroll to **Structured data**: **The page has breadcrumbs**, passed, "The page has a
  breadcrumb trail.". Highlight the source link "Google: Breadcrumb structured data" (do not click). End frame: that
  check.
- **bc-2**: highlight the report's address `/guides/composting-at-home`. Open Settings, Search, Search engine
  optimization, **Advanced SEO**: the **Structured data** tab opens first; in its **Pages** card highlight **Describe
  breadcrumbs** (ticked) and its hint ("Each page tells search engines where it sits in the site, from its URL...").
  Do not change it. End frame: the checkbox and hint.

### 07-settings (When pages are audited)

Same settings page, tab **Audits**: cards **When pages are audited** and **Checks**. Views
`S/Views/SeoAuditSettingsSchedule.Edit.cshtml`, `S/Views/SeoAuditSettingsChecks.Edit.cshtml`; driver
`S/Drivers/SeoAuditSettingsDisplayDriver.cs`.

- **set-1**: click the **Audits** tab. Highlight the hint at the top of **When pages are audited** ("The audit opens
  each published page as a crawler does..."), then **Audit pages after they are published** (ticked) and its hint.
  End frame: the card's top.
- **set-2**: highlight **Audit again after (days)** (`7`) and its hint, then **Pages per run** (`20`) and its hint.
  End frame: both fields.
- **set-3**: open **Content types** (placeholder "Every content type with pages"): **Guide** and **Page** are listed;
  close it without choosing. Highlight its hint. End frame: the closed list and hint.
- **set-4**: scroll to **Checks**, **Checks that run**: the two columns of checkboxes. Untick **The text quotes
  people**. Highlight the hint "A check turned off does not count in the scores...". End frame: the unticked box.
- **set-5**: highlight **Fewest words of a page** (`300`), **Fewest words of a cornerstone page** (`900`), **Most
  words without a subheading** (`300`), **Lowest reading ease** (`60`, with its hint). Click **Save**. End frame:
  the success notice.

### 08-task (The background task)

Page: Tools, **Background tasks** (Orchard Core's `OrchardCore.BackgroundTasks`). The task:
`S/Audits/SeoAuditBackgroundTask.cs` (title "SEO page audits", schedule every five minutes, description "Audits the
pages of published content items for search engines and AI answers.").

- **task-1**: open Tools, Background tasks; find the row **SEO page audits** (type `SEO` in the search box if the
  list has one) with its description, last and next run. End frame: the row.
- **task-2**: click **Run now** on that row (a notice or the row's state shows it running). Point at **Disable**
  without clicking it. End frame: the row after Run now.

### 09-roles (Who sees the scores)

Page: Access control, **Roles**, **Edit** on **Editor**. Permissions: `S/Services/AdvancedSeoPermissionsProvider.cs`.

- **perm-1**: open Access control, Roles; click **Edit** on **Editor**. Find the **Advanced SEO** permissions (the
  feature's group; type `SEO` in the permission filter if the editor has one). Highlight **View the SEO scores and
  reports of pages** (granted). End frame: the group.
- **perm-2**: highlight **Audit pages for SEO on demand** (granted), then **Manage the advanced SEO settings** (not
  granted). Leave the page without saving. End frame: the group.

Slides: chapters `01` and `02`.

## Verify on screen

- **Menu paths and casing** of Orchard Core's screens on the 19266 packages: Design, Content definition, Content
  types; **Add parts**; Content, Content items; Tools, **Background tasks**; Access control, **Roles**. The narration
  follows the screen.
- **part-1:** the part shows as **Search Optimization** (its display name is set in Title Case by the migration) and
  its description. The narration says "Search Optimization".
- **fill-1:** the order on the SEO tab: the score panel, Orchard Core's SEO part, then the Search Optimization fields.
- **chk-1:** "missing from: the main heading, the URL". The main heading is The Theme's `h1` with the title
  "Composting at home"; the first paragraph and a subheading hold "compost bin". If the list differs, name what the
  report lists.
- **chk-2:** the title the audit reads (The Theme's `<title>`, site name and page title) does not hold "compost bin";
  check the meta description check passed and the density check gives a figure under 3%. If the density check
  fails or does not apply, drop its sentence's second half.
- **chk-4:** the 900-word figure (default **Fewest words of a cornerstone page**).
- **bc-1:** the breadcrumb check passes for a guide (Autoroute path `guides/...` with the published Page at
  `guides`).
- **set-3:** the Content types picker lists only types with Autoroute (Guide, Page).
- **task-1:** that the Background tasks screen lists **SEO page audits** by its title and shows **Run now** and
  **Disable** (the 19266 screen has both, and a status filter).
- **perm-1:** the role is **Editor** on a Blank site, its Advanced SEO permissions granted by default as listed in
  "Seed data", and how the roles editor groups permissions (by feature, **Advanced SEO**). The fourth permission,
  **Ask AI to review pages and suggest SEO improvements**, shows granted too; the narration does not name it (see
  Possible bugs).

## Docs fixes

- `src/CrestApps.Docs/docs/user-manual/administration/advanced-seo.md`, "Score your pages", last line: the
  permissions show as **View the SEO scores and reports of pages** and **Audit pages for SEO on demand** (the page
  says **View SEO reports** and **Run SEO audits**). Add that Editor has both by default, and that **Manage the
  advanced SEO settings** includes both. Same in the page's **Permission** row and in `docs/modules/advanced-seo.md`,
  "Page audits and scores".
- Same page, "Score your pages": the Search Optimization paragraph omits **Related keyphrases**; say what it is for,
  and that the audit checks only the focus keyphrase (no check reads related keyphrases, see Possible bugs).
- Same page: say that **Do not audit this page** removes the page's audit when the background task next picks the
  page, not at once (see Possible bugs), and that the page is still audited on demand with **Audit now**.
- Same page, "Score your pages": name the Audits tab's fields as the screen does (**Audit pages after they are
  published**, **Audit again after (days)**, **Pages per run**, **Content types**, **Checks that run**, **Fewest words
  of a page**, **Fewest words of a cornerstone page**, **Most words without a subheading**, **Lowest reading ease**),
  and that the background task needs the **Base URL** of Settings, General.
- `docs/modules/advanced-seo.md`, "Breadcrumbs": fine; the user manual has no breadcrumbs paragraph: add one sentence
  on **Describe breadcrumbs** (Structured data tab, on by default) near "Describe who publishes the site".
- Add the video (see Docs embeds).

## Possible bugs

- **Cornerstone page** hint: "The audit expects more text and more links to it." Only the word count changes
  (`ContentLengthCheck` uses **Fewest words of a cornerstone page**); no check looks at links to a cornerstone page.
  Fix the hint (or add the check).
- **Related keyphrases** are saved (`SearchOptimizationPart.RelatedKeyphrases`) but nothing reads them: no check, no AI
  tool (`UpdateSearchOptimizationTool` sets only the keyphrase, questions and cornerstone flag). Use them (for
  example in the density and placement checks, as variants) or say on the field that they are for reference.
- **Do not audit this page** does not take effect when the page is published: `SeoAuditContentHandler` returns early
  (no mark), so the old audit, its scores and its grade stay in Content, SEO until the background task picks the page
  (when it is due again, after **Audit again after (days)**, or after **Audit all pages**). **Audit now** on such a
  page audits it anyway (`SeoAdminController.AuditNow` does not check the flag). Expected: publishing with the box
  ticked removes the audit (or marks the page so the next run removes it).
- The permission **Ask AI to review pages and suggest SEO improvements** (`UseSeoAI`) is granted to Editor by default
  and checked nowhere in `src/`. Hide it until a screen uses it, or document that it does nothing.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/administration/advanced-seo.md`, section "Score your pages": chapters `03` to
  `05` (start of 03 to end of 05) on the Search Optimization paragraph; `07` and `08` (start of 07 to end of 08) on
  the Audits tab paragraph; `09` on the permissions line. If the lane adds a breadcrumbs sentence, `06` there.
- `src/CrestApps.Docs/docs/modules/advanced-seo.md`: the whole video on "Page audits and scores"; chapter `06` on
  "Breadcrumbs".

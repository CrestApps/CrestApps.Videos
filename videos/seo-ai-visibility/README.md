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
   two other WS1 SEO videos). Code: CrestApps.OrchardCore `1a6fce4946` (Release build of `origin/main` after #1626).
2. Settings, General: **Base URL** = `http://localhost:<your port>`. Tools, Background tasks, **SEO page audits**,
   **Actions**, **Run now** until Content, SEO, Overview says 8 pages audited. `snap seeded`.
3. Prepare (`shots.md`, Site): Design, Content definition, Content types, **Guide**, Add parts, tick **Search
   Optimization**, **Add selected parts**; fill in the tomatoes guide (focus keyphrase, two questions), **Publish**,
   then **Audit now** on its report; then Tools, Features, switch **Advanced SEO** off, **Apply**, **Apply and
   restart**. `snap ai-visibility`.
4. Clips in order: `03-on`, `04-scores`, `05-part`, `06-ai`. Chapters `01`, `02` and `07` are slides.
   `restore ai-visibility` before each full take, then `record all` (one take, about 2.5 minutes of recording).

What the recording shows, and what it had to change:

- Tools, Features has an on/off switch and **Apply** (then **Apply and restart** in a dialog), not an **Enable**
  button, and a search for `SEO` also lists unrelated features: step `on-1` says to search for Advanced SEO, switch it
  on and apply the change. The restart wait is cut.
- Advanced SEO has four tabs (Structured data, llms.txt, Audits, IndexNow). `on-2` then highlights **Robots** in the
  same menu group (its page id is `robotsSettings`). `ai-3` opens **Robots**, scrolls to **AI crawlers**, picks the
  preset **Allow AI search, block training**, saves and shows the **Preview** (the robots.txt with `# AI crawlers
  (Robots settings)`); `ai-4` goes back to Advanced SEO, **IndexNow**.
- After **Save** on Advanced SEO the page reopens on **Structured data**; `ai-2` clicks **llms.txt** off camera.
- The Preview of llms.txt lists the five guides (Anonymous can view them).

## Notes for the lane

- Suspected bugs: none new on this tour; see the two other WS1 packages. The old description of the feature on
  Tools, Features (structured data only) was fixed by CrestApps.OrchardCore#1615.

# Advanced SEO

**Feature:** `CrestApps.OrchardCore.Seo`

**Version 2** of the published video (v1: `pTG4X6c5GkI`, 5:57, recorded in batch `1-13-ai-site`). The settings page
the publisher chapter shows has changed: it has tabs (Structured data, llms.txt, AI crawlers, Audits, IndexNow), the
first card is called **Pages**, and it has a fourth option, **Describe breadcrumbs**. Chapter 03 is corrected and gains
a step for breadcrumbs; the menu reads **Search engine optimization**. Chapters 01, 02, 04 and 05 keep the published
narration (04's card title is in sentence case on screen).

Why search engines and AI agents need structured data, how the site settings, the Schema.org part and the item's
Schema.org tab fit together, how to describe the site (the Structured data tab: the Pages card with its four options,
breadcrumbs included, and the Publisher card), describe the Event content type (a type, its property cards, where
each value comes from, fixed values and Liquid templates, adding and removing properties), and fill in an event's
details on its Schema.org tab. The other tabs of the settings page are taught by the videos of batches `4-03` to
`4-05`. The video shows the admin only: no code, and the structured data itself is never read out or held on screen.

## Recording it again

Fake data only (the organization "Contoso", a made-up event, articles and a recipe). No step calls a model.

1. `newsite seo Blank` (site name **Contoso**, Blue admin scheme); make **The Theme** current.
2. Enable Contents, Content Types, Title, Autoroute, HTML, Content Fields, Liquid, Media, SEO and **Advanced SEO**.
3. Seed with the published `videos/advanced-seo/seed.recipe.json` (or `recorder/Seed.cs`), and put
   `contoso-logo.png` in the root of the media library. `snap seeded`.
4. Record `03-publisher` (selectors changed: see `shots.md`), `04-content-type`, `05-item`; `snap after04` before
   `05`. Chapters `01` and `02` are slides.
5. Keep the site for `advanced-seo-assistant-and-administration` (version 2), which records on it next.

This is version 2 of a published video: `video.json` on `public/main` holds the `youtube` block (v1, `pTG4X6c5GkI`,
also in `published-youtube.json` here); keep it when copying this package, the release makes the recording the next
version and unlists v1. Every docs `start`/`end` of this video must be recomputed (chapter 03 is longer).

## What the recording session did

- Built the site on CrestApps.OrchardCore `main` (`1ed4ec8c20`): a Blank site named Contoso, The Theme current, the
  features of the list above, the published `seed.recipe.json` plus `contoso-logo.png` in the media library.
- Recorded `03-publisher`, `04-content-type` and `05-item` in one run. On this build the settings page has the tabs
  **Structured data**, **llms.txt**, **AI crawlers**, **Audits** and **IndexNow**; the first tab's cards are **Pages**
  and **Publisher**, and **Describe breadcrumbs** is ticked by default. The highlights use the card legends
  (`fieldset.ocat-card-pages legend`, `fieldset.ocat-card-publisher legend`) and the tab list (`ul.nav-tabs`).
- No narration changed against the package: the screen matches it.

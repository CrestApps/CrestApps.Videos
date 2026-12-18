# Advanced SEO: Assistant and Administration

**Feature:** `CrestApps.OrchardCore.Seo` (with `CrestApps.OrchardCore.AI` and `CrestApps.OrchardCore.AI.Agent` for the
Search engine optimization tools, and Orchard Core's `OrchardCore.Seo`, `OrchardCore.Roles` and `OrchardCore.Deployment`)

**Version 2** of the published video (v1: `AnmQJE5NXeU`, 5:25, recorded in batch `1-13-ai-site`). What v1 says about
who may use the assistant's tools is wrong today: the four structured data tools check no permission (whoever may
chat with the profile can use them), so `ask-4` and `perm-1` are rewritten. The screens changed too: the Search
engine optimization group holds eleven tools (the SEO Expert's among them) in sentence case, the item's SEO tab shows
the page's SEO score and the Search Optimization fields, the roles editor shows four Advanced SEO permissions, and
four more deployment steps carry the other tabs of the settings page. The check-a-page slides start with the page's
SEO report. `shots.md` lists every change.

The video gives an AI profile the four structured data tools (or the SEO agent that carries them), asks the assistant
to set up a content type and checks its work, says who can use the tools, shows how Advanced SEO uses what editors
entered in Orchard Core's SEO part, which permission guards the settings, and how deployment plan steps move the
settings to another site. The SEO Expert and the page scores have their own videos (`seo-expert`, `seo-page-scores`).
The video shows the admin only: no code, and the structured data itself is never read out or held on screen.

## Recording it again

Fake data only. Two steps (`ask-1`, `ask-2`) are a live answer of the site's Azure OpenAI chat deployment.

1. Use the site `advanced-seo` (version 2) left. Enable AI Services, Azure OpenAI, AI Chat, Orchard Core AI Agent,
   Roles and Deployment; set the default chat and utility deployments and the **Base URL** (`http://localhost:<port>`).
2. Add the **SEO** part (Open Graph, Twitter and Google schema on) and the **Search Optimization** part to Event; fill
   Spring Open House's Meta description and Default social image; audit it (Content, SEO, Overview, Audit all pages).
3. Create the chat profile **Contoso site assistant**, the role **Content editor** and the empty plan **Copy site
   settings**. `snap seeded-2`.
4. Record `03-tools`, `04-ask`, `05-seo-part`, `06-permissions`, `07-deploy` (selector changes in `shots.md`).
   Chapters `01`, `02` and `08` are slides.

This is version 2 of a published video: `video.json` on `public/main` holds the `youtube` block (v1, `AnmQJE5NXeU`,
also in `published-youtube.json` here); keep it when copying this package, the release makes the recording the next
version and unlists v1. Every docs `start`/`end` of this video must be recomputed.

## What the recording session did

- Continued on the `advanced-seo` site (after its three clips). Enabled Azure OpenAI, AI Chat and Orchard Core AI
  Agent (AI Services comes with them); Roles and Deployment were already on. Set **Base URL**, the default chat
  deployment and the default utility deployment (Settings, Artificial intelligence). Added the SEO part (Open Graph,
  Twitter, Google schema) and the Search Optimization part to Event, filled Spring Open House's **Meta description** and
  **Default social image**, and ran **Audit all pages** so the SEO tab shows a score. Created the profile **Contoso site
  assistant**, the role **Content editor** and the empty plan **Copy site settings** with an import recipe.
- The tools are picked by their title (`.tool-item[data-tool-name=...]`), not by position. On the SEO tab the **SEO
  score** box comes first, then the SEO part (Render, Page title, **Meta description**, Canonical, Meta robots), then the
  Search Optimization fields (**Focus keyphrase** first), then the Social cards and **Google schema**.
- The Content editor role's permission list shows the four Advanced SEO permissions together when the filter says `SEO`:
  **Ask AI to review pages and suggest SEO improvements**, **Audit pages for SEO on demand**, **Manage the advanced SEO
  settings** and **View the SEO scores and reports of pages**; ticking the first does not tick the others.
- `04-ask` is a live answer of the site's model: the assistant set the Article type up as an Article with its
  properties on the first try.
- No narration changed against the package: the screen matches it.

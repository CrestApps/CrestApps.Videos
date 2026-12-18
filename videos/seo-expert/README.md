# SEO Expert

**Feature:** `CrestApps.OrchardCore.Seo` (Advanced SEO), with `CrestApps.OrchardCore.AI.Agent` (Orchard Core AI Agent)
and `CrestApps.OrchardCore.AI.Chat` (AI Chat)

An AI assistant that reads the SEO page audits and drafts the fixes. The video creates an AI profile from the **SEO
Expert** profile template (Artificial intelligence, Profiles, **Add profile**, the **New AI profile** window), shows
what its tools do on the **Capabilities** tab (four that read the overview, the pages, a page's report and a page as
Markdown; three that save drafts: **Update SEO metadata**, **Update search optimization**, **Propose content edit**)
and the **SEO agent** that carries them for another assistant, then holds live chats: which pages score worst and
why, one page's report, a better title, meta description and direct answer saved as a draft, the focus keyphrase and
questions saved to the same draft. The draft is opened from the chat's link, compared with the published page,
published by hand, and audited again from the chat. Last, who may use it: the profile's **Query AI profile**
permission, **View the SEO scores and reports of pages** for the reading tools, and the right to edit the page for
the draft tools. The page scores and the Search Optimization part are taught by `seo-page-scores` and
`seo-search-optimization-and-audits`; the structured data tools by `advanced-seo-assistant-and-administration`. The
video shows the admin only: no code, no key, no JSON.

## Recording it again

Fake data only (Contoso Garden Center). The full shot list, the post texts and the prompts are in `shots.md`.

1. `newsite seoexpert Blog` (site name **Contoso**, Blue admin scheme; the Blog recipe's theme stays on the front end).
2. Enable `OrchardCore.Seo`, `CrestApps.OrchardCore.Seo`, `CrestApps.OrchardCore.AI`,
   `CrestApps.OrchardCore.OpenAI.Azure`, `CrestApps.OrchardCore.AI.Chat`, `CrestApps.OrchardCore.AI.Agent`.
3. Settings: **Base URL** `http://localhost:<port>` (Settings, General: the audits read pages from it); the Azure
   OpenAI chat deployment as default chat and utility deployment (Settings, Artificial intelligence, Default
   deployments).
4. Add the **SEO** and **Search Optimization** parts to **Blog Post**. Create the four blog posts of `shots.md`
   (Garden notes, Watering, Compost weak; the raised beds guide stronger, with its SEO fields), publish them, and run
   **Audit all pages** (Content, SEO, Overview) until Content, SEO, Pages shows their scores. Check that the role
   **Editor** has the three Advanced SEO permissions of its default stereotype and not **Query AI profile -
   seo-expert**. `snap seeded`.
5. Record `03-create`, `snap profile`, then `04-tools` (no save), `05-ask` to `07-publish` in one conversation
   (live answers), `08-who`. Chapters `01` and `02` are slides.

Docs-vs-code differences and the unused permission **Ask AI to review pages and suggest SEO improvements** are in
`shots.md` ("Docs fixes", "Possible bugs").

### What the December 2026 recording did

- Site: setup recipe **Blog**, site name **Contoso**, Blue admin scheme; features **Advanced SEO** (with **Seo**), **AI**, **Azure OpenAI**, **AI Chat**, **Orchard Core AI Agent**; **Base URL** `http://localhost:5503`; the site's default chat and utility deployment set in **Settings, Artificial intelligence**. Blog Post got the **SEO** and **Search Optimization** parts; four posts (Garden notes, Watering, Compost, and the raised beds guide with its SEO fields) were published and audited before the first clip (all pages grade B, 80 to 85).
- `03-create`: the **Technical name** box is filled in with `SeoExpert` by the template; the clip clears it and types `seo-expert` (the name cannot be changed later).
- `04-tools`: nothing is saved. The **Search engine optimization** group lists the seven SEO Expert tools ticked; **Search content items** is in **Content management**.
- `05-ask` to `07-publish`: one live conversation with the site's Azure OpenAI chat deployment; the waits for the answers are cut out. The answers differ at every take. In this take the first save of the draft changed the title, the description, the keyphrase and the question, but not the body ("the passage was not found"); the clip asks once more ("Add the heading and answer at the top of the body as a draft.") and the second save puts the question heading and its answer at the top of the body. The model writes the editor address of the draft as plain text, not as a link, so the clip opens that address. The questions it saved to the SEO part include the titles of two other posts; a retake may give a better list.
- `07-publish`: the published page is compared in a second tab before **Publish**, then again after it.
- `08-who`: ticks **Query AI profile - seo-expert** on **Editor**, shows **Query any AI profile**, the three Advanced SEO permissions the role already has, and **Edit content for others / Edit own content**, then saves. Restore the `profile` snapshot before a retake.
- The chat page shows its history panel once a conversation exists; the title the site gave the conversation is an odd sentence of the model (a quirk of the title generator, not part of this video).
- Checked the finished video with OCR (the on-screen text of every frame): only fake names, example addresses, the local site address in the page's Permalink box and the public docs address appear; no key, token, secret or deployment name.

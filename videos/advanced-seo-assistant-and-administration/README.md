# Advanced SEO: Assistant and Administration

**Feature:** `CrestApps.OrchardCore.Seo` (with `CrestApps.OrchardCore.AI` and `CrestApps.OrchardCore.AI.Agent` for the Search Engine Optimization tools, and Orchard Core's `OrchardCore.Seo` and `OrchardCore.Deployment`)

The second Advanced SEO video. It shows how to give an AI profile the four Search Engine Optimization tools (or the SEO Agent that carries them), ask the
assistant to describe a content type and check its work, how Advanced SEO uses what editors entered in Orchard Core's
SEO part, which permission guards the settings, and how two deployment plan steps move the settings to another site.
A slide chapter covers checking a page with a validator and pages built by a developer. The video shows the admin
only: no code, and the structured data itself is never read out or held on screen. The title, description, tags and
chapters YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (the organization "Contoso", a made-up event and articles). Two steps (`ask-1` and `ask-2` in
`04-ask`) call the chat model of the site's Azure OpenAI connection (`newsite` sets it up); the answer on screen is
real, and the clip is cut while the model works. Never show the connection's key.

1. Use the site the `advanced-seo` video left (Blank recipe, site name **Contoso**, the Event type with its
   Schema.org part and the item **Spring Open House**, the Article type without it), or prepare it as that package's
   README says. Turn on **AI Services**, **Orchard Core AI Agent**, **AI Chat**, **Azure OpenAI Chat**, **SEO**,
   **Roles** and **Deployment**, and choose the default chat deployments under Settings, Artificial Intelligence.
2. Add the **SEO** part to the Event type with its three groups turned on in the part's settings (**Display Open
   Graph**, **Display Twitter**, **Display Google Schema**; otherwise the item's SEO tab shows only the meta
   description and the images). On the item **Spring Open House** fill in **Meta Description** (`Meet the Contoso team
   at our spring open house on 17 April.`) and **Default social image** (`contoso-logo.png`); leave Google Schema empty.
3. Create the chat profile **Contoso site assistant** (type Chat, no tools), the role **Content editor** and the
   deployment plan **Copy site settings** (no steps). Then `snap seeded-2`.
4. Record the clips in order: `03-tools`, `04-ask`, `05-seo-part`, `06-permissions`, `07-deploy`. `03-tools` ticks the
   four tools and then the **SEO Agent**: ticking an agent clears the ticks of the tools it carries, so the saved
   profile has the agent. `04-ask` asks for `Set up the Article content type as a schema.org Article.`; the model
   sometimes only describes the type instead of setting it up, so the clip checks that Article now has its Schema.org
   part and fails otherwise: restore the copy and record it again. Chapters `01`, `02` and `08` are slides.
5. The Search Engine Optimization group of the tool list has five tools on a Blank site (**Get Robots.txt** besides the
   four of this feature), and the **Search tools...** box matches titles and descriptions only, so the clip scrolls to
   the group instead of searching.

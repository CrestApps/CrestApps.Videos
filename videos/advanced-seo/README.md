# Advanced SEO

**Feature:** `CrestApps.OrchardCore.Seo`

Why search engines and AI agents need structured data, how the site settings, the Schema.org part and the item's
Schema.org tab fit together, and how to describe who publishes the site (both cards of the settings page), describe
the Event content type (a type, its property cards, where each value comes from, fixed values and Liquid templates,
adding and removing properties), and fill in an event's details on its Schema.org tab. The AI assistant, the SEO
part, the permission, the deployment step and checking a page are in the second video,
`advanced-seo-assistant-and-administration`. The video shows the admin only: no code, and the structured data itself
is never read out or held on screen. The title, description, tags and chapters YouTube shows are in `video.json`; the
shot list is in `shots.md`.

## Recording it again

Fake data only (the organization "Contoso", a made-up event, articles and a recipe). No step calls a model, so the
whole video records with outbound calls blocked.

1. `source C:/cavideo/r4/env.sh <lane> <port>`, then `newsite seo Blank`: a fresh SQLite site named **Contoso**, user
   `admin`, Blue admin scheme, behind the dead proxy.
2. Enable the features (Tools, Features): Contents, Content Types, Title, Autoroute, HTML, Content Fields, Liquid,
   Media, SEO and **Advanced SEO** (`enable OrchardCore.Contents ... CrestApps.OrchardCore.Seo`), and enable and
   make **The Theme** current (Design, Themes), so that content items have a public page.
3. Import `seed.recipe.json` (Tools, Deployments, JSON Import; `recipe seed.recipe.json`). It creates the **Event**
   type without the Schema.org part, the **Article** type, the **Recipe** type with a Schema.org part, the event
   **Spring Open House**, the articles **Returns policy** and **Opening hours**, and the recipe **Lemon cake**
   (`make_seed.py` writes it). Put any square PNG named `contoso-logo.png` in the root of the media library
   (`App_Data/Sites/Default/Media/`) so that `/media/contoso-logo.png` exists.
4. `snap seeded`, narrate, and record the clips in order: `03-publisher`, `04-content-type`, `05-item`. `04` adds
   and configures the Schema.org part that `05` fills in, so `snap after04` before `05` and restore it for a
   retake. Chapters `01` and `02` are slides.
5. Keep the site for `advanced-seo-assistant-and-administration`, which records on it next.

The settings page, the content type editor and the item's Schema.org tab are recorded as they are: the property
cards of the Event type are the ones the editor proposes when you choose the type Event.

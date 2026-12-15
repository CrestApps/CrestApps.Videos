# Content AI Agents: Pages, Types, Menus, Media, SEO and Search in the Admin Chat

**Feature:** `CrestApps.OrchardCore.AI.Agent` (with Contents, Content Types, Menu, Autoroute, Media, URL Rewriting,
Indexing, Lucene and Search)

Why the content agents save screen-hopping, how each agent comes with its Orchard Core features, ticking **Content
Agent**, **Content Type Agent**, **Site Structure Agent**, **Media Agent**, **SEO Agent** and **Search Agent** on the
Capabilities tab of the admin assistant's profile, and real conversations in the admin chat widget that write and
publish articles, add fields to a content type, fill the main menu, set the home page, rename and delete media files,
add a redirect, and build and search a Lucene index, each proved on the admin page or the site; then the per-agent
permissions on a role. The title, description, tags and chapters YouTube shows are in `video.json`; the shot list is
in `shots.md`.

## Recording it again

Fake data only (Contoso, Jamie Chen, Priya Patel, Marcus Hill, example.com). The AI answers are real (the recording
site's Azure OpenAI connection); nothing else leaves the site.

1. Site: `newsite <name> Blank` (one site for the three videos of batch 2-28), then import `seed.recipe.json`
   (Configuration, Import/Export, Import JSON, or `recipe seed.recipe.json`). Code: CrestApps.OrchardCore
   `de69f2ee7`.
2. The seed turns on every feature the three videos need, adds the Article and Event types and five items, the Main
   Menu, three images and a CSV file in the media library, a rate-limit policy, a workflow and the **Admin Assistant**
   profile. Then set Settings, Artificial Intelligence, Admin Widget, **Chat profile** = Admin Assistant, and create
   the users of `shots.md`. `snap seeded`.
3. Record in order: `03-agents`, `04-content`, `05-types`, `06-structure`, `07-media`, `08-seo-search`,
   `09-permissions`. Restore the seeded snapshot before each full take: the conversations change the site.

## What the recording session did

- Recorded on the Blank site Contoso (second site of batch 2-28) from `seed.recipe.json`; the admin widget is set to the side panel and uses the profile Admin Assistant, whose six agents are ticked on camera. The AI connection, model and keys are never shown.
- The Site Structure Agent adds the three menu items but leaves the menu as a draft (it has no publish tool; the Content Agent does), so the narration of `nav-1` says the menu is opened and Publish is clicked by hand. The prompt therefore does not ask it to publish.
- The Shipping times article was published by admin after Jamie's edit, so the first question about drafts names only Summer sale 2025.
- Answers are the model's and differ between takes; the clips were recorded in order from one copy of the site, with the clips after the content chapter restored from a copy taken after it.

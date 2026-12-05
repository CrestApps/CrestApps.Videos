# WebMCP

**Feature:** `CrestApps.OrchardCore.AI.WebMcp`

Why a browser's AI assistant needs tools from the page, how the two WebMCP settings cards (Availability and Exposed Tools), the WebMCP tools part, the page tools and
the profile option fit together, and how to choose the tools every page offers, offer storefront tools to shoppers who
are not signed in, offer tools on one product's page, let the admin chat widget fill in the form of the page you
have open, and give roles the two WebMCP permissions. The video shows the admin and the storefront only: no code or configuration files. The title, description,
tags and chapters YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (the store "Contoso", made-up products). One clip (`07-chat`) calls the chat model of the site's Azure
OpenAI connection through the admin chat widget; the answer on screen is real.

1. `source C:/cavideo/r4/env.sh <lane> <port>`, then `newsite webmcp OnlineStore` in the background (several
   minutes): site name **Contoso**, SQLite, user `admin`, Blue admin scheme, the AI connection. `localhost` counts as
   a secure address, which WebMCP needs.
2. Never show the AI connection's key; mask deployment names where a list shows them.
3. `prepare` enables the features **AI Services**, **AI Chat**, **AI Chat Admin Widget** (it brings **Orchard Core AI
   Agent**), **WebMCP**, **Product Feeds** and **Agentic Commerce** (the store tools need the last two with **Product
   Listing**), chooses the default deployments, creates the chat profile **Contoso admin assistant**, sets it as the
   admin widget's profile, creates the tool instance **Contoso order lookup**, and publishes the seed products of `shots.md`. The two WebMCP cards are left untouched, and the
   Product type has no WebMCP tools part yet: both are done on camera.
4. `snap seeded`, narrate and record the clips in order: `03-settings`, `04-storefront`,
   `05-content-item`, `07-chat`, `08-permissions`. `03` and `04` save the WebMCP settings (each save reloads the site's settings, so wait off
   camera); `04` ends by enabling **Rate Limits** (leave it off before) and is recorded signed in as `admin`, so
   the storefront shows the admin bar. `05` adds the part to the Product type. `08` only shows a role and saves nothing.
   Chapters `01`, `02`, `06` and `09` are slides.
5. Record `07-chat` from the snapshot taken after `04`, before `05` adds the part to the Product type. The page tools
   list only the first 200 form fields of a page, and the part's tool list (hundreds of check boxes) comes before the
   product's Title field, so the assistant cannot find the Title there ("Filling a field" fails and it asks for the
   field's name). Restore the snapshot again before recording `05`.
6. Mask the connection and deployment names with the init script (`VIDEO_INIT_SCRIPT`, outside the
   repository) wherever the profile editor shows them.
7. The video must stay under seven minutes: the recorder pauses are short on purpose, and the slow page loads of
   **Features** and the settings save are recorded off camera.

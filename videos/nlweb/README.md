# NLWeb

**Feature:** `CrestApps.OrchardCore.NLWeb`

Why a site should answer questions asked in plain language, what NLWeb needs before you start (the site's search, or
an AI data source), and how to choose the search indexes and content types it answers from, set the number of results
and the default mode, use AI for follow-up questions, ranking, summaries and answers, offer the Ask the Site (NLWeb)
tool to assistants that connect through the MCP server and to the site's own chat, decide who can ask and who can change the settings, limit how often visitors ask with the Rate Limits feature, and
move the settings to another site with a deployment plan step. The video
shows the admin only: no code, and no request or response of the NLWeb endpoints. The title, description, tags and
chapters YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (the company "Contoso", made-up articles and an event). One step (`mcp-3` in `05-mcp`) calls the chat
model of the site's Azure OpenAI connection; the answer on screen is real.

1. `source C:/cavideo/r4/env.sh <lane> <port>`, then `newsite seo Blank` (site name **Contoso**, SQLite, user
   `admin`, Blue admin scheme, the AI connection), or restore the snapshot the `advanced-seo` videos left (the
   **Article** and **Event** types, the items **Returns policy**, **Opening hours** and **Spring Open House**, **The
   Theme** current).
2. Enable these features: Indexing, Search, Lucene (`OrchardCore.Lucene` and `OrchardCore.Search.Lucene`),
   **NLWeb** (brings **Advanced SEO**), **AI Services**, **Orchard Core AI Agent**, **AI Chat**, **Model Context
   Protocol (MCP) Server**, **Deployment**, **Roles**, and the **Azure OpenAI** provider (`CrestApps.OrchardCore.OpenAI.Azure`)
   so the site's connection lists its deployments. **AI Data Sources** is enabled by a provider feature only: turn on
   **AI Data Sources: Azure AI Search** (`CrestApps.OrchardCore.AI.DataSources.AzureAI`), which shows the **Data
   Source** card with **None** only (nothing is connected). **Rate Limits** stays off: `06-who` enables it.
3. Settings, Artificial Intelligence: choose the chat deployment as the default chat and the default utility
   deployment. Seed the article **Support plans** ("Contoso offers three support plans. Basic includes email support.
   Plus includes email and phone support on weekdays. Premium includes phone support around the clock."), a Lucene
   content index **content** (Article and Event, published versions; reset and rebuild it after the articles exist),
   the chat profile **Contoso site assistant** (type Chat, no tools) and the empty deployment plan **Copy site
   settings**. The NLWeb settings stay at their defaults. `snap nlweb`.
4. Record the clips in order with the site running: `03-settings`, then `snap after03`; `04-ai`; then untick
   **Rank the results** and save the page (so `05-mcp` makes no ranking call) and `snap after04`; `05-mcp`
   (retry if the answer does not mention the plans), `snap after05`; `06-who` and `07-deploy` each start from
   `after05`. `03` saves the index selection that `05` needs for its answer. `06-who` shows the two permissions on the
   **Anonymous** and **Editor** roles without saving (the Administrator role has no permission search box) and
   enables Rate Limits; `07-deploy` adds a step to the plan **Copy site settings**. Chapters `01`, `02` and `08` are
   slides.
5. Use a mask script for the deployment names (a connection name and two deployment names are drawn in the **AI
   deployment** list of `04-ai`, also in the group label of the list).

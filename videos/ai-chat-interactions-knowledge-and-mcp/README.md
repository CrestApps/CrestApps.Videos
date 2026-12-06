# Chat interactions: your files and connected tools

**Feature:** `CrestApps.OrchardCore.AI.Chat.Interactions` (with AI Documents for Chat Interactions, AI Data Sources and the MCP client and server)

The two parts of a chat interaction that `ai-chat-interactions` only names: the **Knowledge** tab (uploading a file
and asking about it, downloading and removing files, the document retrieval mode, answering from a data source) and
the **Connections** of the **Capabilities** tab (ticking a Model Context Protocol connection and letting the
assistant call a tool of the connected server). It replaces the silent reel chapters "Ask about a PDF" (as far as it
was recorded in a chat interaction) and "MCP tools in the chat". Creating a data source and a connection have their
own videos (`ai-data-sources`, `ai-mcp`). The video shows the admin only: no code or configuration files.

## Recording it again

Not recorded yet: this folder is the content package. The recording session completes this section with what it did.

1. `export VR=<worktree>; source C:/cavideo/r4/env.sh <lane> <port>`, and the site of batch `1-18-reels`
   (`newsite ai-reels Blank`: Contoso, SQLite, `admin`, Blue admin scheme, behind the dead proxy, with the live Azure
   OpenAI connection: a chat and an embedding deployment). Start a **local Elasticsearch** (8.x, single node,
   security off, port 9200) as the README of `ai-documents` describes.
2. `enable` the features and seed the records listed in `shots.md`: the **Contoso documents** index, the articles
   recipe of `ai-data-sources`, the **Help articles** data source, the MCP Server settings (cards
   **Authentication** and **Exposed Tools**), and the MCP connection **Contoso site tools**, which points at the
   site's own MCP server (so no outside server is contacted). Then `snap seeded`.
3. The file that is uploaded is `seed/return-policy.md` of `ai-documents` (`make_docs.py` writes it again).
4. Narrate, then record the clips in order: `03-settings` (saves nothing), `04-documents` (creates the interaction
   **Return policy questions** and uploads the file), `05-files` (same interaction; it opens the Remove File
   confirmation and cancels it), `06-datasource` (same interaction; first remove the file off camera so the answer
   can only come from the data source), `07-mcp` (a second interaction, **Tools test**). To record again,
   `restore seeded`.

## What the recording did

- The site has the AI Documents feature for chat interactions, the Elasticsearch AI Documents index *Contoso documents*,
  the data source *Help articles* (four synced articles) and the MCP connection *Contoso site tools* (the site's own
  MCP server with only the date and time tool exposed). The seed file is `seed/return-policy.md`; the clip uploads it
  with the **Browse Files** file chooser. Names of the real connections are replaced on screen by *Contoso*.
- The native confirmation of **Remove File** is not drawn in a recording: the clip clicks the button and dismisses the
  box, and the narration says "after you confirm". The **Document retrieval mode** list is a native list that is not
  drawn either, so the clip highlights the list and the hint under it.
- **Strictness** and **Retrieved documents** are not empty: they hold the defaults 3 and 5. The narration of `ds-3` says so.
- The answers are real (the chat model of the site). The model sometimes answers the date from memory, so the clip asks
  "What is the date today? Use your tools."; the narration of `mcp-3` is unchanged.
- The answer of `doc-5` names `return-policy.md` as a numbered source; the narration of `doc-5` now says so.
- Product bug found: choosing a file on the Knowledge tab failed with "The antiforgery token is missing or invalid."
  (the same for **Remove File**). The recording ran on the build of the fix,
  [CrestApps.OrchardCore#1478](https://github.com/CrestApps/CrestApps.OrchardCore/pull/1478).

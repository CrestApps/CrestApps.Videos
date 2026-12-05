# AI at a glance

**Feature:** `CrestApps.OrchardCore.AI` (AI Services, with AI Chat, AI Chat Interactions, AI Data Sources, AI Tool Instances and the MCP client)

A tour of the Artificial Intelligence menu for someone who has not used it yet: the chain every assistant rests on
(connection, deployment, profile, chat), then the list pages of each step, where knowledge and tools fit, the site
settings, and which video to watch next. It replaces the silent "AI features at a glance" reel chapter. Each feature
keeps its own video; this one only shows where things are. The video shows the admin only: no code or configuration
files.

## Recording it again

Not recorded yet: this folder is the content package. The recording session completes this section with what it did.

1. `export VR=<worktree>; source C:/cavideo/r4/env.sh <lane> <port>; newsite ai-reels Blank`: a fresh site, **Blank**
   recipe, site name **Contoso**, SQLite, user `admin`, Blue admin scheme, behind the dead proxy, with the live Azure
   OpenAI connection (chat and embedding deployments). One real model answers the single question of `05-chat`.
2. The connection and the deployments are configuration-based, so both lists show them under their
   "Configuration-based" heading. If their real names or the host name show, use the mask script of
   `ai-chat-interactions` (`VIDEO_INIT_SCRIPT`) to show them as **Contoso AI**, `contoso-chat` and
   `contoso-embedding`; never commit that script.
3. `enable` the features and seed the records listed in `shots.md`, set the default deployments, then `snap seeded`.
4. Narrate, then record the clips in order: `03-connections`, `04-profiles`, `05-chat`, `06-knowledge`,
   `07-settings`. Only `05-chat` creates anything (one chat session and one chat interaction); `restore seeded` to
   record it again.

### What the recording did

- Site `newsite ai-reels Blank`; features: AI Services, AI Connection Management, Azure OpenAI Chat, AI Chat, AI Chat
  Interactions, AI Personas, AI Tool Instances, Model Context Protocol (MCP) Client, and **AI Data Sources - Elasticsearch**
  (AI Data Sources alone is "on demand": it does not show its menu or page until a provider feature is on; the list is
  empty in the video).
- Seeds (off camera): profiles Support assistant, Website assistant (Chat) and Summarize a ticket (Utility); persona
  Friendly helper; tool instance Order Lookup API (HTTP API Request, `https://orders.example.com`); MCP connection
  Contoso tools (`https://mcp.example.com`); default chat and utility deployment `gpt-4.1-mini`, default embedding
  `text-embedding-3-small` in Settings > Artificial Intelligence.
- The configuration-based connection name showed the developer's own name; a mask script (text replaced by "Contoso AI",
  `VIDEO_INIT_SCRIPT`, not committed) showed it as Contoso AI. Deployments show only model names.
- `05-chat` creates one chat session and one chat interaction; the question is "What can you help me with?".

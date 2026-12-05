# Agentic commerce protocols: UCP, ACP and AP2

**Feature:** `CrestApps.OrchardCore.AgenticCommerce`

The three protocols a store speaks to AI agents, explained in plain words for a store owner: the Universal Commerce
Protocol (UCP) of Google's agents, the Agentic Commerce Protocol (ACP) of ChatGPT, and the Agent Payments Protocol
(AP2, a preview) with its mandates. For each: what it is for, the feature that turns it on, and where it shows in the
admin (the Protocols boxes, the UCP profile, the ACP Request Signatures card, the order updates address and signing
secret). Then agents that talk to other agents (A2A and MCP), the agent product feeds, the store tools of the site's own
AI assistant, and which features to turn on. AP2, A2A, MCP and the assistant have no screen of their own, so they are
narrated slides. The video never shows a payload, an endpoint or a signature. The title, description, tags and chapters
YouTube shows are in `video.json`.

## Recording it again

Fake data only: the store Contoso, the made-up platforms **Tailspin Shopper** (UCP) and **Northwind Assistant** (ACP),
example.com addresses. No agent platform is contacted. The full shot list is in `shots.md`.

1. Use the site of `agentic-commerce-setup` (Online store setup recipe, site name **Contoso**, the recipe **Agentic
   commerce: sample**), or build it again the same way.
2. Seed what "Seed data" in `shots.md` lists: the two platforms, and the product feed's settings so the OpenAI product
   feed card counts products.
3. Leave **Agent Payments Protocol (Preview)** off: `05-ap2-feature` only shows it in the features list.
4. Copy the site's `App_Data` aside, narrate, and record the clips in order: `03-ucp`, `04-acp`, `05-ap2-feature`,
   `07-feeds`. Nothing is saved on camera, so the order does not matter for the data.

The recording session completes this file with what it actually did.

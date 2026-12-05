# AI agents: product feeds and your own assistant

**Feature:** `CrestApps.OrchardCore.AgenticCommerce.Feeds`

How AI agents learn a store's catalog: which products agents may show and buy (the two boxes under Settings, Commerce,
Product Feeds, and the two choices on a product's Product Feed part), every card of Settings, Commerce, Agent Feeds (the
OpenAI Product Feed and what it leaves out, target countries, the daily SFTP push with all its fields, the ACP feed
APIs and when the store pushes), the store tools and the Shop Agent of the site's own AI assistant on an AI profile, the storefront tools offered to
visitors through WebMCP, and the feature and permission behind the page. The shopping feeds for Google, Meta and TikTok
are in the published `product-import-and-feeds` video. The video shows the admin only: no file contents, no code. The
title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only: the store Contoso, the made-up platform address `feeds.northwind-assistant.example.com`, the made-up
SFTP host `sftp.example.com`, placeholder keys. Nothing is pushed anywhere: the site runs with the dead proxy. The full
shot list is in `shots.md`.

1. Use the site of `agentic-commerce-setup` (Online store setup recipe, site name **Contoso**, the recipe **Agentic
   commerce: sample**, which turns on Agent Product Feeds and Product Feeds), with **Base url** set under Settings,
   General.
2. Enable the AI features listed in `shots.md` for `07-assistant` (no chat is opened: the clip only opens a
   profile's Capabilities tab and the WebMCP card).
3. Seed what "Seed data" in `shots.md` lists, copy the site's `App_Data` aside, narrate, and record the clips in order:
   `03-products`, `04-feed`, `05-sftp`, `06-api`, `07-assistant`, `08-access`.

The recording session completes this file with what it actually did.

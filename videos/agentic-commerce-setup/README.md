# Sell through AI agents: setup

**Feature:** `CrestApps.OrchardCore.AgenticCommerce`

Why a store sells through AI agents, how an agent buys (narrated slides, in plain words), where agent platforms,
protocols and settings are, what to prepare (the base URL, the store's policies, the payment provider, the product
feed), and how to add an agent platform, give it its API key and signing secret, and test it with test credentials
until its first order shows under Commerce, Orders. Checkout and payment settings, agent orders, embedded checkout,
account linking and troubleshooting are in `agentic-commerce-checkout-and-orders`; the protocols are explained in
`agentic-commerce-protocols`. The video shows the admin only: no code, no payloads, no configuration files. The title,
description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only: the store Contoso, the made-up platform **Northwind Assistant**, example.com addresses. No agent
platform and no payment provider is contacted. The full shot list is in `shots.md`.

1. `newsite agentic OnlineStore` (site name **Contoso**, SQLite, user `admin`, Blue admin scheme, dead proxy). The
   site runs as Production, so off camera allow the test payment provider there (the shell configuration key in
   `shots.md`, "Site") and restart.
2. Prepare the shop as the Orders video does (products, a shipping zone **Everywhere** with a flat rate).
3. Run the recipe **Agentic commerce: sample** (Tools, Recipes). It turns on Test payments, Agentic Commerce, both
   protocols and the agent feeds, and adds the *Test agent platform*.
4. Seed what "Seed data" in `shots.md` lists, copy the site's `App_Data` aside, narrate, and record the clips in order:
   `04-before`, `05-platform`, `06-keys`, `07-test`.
5. Between `06-keys` and `07-test`, off camera, place the test order with the request described under "The order from
   an AI agent" in `shots.md`, using the API key that `06-keys` showed.
6. The API key and the signing secret appear on screen in `06-keys`. They belong to the throwaway site; make a new key
   and a new secret off camera after the recording so the ones in the video never work.

The recording session completes this file with what it actually did.

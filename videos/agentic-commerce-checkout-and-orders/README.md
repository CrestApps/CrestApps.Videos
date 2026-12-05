# AI agents: checkout, payment and orders

**Feature:** `CrestApps.OrchardCore.AgenticCommerce`

What a store owner decides once agent platforms may buy: the Agentic Commerce settings (the checkout lifetime, open
checkouts per platform, platforms the store doesn't know, the Stripe business profile, Google Pay, 3-D Secure by
agents), a platform's payment handlers, agent orders under Commerce, Orders with the AI agents channel, embedded
checkout, account linking, pausing or removing a platform, and four troubleshooting checks. Adding and testing a
platform is in `agentic-commerce-setup`; the protocols are explained in `agentic-commerce-protocols`. The video shows
the admin only: no code, no payloads, no configuration files. The title, description, tags and chapters YouTube shows
are in `video.json`.

## Recording it again

Fake data only: the store Contoso, the made-up platforms **Northwind Assistant** and **Tailspin Shopper**, example.com
addresses, placeholder IDs. No agent platform and no payment provider is contacted. The full shot list is in
`shots.md`.

1. Use the site of `agentic-commerce-setup` after its clips (Online store setup recipe, site name **Contoso**, the
   recipe **Agentic commerce: sample**, the Test payments provider allowed on the Production host, see that package's `shots.md`), with the platform **Northwind
   Assistant** holding an API key.
2. Seed what "Seed data" in `shots.md` lists: a second platform **Tailspin Shopper** (UCP), one paid agent order, one
   agent checkout left open so a draft order exists, and one agent order with a shipment.
3. Copy the site's `App_Data` aside, narrate, and record the clips in order: `03-checkouts`, `04-pay`, `05-orders`,
   `06-embedded`, `07-link`, `08-stop`. `08-stop` deletes Tailspin Shopper, so record it last.

The recording session completes this file with what it actually did.

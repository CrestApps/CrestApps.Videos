# Agentic commerce for administrators

**Feature:** `CrestApps.OrchardCore.AgenticCommerce`

The administrator's side of selling through AI agents: every feature of the module on the Features page and what it
adds, the two recipes (the sample setup and UCP account linking), where Test payments may run, the three permissions
on a role, setting up account linking (the recipe, then an OpenID Connect application for the platform), the three
background tasks, the **AI agent platforms** deployment step that moves platforms without their credentials, and the
Sales Summary dashboard widget counting only agent orders. The store owner's screens are in
`agentic-commerce-setup` and `agentic-commerce-checkout-and-orders`. The video shows the admin only: no code, no
recipe files, no configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only: the store Contoso and the made-up platform **Tailspin Shopper**. No agent platform is contacted. The
full shot list is in `shots.md`.

1. `newsite agentic-admin OnlineStore` (site name **Contoso**, SQLite, user `admin`, Blue admin scheme). Do **not**
   run the agentic commerce recipes beforehand: `04-recipes` and `06-linking` run them on camera. Enable only
   **Agentic Commerce**, **Deployment** and the AI features with **Orchard Core AI Agent** first, so `03-features`
   shows a mix of enabled and disabled features. The site runs as Production: allow the Test payments provider off
   camera (see `agentic-commerce-setup/shots.md`, "Site") for the paid agent order behind `09-dashboard`.
2. Seed what "Seed data" in `shots.md` lists (the Store manager role, a deployment plan, the admin dashboard).
3. Copy the site's `App_Data` aside, narrate, and record the clips in order: `03-features`, `04-recipes`,
   `05-permissions`, `06-linking`, `07-tasks`, `08-deploy`, `09-dashboard`, `09-tools`. `04-recipes` turns on the features the
   later clips need, so the order matters.

The recording session completes this file with what it actually did.

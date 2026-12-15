# Admin AI Agents: Users, Security, Settings, Tenants and Workflows in the Admin Chat

**Feature:** `CrestApps.OrchardCore.AI.Agent` (with Users, Roles, Rate Limits, Settings, Features, TheAdmin, Tenants,
Recipes, Deployment and Workflows)

Why the admin agents help with questions spread over many screens, how each agent comes with its Orchard Core
features, ticking **User Access Agent**, **Security Agent**, **Site Configuration Agent**, **Admin Design Agent**,
**Tenant Agent**, **Deployment Agent** and **Workflow Agent** on the admin assistant's profile, and real conversations
in the admin chat widget that explain a user's access and add a role, turn on a rate-limit policy, rename the site and
enable a feature, add an admin color scheme (and deny making it the default), create a tenant, create a deployment
plan, explain a workflow and turn it off, each proved on the admin page; then the per-agent permissions. The title,
description, tags and chapters YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso, Jamie Chen, Priya Patel, Marcus Hill, example.com). The AI answers are real; nothing else
leaves the site.

1. Site: the shared site of batch 2-28 (`newsite <name> Blank`, then `seed.recipe.json`, the Admin Widget's chat
   profile and the three users; see `shots.md`). Code: CrestApps.OrchardCore `de69f2ee7`.
2. Record after `ai-agents-content-and-media`, from the seeded snapshot, in order: `03-agents`, `04-users`,
   `05-security`, `06-settings`, `07-design`, `08-tenants`, `09-workflows`, `10-permissions`. Restore the snapshot
   before each full take. Keep the Blue scheme: `des-2` denies the default change.

## What the recording session did

- Recorded on the Blank site Contoso (second site of batch 2-28) from `seed.recipe.json`; the admin widget is a side panel with the profile Admin Assistant, whose seven admin agents are ticked on camera (the Tenant Hierarchy Agent is only named).
- Users are asked about by user name (`marcus`): the User Access Agent could not find "Marcus Hill" by display name. Marcus is a Contributor, and the answer names the missing publish permission.
- The Markdown feature is already on in the seed, so the feature step turns on **Publish Later** instead.
- The default admin color scheme step answers **Deny**, so the admin stays Blue. Site name and the other changes are shown on their own pages after each answer.
- The model's answers differ between takes; clips were retaken until the answer matched the narration.

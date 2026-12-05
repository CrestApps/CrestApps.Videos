# AI Webhooks

**Feature:** `CrestApps.OrchardCore.AI.Webhooks` (the AI events) with `CrestApps.OrchardCore.Webhooks` (the subscriptions, the secret and the delivery log)

Why another system needs to hear about AI conversations, how the two features work together, and how to use every
screen under Settings, Webhooks: add a webhook, choose the AI events, copy the signing secret, read the deliveries,
send a test event, send a delivery again, make a new secret, delete a webhook, add the Webhook subscriptions step
to a deployment plan, and find the Webhooks Agent an AI profile can be given. The video shows the admin only: no payloads, headers or code. The title, description, tags and
chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only (the receiver `https://quality.example.com/hooks/ai` does not exist, and the site runs behind the dead
proxy, so nothing is delivered). No AI deployment is needed. The full shot list is in `shots.md`.

1. `source C:/cavideo/r4/env.sh <lane> <port>`, then `newsite aikeys Blank` (site name **Contoso**, SQLite, user
   `admin`, Blue admin scheme), or keep the site the `ai-api-keys` video used.
2. Enable **AI Services**, **AI Chat**, **Orchard Core AI Agent**, **Deployment** and **Roles**. Leave **AI Webhooks** off: `03-add` enables it on camera.
3. Seed before `03-add`: the empty deployment plan **Move webhooks**, the role **AI integrations** and the chat profile
   **Contoso website assistant**. Right after `03-add`, add a second webhook, **Contoso help desk** (URL
   `https://helpdesk.example.com/hooks/ai`, **On** switch off, **Every event, those added later too**), and press
   **Send a Test Event** twice on **Contoso quality tool** (the deliveries all fail at once behind the dead proxy and
   read "The host '127.0.0.1' is on the site's own network", which is what `05-deliveries` shows); take a snapshot.
4. Record the clips in order: `03-add`, `04-events`, `05-deliveries`, `06-manage`.
5. The Signing secret card has a hint under the field that names the request headers: hide it with the init script
   (`VIDEO_INIT_SCRIPT`, outside the repository) so it never shows. Never open a delivery's payload.
6. The permission **Manage webhooks** (role editor, search `webhooks`) sits in the **Webhooks** group. In
   `06-manage`, the **Add Step** dialog of a deployment plan lists **Webhook subscriptions** with its title and
   description only with the display-driver fix in CrestApps.OrchardCore#1442; without it the card is blank. The
   clip was recorded on a build with that fix.

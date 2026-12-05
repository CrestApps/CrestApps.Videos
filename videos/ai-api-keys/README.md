# AI API Keys

**Feature:** `CrestApps.OrchardCore.AI.Chat.Api` (AI Chat WebAPI), which adds Artificial Intelligence, API Keys

Why a program needs a key instead of a password, the two kinds of key, and how to use the API keys screens: make a
server key (areas, roles, an end date, the page that shows the key once), make a browser key (web sites, profiles),
read the list (last used, badges), disable a key, delete one, and find the AI API Keys tools an assistant can be given. The video shows the admin only: no request, header
or code. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only ("Contoso CRM", `https://www.example.com`). The keys on screen are random and belong to a throwaway
site; delete the site's `App_Data` after recording. No AI deployment is needed.

1. `source C:/cavideo/r4/env.sh <lane> <port>`, then `newsite aikeys Blank` (site name **Contoso**, SQLite, user
   `admin`, Blue admin scheme). The same site records `ai-webhooks` next.
2. Enable **AI Services**, **AI Chat**, **Orchard Core AI Agent** and **Roles**. Leave **AI Chat WebAPI**
   (`CrestApps.OrchardCore.AI.Chat.Api`) off: `03-server` enables it on camera.
3. Seed: the role **AI integrations** (no permission ticked), the chat profile **Contoso website assistant**
   (type Chat), then `snap seeded`.
4. Record `03-server` (it enables AI Chat WebAPI, adds **Contoso CRM**, a server key limited to `ai.calls` with the
   role AI integrations), `snap after03`, then `04-browser` (**Contoso website chat**, a browser key for
   `https://www.example.com` and the profile). After `04-browser` create two more server keys without recording:
   **Build pipeline** (`ai.tests`, role AI integrations, **Expires** about three months ahead) and **Old reporting
   script** (`ai.conversations`, **Enabled** cleared); `snap after04`, then record `05-manage` and `snap after05`.
5. The page that shows a new key has a hint under the key that names the request header: hide it with the init
   script (`VIDEO_INIT_SCRIPT`, outside the repository) so it never shows.
6. Badges: the end date is a badge with a clock and the date (its tooltip reads **Expires**); **Disabled**,
   **Server key**, **Browser key** and **Areas: n** are text badges. The Roles and Profiles boxes of the form are
   Bootstrap-select lists: click the box, then the option.

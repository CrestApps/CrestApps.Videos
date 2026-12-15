# The Admin Assistant as a Side Panel

**Feature:** `CrestApps.OrchardCore.AI.Chat.AdminWidget` (with `CrestApps.OrchardCore.AI.Chat` and
`CrestApps.OrchardCore.AI.Agent`)

Why the admin AI assistant can be a side panel, the **Display style** setting of the **Admin Widget** card (**Side
panel (offcanvas)**), and what the panel does: full height at the right edge, widened by dragging its inner edge or with
the arrow keys, **Restore Size**, the page making room so **Publish** stays usable, the panel following you from page
to page, then a real conversation about the page being edited, answered with the **Content Agent**, and **New Chat**
and **Chat History**. Phones, the two remembered layouts and right-to-left pages are on a slide. The floating window
and the other widget settings (`ai-chat-widgets`), and the step cards, approvals and page context
(`ai-chat-approvals-and-page-context`) are named in one clause. The video shows the admin only: no code or
configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only (Contoso, 555 numbers, example.com). The AI answers are real (the recording site's Azure OpenAI
connection); nothing else is contacted, and no key, deployment or connection name is shown.

1. Site: `newsite aiadmin Blank`, then import `seed.recipe.json` (features, the Page type, two pages, the role AI
   managers). Code: CrestApps.OrchardCore `de69f2ee7`. The same site serves `ai-agents-ai-setup`, recorded after this.
2. Seed in `prepare` (see `shots.md`): the deployment **Contoso chat**, the profile **Contoso admin assistant** with
   **Content Agent** ticked and session metrics on, the Admin Widget settings (floating window), two warm-up chats.
3. `snap seeded`; before each take `restore seeded` and clear the site's local storage in the browser.
4. Record in order: `03-settings`, `04-panel`, `05-work`, in a 1920x1080 window.

## What the recording session did

- Recorded on the Blank site Contoso from `seed.recipe.json`, with the Azure OpenAI connection hidden (nothing on camera shows a connection, model or key) and the profile Contoso admin assistant with only the Content Agent ticked. Two warm-up chats were made before the recording so Chat History is not empty.
- Display style starts on Floating window; chapter 03 changes it to Side panel on camera. The window is 1536 by 864 (the page only makes room from 768 pixels).
- The answer to "What is this page about?" came from the page context alone, with no hand-off card, so the narration of that step says the assistant reads the page you are on and does not mention a card. The answers are the model's and differ between takes.
- Chapters 01, 02 and 06 are slides; the phone and right-to-left cases are said, not shown.

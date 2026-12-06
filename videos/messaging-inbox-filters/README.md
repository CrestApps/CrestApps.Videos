# Messaging: Inbox Filters

**Feature:** `CrestApps.OrchardCore.Omnichannel.Messaging` with `CrestApps.OrchardCore.Omnichannel.Messaging.Sms`

How to narrow the messaging inbox: the filter menu with its tabs and counts, the unread-only button, and **More
Filters** with the **Assigned to**, **Queue** and **Campaign** pickers; how filters combine, show as chips and are
cleared; and who is offered which picker. The video shows the admin only: no code or configuration files. The title,
description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only ("Contoso", made-up people and 555 numbers). No SMS provider is reached: Twilio is configured with
made-up credentials and customers' texts are simulated with a signed post to the site's own `/api/twilio/webhook/sms`.

1. `newsite routing Blank`; enable SMS Messaging Channel, Contact Center Work Distribution, Inbound Entry Points and
   Agent Entitlements, Omnichannel Channel Endpoints, Omnichannel Management and User Display Name (display name format *Display name*, so
   people show as Jamie Chen, not `jamie.chen`).
2. Seed the users Jamie Chen and Priya Patel, the Support and Sales lines, queues and entry points, the entitlements,
   the Sales team and the campaign Spring Tune-Up (imported with the channel SMS), as listed in `shots.md`.
3. Simulate the eight customers' texts, have Jamie claim three Support conversations and Priya one Sales conversation,
   then `snap seeded`.
4. Record as `admin`, in order: `03-menu`, `04-more`, `05-clear`. Nothing is changed while recording, so no restore is
   needed between takes.

## Notes from the take

- No narration changed: every step matches the live screen.
- Seed details beyond `shots.md`: the Sales team's members come from **Staff** profiles (the **Staff** feature is on, with a profile for Jamie Chen and Priya Patel in the team), because a team has no member list of its own; the role **Messaging agent** also needs **Access admin panel**, or an agent is refused at **Messaging** > **Inbox**. The Twilio provider is switched on under **Settings** > **Communication** > **SMS**, with made-up credentials (never shown).
- The filters live in the page address, so a fresh page load starts with none. `05-clear` narrows the list (Jamie Chen, then Support) off camera before the capture starts.
- A headless browser draws no open drop-down list, so the take shows the picker highlighted and then its new choice, not the list of options.
- Checked on screen: the menu shows the counts 8, 0, 0 and 4 (**All Conversations**, **My Conversations**, **Favorites**, **Unassigned**); the **Assigned to** list is Anyone, Alex Morgan, Jamie Chen, Priya Patel; **Queue** is Any queue, Sales, Support; **Campaign** is Any campaign, Spring Tune-Up (the campaign was imported with the channel SMS); a picker reloads the list at once and adds a chip; the filter button turns solid blue; "No conversations match these filters." comes with **Clear the filters**; **Unassigned** with **Queue** Support leaves the two unclaimed Support texts.
- Not checked: the slide `06-who` (what an agent without the right to see all conversations is offered), "kept from page to page" (eight conversations fit on one page), and that **Clear the filters** keeps the tab and the unread button.
- Possible bugs seen (not fixed): the label under the search box ("All conversations") is sentence case next to the Title Case menu items; a campaign made in the admin has no channel, so the **Campaign** picker stays empty until the campaign is imported with one.

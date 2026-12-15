# Messaging: Routing Rules

**Feature:** `CrestApps.OrchardCore.Omnichannel.Messaging` with `CrestApps.OrchardCore.Omnichannel.Messaging.Sms`

Why conversations nobody owns need routing rules, how rules are tried in order, and how to add one: the General card,
the four moments of **When the Rule Applies**, the lists of **Conversations the Rule Takes**, a first look at **Who
Gets the Conversation**, a rule assigning a simulated customer's text with the line the thread shows, and the list of
rules with its badges. The second video, `messaging-routing-rules-agents-and-picking`, covers every choice of who gets
the conversation. The video shows the admin only: no code or configuration files.

## Recording it again

Fake data only. No SMS provider is reached: customers' texts are simulated with a signed post to the site's own
`/api/twilio/webhook/sms`.

1. Use the site of the batch (`shots.md`, Site and Seed data; the seed of `messaging-inbox-filters` is the base):
   Support and Sales lines, queues and entry points, the agents Jamie Chen and Priya Patel with an agent profile and a display name (User Display Name), the
   Sales team, the campaign Spring Tune-Up. No routing rule exists yet. `snap seeded`.
2. Keep a second browser session signed in as `priya.patel` with **Messaging > Inbox** open and **Available** on, off
   camera, so the rule can pick her.
3. Record as `admin`, in order: `03-general`, `04-when`, `05-scope`, `06-who` (one continuous take of the New Routing
   Rule page, saved at the end), `07-result` (simulates one text to the Sales line while recording), `08-list`.
   `restore seeded` before a full take.

## Notes from the take

- No narration changed: every step matches the live screen.
- Seed details beyond `shots.md`: the Sales team's members come from **Staff** profiles (the **Staff** feature is on, with a profile for Jamie Chen and Priya Patel in the team); the role **Messaging agent** also needs **Access admin panel**. A small script kept Priya Patel's inbox open in a second session (headless, off camera) while `07-result` was recorded. For the take that is in the video the text came from `+14155550122` (a first try with `+14155550121` was kept as an older conversation).
- `03-general` to `06-who` build the rule across four takes: each clip opens **New Routing Rule** again and fills in, without the camera, what the clips before it entered (name, description, order 10, and the Sales line for `06-who`). `06-who` saves the rule.
- Before `08-list` a second rule, **Everything else** (order 20, **Enabled** cleared, the at-send moment ticked, **Agents signed in to a queue**), was added off camera so the list shows **Signed in to a queue**, **At send**, **Disabled** and `20`.
- Expected side effect seen: the waiting moment of the rule also gave the seed's unclaimed Sales conversations to Priya Patel within minutes, so the inbox in `07-result` shows more of her conversations.
- Checked on screen: a new rule has **Enabled** and the first, second and fourth moments ticked and **Wait (minutes)** 5; the third moment is off; the lists read Every channel, Every number and address, Any queue or none, Any campaign or none; the numbers appear as "Sales line (+1 (415) 555-0200)" under the group SMS; **Deselect All** is spelled that way; the Pick list reads "Round robin: the agent who got a conversation longest ago", "Fewest open conversations", "Least busy: open conversations and live calls"; **Teams** appears after **Members of teams** is chosen; the thread says "Assigned to Priya Patel by the routing rule Lead replies to sales" with the time, and the header says "Assigned to Priya Patel - Sales"; the row actions are the buttons **Edit** and **Delete**.
- A headless browser draws no open drop-down list of a plain list, so the **Agents** and **Pick** lists are highlighted, not opened (the narration does not name their choices); the multiple lists (Channels, Business numbers, Queues, Campaigns, Teams) are drawn open.
- Not checked: that Priya is told ("A conversation was assigned to you"), and the confirmation of **Delete** (nothing was deleted).
- Possible bugs seen (not fixed): after a search in the rule list the header still says "2 items / 2 items in total" while one row shows; the card **Conversations the Rule Takes** offers every campaign while the inbox **Campaign** picker offers only campaigns with a channel (see `messaging-inbox-filters`).

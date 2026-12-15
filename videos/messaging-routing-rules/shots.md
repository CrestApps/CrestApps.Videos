# Shot list: `messaging-routing-rules`

First of two videos on **Messaging > Routing Rules**. This one adds a rule card by card and shows it assign a
conversation; `messaging-routing-rules-agents-and-picking` covers the **Who Gets the Conversation** card in full.

## Site

- Setup recipe: **Blank** (`newsite routing Blank`), site name **Contoso**. One site serves the whole batch
  `2-20-messaging-routing`; this seed is shared, and each package adds its own records.
- Features (`enable ...`): `CrestApps.OrchardCore.Omnichannel.Messaging.Sms` (**SMS Messaging Channel**; brings
  `CrestApps.OrchardCore.Omnichannel.Messaging`, **Omnichannel Messaging Workspace**, which brings **Teams**,
  `CrestApps.OrchardCore.Teams`), `CrestApps.OrchardCore.ContactCenter.Queues` (**Contact Center Work Distribution**),
  `CrestApps.OrchardCore.ContactCenter.EntryPoints` (**Contact Center Inbound Entry Points**),
  `CrestApps.OrchardCore.ContactCenter.AgentEntitlements` (**Contact Center Agent Entitlements**),
  `CrestApps.OrchardCore.Omnichannel.ChannelEndpoints` (**Omnichannel Channel Endpoints**),
  `CrestApps.OrchardCore.Omnichannel.Managements` (**Omnichannel Management**: campaigns, dispositions, subject flows).
  Also `CrestApps.OrchardCore.Users.DisplayName` (**User Display Name**): without it every name on screen (the
  **Assigned to** picker, the thread's routing line, the team members) is the user name `jamie.chen`, because the
  default display name is the user name (`DisplayNameProvider.cs`, `DisplayNameSettings.Type` defaults to Username).
  Do **not** enable **Email Messaging Channel**: with one channel the filter menu has no **Channel** section and the
  thread has one channel tab, which the narration assumes.
- Settings: **Settings > Communication > SMS**: **Twilio** enabled with a made-up Account SID and Auth Token, default
  provider Twilio. Never show this page's secret fields.
- No SMS provider is reached (dead proxy). Customers' texts are **simulated**: post a Twilio-shaped request, signed with
  the made-up auth token (`X-Twilio-Signature`), to the site's own `/api/twilio/webhook/sms` with `From` = the
  customer's number, `To` = one of the business numbers and `Body` = the text, exactly as the published
  `messaging-inbox` and `messaging-routing-and-transfers` recorders do (`videos/messaging-inbox/recorder/` on
  `public/main` has the helper). Replies the site tries to send stay **Queued** or show a failure notice: no step of
  this video sends one.
  Give every simulated text its own made-up `MessageSid` (`SM` + 32 hex characters): the endpoint
  (`Core/CrestApps.OrchardCore.Omnichannel.Messaging.Sms.Core/Twilio/TwilioWebhookEndpoint.cs`) treats a repeated
  `MessageSid` as a redelivery and drops it.

## Seed data

Create in this order, outside the capture (shared by the batch):

1. **Users** (Access Control, Users): `jamie.chen` (display name Jamie Chen, `jamie.chen@example.com`) and
   `priya.patel` (Priya Patel, `priya.patel@example.com`), password as for `admin`. First, under **Configuration,
   Settings, User Display Name**, set **Display name format** to *Display name* and **Display name** to *Optional*;
   then type each user's **Display Name** on the user editor. Give `admin` the display name `Alex Morgan`.
2. **Role** `Messaging agent` with **Use the messaging workspace** and **View your own and your queues' unclaimed
   messaging conversations**; give it to both users. `admin` (Administrator) views all conversations.
3. **Omnichannel Addresses** (Interaction Center, Management, Omnichannel Addresses): `+14155550100` named
   `Support line`, and `+14155550200` named `Sales line`; both **Used for** Text messages (SMS), provider Twilio.
4. **Queues** (Interaction Center, Management, Queues): `Support` and `Sales`.
5. **Inbound Entry Points** (Interaction Center, Management, Inbound Entry Points): `Support texts` (the Support line,
   **Route to** queue, **Target queue** Support, **Queue distribution** Shared pool) and `Sales texts` (the Sales
   line, queue Sales, Shared pool).
6. **Agent Entitlements** (Interaction Center, Management, Agent Entitlements): `admin` for Support and Sales,
   `jamie.chen` for Support, `priya.patel` for Sales.
7. Sign in once as `jamie.chen`, then as `priya.patel`, and open **Messaging > Inbox** (this creates each agent
   profile: without it a rule cannot pick them and **Assigned to** does not list them). Open it once as `admin` too.
8. **Team** (Content, Teams): `Sales team` with the members Priya Patel and Jamie Chen.
9. **Campaign** `Spring Tune-Up`. The campaign editor (Interaction Center, Management, Campaigns) has only **Name**,
   **Campaign group** and **Description**; the inbox's **Campaign** picker lists only campaigns whose channel is a
   messaging channel, and no screen sets a campaign's channel (see Possible bugs). So create it with the Import JSON
   page (Tools, Recipes or Deployment, Import JSON), off camera, using the campaigns recipe step
   (`OmnichannelCampaignStep.cs` in `Omnichannel.Managements/Recipes` has the step name and shape) with the display
   text `Spring Tune-Up` and the channel `SMS`.
10. The customers' texts and claims of `messaging-inbox-filters` may stay (the inbox then is not empty); none of them
    is touched here.
11. No routing rule exists before `03-general`. `snap seeded`.
12. Off camera, a second browser session signed in as `priya.patel`, **Messaging > Inbox** open, **Available** on.
    `jamie.chen` is signed out, so of the two members of the Sales team only Priya is available and the rule picks her.

## Per clip

Views: `src/Modules/CrestApps.OrchardCore.Omnichannel.Messaging/Views/RoutingRules/Index.cshtml`, `Create.cshtml`,
`MessagingRoutingRuleGeneral.Edit.cshtml`, `MessagingRoutingRuleTriggers.Edit.cshtml`,
`MessagingRoutingRuleScope.Edit.cshtml`, `MessagingRoutingRuleCandidates.Edit.cshtml`,
`Views/Items/MessagingRoutingRule.*.SummaryAdmin.cshtml`, `Views/Admin/_ThreadEvent.cshtml`; driver
`Drivers/MessagingRoutingRuleDisplayDriver.cs` (card titles **General**, **When the Rule Applies**, **Conversations the
Rule Takes**, **Who Gets the Conversation**).

### `03-general` (Messaging > Routing Rules, `/Admin/messaging/routing-rules`)

- `gen-1`: highlight **Messaging > Routing Rules** in the menu; the page shows its introduction and the empty list
  ("Nothing here! There are no routing rules at the moment."). Click **Add Routing Rule**. End frame: **New Routing
  Rule**, the **General** card.
- `gen-2`: type **Name** `Lead replies to sales`, **Description** `Texts to the Sales line go to the sales team`.
- `gen-3`: type **Order** `10`; highlight the hint "Rules are tried from the lowest order up...".
- `gen-4`: highlight the ticked **Enabled** box and its hint "A disabled rule is never tried."

### `04-when` (same page, card **When the Rule Applies**)

- `when-1`: scroll to the card; highlight the first checkbox **A contact replies to a conversation nobody owns**.
- `when-2`: highlight **A contact starts a new conversation** and its hint.
- `when-3`: highlight **A workflow or broadcast starts a conversation without an agent** (leave it unticked).
- `when-4`: highlight **A contact's message is still waiting for a person**, then **Wait (minutes)** (shows 5). Untick
  the box for a moment to show that **Wait (minutes)** hides, tick it again. End frame: the first, second and fourth
  boxes ticked, Wait 5.

### `05-scope` (same page, card **Conversations the Rule Takes**)

- `scope-1`: scroll to the card; highlight the hint "Leave a list empty to take every value." and the four lists with
  their placeholders (**Every channel**, **Every number and address**, **Any queue, or none**, **Any campaign, or
  none**).
- `scope-2`: open **Channels** (one choice, **SMS**), close it without choosing. Open **Business numbers and
  addresses**, choose the Sales line (`+14155550200`).
- `scope-3`: open **Queues** (Sales, Support) and close it; open **Campaigns** (Spring Tune-Up), tick it, then click
  **Deselect All** at the top of the open list so it is empty again. End frame: only the Sales line chosen.

### `06-who` (same page, card **Who Gets the Conversation**)

- `who-1`: scroll to the card; open **Agents** to show the five sources, then **Pick** to show the three choices; close
  both.
- `who-2`: choose **Agents** = **Members of teams**; in **Teams** tick **Sales team**; **Pick** stays on **Round
  robin: the agent who got a conversation longest ago**; both checkboxes stay ticked. Click **Save**. End frame: the
  Routing Rules list with the rule.

### `07-result` (Messaging > Inbox)

- Before the step, simulate a text from `+14155550121` to the Sales line: "Hi, I got your offer. Is it still on?".
- `res-1`: open **Messaging > Inbox** as `admin`; the new conversation is at the top. Open it: the header badge says
  **Assigned to Priya Patel** (`_Thread.cshtml`).
- `res-2`: highlight the line in the thread with the route icon: "Assigned to Priya Patel by the routing rule Lead
  replies to sales" and the time.
- `res-3`: stay on the conversation; highlight the queue shown for it (Sales) in the header or the list row.
- Expected side effect: the rule's waiting moment also gives the seed's two unclaimed Sales conversations (`+14155550117`,
  `+14155550118`) to Priya within about five minutes. Record `07-result` soon after saving the rule, or accept it.

### `08-list` (Messaging > Routing Rules)

- `list-1`: the row of **Lead replies to sales**: badges **Teams**, **Round robin**, the order badge `10`, and the
  description under the name. To show **Disabled** and **At send**, seed (off camera, before this clip) a second rule
  `Everything else` with **Order** 20, **Enabled** cleared, the third moment ticked, **Agents signed in to a queue**:
  its row shows **Signed in to a queue**, **Round robin**, **At send**, **Disabled**, `20`.
- `list-2`: type `lead` in **Search** (one row stays), clear it; highlight **Edit** and **Delete** on a row (do not
  delete). The deployment step is narrated over the list; do not open Deployment.

## Verify on screen

- `gen-4`: **Enabled** is ticked on a new rule (`PopulateFields`: `isNew || rule.Enabled`). Which of the four moments
  are ticked on a new rule (the manual says the first, second and fourth); tick them to match the end frame of
  `04-when` if they are not.
- `scope-2`: a number is listed as its name and formatted number, for example "Sales line (+1 415-555-0200)", under the
  group **SMS** (`MessagingRoutingRuleDisplayDriver.PopulateScopeListsAsync`); confirm the number format.
- `scope-3`: **Deselect All** is the bootstrap-select button of a multiple list (`data-actions-box`); confirm its
  spelling.
- `res-1`: that Priya is picked with her inbox open in the second session. If she is not, clear **Only agents available
  for messaging** on the rule off camera and simulate the text again; say so in `DONE.md`.
- `res-1` "who is told": the notice an agent gets ("A conversation was assigned to you") appears in Priya's session,
  not on camera.
- `res-3`: how the conversation shows its queue to a supervisor.
- `list-2`: the row actions may be a menu instead of buttons, by the admin's list settings; say what the screen shows.

## Docs fixes

- `user-manual/messaging-routing-rules.md`, **Pick** table: the choices are named **Round robin**, **Fewest open
  conversations** and **Least busy**; the list on screen reads "Round robin: the agent who got a conversation longest
  ago", "Fewest open conversations" and "Least busy: open conversations and live calls".
- Same page, headings **When the rule applies**, **Conversations the rule takes**, **Who gets the conversation**: the
  cards are Title Case (**When the Rule Applies**, **Conversations the Rule Takes**, **Who Gets the Conversation**).
- Same page: the list's badges (**Signed in to a queue**, **Queue agents**, **Teams**, **Roles**, **Specific users**,
  **At send**, **Disabled**, the order) are not described.
- `user-manual/workflows.md` and the changelog of the pull request name a "Reroute Activity" workflow task nowhere, and
  the code has no such task: what shipped is the follow-up section of the subject flow's **Try Again** and **New
  Activity** actions (covered by `omnichannel-subject-flow-follow-ups`). Nothing to fix unless a page promises the task.

## Possible bugs

- The feature description of **Omnichannel Messaging Workspace** (`Manifest.cs`) lists the picks as "round robin or
  fewest open conversations" and leaves out **Least busy**.
- The **Campaigns** list of the rule offers every campaign, while the inbox's **Campaign** picker offers only campaigns
  with a messaging channel, which no screen can set (see `messaging-inbox-filters`, Possible bugs).
- The deployment step's card is titled "Messaging routing rules" (`MessagingRoutingRulesDeploymentStep.Thumbnail.cshtml`,
  `...Summary.cshtml`), sentence case where admin cards are Title Case ("Messaging Routing Rules"). `list-2` says it as
  words, not as a label.
- The list badge for the at-send moment says "Conversations a workflow or another automated send starts..." while the
  checkbox says "A workflow or broadcast starts a conversation without an agent": two wordings for one thing.

## Docs embeds

- `user-manual/messaging-routing-rules.md`: the whole video under the introduction; chapter 04 "When the rule applies"
  on the section **When the rule applies**; chapter 05 on **Conversations the rule takes**; chapter 07 on **What
  happens when a rule assigns a conversation**.
- `user-manual/messaging.md`: the whole video where the page links to routing rules.
- `omnichannel/messaging-workspace.md`: the whole video on the routing rules section.

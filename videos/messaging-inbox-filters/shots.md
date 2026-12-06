# Shot list: `messaging-inbox-filters`

The person, queue and campaign filters of the messaging inbox. The published `messaging-inbox` (and its next version in
this round) names **More Filters** in one sentence; this video shows the pickers, the chips and the empty state.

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
10. **Customers' texts** (simulated, oldest first), then the claims. Claim by signing in as the agent and clicking
    **Claim** on the conversation:

| From | To | Text | Then |
| --- | --- | --- | --- |
| `+14155550111` | Support line | "Hi, is my bike repair ready?" | Jamie Chen claims it |
| `+14155550112` | Support line | "Can I move my pickup to Friday?" | Jamie Chen claims it |
| `+14155550113` | Support line | "Do you have the blue helmet in medium?" | Jamie Chen claims it |
| `+14155550114` | Support line | "What time do you close today?" | left unclaimed, unread |
| `+14155550115` | Support line | "Is the shop open on Sunday?" | left unclaimed, unread |
| `+14155550116` | Sales line | "Do you sell electric bikes?" | Priya Patel claims it |
| `+14155550117` | Sales line | "Can I get a quote for ten helmets?" | left unclaimed, unread |
| `+14155550118` | Sales line | "Is the spring sale still on?" | left unclaimed, read (open it once as admin) |

    So, for `admin`: **All Conversations** 8, **Unassigned** 4, Jamie holds 3 (all Support), Priya 1 (Sales), Support
    has 5 and Sales 3. No conversation belongs to the campaign, which `clear-2` relies on. No number is spoken.
11. `snap seeded`. Record signed in as `admin`.

## Per clip

Views: `src/Modules/CrestApps.OrchardCore.Omnichannel.Messaging/Views/Admin/Workspace.cshtml` (filter menu, pickers
`#messaging-filter-agent`, `#messaging-filter-queue`, `#messaging-filter-campaign`, chips `[data-inbox-narrowing-chips]`),
`_InboxList.cshtml` (empty states); script `Assets/js/messaging-workspace.js` (a picker submits the form on change).

### `03-menu` (Messaging > Inbox, `/Admin/messaging`)

- `menu-1`: highlight **Messaging > Inbox** in the menu, click the funnel button beside **Search**. The menu shows
  **All Conversations** (active), **My Conversations**, **Favorites**, **Unassigned**, each with a count badge, a
  divider and **More Filters**. End frame: the open menu.
- `menu-2`: close the menu, hover the envelope button (tooltip "Show unread conversations only"), click it: three rows
  stay and the **Unread** badge shows beside "All conversations". Click it again to turn it off. End frame: the full
  list.
- `menu-3`: open the funnel menu, click **More Filters**. End frame: the three pickers **Assigned to** (Anyone),
  **Queue** (Any queue), **Campaign** (Any campaign) under the search box.

### `04-more` (same page)

- `more-1`: open **Assigned to**: the options are Anyone, Alex Morgan, Jamie Chen, Priya Patel (sorted by name). Choose
  **Jamie Chen**. The page reloads by itself. End frame: three rows.
- `more-2`: highlight the chip "Jamie Chen x" above the list, then the funnel button (solid, `btn-primary`).
- `more-3`: open **Queue** (Any queue, Sales, Support), choose **Support**. End frame: the same three rows, two chips
  (Jamie Chen, Support). To make "add up" visible, switch **Queue** to **Sales** for a moment (the list shows "No
  conversations match these filters."), then back to **Support**; skip this if it lengthens the step.
- `more-4`: click the first row. The conversation opens on the right; the list on the left still has the pickers and
  both chips. End frame: conversation open, chips visible.

### `05-clear` (same page, continues from `04-more`)

- `clear-1`: click the chip **Jamie Chen** (tooltip "Remove this filter"). End frame: five Support rows, one chip
  (Support).
- `clear-2`: open **Campaign**, choose **Spring Tune-Up**. End frame: the funnel-with-x icon and "No conversations
  match these filters." with the link **Clear the filters**.
- `clear-3`: click **Clear the filters**. End frame: all eight rows, pickers closed, no chips.
- `clear-4`: open the funnel menu, choose **Unassigned** (four rows); open the menu, **More Filters**, choose **Queue**
  Support. End frame: the two unclaimed Support conversations, the label "Unassigned" under the search box and the chip
  Support.

## Verify on screen

- That the option of `admin` in **Assigned to** exists and reads `Alex Morgan` (the user's display name, seed step 1;
  `MessagingAgentNameProvider.cs`).
- "the filter button turns solid" (`more-2`): the button switches from `btn-outline-secondary` to `btn-primary`; say
  "turns blue" if that reads better with the Blue scheme.
- `who-1`: **Assigned to** is offered when the viewer's scope includes all conversations
  (`MessagingWorkspaceBuilder.cs`, `CanFilterByAgent = scope.IncludeAll`); confirm it is hidden for `jamie.chen` if in
  doubt (not recorded).
- `clear-2`: the **Campaign** picker is there only if the campaign was imported with a messaging channel (seed step 9).
  If the picker cannot be made to appear, record `clear-2` and `clear-3` with **Queue** Sales plus **Assigned to** Jamie
  Chen (no match) and change `clear-2` to "Choose a queue that Jamie does not work. When nothing matches, the list says
  No conversations match these filters."; say so in `DONE.md`.
- `more-4` "kept from page to page": the **Newer** and **Older** links carry the filters (`_InboxList.cshtml`); with
  eight conversations there is one page, so this is not shown.
- Title Case: the menu items are **All Conversations**, **My Conversations**, **More Filters**; the label under the
  search box is "All conversations" / "My conversations" (sentence case); the message link is **Clear the filters**.

## Docs fixes

- `user-manual/messaging.md`, table of the inbox list (lines 44 to 46): the menu items are Title Case on screen
  (**More Filters**, **All Conversations**, **My Conversations**), the page writes "More filters", "All conversations",
  "My conversations". The row should also give the pickers' empty choices (*Anyone*, *Any queue*, *Any campaign*), say
  that a picker with nothing to offer is hidden (and **More Filters** with it), and that **Campaign** lists only
  campaigns that run on a messaging channel ("handed off from one Campaign" is narrower than what the picker does since
  conversations record a campaign in other ways too; see `messaging-routing-rules.md`, **Campaigns**).
- The same row says the chips show "under the buttons": they are under the line with the tab name and the **Available**
  switch, above the list.

## Possible bugs

- **The inbox's Campaign picker can stay empty on a site set up in the admin.** `MessagingWorkspaceBuilder.Filters.cs`
  offers only campaigns whose `Channel` resolves to a messaging channel, but the campaign editor
  (`OmnichannelCampaignFields.Edit.cshtml`: Name, Campaign group, Description) has no channel field, so a campaign
  created in the admin has no channel and is never offered, while the routing rule's **Campaigns** list
  (`MessagingRoutingRuleDisplayDriver`) offers every campaign. A conversation routed by campaign can then not be
  filtered by that campaign in the inbox.
- The label under the search box ("All conversations", "My conversations") is sentence case next to the Title Case
  menu items **All Conversations** and **My Conversations**; the envelope's tooltips mix "Show All Conversations" and
  "Show unread conversations only".

## Docs embeds

- `user-manual/messaging.md`: the whole video under the paragraph that describes the inbox filters (the section on
  the inbox list); chapter 04 "Narrow the list" (`start`/`end`) where the page describes **More Filters**.
- `omnichannel/messaging-workspace.md`: the whole video where the page describes the person, queue and campaign
  filters.

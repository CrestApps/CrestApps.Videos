# Shot list: `messaging-routing-rules-agents-and-picking`

Second of two videos on **Messaging > Routing Rules**: the **Who Gets the Conversation** card, the **Available**
switch, and rules in a chain.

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
10. **Role** `Sales` (Access Control, Roles), given to `priya.patel`, so the **Roles** list of `p-2` has a role that
    means something (the list also offers the site's other roles).
11. **Routing rules** (Messaging > Routing Rules). `messaging-routing-rules` leaves `Lead replies to sales` as below
    and `Everything else` disabled with the at-send moment: edit `Everything else` to match this list (or add both
    if that video was not recorded here):
    - `Lead replies to sales`: **Order** 10, enabled; moments: first, second and fourth, **Wait (minutes)** 5;
      **Business numbers and addresses** = the Sales line; **Agents** = Members of teams, **Teams** = Sales team;
      **Pick** = Round robin; both checkboxes ticked.
    - `Everything else`: **Order** 20, **Enabled** ticked; the same three moments (clear the third); every list
      empty; **Agents** = Every agent who works a queue, **Queue** = The conversation's own queue; **Pick** = Fewest
      open conversations; both checkboxes ticked. Not **Agents signed in to a queue**: a queue sign-in is made on
      **Interaction Center, My Workspace**, which this site does not have (`AgentDesktopStartup` needs Contact Center
      Voice and the soft phone), so that source finds nobody here.
12. For `07-chain`: nobody of the Sales team has the inbox open (close every session of `priya.patel` and `jamie.chen`
    and wait a few minutes, since availability lapses "after a short while"), and `admin` (entitled to Sales, seed step
    6) has **Messaging > Inbox** open with **Available** on in the recording session. So the first rule finds nobody
    available and the second takes the agents entitled to the Sales queue (Alex Morgan and Priya Patel), of whom only
    `admin` is available. Expected side effect: the waiting moment of `Everything else` (every list empty) also gives
    the seed's older unclaimed conversations to `admin` within minutes.
13. `snap seeded`.

## Per clip

Views: `src/Modules/CrestApps.OrchardCore.Omnichannel.Messaging/Views/MessagingRoutingRuleCandidates.Edit.cshtml`
(the script shows the **Queue**, **Teams**, **Roles** or **Users** field for the chosen source),
`Views/RoutingRules/Edit.cshtml`, `Index.cshtml`, `Views/Admin/Workspace.cshtml` (`#messaging-available-toggle`),
`Views/Admin/_ThreadEvent.cshtml`; option names in `Drivers/MessagingRoutingRuleDisplayDriver.cs`.

### `03-queue` (Messaging > Routing Rules, **Edit** on `Everything else`)

- `q-1`: scroll to **Who Gets the Conversation**; open **Agents**: **Agents signed in to a queue**, **Every agent who
  works a queue** (selected), **Members of teams**, **Users in roles**, **Specific users**. Choose **Agents signed in
  to a queue**; the **Queue** field stays.
- `q-2`: choose **Every agent who works a queue** again.
- `q-3`: open **Queue**: **The conversation's own queue** (selected), Sales, Support. Highlight the hint "A
  conversation that belongs to no queue, such as a text a workflow or a dialer sent, takes the agents of any queue."
- `q-4`: choose **Sales**, then put it back on **The conversation's own queue**.

### `04-people` (same page)

- `p-1`: choose **Members of teams**: the **Queue** field is replaced by **Teams**; open it (Sales team) and highlight
  the hint "The members of these teams and of the teams under them." With **Teams** empty, click **Save**: the page
  comes back with "Choose at least one team." under the field (`MessagingRoutingRuleHandler.cs`); nothing is saved.
  Carry on from there (the form keeps **Members of teams**).
- `p-2`: choose **Users in roles**: **Roles** shows; open it (Sales, Messaging agent, ...). Choose **Specific users**:
  **Users** shows; click **Select users**, type `pri` in **Search users**, tick Priya Patel.
- `p-3`: highlight the hint "Only users with an agent profile can get conversations."

### `05-pick` (same page)

- `pick-1`: open **Pick**: "Round robin: the agent who got a conversation longest ago", "Fewest open conversations",
  "Least busy: open conversations and live calls". Highlight the first.
- `pick-2`: highlight the second, then the third; close the list.
- `pick-3`: highlight **Only agents available for messaging** and its hint.
- `pick-4`: highlight **Skip agents at their conversation limit** and its hint "Live calls count toward the limit, each
  as several conversations." Leave the page with **Cancel** (nothing is saved).

### `06-available` (Messaging > Inbox)

- `av-1`: highlight the **Available** switch (on), on the line under the search box, right of the tab name ("All
  conversations"). Hover it: tooltip "Accept routed conversations to your inbox".
- `av-2`: turn it off, then on again. End frame: the switch on.

### `07-chain` (Messaging > Routing Rules, then Messaging > Inbox)

- `ch-1`: the list: `Lead replies to sales` (badges **Teams**, **Round robin**, order 10) above `Everything else`
  (**Queue agents**, **Fewest open conversations**, order 20). Highlight the two order badges.
- `ch-2`: before the step, simulate a text from `+14155550122` to the Sales line: "Can someone call me about the
  spring sale?". Open **Messaging > Inbox**: the conversation is at the top; open it. The thread line reads "Assigned
  to Alex Morgan by the routing rule Everything else".
- `ch-3`: back to **Messaging > Routing Rules**, **Edit** on `Lead replies to sales`, scroll to **When the Rule
  Applies** and highlight **A contact's message is still waiting for a person** with **Wait (minutes)** 5. Cancel.

## Verify on screen

- `q-1` "whatever their presence, but not those who are offline": from the manual; not visible on screen.
- `q-4` skills, `pick-2` "a live call weighs as several conversations", `av-2` "after a short while": from the manual
  and the hints; not visible on screen.
- `av-1`: where the switch sits ("across from the name of the list"): correct the words to what the screen shows. The
  switch is rendered only for a user with an agent profile (`inbox.HasAgentProfile`).
- `ch-2`: that the second rule picks `admin` (entitled to Sales, inbox open, Available on) after the first finds nobody
  available. If Priya is still counted as available, wait longer after closing her session.
- `p-1`: where "Choose at least one team." shows (under **Teams** or in the summary at the top); say "shows" either way.
- `p-2`: the user picker's button (**Select users**) and search box (**Search users**).

## Docs fixes

- `user-manual/messaging-routing-rules.md`, **Agents** table: the page says an agent's messaging limit is "ten by
  default"; the screen does not say where the limit is set. Add where an administrator changes it, or drop the number.
- Same page, **Only agents available for messaging**: it says the switch is "at the top of the inbox, beside the
  conversation list"; it is on the line under the search box, right of the tab name.
- Same page: the **Pick** names differ from the list on screen (see `messaging-routing-rules`, Docs fixes).

## Possible bugs

- With **Agents** set to **Members of teams**, **Users in roles** or **Specific users**, the hint about a conversation
  with no queue is hidden together with the **Queue** field, but nothing says whether a queue's required skills apply
  to those sources (the manual says skills apply "where the queue requires skills" only for the queue sources). Worth a
  hint.
- **Agents signed in to a queue** is the default source of a new rule (`MessagingRoutingRule.CandidateSource`), but a
  queue sign-in is made only on **Interaction Center, My Workspace**, which needs Contact Center Voice and the soft
  phone (`AgentDesktopStartup.cs`). On a site with messaging and no voice, a rule left on the default finds nobody, and
  the form does not say so. A hint, or a messaging-only default (**Every agent who works a queue**), would help.
- **Pick** offers no description for "Fewest open conversations" while the other two carry one after a colon.

## Docs embeds

- `user-manual/messaging-routing-rules.md`: chapter 03 "Agents from a queue" through chapter 05 on the section **Who
  gets the conversation** (or the whole video there), chapter 07 "Rules that work together" on **How the rules work**,
  and chapter 08 beside the tip **Agents are not being picked**.

# Shot list: `messaging-campaign-routing`

Campaign texts routed by campaign: the **Campaign** field of the **Send Text Message** task, the **Campaigns** list of
a routing rule, and the inbox's **Campaign** filter.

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
- In addition: `OrchardCore.Workflows` (**Workflows**) and `CrestApps.OrchardCore.Omnichannel.Crm` (**Omnichannel
  CRM**), then the recipe **Omnichannel CRM starter** (Tools, Recipes) for the **Contact** type.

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
10. **Routing rules** left by the other videos of the batch (`Lead replies to sales`, `Everything else`): clear
    **Enabled** on both, so only the rule made in `04-rule` can assign.
11. **Contact** `Marcus Hill` (Interaction Center, Contacts): mobile `+1 415 555 0131`, published.
12. A **subject** and one **activity** of the campaign **Spring Tune-Up** for Marcus Hill. A subject is a content type
    with the **Omnichannel Subject** part: Interaction Center, Management, Subject Flows, **Add Subject** opens the
    content type editor; create `Tune-Up Call`, add the part, and in the part's settings set **Default campaign** =
    Spring Tune-Up and **Direction** = Outbound (`OmnichannelSubjectPartSettings.Edit.cshtml`). Then on Marcus Hill's
    contact page click **Add Activity**, **Outbound**: **Subject content type** = Tune-Up Call (its hint: the subject
    determines the campaign), **Schedule at** = today, **User to assign activity to** = admin; save. It stays open: the
    campaign lookup takes the contact's last completed campaign activity, or else the last one created
    (`MessagingConversationCampaignResolver.cs`), and Marcus Hill's number is used by no earlier text of the batch.
13. **Workflow** `Text after a missed call` (Tools, Workflows): start event **Contact Center Event** (category
    **Contact Center**), followed by one **Send Text Message** task (category **Contact Center**) with **From**, **To**
    and **Message** filled in as the task's hints suggest, **Agent** and **Campaign** empty. It is never run; leave it
    disabled.
14. `snap seeded`. For `05-inbox`: a second browser session signed in as `priya.patel`, **Messaging > Inbox** open,
    **Available** on.

## Per clip

Views: `src/Modules/CrestApps.OrchardCore.Omnichannel.Messaging.Sms/Views/Items/SendTextMessageTask.Fields.Edit.cshtml`
(fields **From**, **To**, **Message**, **Agent**, **Campaign**),
`src/Modules/CrestApps.OrchardCore.Omnichannel.Messaging/Views/MessagingRoutingRuleScope.Edit.cshtml` (**Campaigns**,
shown only when the site has campaigns), `MessagingRoutingRuleCandidates.Edit.cshtml`, `Views/Admin/Workspace.cshtml`
(`#messaging-filter-campaign`), `Views/Admin/_ThreadEvent.cshtml`.

### `03-task` (Tools > Workflows, **Edit** on `Text after a missed call`)

- `task-1`: the workflow editor; double-click (or **Edit** on) the **Send Text Message** task. The edit page shows
  **From**, **To**, **Message**, **Agent**, **Campaign**. Move the highlight over the first four as they are named.
- `task-2`: highlight **Campaign** (empty; its placeholder is the product's own example) and the first sentences of
  its hint. Type nothing.
- `task-3`: highlight the last sentence of the hint ("Leave it empty to use the campaign of the activity that started
  the workflow, such as the dialer call a disposition was applied to."). Leave with **Cancel**.

### `04-rule` (Messaging > Routing Rules > **Add Routing Rule**)

- `rule-1`: **Name** `Spring Tune-Up replies`, **Order** `5`. Scroll to **Conversations the Rule Takes**, open
  **Campaigns**, tick **Spring Tune-Up**.
- `rule-2`: highlight the hint under **Campaigns**; briefly click **Deselect All** to show the placeholder **Any
  campaign, or none**, then tick **Spring Tune-Up** again.
- `rule-3`: **Who Gets the Conversation**: **Agents** = **Members of teams**, **Teams** = **Sales team**; **Save**.
  End frame: the list with the rule (and the two disabled rules with their **Disabled** badge).

### `05-inbox` (Messaging > Inbox)

- Before the clip, simulate a text from Marcus Hill, `+14155550131`, to the Sales line: "Yes please, book my tune-up
  for Friday."
- `inbox-1`: open the conversation at the top (Marcus Hill). Highlight the thread line "Assigned to Priya Patel by the
  routing rule Spring Tune-Up replies".
- `inbox-2`: click the funnel button, **More Filters**, open **Campaign**, choose **Spring Tune-Up**. End frame: the
  list with Marcus Hill's conversation only and the chip Spring Tune-Up.
- `inbox-3`: click the chip **Spring Tune-Up** (tooltip "Remove this filter"). End frame: the full list.

## Verify on screen

- `task-1`: the menu path of the workflows list (**Tools > Workflows**) and how a task's editor opens on this version.
- `05-inbox`: confirm before recording. In the code (`MessagingRoutingRuleEvaluator.EnsureCampaignAsync`), when an
  enabled rule names campaigns and the conversation has none, the campaign of the contact's latest campaign activity
  is written on the conversation, which is saved; the inbox's **Campaign** filter reads that recorded campaign
  (`MessagingConversationIndex.CampaignId`). So (a) the rule should assign Marcus Hill's text to Priya and (b) the
  filter should list it. If (a) fails, check that the contact's mobile number matches the sender and that the activity
  carries the campaign (the subject's **Default campaign**). If (b) fails, keep `inbox-1`, show the empty result ("No
  conversations match these filters.") and report it in `DONE.md` as a bug.
- The inbox's **Campaign** picker needs the campaign imported with the channel SMS (seed step 9).
- `how-1` to `how-3` are from `user-manual/messaging-routing-rules.md` (**Campaigns** row) and the task's hint; they
  are slides.
- `rule-2` "The list offers the campaigns of the site": every campaign, whatever its channel.

## Docs fixes

- `user-manual/workflows.md` already describes the task's **Campaign** field (line 110); nothing to fix there.
- `user-manual/messaging-routing-rules.md`, **Campaigns** row: it says "A conversation an AI agent handed off records
  its campaign. Any other conversation ... takes the campaign of the contact's latest campaign activity". It leaves out
  the middle case the task's hint describes: a workflow's **Send Text Message** moves the conversation to the campaign
  in its **Campaign** field, or to the campaign of the activity that started the workflow.
- `user-manual/messaging.md`, **More filters** row: "handed off from one Campaign" should say "of one campaign".

## Possible bugs

- The **Send Text Message** task is in the workflow category **Contact Center** although it belongs to the SMS
  messaging channel; people look for it under a messaging or omnichannel category.
- The inbox's **Campaign** picker offers only campaigns with a messaging channel, which no admin screen sets (see
  `messaging-inbox-filters`, Possible bugs); the rule's **Campaigns** list offers them all.
- The **Campaign** field's placeholder shows `Workflow.Input.Data.CampaignId`, while its hint says empty already uses
  the activity's campaign: the placeholder suggests typing what the default does.

## Docs embeds

- `user-manual/messaging-routing-rules.md`: chapter 04 "Route by campaign" on the **Campaigns** row of **Conversations
  the rule takes** (or the whole video under that table).
- `user-manual/workflows.md`: chapter 03 "Name the campaign on a workflow's text" where the page describes **Send Text
  Message**.

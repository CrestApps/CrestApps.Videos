# Shot list: `omnichannel-subject-flow-follow-ups`

The follow-up section of the **Try Again** and **New Activity** subject flow actions (**Campaign**, **Dial with**,
**Assign to**). This is what the pull request titled "Reroute Activity workflow task" shipped: the code has no workflow
task of that name; routing the next activity is done here, on the subject flow.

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
- In addition: `CrestApps.OrchardCore.Omnichannel.Crm` (**Omnichannel CRM**) with the recipe **Omnichannel CRM
  starter** (Tools, Recipes) for the **Contact** type, and `CrestApps.OrchardCore.ContactCenter.Dialer` (**Contact
  Center Outbound Dialer**) so that **Dial with** lists a dialer profile. **Teams** is on with the messaging workspace;
  without it **A pool of agents** is not offered.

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
10. **Dispositions** (Interaction Center, Management, Dispositions): `Call Back`, `No Answer`, `Not Interested`.
11. **Subject** `Tune-Up Call` (skip if `messaging-campaign-routing` already made it). A subject is a content type with
    the **Omnichannel Subject** part: Interaction Center, Management, Subject Flows, **Add Subject** opens the content
    type editor; create `Tune-Up Call`, add the part, and in its settings set **Default campaign** = Spring Tune-Up and
    **Direction** = Outbound (an outbound subject has no channel field; `OmnichannelSubjectPartSettings.Edit.cshtml`).
    Its flow has one action before recording: **Finish** on `Not Interested` (so the flow page is not empty); no action
    on `Call Back`. If the subject flow of that video already has actions on `Call Back`, delete them first.
12. **Dialer profile** `Spring power dialer` (Interaction Center, Management, Dialer Profiles), any mode; it is only
    listed, never run.
13. **Contact** `Marcus Hill` (Interaction Center, Contacts): mobile `+1 415 555 0131`, published (made by
    `messaging-campaign-routing`), and one open **activity** of the subject `Tune-Up Call` for him: on his contact page
    **Add Activity**, **Outbound**, **Subject content type** = Tune-Up Call, **Schedule at** = today, **User to assign
    activity to** = admin. The activity of `messaging-campaign-routing` serves if it is still open.
14. The team **Sales team** has Priya Patel and Jamie Chen (seed step 8); neither has been given an activity by a
    subject flow pool yet. `see-1` names Priya Patel: after a trial run check who is picked first, and put that member
    first (or make her the only member with no open activities) so the take matches the narration.
15. `snap seeded`.

## Per clip

Views: `src/Modules/CrestApps.OrchardCore.Omnichannel.Managements/Views/SubjectFlows/Index.cshtml`,
`ManageActions.cshtml` (**Add Action**, the **Available Action Types** window with **Select**), `CreateAction.cshtml`,
`SubjectActionFields.Edit.cshtml` (**Disposition**, **When to choose this disposition**),
`TryAgainSubjectActionFields.Edit.cshtml` (**Maximum attempts**, **Urgency level**, **Default schedule hours**),
`NewActivitySubjectActionFields.Edit.cshtml`, `FollowUpRoutingSubjectAction.Edit.cshtml` (the follow-up section; its
script hides **Assign to** for a dialer profile and shows the **User** or **Pool** fields); driver
`Drivers/FollowUpRoutingSubjectActionDisplayDriver.cs` (card **Action**).

### `03-open` (Interaction Center > Management > Subject Flows)

- `open-1`: highlight the menu path; on the row **Tune-Up Call** click **Manage Flow**. The page **Manage Flow:
  Tune-Up Call** lists the Finish action. Click **Add Action**; in **Available Action Types** click **Select** beside
  **Try Again**.
- `open-2`: choose **Disposition** = **Call Back**. Move the highlight over **Maximum attempts** (type `3`),
  **Urgency level** and **Default schedule hours** (type `24`), then scroll so **Campaign**, **Dial with** and **Assign
  to** are in view.

### `04-dial` (same page)

- `dial-1`: open **Campaign**: **Keep its campaign** (selected), Spring Tune-Up. Close it unchanged; highlight the
  hint.
- `dial-2`: open **Dial with**: **Same as before** (selected), **Manual: an agent works it**, and the group **Dialer
  profiles** with `Spring power dialer`. Highlight the first.
- `dial-3`: choose **Manual: an agent works it**.
- `dial-4`: choose `Spring power dialer`: **Assign to** disappears. Then choose **Manual: an agent works it** again:
  **Assign to** is back. End frame: Dial with = Manual, Assign to visible.

### `05-assign` (same page)

- `as-1`: open **Assign to**: **The user who completed the activity** (selected), **The agent the dialer called for**,
  **A specific user**, **A pool of agents**.
- `as-2`: choose **The agent the dialer called for**; highlight the hint under the field.
- `as-3`: choose **A specific user**: the **User** picker appears. Click **Browse users**, type `jamie` in **Search
  users**, select Jamie Chen, then go on (the choice is replaced in the next step).
- `as-4`: choose **A pool of agents**: **Pool** and **Pick** appear. Open **Pool** (**Members of a team**, **Users in
  roles**, **Specific users**); with **Members of a team**, **Team** shows. Open **Pick** ("Round robin: the user given
  an activity longest ago", "Fewest open activities").
- `as-5`: **Team** = **Sales team**, **Pick** stays on round robin; highlight the hint "When the pool has nobody to
  pick, any agent can take the follow-up." Click **Create**. End frame: the flow page with **Call Back / Try Again**
  listed.

### `06-result` (Interaction Center > Activities, then the contact)

- `see-1`: open Marcus Hill's open **Tune-Up Call** activity (Interaction Center, Activities), click **Complete**,
  choose the disposition **Call Back**; the preview lists the Try Again action; submit. Then open the place that shows
  the new attempt with its owner (Interaction Center, Management, Manage Activities filtered to the subject, or the
  contact's activities): the scheduled Tune-Up Call belongs to **Priya Patel**.
- `see-2`: back on **Manage Flow: Tune-Up Call**, **Add Action**, **Select** beside **New Activity**: scroll to the
  same **Campaign**, **Dial with**, **Assign to** fields under **Target subject type**, **Urgency level** and **Default
  schedule hours**. Cancel.

## Verify on screen

- `open-2`: the order of the fields on the **Action** card (the Try Again fields are placed at position 5 and the
  follow-up section at 6 of the same card).
- `dial-1`: "A dialer queues the follow-up on this campaign's dialer queue" is the field's hint.
- `as-2`: the dialer cases cannot be produced on the recording site (no call is placed); the step shows the option and
  its hint only.
- `as-3`: the picker's labels (**Browse users**, **Search users**, "No user selected.").
- `see-1`: the labels of the Complete page, and **where the owner of the new attempt is shown** (which list and which
  column, for example **Handled By** or an owner badge). If the pool picked Jamie Chen, re-seed as step 14 says, or say
  the name the screen shows.
- `see-1`: that completing by hand as `admin` runs the pool (the pick is made when the follow-up is created); if the
  follow-up stays with `admin`, check that **Dial with** was saved as **Manual: an agent works it** and the team has
  members with user accounts, and report it in `DONE.md`.
- The **A pool of agents** option needs Teams (`PoolAvailable`); confirm it is listed.

## Docs fixes

- `user-manual/subject-flows.md`, "Campaign, dialer and owner of the follow-up": the page names the dial choice "**A
  dialer profile by name**"; the list shows a group **Dialer profiles** with each profile's name. It names the pool
  picks **Round robin** and **Fewest open activities**; the list reads "Round robin: the user given an activity longest
  ago" and "Fewest open activities". The **Pool** field and its three choices (**Members of a team**, **Users in
  roles**, **Specific users**) are not named.
- The published video `omnichannel-subject-flows` (embedded on that page) says in `again-2` "The assignment type keeps
  the same owner, or gives the follow-up to a specific user": the **Assignment type** and **Assign to user** fields no
  longer exist. Until that video has a next version, point the section "Campaign, dialer and owner of the follow-up" to
  this video.
- The pull request (#1372) is titled "Reroute Activity workflow task", and the changelog does not list such a task: no
  page should promise one.

## Possible bugs

- **Assign to**'s hint explains only the first two choices and what happens when nobody is found; **A specific user**
  and **A pool of agents** are not explained there.
- With **Dial with** on **Same as before** for a dialer activity, **Assign to** stays visible although the dialer, not
  the owner, decides who gets the call (the manual says the dialer offers it to a free agent only for a named
  profile); the form does not say that the owner is ignored in that case, if it is.

## Docs embeds

- `user-manual/subject-flows.md`: the whole video on the section **Campaign, dialer and owner of the follow-up**;
  chapter 04 on the **Dial with** row and chapter 05 on the **Assign to** row if the page embeds per row.

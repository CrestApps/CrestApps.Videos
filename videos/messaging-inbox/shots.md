# Shot list: `messaging-inbox` (next version of the published video)

This is the next version of the published video `messaging-inbox` (v1, `https://youtu.be/Tk8ChfZiVNs`). When you copy
the package into `videos/messaging-inbox/`, **keep the `youtube` block and history that `public/main` has in its
`video.json`** (`"youtube": {"id": "Tk8ChfZiVNs", "url": "https://youtu.be/Tk8ChfZiVNs", "version": "v1"}`); the package's
`video.json` leaves it out only because `validate.py` requires that. The published recorder
(`videos/messaging-inbox/recorder/` on `public/main`) is a good start for `Scenes.cs`: the selectors that changed are
named below.

Compared with v1: `rep-card` shows **View Lead** and **View Account** on the Customer card; chapter 03 has the unread-only envelope button and the bigger filter menu (`open-2`, `open-4`,
`open-5`); chapter 04 describes the header as it is (`rep-1`, `rep-2`: name, number, Contact or Lead badge, "Our
number" line); buttons are Title Case (**Mark Spam**, **Add to Favorites**, menu items **All Conversations**, **My
Conversations**); `new-3` says what the compose page says about several recipients.

## Site

- Setup recipe: **Blank** (`newsite inbox Blank`), site name **Contoso**.
- Features (`enable ...`): `CrestApps.OrchardCore.Omnichannel.Messaging.Sms` (**SMS Messaging Channel**; it brings
  `CrestApps.OrchardCore.Omnichannel.Messaging`, **Omnichannel Messaging Workspace**),
  `CrestApps.OrchardCore.ContactCenter.Queues` (**Contact Center Work Distribution**),
  `CrestApps.OrchardCore.ContactCenter.EntryPoints` (**Contact Center Inbound Entry Points**),
  `CrestApps.OrchardCore.ContactCenter.AgentEntitlements` (**Contact Center Agent Entitlements**),
  `CrestApps.OrchardCore.Omnichannel.ChannelEndpoints` (**Omnichannel Channel Endpoints**),
  `CrestApps.OrchardCore.Omnichannel.Crm` (**Omnichannel CRM**). Do **not** enable **Email Messaging Channel**: with one
  channel the thread has a single channel tab and the filter menu has no **Channel** section, which is what the
  narration assumes.
- Recipe: **Omnichannel CRM starter** (Tools, Recipes) for the **Lead** and **Contact** types.
- Settings: **Settings > Communication > SMS**: **Twilio** enabled, number `+14155550100`, made-up account SID and auth
  token, default provider Twilio. Never show this page's secret fields.
- The provider is unreachable (dead proxy). A reply stays **Queued** or shows a failure notice; hide the failure notice
  with the mask script of v1 (outside the repository, `VIDEO_INIT_SCRIPT`), or leave the status as the site shows it.

## Seed data

Create in this order, outside the capture:

1. **Omnichannel Address** (Interaction Center, Management, Omnichannel Addresses): `+14155550100`, **Used for** Text
   messages (SMS), provider Twilio.
2. **Queue** `Support` (Interaction Center, Contact Center, Queues), shared pool distribution.
3. **Inbound Entry Point** `Support texts`: channel text, the address above, **Route to** queue, **Target queue**
   Support.
4. **Agent Entitlement** for `admin`: queue Support. Open **Messaging > Inbox** once as `admin` (ties the agent to the
   queue; needed by `07-notice`).
5. **Lead** `Marcus Hill` (Interaction Center, Leads, type Lead): mobile `+1 415 555 0111`, published.
6. **Contact** `Jamie Chen` (Interaction Center, Contacts, type Contact): mobile `+1 415 555 0112`, published.
7. Inbound texts, simulated with a signed Twilio webhook post to `/api/twilio/webhook/sms` (To `+14155550100`), oldest
   first:

| From | Text | State before recording |
| --- | --- | --- |
| `+14155550114` | "Thanks, that is all I needed." | read (open it once) |
| `+14155550113` | "Do you have the blue helmet in medium?" | read |
| `+14155550112` (Jamie Chen) | "Can I move my pickup to Friday?" | read |
| `+14155550115` | "What time do you close today?" | unread |
| `+14155550111` (Marcus Hill) | "Hi, is my bike repair ready?" | unread |

   So the list has five customers, two of them with a red count. `07-notice` posts one more text from `+14155550116`
   ("Is the shop open on Sunday?") while recording.
8. `snap seeded`.

## Per clip

### `03-open` (Messaging > Inbox, `/Admin/messaging`)

Views: `src/Modules/CrestApps.OrchardCore.Omnichannel.Messaging/Views/Admin/Workspace.cshtml`, `_InboxList.cshtml`.

- `open-1`: highlight the menu item **Messaging > Inbox**, then the first row of the list (Marcus Hill, red badge 1).
  End frame: the list with five customers.
- `open-2`: type `0113` in **Search** (one row stays), clear it. Click the funnel button: the menu shows **All
  Conversations**, **My Conversations**, **Favorites**, **Unassigned** with counts, then **More Filters** at the
  bottom. Highlight the four items, then **More Filters** (do not open it: the routing and filters video of batch `2-20` covers the person, queue and campaign filters). End frame: menu
  open.
- `open-3`: close the menu; highlight the **Available** switch (`#messaging-available-toggle`).
- `open-4`: hover the envelope button (`a[data-unread-toggle]`, title "Show unread conversations only"). Click it: the
  button turns blue, two rows stay, the badge **Unread** shows beside "All conversations" under the buttons. Open the
  funnel menu to show the counts changed, close it. Click the envelope again (title "Show All Conversations"). End
  frame: all five rows.
- `open-5`: highlight the star (`a[data-favorites-toggle]`, title "Your favorite customers"), then the pencil button
  (title "New Conversation").

### `04-reply` (the conversation of Marcus Hill)

View: `Views/Admin/_Thread.cshtml` (header lines 34 to 150, channel tabs and "Our number" line 156 to 182, composer 246
to 306).

- `rep-1`: click the row of Marcus Hill. Highlight in order: the name (a link, title "Open this lead"), the badge
  **Lead**, the customer's number (`[data-customer-address]`, title "The customer's number"). Then click the row of
  Jamie Chen for two seconds to show the badge **Contact**, and go back to Marcus Hill.
- `rep-2`: highlight the chip "In the Support shared inbox" (`[data-conversation-owner]`), then the line "Our number
  +1 415 555 0100 · Open" at the right of the channel tab row.
- `rep-card`: highlight the **Customer** card at the right: the number, the row of Marcus Hill with its **Lead** badge and
  the button **View Lead** (title "Open this lead."; do not click). A contact's row has **View Account**: switch to
  Jamie Chen for two seconds to show it, then back.
- `rep-3`: highlight **Claim** (`button[title^='Claim']`), click it. End frame: the chip reads "Assigned to you".
- `rep-4`: type "Good news, your repair is ready.", Shift+Enter, "You can pick it up until 18:00.", then click the
  send arrow (`button.btn-dark.btn-sm`, title "Send").
- `rep-5`: the bubble in the thread with its delivery status. End frame: the thread with the agent's message.

### `05-close` (the conversation of `+14155550114`)

- `cls-1`: open the conversation, highlight and click **Close**. End frame: the notice "This conversation is closed
  and cannot be replied to."
- `cls-2`: highlight and click **Reopen**. End frame: the composer is back.
- `cls-3`: highlight **Mark Spam** (do not click).

### `06-favorites` (the conversation of `+14155550113`)

- `fav-1`: highlight **Add to Favorites** in the header (`button[title^='Add this customer']`), click it: it reads
  **Favorite**. Highlight the same button on the **Customer** card at the right (it reads **Remove From Favorites**
  once the customer is a favorite).
- `fav-2`: click the star above the list: the favorites view with one customer. Click the star again (title "Back to
  Conversations").
- `fav-3`: open the conversation again; highlight the attach button (`button[data-composer-attach]`, picture icon),
  hover it so its tooltip shows the accepted formats.

### `07-notice` (starts on another admin page, for example Interaction Center, Contact Center, Queues)

View: `Views/MessagingNotifications.cshtml`, `Views/NavigationItemText-messagingInbox.Id.cshtml`.

- `not-1`: highlight the **Inbox** menu item with its red count (`[data-messaging-attention-badge]`) and the Messaging
  icon.
- `not-2`: post the text from `+14155550116`; the notice "New message from ..." appears at the bottom right with
  **Open conversation**. Click it. End frame: that conversation.
- `not-3`: back on the inbox list; no click.

### `08-new` (pencil button, `/Admin/messaging/new`)

View: `Views/Admin/_Compose.cshtml`.

- `new-1`: click the pencil. Highlight **From** and pick `+1 415 555 0100`.
- `new-2`: in **To**, type "Jamie" and pick Jamie Chen. Highlight **Other** and type `+14155550120, +14155550121`.
- `new-3`: type "We close at noon on Friday." in the body; highlight the note under it ("One recipient starts a
  conversation. Several each get the message on their own, and a conversation opens when one of them replies."), then
  **Send**. Click **Discard** instead of **Send** off camera if the send would show a provider error.

## Verify on screen

- **More Filters** shows only when there is a person, queue or campaign to narrow to (`HasNarrowingOptions`); with the
  queue Support it should. If it does not show for `admin`, drop the last sentence of `open-2`.
- The filter menu items are Title Case (**All Conversations**, **My Conversations**), while the label under the
  buttons is "All conversations" / "My conversations": captions follow each place.
- The count and position of **Favorites** in the filter menu (it shows only for a user with an agent profile).
- "Our number ... · Open" sits at the right of the channel tab row, and with one channel there is one tab (an SMS
  icon). A conversation not linked to a record shows the name without a link and without a badge.
- How a conversation gets linked to the lead or the contact (by the matching number when the text arrives): if the
  header shows no badge for Marcus Hill, create the records before posting the texts.
- `rep-4`: Enter sends on the text channel (`data-enter-sends="true"`), Shift+Enter makes a line.
- `fav-3`: the tooltip's wording and the limit of ten pictures (`MessagingAttachmentCapabilities.MaxCount`).
- `new-2`: the **Enter a Number** button beside **To** (hidden until the script shows it for a phone channel) is not
  narrated; if it is on screen it may be highlighted with `new-2`.
- `not-1`: the Messaging icon turning red while conversations wait.

## Docs fixes

- `user-manual/messaging.md`, "Start a new conversation": says "several get their own private conversation each"; the
  compose page says "Several each get the message on their own, and a conversation opens when one of them replies."
- `user-manual/messaging.md` writes buttons in sentence case where the screen has Title Case: **Mark spam** (screen:
  **Mark Spam**), **Add to favorites** (**Add to Favorites**), **More filters** (**More Filters**), **New
  conversation** (title **New Conversation**), and the filter menu items **All conversations**, **My conversations**
  (**All Conversations**, **My Conversations**). `omnichannel/messaging-workspace.md` has **More filters** too.
- `user-manual/messaging.md` line 47 names the envelope button **Unread only**; its accessible name is **Unread Only**
  and its tooltip "Show unread conversations only".

## Possible bugs

- `Workspace.cshtml`: mixed casing in one control group: the envelope's tooltips are "Show unread conversations only"
  (sentence case) and "Show All Conversations" (Title Case); the star's are "Your favorite customers" and "Back to
  Conversations". `_Thread.cshtml` has **Attach Pictures** but "Attach files", and the modal title "Transfer
  conversation" beside the Title Case buttons.
- `_InboxList.cshtml` line 17 tells the agent to "click Add to favorites", but the button reads **Add to Favorites**.

## Docs embeds

Unchanged places, with the times of the assembled chapters:

- `user-manual/messaging.md`: whole video under the introduction; chapters 03 and 04 ("Open the inbox" start to
  "Claim and reply" end) on the section that explains the list and answering; chapter 05 on closing and spam; chapter
  07 on badges and notices; chapter 06 on favorites and attachments; chapter 08 on "Start a new conversation".
- `omnichannel/messaging-workspace.md`: whole video under the introduction.

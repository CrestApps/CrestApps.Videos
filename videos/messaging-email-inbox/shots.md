# Shot list: Messaging: email in the inbox

Written against `C:\cavideo\r4\oc-main` (CrestApps.OrchardCore `de69f2ee7`). Module paths are relative to `src/Modules/`.
Second video of batch `2-19-messaging-email`.

## Site

- Start from `restore email-ready`: the site `messaging-email-setup` leaves behind (Blank recipe, site name **Contoso**,
  user `admin`, Blue admin scheme, dead proxy) with **Email Messaging Channel**
  (`CrestApps.OrchardCore.Omnichannel.Messaging.Email`), **Contact Center Queues**, **Inbound Entry Points**,
  **Agent Entitlements**, **Business Hours**, the **Omnichannel CRM starter** recipe, the queue **Support**, the address
  **Contoso Support** (`support@example.com`, **Send through** Orchard Core email service, **Receive mail by** webhook)
  and the entry point **Support email** (Queue, **Support**, shared pool). Recorded alone: seed those first as
  `messaging-email-setup/shots.md` lists them.
- Before seeding, enable **SMS Messaging Channel** (`CrestApps.OrchardCore.Omnichannel.Messaging.Sms`) off camera
  (Tools, Features; it brings Orchard Core's SMS feature; no SMS provider is needed). The **Channel** section of the
  inbox filter menu shows only when more than one messaging channel is enabled (`Workspace.cshtml`,
  `inbox.Channels.Count > 1`), and the thread then has an SMS tab beside the envelope tab. Add no phone number and no
  SMS address: nothing is texted.
- For this video, clear the entry point's **Auto-reply** and **Closed auto-reply** and set **Business hours** to
  **Always open**, so the threads hold only the seeded emails and the agent's reply.
- No email provider is contacted. Sending goes to Orchard Core's email service, which has no provider on this site:
  the agent's reply is recorded in the thread and its status shows what the site shows (see `rep-4`).

## Seed data

| Record | Values |
| --- | --- |
| Contact (Contact type of the CRM starter; Content, New, Contact) | **Jamie Chen**: First name `Jamie`, Last name `Chen`; under **Contact Methods** add an **Email Address** `jamie.chen@example.com` |
| Contact | **Dana Brooks**, same way, **Email Address** `dana.brooks@example.com` |
| No contact | Alex Rivera, `alex.rivera@example.com` (stays unknown, for `open-3`) |
| Template (Messaging, Templates) | Name **Return policy**, Body `You can return any item within 30 days of delivery. Reply with your order number and we will send a return label.` |
| Files (made off camera) | `invoice-1042.pdf` (any one-page PDF with made-up content) and `damaged-box.png` (any small picture), base64-encoded for the payload; `return-label.pdf` on disk for `rep-3` |

### How incoming email is seeded

The inbound email webhook of the site takes the email as JSON (`EmailInboundWebhookEndpoint`,
`JsonInboundEmailWebhookParser`): `POST /api/omnichannel/email/inbound/json?key=<key>`. The key is created the first
time Settings, Communication, Email is saved (done in `messaging-email-setup`); copy the JSON row's address from the
**Inbound Email** tab, or from the **Email** card of the address. Post each email **off camera**, in this order, from
the lane's shell (the dead proxy does not apply to a call to `localhost`):

```bash
curl -s -X POST "$VIDEO_BASE_URL/api/omnichannel/email/inbound/json?key=$KEY" -H "Content-Type: application/json" --data-binary @mail-1.json
```

The webhook answers 200 at once and processes the email a moment later; a second post with the same `messageId` is
ignored, so give every email its own. Payloads (`to` must be the address `support@example.com`):

```json
{ "from": "Alex Rivera <alex.rivera@example.com>", "to": ["support@example.com"],
  "subject": "Do you ship to Canada?", "messageId": "<seed-1@mail.example.com>",
  "text": "Hello, do you ship to Canada, and how long does it take?\n\nAlex" }
```

```json
{ "from": "Dana Brooks <dana.brooks@example.com>", "to": ["support@example.com"],
  "subject": "Automatic reply: Your order has shipped", "messageId": "<seed-2@mail.example.com>",
  "headers": { "Auto-Submitted": "auto-replied" },
  "text": "I am out of the office until Monday and will answer when I am back.\n\nDana" }
```

```json
{ "from": "Jamie Chen <jamie.chen@example.com>", "to": ["support@example.com"],
  "subject": "Order 1042 arrived damaged", "messageId": "<seed-3@mail.example.com>",
  "text": "Hi, my order 1042 arrived today and the box was crushed. The invoice and a photo are attached. Can I return it?\n\nJamie",
  "attachments": [
    { "fileName": "invoice-1042.pdf", "contentType": "application/pdf", "content": "<base64 of invoice-1042.pdf>" },
    { "fileName": "damaged-box.png", "contentType": "image/png", "content": "<base64 of damaged-box.png>" } ] }
```

```json
{ "from": "Jamie Chen <jamie.chen@example.com>", "to": ["support@example.com"],
  "subject": "Re: Order 1042 arrived damaged", "messageId": "<seed-4@mail.example.com>",
  "inReplyTo": "<seed-3@mail.example.com>", "references": ["<seed-3@mail.example.com>"],
  "text": "One more thing: the order number on the box is 1042-B.\n\nOn Tue, 1 Dec 2026 at 09:12, Jamie Chen <jamie.chen@example.com> wrote:\n> Hi, my order 1042 arrived today and the box was crushed. The invoice and a photo are attached. Can I return it?\n>\n> Jamie" }
```

After posting, open **Messaging > Inbox** once and check three conversations are there (Alex Rivera, Dana Brooks, Jamie
Chen with two messages), all unassigned in the Support shared inbox. Then `snap email-inbox`; `restore email-inbox`
before each full take (`05-reply` claims and answers Jamie's conversation, `06-compose` starts one).

## Per clip, per step

### `01-why`, `02-how`, `07-know` (slides: `slides.py`, no recording)

### `03-find` (admin: Messaging, Inbox)

Source: `CrestApps.OrchardCore.Omnichannel.Messaging/Views/Admin/Workspace.cshtml`, `_InboxList.cshtml`, `_Thread.cshtml`

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `open-1` | Open **Messaging > Inbox**, show **All Conversations** with the three rows. Click the filter button (funnel icon beside **Search**): the menu lists **All Conversations**, **My Conversations**, **Favorites**, **Unassigned**, then the header **Channel** with **Every Channel**, **Email** (envelope) and **SMS**. Choose **Email**. | The list filtered on Email. |
| `open-2` | Click **Jamie Chen**. Highlight the header (name, **Contact** badge, `jamie.chen@example.com`), then the channel tabs (the envelope tab is active), then **Our address support@example.com** on the right of the tabs. | Jamie's thread with the header and tabs. |
| `open-3` | Highlight the **Customer** card on the right (Jamie Chen, **View Account**). Then click **Alex Rivera** in the list: the card says "No contact or lead matches this address." | Alex's thread with the Customer card. |

### `04-read` (same page)

Source: `Views/Admin/_MessageBubble.cshtml`

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `read-1` | Back on **Jamie Chen**. Highlight the first message: the bold subject **Order 1042 arrived damaged**, the text, then the line under it (Jamie Chen, the time). | The first message. |
| `read-2` | Highlight the second message, click **Show quoted text**: the quoted lines open under it. | The second message with the quoted text open. |
| `read-3` | Back on the first message: the thumbnail of `damaged-box.png` and the file row `invoice-1042.pdf` (type and size, download icon). Hover the file row (tooltip "Download invoice-1042.pdf"); do not click. | The attachments of the first message. |
| `read-4` | Click **Dana Brooks**: the message carries the badge **Automatic message** (hover it for its tooltip). | Dana's thread with the badge. |

### `05-reply` (same page, Jamie Chen's conversation)

Source: `Views/Admin/_Thread.cshtml` (composer, lines 240 to 305)

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `rep-1` | On **Jamie Chen**, click **Claim**. Highlight the reply box: the **Subject** line holds `Re: Order 1042 arrived damaged`; the placeholder reads "Reply by Email... (Ctrl+Enter to send)". | The reply box with the subject. |
| `rep-2` | Open **Insert a canned response** and choose **Return policy**: its text fills the box. Add a first line `Hi Jamie, sorry about the box.` above it (Enter makes new lines). | The drafted reply. |
| `rep-3` | Click the paperclip (**Attach files**) and choose `return-label.pdf`: its preview shows above the text. | The reply with the file attached. |
| `rep-4` | Press **Ctrl+Enter**. The reply joins the thread on the right side with the subject, the file, the agent's name, the time and the delivery status. | The thread with the sent reply and its status. |

On this site the status after sending is whatever Orchard Core's email service returns without a provider: expect
**Queued** and later **Failed** (the outbox retries). Record the frame as it is; if the status reads Failed at once,
keep it: the narration names the three statuses. A notice that the email could not be sent may show at the top of the
thread; let it show (it is what the site shows), or hide it with the mask script if it covers the thread.

### `06-compose` (admin: Messaging, Inbox, **New Conversation**)

Source: `Views/Admin/_Compose.cshtml`

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `new-1` | Click **New Conversation**. The pane **New message** opens. Under **From** choose **Contoso Support** (Email): the **Subject** line appears. | The compose pane with From chosen and the Subject line. |
| `new-2` | Under **To** type `Dana` and pick **Dana Brooks**. Point at **Other** ("Addresses not in your contacts, comma-separated") and type `pat.morgan@example.com`. Point at the hint "One recipient starts a conversation. Several each get the message on their own...". Then clear **Other** so one recipient is left. | To with Dana Brooks, Other shown. |
| `new-3` | Type **Subject** `Your return label` and the message `Hi Dana, your return label is on its way.` Click **Send**. Dana's conversation opens with the email in it. | Dana's thread with the email sent. |

## Verify on screen

- `open-1`: that the **Channel** section shows in the filter menu once SMS Messaging Channel is enabled.
- `open-2`: the envelope icon on the channel tab (the tab has an icon and a hidden name), and the text **Our address** followed by the address and the conversation status.
- `open-3`: the Customer card of a contact shows **View Account** (a lead shows **View Lead**).
- `read-2` (the splitter in `Omnichannel.Messaging.Email.Core/Inbound/EmailReplyText.cs` recognises "On ... wrote:" and `>` lines): that the quoted block of seed 4 is separated from the reply ("On ... wrote:" and `>` lines) and **Show quoted text** shows; if the body is shown whole, adjust the seed text to the form the parser splits.
- `read-4`: that the `Auto-Submitted` header of seed 2 gives the **Automatic message** badge.
- `rep-2`: Enter adds a line and Ctrl+Enter sends (`data-enter-sends="false"` on an email reply).
- `rep-4`: the statuses the thread shows for this reply (Queued, Sent, Failed) and whether a failure notice shows.
- `new-3`: whether **Send** needs a subject (the narration says an empty one takes the address's default subject).

Confirmed in the code: the paperclip is labelled **Attach files** and email takes every file format, up to ten files and
20 MB (`EmailMessagingChannel` capabilities); the list header's **New Conversation** is an icon button with that
title, and the pane it opens is titled **New message**; delivery statuses are **Queued**, **Sent** and **Failed**.

## Docs fixes

- `docs/user-manual/messaging.md`: "Work the inbox", "Send and receive attachments" and "Start a new conversation" describe text messages only. Add what email changes: the **Channel** filter and envelope tab, the subject on each message and on the reply box, **Show quoted text**, the **Automatic message** badge, files of any document format, Ctrl+Enter, and the **Subject** line of **New message**.
- `docs/omnichannel/email.md`, "Answer email in the workspace": says "**New message** shows a **Subject** line"; the button is **New Conversation** and the pane it opens is titled **New message**.

## Possible bugs

- `Omnichannel.Messaging/Views/Admin/_Thread.cshtml` line 277: `aria-label` **Attach Pictures** is Title Case but **Attach files** is not.
- `Omnichannel.Messaging/Views/Admin/Workspace.cshtml`: the tab labels in the script strings (lines 15 to 17: "My conversations", "All conversations") and the links (lines 75, 83: **All Conversations**, **My Conversations**) differ in case; "Show unread conversations only" beside **Show All Conversations**.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/messaging.md`: the whole video under "Work the inbox" (after the `messaging-inbox` embed), with one sentence saying it covers email conversations; chapter `06` on "Start a new conversation".
- `src/CrestApps.Docs/docs/omnichannel/email.md`: chapters `03` to `06` on "Answer email in the workspace".

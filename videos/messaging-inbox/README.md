# The Messaging Inbox

**Feature:** `CrestApps.OrchardCore.Omnichannel.Messaging` with `CrestApps.OrchardCore.Omnichannel.Messaging.Sms`

Why a shared inbox beats one person's phone, and how to use every part of it: the list, the conversation, the composer
and the Customer card, searching, filtering and the unread-only button, the conversation header with the customer's
number and the Contact or Lead badge, claiming and replying, closing, marking spam and reopening, favorites and
attachments, the badges and notices when work arrives, and starting a conversation. The video shows the admin only: no
code or configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

This is the next version of the published video `messaging-inbox`: `video.json` keeps the `youtube` block and history of
`public/main` (the release makes it the next version).

## Recording it again

Fake data only ("Contoso", made-up 555 numbers and texts). No SMS provider is reached: the site runs behind the dead
proxy, a Twilio provider is configured with made-up credentials, and customers' texts are simulated by posting a
Twilio-shaped, correctly signed request (signed with the made-up auth token) to the site's own
`/api/twilio/webhook/sms` address. A mask script kept outside the repository removes the notice about a text the
provider could not send.

1. `newsite inbox Blank`, then enable the features listed in `shots.md` (SMS Messaging Channel brings the workspace;
   Omnichannel CRM for the lead), and run the recipe **Omnichannel CRM starter** under Tools, Recipes.
2. Under **Settings > Communication > SMS** enable **Twilio** with the made-up number `+14155550100`, a made-up account
   SID and token, and choose it as the default provider.
3. Add the **Omnichannel Address** `+14155550100` used for **Text messages (SMS)**, the queue **Support**, a text
   **Inbound Entry Point** that routes the number to the queue (shared pool), and give the `admin` agent entitlement
   the queue. Create the lead **Marcus Hill** and the contact **Jamie Chen** with the numbers of `shots.md`. Open
   **Messaging > Inbox** once.
4. Simulate the customers' texts of `shots.md`, `snap seeded`, then record the clips in order: `03-open`, `04-reply`
   (claims and answers one conversation), `05-close`, `06-favorites`, `07-notice` (simulates one more text while
   recording) and `08-new`. `restore seeded` before a full take.

## Notes from the take

- No narration change beyond the package's own (the new unread and favorites buttons, the header, the Customer card): every step matches the screen.
- The recorder is rewritten for the current inbox: rows are `a.messaging-inbox-row`, and every click in the list (a row, the envelope, the star, Claim, Close, Reopen) loads the page again, so the clips wait for the new page.
- `04-reply` opens Marcus Hill (badge **Lead**), Jamie Chen (badge **Contact**, **View Account** on the Customer card) and goes back to Marcus Hill before it claims and answers; the text then stays **Queued** because the provider is unreachable, and the red notice about it is hidden by a mask script kept outside the repository.
- `07-notice` posts the text from `+14155550116` ("Is the shop open on Sunday?") while recording; the notice "New message from ..." and **Open conversation** appear within seconds.
- `08-new` shows **From**, picks Jamie Chen in **To**, opens **Enter a Number** and types two made-up numbers in **Other**, writes the text and highlights the note about several recipients and **Send**, but does not click it, so no text is sent.
- Checked on screen: the filter menu (**All Conversations**, **My Conversations**, **Favorites**, **Unassigned** with counts, and **More Filters**); the **Unread** badge after the envelope; the chip "In the Support shared inbox"; "Our number +1 (415) 555-0100 · Open"; **View Lead** and **View Account**; Enter sends (the reply was sent with the arrow); **Add to Favorites** becomes **Favorite** and the card says **Remove From Favorites**; the attach tooltip is not drawn by a headless browser, so it is not shown.
- Not checked: the empty "You're all caught up" view of the unread filter, and the limit of ten pictures.
- Possible bugs seen: none.


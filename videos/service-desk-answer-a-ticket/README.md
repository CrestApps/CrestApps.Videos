# Service Desk: Answer a Ticket

**Feature:** `CrestApps.OrchardCore.Tickets`

Why the ticket page and how it is laid out, then reading a ticket (Details, Conversation, Files, History, the Requester card), replying to the requester with a status change, an internal note with a mention and Redact, a reply template that also sets the status, changing the ticket's values and category in the Ticket card, the note that says who else is on the ticket, and solved and closed tickets. The video shows the admin only: no code or configuration files. The title, description, tags and
chapters YouTube shows are in `video.json`.

## Recording it again

The video is recorded on a **fresh site** with fake data only (made-up people, the company Contoso,
`name@example.com` addresses), so it needs no mask script. It is one of the eight videos of the batch
`2-07-service-desk-setup-and-agents`, which share one site and are recorded in the order of the batch file.

1. Start from the batch's site as the fifth video leaves it (see `service-desk-getting-started/shots.md`).
2. Enable **Omnichannel Messaging Workspace** (`CrestApps.OrchardCore.Omnichannel.Messaging`) for the reply templates.
3. Seed one closed ticket, and open a second signed-in session as `jamie` for the clip `08-life` (details in `shots.md`).
4. The reply, the note and the template **Ask for details** are made on camera.

Clips, in order: `03-read`, `04-reply`, `05-note`, `06-templates`, `07-change`, `08-life`. The shot list of the content package (`shots.md`) has every step, value and end frame.

## Notes for recording

- `recorder/seed-answer.py` adds jamie's earlier internal note with `screenshot.png` on ticket 1 and the closed ticket "Update my e-mail address", over HTTP; `recorder/seed-role.py` adds **View all tickets** to the role Support Agent, so jamie's session lists ticket 1.
- The clip `08-life` opens its own second browser context signed in as `jamie` (password `Password1!`) and plays the presence note: the page polls every 15 seconds, so that step runs longer than its narration.
- The Requester card of a ticket opened by a guest shows the name and e-mail only; the account, the people also following and the requester's other tickets show for a known contact. The narration of `read-4` says so.
- A reply to a guest requester shows "Not delivered yet, trying again. Email settings must be configured before an Email message can be sent." under it (the site cannot send e-mail).
- Conversation is newest first; the message on Redact reads "Remove the text and files of this entry? This can't be undone."
- A click on the subject of a wrapped row can miss: the recorder clicks the ticket number instead.

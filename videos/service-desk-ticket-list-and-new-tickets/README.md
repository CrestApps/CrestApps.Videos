# Service Desk: The Ticket List and New Tickets

**Feature:** `CrestApps.OrchardCore.Tickets`

Why the ticket list, then the list itself (rows, badges, saved views, search, the grid layout), every filter and the sort, the bulk actions, opening an IT request for a guest requester with the whole New Ticket form, and the Tickets tab of an account. The video shows the admin only: no code or configuration files. The title, description, tags and
chapters YouTube shows are in `video.json`.

## Recording it again

The video is recorded on a **fresh site** with fake data only (made-up people, the company Contoso,
`name@example.com` addresses), so it needs no mask script. It is one of the eight videos of the batch
`2-07-service-desk-setup-and-agents`, which share one site and are recorded in the order of the batch file.

1. Start from the batch's site as the fourth video leaves it (ten seeded tickets, the HR desk, the view Urgent IT; see `service-desk-getting-started/shots.md`).
2. Enable **Accounts** (`CrestApps.OrchardCore.Accounts`), add the account **Fabrikam Dental**, and open two tickets for it from its Tickets tab (subjects in `shots.md`).
3. The ticket **Laptop screen flickers** is opened on camera.

Clips, in order: `03-list`, `04-filters`, `05-bulk`, `06-create`, `07-account`. The shot list of the content package (`shots.md`) has every step, value and end frame.

## Notes for recording

- Also enable **Attachments** (`CrestApps.OrchardCore.Attachments`) before recording: the **Files** drop box of the Message card only shows when the site can store attachments.
- `recorder/seed-account.py` makes the account **Fabrikam Dental** (Accounts must be on), its two tickets, and the protected information of ticket 4, over HTTP.
- The bulk action ends with one message, "2 tickets changed.", not one per ticket.
- The account page opens from the **Accounts** entry of the menu (a list of content items); its **Tickets** tab is the second one, after Notes.
- Ticket numbers on this build start at T-1: the account's tickets are T-11 and T-12 and the new one is T-13. After the bulk clip, set T-8 back to unassigned (the next videos expect it).
- The headless capture does not draw native select popups; the clips click the select and show its value instead.

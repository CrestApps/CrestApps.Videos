# Service Desk: Plan, Link and Merge Tickets

**Feature:** `CrestApps.OrchardCore.Tickets`

The Planning card of a ticket (impact and urgency with the desk's priority matrix, estimated start and time, the
billing type, who solved it), the Links card (linking a ticket to another ticket or record, the relations, removing a
link, follow-ups), problems and their incidents (solving the problem solves them), and merging a duplicate into the
ticket you keep. The video shows the admin only: no code or configuration files. The title, description, tags and
chapters YouTube shows are in `video.json`.

## Recording it again

The video is recorded on a **fresh site** with fake data only (made-up people, the company Contoso,
`name@example.com` addresses), so it needs no mask script. It is the seventh of the eight videos of the batch
`2-07-service-desk-setup-and-agents`, which share one site and are recorded in the order of the batch file.

1. Start from the state `service-desk-answer-a-ticket` leaves (Blank site Contoso, Tickets and the Help desk starter
   recipe, the ten seeded tickets `T-1001` to `T-1010` and the records the earlier videos made).
2. Off camera, give the **IT** desk a priority matrix (High/High Urgent, High/Medium High, Medium/High High,
   Medium/Medium Normal, Low/Low Low) and attach a small image to an internal note on T-1006. `snap plan-seeded`.
3. Record the clips in order: `03-impact`, `04-estimate`, `05-link`, `06-problem`, `07-merge`, then `snap
   desk-planned` for `service-desk-boards`.

The shot list of the content package (`shots.md`) has every step, value and end frame.

## Notes for recording

- Ticket numbers on this build start at T-1: the tickets of the shot list are T-3 (Laptop will not start), T-5, T-6, T-7, T-8, T-2 and T-10; the narration says T-5 for the ticket kept in the merge.
- `recorder/seed-plan.py` sets the IT desk's priority matrix and attaches `printer-error.png` to an internal note on T-6, over HTTP.
- The history of a new link shows the record's id, not its ticket number ("Link: (empty) → Related: Ticket:<id>"); the History card says nothing more readable.
- A merged guest requester is not listed under "Also following" on the ticket kept (the Requester card stays as it was); the narration does not claim it.
- A link that wraps over two lines is clicked on its box (the recorder makes the link solid first), and rows are opened by their ticket number.
- Estimated start is set with the field's value (the native date picker is not drawn by the headless capture).

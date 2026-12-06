# Service Desk: Ticket Boards

**Feature:** `CrestApps.OrchardCore.Tickets`

The boards list under Service Desk, Boards; reading a board (columns, cards, search, the assignee filter, statuses in
no column); moving cards by dragging and with the card's menu, and live updates; changing a board's columns (statuses,
limits, the status a dropped card gets); building a team board with its sharing, filters and columns; pinning a board
to the menu, switching boards and deleting one. The video shows the admin only: no code or configuration files. The
title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

The video is recorded on a **fresh site** with fake data only (made-up people, the company Contoso,
`name@example.com` addresses), so it needs no mask script. It is the last of the eight videos of the batch
`2-07-service-desk-setup-and-agents`, which share one site and are recorded in the order of the batch file.

1. Start from the snapshot `desk-planned` that `service-desk-plan-link-and-merge-tickets` leaves.
2. Enable **SignalR** (`OrchardCore.SignalR`), run `recorder/seed-boards.py` (T-2 to Open) and `recorder/seed-team.py`
   (a staff member Admin, `admin@example.com`, linked to the admin user, in the team IT Help Desk). `snap boards-seeded`.
3. The recorder opens a second browser context signed in as `marcus` for clip `05-move`.
4. Record the clips `05-move` to `08-pin` in ONE run: the later clips continue from the tickets the move clips changed
   (the counts in `07-new` depend on it). `03-list` and `04-read` can be recorded alone.

## Notes for recording

- Ticket numbers on this build start at T-1 (the shot list says T-1001...): the tickets are T-2, T-3, T-4, T-5, T-7, T-8, T-10, T-11 and T-13; the narration says T 5 and T 13 (spoken map).
- The team board of `07-new` is shared with the team IT Help Desk, so its creator must be a member of it: a board shared with a team is visible to its members only, and for a creator outside the team Save ends on "The page could not be found." (possible bug, see DONE.md of the batch).
- The board of the Service desk has a fifth column (Solved) off screen; `04-read` scrolls the columns sideways to show it.
- No card is past its target (no "Past its target" badge): the due dates of the tickets are in the future.
- The page of a board never settles on a quiet network (live connection), so the recorder waits for the columns instead.
- Native selects are not drawn by the headless capture: the recorder clicks, closes and sets the value.
- Narration differs from the shot list where the screen differs: the board refreshes at once with SignalR on (within 20 seconds without it); `08-pin` does not switch boards or click Cancel in the delete dialog.

The shot list of the content package (`shots.md`) has every step, value and end frame.

# Service Desk: Ticket Types and Categories

**Feature:** `CrestApps.OrchardCore.Tickets`

Why ticket types and categories, making the ticket type HR request (Title and Ticket parts, a Start date field), every setting of the Ticket part on a type, the IT categories taxonomy and the Ticket category part of a term, the Show This Field When card of a field, and the questions appearing on the New Ticket form. The video shows the admin only: no code or configuration files. The title, description, tags and
chapters YouTube shows are in `video.json`.

## Recording it again

The video is recorded on a **fresh site** with fake data only (made-up people, the company Contoso,
`name@example.com` addresses), so it needs no mask script. It is one of the eight videos of the batch
`2-07-service-desk-setup-and-agents`, which share one site and are recorded in the order of the batch file.

1. Start from the snapshot `desk-tickets` with the records the third video added (see `service-desk-getting-started/shots.md`).
2. Enable **Skills** (`CrestApps.OrchardCore.Skills`) and add the skill **Hardware repair**, so the Ticket part's settings show **Required skills**.
3. The type **HR request** is made on camera; the IT request type and the IT categories taxonomy come from the Help desk starter recipe.

Clips, in order: `03-type`, `04-settings`, `05-categories`, `06-conditions`, `07-form`. The shot list of the content package (`shots.md`) has every step, value and end frame.

## Notes for recording

- The type's technical name comes out as **HRrequest** (Orchard drops the space and keeps the casing); the video shows it as is.
- In the Ticket part's settings the **Required skills** line only appears when Skills is on, so enable it off camera before the clip.
- The category on a term is saved with **Save Term**; the taxonomy itself still needs **Publish** afterwards.
- The headless capture does not draw native select popups; the clips highlight the select and show its value instead.
- Ticket numbers on this build start at T-1 (not T-1001).

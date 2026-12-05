# Teams

**Feature:** `CrestApps.OrchardCore.Teams`

Why a site needs one team tree, how kinds, the Part of field, members and other features fit together, and how to
use the Teams screens: building the tree under Content, Teams, a team's fields, adding people to teams with a role on
the Teams card of their staff record, finding, turning off and deleting teams, and what Workforce adds to every team.
The video shows the admin only: no code or configuration files. The title, description and tags YouTube shows are in
`video.json`; the shot list is in `shots.md`.

## Recording it again

The video is recorded on the site the Staff, Teams, Skills and Workforce videos share, with fake data only (the
company Contoso and made-up people), so it needs no mask script.

1. Start a fresh site that reaches no outside provider (in the December 2026 round: `newsite staff Blank`).
2. The site is set up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`, Blue admin scheme.
3. Enable the features **Teams**, **Staff**, **Addresses** and **Workforce** (`CrestApps.OrchardCore.Teams`,
   `CrestApps.OrchardCore.Staff`, `CrestApps.OrchardCore.Addresses`, `CrestApps.OrchardCore.Workforce`) before any
   team is created.
4. Seed the data of `shots.md`, "Seed data": the West Region branch of the Contoso team tree and the six staff
   members. The East Region branch (East Region, Boston Depot, Install Crew B) is made on camera.
5. Copy the site's `App_Data` aside, narrate, and record the clips in order: `03-tree`, `04-fields`, `05-members`,
   `06-manage`, `07-features`. `04-fields` continues from the end of `03-tree`.

### What the December 2026 recording did

- The site is the one shared by the Staff group (`newsite staff Blank`) with Teams, Staff, Addresses, Workforce and the
  other features of the group on, all switched on before any team was made. The team tree, the skills and the staff
  members are seeded off camera by recipe (the Teams step has `enabled: false` for **Spokane Depot**, so it shows
  **Not in use**). Marcus Hill leads Install Crew A and Jamie is linked to the user `jamie`, so the list and the
  Members card show `jamie` (the user name), not "Jamie Chen".
- Every clip starts in a fresh browser context, so `04-fields` prepares the editor `03-tree` leaves open before the
  capture starts: it opens East Region's **Add a Team Under It**, types the name **Boston Depot** and chooses the kind
  **Site**.
- **Time zone** shows the stored id with an offset, `(GMT-05) America/New_York (-05:00)`; the list badge shows the id.
- Marcus Hill's second membership (Boston Depot, Manager, from 2027-01-01) is entered on camera. The profile's Teams
  section lists it with its From date.
- The delete error reads "The team can't be deleted. The team still has sub-teams. Move or delete them first."
- Open question for the Workforce module (not changed here): the Members card's hint says members of sub-teams count
  too and mentions "worker pages", while the card lists only the team's own members.
- The site is left with the East Region branch and Marcus's second membership; restore the snapshot taken before the
  video for the videos that expect the seeded state.


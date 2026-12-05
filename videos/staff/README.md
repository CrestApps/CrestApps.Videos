# Staff

**Feature:** `CrestApps.OrchardCore.Staff`

Why a business needs one record for each person who works for it, how users, staff members, profiles and capabilities
fit together, and how to use every Staff screen: the directory under Staff, All Staff, adding a staff member with or
without a user account, the profile page and its sections, the organization chart, capabilities, the people picker
and staff editor settings and the permissions. The video shows the admin only: no code or configuration files. The title, description
and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

The video is recorded on the site the Staff, Teams, Skills and Workforce videos share, with fake data only (the
company Contoso, made-up people, `name@example.com` addresses and 555 numbers), so it needs no mask script.

1. Start a fresh site that reaches no outside provider (in the December 2026 round: `newsite staff Blank`).
2. The site is set up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`, Blue admin scheme.
3. Enable the features **Staff**, **Staff Organization Chart**, **Teams**, **Skills**, **Workforce** and
   **Scheduling** (`CrestApps.OrchardCore.Staff`, `CrestApps.OrchardCore.Staff.OrgChart`,
   `CrestApps.OrchardCore.Teams`, `CrestApps.OrchardCore.Skills`, `CrestApps.OrchardCore.Workforce`,
   `CrestApps.OrchardCore.Scheduling`). Scheduling is on only so that the built in **Bookable** capability shows.
4. In Settings, Staff, tick **Show where each person works** and save (the staff editor then has the **Place of
   Work** card). Seed the data of `shots.md`, "Seed data": the users `priya`, `jamie` and `sofia`, the Contoso team tree, and the
   staff members Priya Patel, Sofia Reyes, Daniel Okafor and Elena Rossi. Marcus Hill, Jamie Chen and the
   **Inspector** capability are made on camera.
5. Copy the site's `App_Data` aside, narrate, and record the clips in order: `03-directory`, `04-add`, `05-account`,
   `06-profile`, `07-capabilities`, `08-settings`. `06-profile` needs Marcus and Jamie, so it follows `04-add` and
   `05-account`.

### What the December 2026 recording did

- The site is `newsite staff Blank`. The features above are on, and the Settings, Staff option **Show where each person
  works** is on. The data is seeded off camera with recipes (the Teams, Skills and Staff steps, matching staff by
  employee number) and three users made with form posts: `priya`, `jamie` and `sofia`. Teams: Contoso, West Region,
  Seattle Depot, Service Desk and Install Crew A. Staff members: Priya Patel (1001, manager of Seattle Depot), Sofia
  Reyes (1004, Spanish level 3), Daniel Okafor (1005) and Elena Rossi (1006).
- After `04-add` and `05-account` are recorded, Marcus Hill (1003, Install Crew A, lead) and Jamie (1002, Service Desk,
  member, Spanish level 2) are completed off camera with a recipe, so `06-profile` shows their teams and skills.
- A staff member linked to a user shows the user name when the user has no display name, so the linked staff member
  reads `jamie`, not "Jamie Chen" (and the user picker lists `jamie`). The video records it as it is; set display
  names on the users first if the full names are wanted.
- `06-profile` clicks the section tabs (they are buttons labelled Teams, Skills, Work and Employment history).
  `07-capabilities` needs Scheduling on for the built in **Bookable** capability to show as **Built in**.
- Marcus Hill is given the Inspector capability on camera in `07-capabilities`; the directory is then filtered by it.

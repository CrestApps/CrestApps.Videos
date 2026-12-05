# Skills and Certifications

**Feature:** `CrestApps.OrchardCore.Skills`

Why a site keeps one list of skills and certificates, how skills, certification types and certificates fit together,
and how to use the screens: adding a skill under Content, Skills, adding a certification type and requiring it for a
skill, giving a person their skills at a level on the Skills card of their staff record, recording a certificate on
the staff profile and under Content, Certificates, checking, withdrawing and finding certificates, the daily expiry
check, and where shift planning uses skills. The video shows the admin only: no code or configuration files. The
title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

The video is recorded on the site the Staff, Teams, Skills and Workforce videos share, with fake data only (the
company Contoso, made-up people and a made-up issuer), so it needs no mask script.

1. Start a fresh site that reaches no outside provider (in the December 2026 round: `newsite staff Blank`).
2. The site is set up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`, Blue admin scheme.
3. Enable the features **Skills**, **Staff**, **Teams**, **Workforce** and **Workforce Shift Planning**
   (`CrestApps.OrchardCore.Skills`, `CrestApps.OrchardCore.Staff`, `CrestApps.OrchardCore.Teams`,
   `CrestApps.OrchardCore.Workforce`, `CrestApps.OrchardCore.Workforce.ShiftPlanning`).
4. Seed the data of `shots.md`, "Seed data": the team tree, the six staff members, the skills Spanish and Boiler
   servicing, the certification type First aid with three certificates, and the shift template Install day. The
   skill Heat pump installation, the certification type Gas safety and Marcus Hill's certificate are made on camera.
5. Copy the site's `App_Data` aside, narrate, and record the clips in order: `03-skill`, `04-certification`,
   `05-assign`, `06-certificate`, `07-check`, `08-used`. Each clip builds on the one before.

### What the December 2026 recording did

- The site is the one shared by the Staff group (`newsite staff Blank`) with Teams, Staff, Addresses, Workforce, Skills
  and Workforce Shift Planning on. The team tree, the staff members, the skills Spanish and Boiler servicing, the
  certification type First aid, its three certificates and the shift template Install day are seeded off camera by
  recipe, then the site is snapshotted and restored before each full take.
- Jamie is linked to the user `jamie`, so the Certificates list shows `jamie` (the user name) for the certificate held
  by Jamie Chen. Marcus Hill has no account, so his certificate `GS-20418` is added from his profile, Skills section,
  and the list badge reads **Staff member**.
- The clips build on one another, so a clip is only recorded again as part of a full take (`restore`, then all six).
- **Mark as Checked** asks for confirmation; **Withdraw** is in the menu of a valid certificate.
- **Expiring in 60 days** lists Sofia Reyes only (her First aid certificate runs out 40 days after the recording day);
  the filters are chosen from the real drop-downs and the list reloads on its own.
- Possible bugs left as they are (see `shots.md`): a certification type that needs a copy cannot be added as Checked
  from the staff profile; the editor hint for a certificate held by staff says "workforce worker" while the list badge
  says **Staff member**; the messages say "certification" where the page says "certification type".


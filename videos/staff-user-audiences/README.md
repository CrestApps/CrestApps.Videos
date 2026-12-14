# User Audiences from Staff, Teams and Skills

**Feature:** `CrestApps.OrchardCore.Users.Audiences` (with `CrestApps.OrchardCore.Staff`, `CrestApps.OrchardCore.Teams`
and `CrestApps.OrchardCore.Skills`)

Why audiences replace lists kept by hand, how the User Audiences screen of the Users module works (Add Audience, the
General and Membership cards, every rule or any rule, the People page), and the rules Staff, Teams and Skills add:
Member of a team or its sub-teams, Holds a skill, Holds a valid certification, Hired at least some days ago and
Employment type. It ends with where audiences are used (required learning, surveys, course items, layer rules), which
have their own videos. The video shows the admin only: no code or configuration files. The title, description and
tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso, Priya Patel, Sofia Reyes, Jamie Chen, Marcus Hill at example.com). No outside service is used.

1. Shared site of batch 2-24 (see `shots.md`, "Site"): `newsite staffai Blank`, site name **Contoso**, SQLite, user
   `admin`, Blue admin scheme. Code: CrestApps.OrchardCore `de69f2ee7`.
2. Enable the features of `shots.md`; for this video **Staff**, **Teams**, **Skills** and **User Audiences** matter.
3. Add the users `priya`, `sofia`, `jamie` and `marcus` (with display names), import `seed.recipe.json`, finish the
   by-hand seed of `shots.md`, and `snap seeded`.
4. Narrate, and record the clips in order: `03-add`, `04-teams-skills`, `05-people`, `06-staff`.

The recording session completes this section with what it actually did.

## What the recording session did

- Started from the shared batch 2-24 site: a fresh Blank site (Contoso, Blue admin scheme, time zone America/Los_Angeles) with Staff, Teams, Skills and User Audiences on, the four users and the seed recipe imported once, and `restore seeded` before this video.
- The site also has the feature **User Display Name** on, with **Display name** the format and Priya Patel, Sofia Reyes, Jamie Chen and Marcus Hill typed as display names. Without it the People page lists the user names (`sofia`, `jamie`) in place of the people.
- The rule lists are the lists of a native select, which the recording does not draw: each is shown as a list box for a moment, the rule is clicked in it and the select is put back.
- The audience editor of the build used shows the value lists of all six rules at once, greyed, whatever rule is chosen. The recorder hides the lists of the other rules with a style rule so only the chosen rule's list shows, as it does once the fix is in (CrestApps.OrchardCore PR 1518).
- The first audience is filled again off camera at the start of `04-teams-skills`, since each clip starts on a new page; the audience made there is the one `05-people` opens, and `06-staff` adds the second.

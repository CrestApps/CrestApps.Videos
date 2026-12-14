# Skills: Import Skills and Competency Frameworks

**Feature:** `CrestApps.OrchardCore.Skills` (with `CrestApps.OrchardCore.ContentTransfer`)

Why a skill catalog is imported rather than typed, the **Import** button of Content, Skills and the page **Import
Skills and competency frameworks** (file requirements, template, columns), importing a file of your own (Name,
Category, Description, Enabled), importing a Moodle competency framework export as it is, importing again (updates,
unchanged rows, a name held by another category left out, Download Errors), and who can import (Content, Import and
the Manage skills and certifications permission). The Content Transfer pages in general are the `content-transfer`
video. The video shows the admin only: no code or configuration files. The title, description and tags YouTube shows
are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso, made-up skills and people). No outside service is used.

1. Shared site of batch 2-24 (see `shots.md`, "Site"): `newsite staffai Blank`, site name **Contoso**, SQLite, user
   `admin`, Blue admin scheme. Code: CrestApps.OrchardCore `de69f2ee7`.
2. Enable the features of `shots.md`; for this video **Skills** and **Content Transfer** matter (Content Transfer
   (OpenXml) stays off, so the page offers CSV only).
3. Add the users `priya`, `sofia`, `jamie` and `marcus`, import `seed.recipe.json`, finish the by-hand seed of
   `shots.md`, and `snap seeded`.
4. Save the three CSV files of `shots.md` in the recorder's working folder.
5. Narrate, and record the clips in order: `03-page`, `04-plain`, `05-moodle`, `06-again`, `07-who`. Each import runs
   in the background within a minute: wait off camera for its status.

The recording session completes this section with what it actually did.

## What the recording session did

- Started from a fresh Blank site (Contoso, Blue admin scheme, time zone America/Los_Angeles) with Staff, Teams, Skills, Content Transfer (CSV only), Workflows, Webhooks and the AI features turned on. This site is shared by the four videos of batch 2-24; the seed (the users priya, sofia, jamie and marcus, then the one seed recipe) was imported once, and `restore seeded` ran before this video.
- The three skills of the seed (Spanish, Boiler servicing, Forklift driving) are the ones on the Skills list before the first import. The three CSV files are kept outside the package and are chosen through the browser's file chooser, so the file dialog is never shown.
- The imports run as a background task. After each **Upload** the recording waits off camera (the clip cuts) until the Bulk Import row reads **Completed**, or **Completed with errors** for the third file.
- The round button of the admin chat widget is hidden in this video, because the video is not about the chat. The real site shows it (it is used in `staff-and-skills-ai-agents`).
- Seen on screen: the Bulk Import row shows the content type as `Skills.Skill`, the technical name of the import target, where the import page says **Skills and competency frameworks** (listed under possible bugs).

# Share Report Builder reports

**Feature:** `CrestApps.OrchardCore.Reports.Builder`

Why reports are shared and what a shared report shows, then every way to share one: **People** and **Roles** on the
**Sharing** tab, the export setting, what a viewer gets under **Reports, Shared Reports** and on the report page, the
**Anonymous** role and the report's page outside the admin, and share links: **Recipients**, **Note**, **Expires
after (days)**, **Most uses**, **Allow export**, **Email the link to the recipients**, **Create link**, **Copy**, the
list with its **Status** and **Revoke**, a recipient opening the link, and **Tools, Shared Links**. The video shows
the admin and the public report page only: no code or configuration files. The title, description and tags YouTube
shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (the staff users of the Contoso site, no email sent); the site runs behind a dead proxy. A share
link's address is a secret: it is blurred in the capture, and the address bar is kept out of the frame.

1. Start from the site of `videos/reports-run-and-export` (its README on `public/main`): the **Blank** recipe, site
   name **Contoso**, the Reports features, the **Omnichannel CRM starter** recipe and the fake data of
   `seed-reports-data.py` in that folder (run it the day you record).
2. Enable **Report Builder** (`CrestApps.OrchardCore.Reports.Builder`) and import `seed-reports.json` of this folder
   (Tools, Deployments, JSON Import, signed in as `admin`): the roles **Report viewer** (with Access Admin Panel) and
   **Sales team**, and the published reports **Activity outcomes by agent** and **Weekly scoreboard**. Give `jamie.chen`
   and `maria.lopez` the role Report viewer and `sam.patel` the role Sales team (Access Control, Users). Save a
   sign-in for `jamie.chen` and one for `maria.lopez` beside the admin's (`Recorder setup` with `VIDEO_USER_NAME`;
   the files are `state-<user>.json`, never committed). Copy `App_Data` aside.
3. Narrate, then record `03-share`, `04-viewer`, `05-public`, `06-links` and `07-open` in this order, in one take: each
   depends on what the clip before published or created, and `07-open` opens the link that `06-links` created (the
   recorder keeps its path in a temporary file; the address is blurred in the capture and never shown whole).
   Chapters `01`, `02` and `08` are slides.

A recorded take does not show a revoked link or a used-up link; create them beforehand if the video should.

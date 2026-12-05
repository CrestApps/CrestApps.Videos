# Manage Report Builder reports

**Feature:** `CrestApps.OrchardCore.Reports.Builder`

Why the builder keeps drafts and versions, and the life of a report after it is built: the list of reports with its
badges (**Not published**, the group, **Menu**, **Shared**, **Yours** or the owner), search and the **Status** menu;
drafts (**Draft saved**, **Delete draft**, **Unpublished changes**, **Discard changes**); **Publish** with its title
check, its list of problems and **Published as version**; **Versions** with **Preview** and **Restore**; **Clone**
and **Delete**; what happens when someone else changed the report (**Reload their changes**, **Keep mine**); and the
**Designed Reports and Views** step of a deployment plan. Importing reports on the other site is in
`report-builder-administration`. The video shows the admin only: no code or configuration files. The title,
description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only; the site runs behind a dead proxy and needs no mask script.

1. Start from the site of `videos/reports-run-and-export` (its README on `public/main`): the **Blank** recipe, site
   name **Contoso**, the Reports features, the **Omnichannel CRM starter** recipe and the fake data of
   `seed-reports-data.py` in that folder (run it the day you record).
2. Enable **Report Builder** (`CrestApps.OrchardCore.Reports.Builder`) and **Deployment** (`OrchardCore.Deployment`), then
   import `seed-reports.json` of this folder (Tools, Deployments, JSON Import, signed in as `admin`): the role **Report
   manager** (Access Admin Panel and Manage all custom reports and views) and the four published reports, one of them
   owned by `maria.lopez` and one shown in the admin menu and shared with the role. Give `maria.lopez` the role
   (Access Control, Users). Save a sign-in for `maria.lopez` beside the admin's (`Recorder setup` with
   `VIDEO_USER_NAME`, kept as `state-maria.lopez.json`, never committed).
3. Run `Recorder prepare`: it publishes **Activity outcomes by agent** twice with a small change, so **Versions** lists
   three versions. Then create the draft **Activities by channel** (never published: `POST /Admin/reports/builder/drafts`
   with a Channel and a Number of rows column), the empty deployment plan **Reports to production** and the empty
   report group **Archive**. Copy `App_Data` aside.
4. Narrate, then record `03-list`, `04-drafts`, `05-publish`, `06-versions`, `07-clone`, `08-together`, `09-groups`
   and `10-deploy` in one take from that copy (the list is recorded first, while **Activities by channel** is
   unpublished). Then restore the copy, enable **SignalR** (`OrchardCore.SignalR`) and record `08-live`. Chapters
   `01` and `02` are slides.

Notes: the builder asks its questions (discard changes, restore) with the browser's own window, which a headless capture
does not draw, so the recorder answers yes. `05-publish` stages the design problem before the capture, and shows the
fix off camera. In `07-clone` the title of the copy is set to the name the page is meant to give it, off camera, before
the copy is shown (see the bug note in the pull request). `06-versions` restores Version 2, because Version 1 and
Version 3 are the same report and restoring one would change nothing to publish.

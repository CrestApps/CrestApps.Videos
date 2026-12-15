# Report Builder administration

**Feature:** `CrestApps.OrchardCore.Reports.Builder`

For the person who looks after the Report Builder: the five permissions in a role, what a person sees before and after
the build permission, moving reports with the deployment plan step **Designed Reports and Views** and **JSON Import**
or **Package Import**, the limits on large data, and the common problems. The video shows the admin only: no code or
configuration files. This is the next version of the published video of the same slug. The title, description and
tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Start from the site of `videos/reports-run-and-export` (fresh Contoso site, the Reports features and the fake data of
`seed-reports-data.py` in that folder; behind a dead proxy). It needs a role named **Report viewer** with the user
**jamie.chen** in it.

1. Turn on the Report Builder and **Deployments**, import `seed-reports.json` of this folder on `public/main` (**Call
   dashboard**) with **Tools > Deployments > JSON Import**, and save a sign-in of **jamie.chen**. Copy `App_Data`
   aside.
2. Record `03-roles`, `04-before`, `04-grant`, `04-after` and `05-deploy`. `04-grant` gives the role the build
   permission, so restore the copy before recording `04-before` or `04-grant` again. `04-after` signs in again.
   Chapters `01`, `02`, `06` and `07` are slides.
3. Keep the `youtube` block and history of `video.json` on `public/main`.

The recording session completes this section with what it actually did.

## What the recording session did

- Same site as the other Report Builder videos (Blank, Contoso, Omnichannel CRM starter, five demo users,
  `seed-reports-data.py`), plus a role **Report viewer** (it can open the admin and the Contact Center reports) holding
  **jamie.chen**, and **Call dashboard** imported from `seed-reports.json`. `04-grant` gives the role the build
  permission, so the site copy taken before it is restored for each take.
- `05-deploy` builds the plan **Reports to live** with the step **Designed Reports and Views** (unticking **Include all
  reports and views** shows the **Reports** list and the line about views), then uses **Package Import** with a file
  holding the same content as `seed-reports.json` (the JSON Import editor stays empty, so no text is on screen), and
  ends on the Report Builder list and **Report Groups**.
- The Contact Center agent bar ("Offline") is hidden by a style rule in the init script (outside the repository).

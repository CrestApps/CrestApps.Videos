# Report groups and PDF export

**Feature:** `CrestApps.OrchardCore.Reports.Builder` (and `CrestApps.OrchardCore.Reports.Pdf` for the PDF)

Why report groups, **Reports > Report Groups** (**Add Group**, **Name**, **Parent group**, **Display order**, **Add a
Group Inside**), a report's **Settings** tab (**Group**, **Manage groups**, **Show in the admin menu**, **Let people the
report is shared with export it**), the report in the admin menu inside its nested group, and **Export PDF**. The video
shows the admin only: no code or configuration files. This is the next version of the published video of the same
slug. The title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Start from the site of `videos/reports-run-and-export` (fresh Contoso site, the Reports features, the CRM starter
recipe and the fake data of `seed-reports-data.py` in that folder; behind a dead proxy).

1. Turn the Report Builder on and import `seed-reports.json` of this folder on `public/main` (the **Call dashboard**,
   in a *Contact Center* group) with **Tools > Deployments > JSON Import**.
2. Record `03-groups` (creates the **Service** group and **Regional** inside it), copy `App_Data` aside, then
   `04-settings` (publishes the dashboard into *Service / Regional*, in the admin menu) and `05-export` (saves the PDF
   to `shots/downloads/`, which `slides.py` can draw in the `05-files` slide).
3. Keep the `youtube` block and history of `video.json` on `public/main`.

The recording session completes this section with what it actually did.

## What the recording session did

- Same site as `report-builder-dashboards` (Blank, Contoso, Omnichannel CRM starter, five demo users,
  `seed-reports-data.py`), with **Call dashboard** imported from `seed-reports.json` (published, in the group **Contact
  Center**). `03-groups` makes **Service** and **Regional** (inside Service); `04-settings` and `05-export` are recorded
  from a copy of the site taken after that, so the group list holds both. `04-settings` publishes the report into
  **Service / Regional** and ends on the report opened from the admin menu.
- The dashboard's tables are not sortable by a click on a header, so the narration of `pdf-2` no longer says the file
  keeps "the order of a table you sorted", and `file-1` no longer says the PDF keeps "colors" (the slide draws the real
  first page of the PDF, saved by `05-export` to `shots/downloads/`).
- The Contact Center agent bar ("Offline") is hidden by a style rule in the init script (outside the repository).

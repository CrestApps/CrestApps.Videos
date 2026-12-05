# Report Builder links, header sorting and run on request

**Feature:** `CrestApps.OrchardCore.Reports.Builder`

Three settings that change what viewers can do on a report's page. A column's **Link**: **Cells link to** with its
ready-made entries for a web address, an email and a phone call, and **An address I write** with its placeholder
buttons, a hidden column that feeds the address, **Link text** and **Open in a new tab**. A Table's **Let viewers sort
by clicking a column header**: the three clicks of a header, and the sort kept through **Show** and exports. And the
report's **Wait for viewers to run the report**: the page with filters only, **Run Report**, and **Reset Filters**.
The video shows the admin only: no code or configuration files. The title, description and tags YouTube shows are in
`video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only; the site runs behind a dead proxy and needs no mask script.

1. Set up a site as in `videos/report-builder-visuals` step 1 (the **Blank** recipe, site name **Contoso**, SQLite,
   user `admin`, the Blue admin scheme, the Reports features with **Reports (OpenXml)** and **Reports (PDF)**, the
   Contact Center features, the **Omnichannel CRM starter** recipe, the five fake users and the fake activities of
   `videos/reports-run-and-export/seed-reports-data.py`).
2. Import `seed-reports.json` of this folder (Tools, Deployments, JSON Import, signed in as `admin`): the published
   report **Agent activity**. Copy `App_Data` aside.
3. Narrate, then record `03-links`, `04-address`, `05-sorting` and `06-wait` in this order, in one take: each
   continues from the draft the clip before left; `05-sorting` and `06-wait` publish it. Chapters `01`, `02` and `07`
   are slides.

The pills of the Columns shelf have their menu arrow in the middle, so the recorder clicks the name part of a pill
(its first child). The address box applies its text when it loses focus and the panel then draws again, so the
recorder presses Tab before it clicks a placeholder button. The **Settings** tab shows an "Unpublished changes"
banner about a second after the first change, so the recorder waits before it points at a setting.

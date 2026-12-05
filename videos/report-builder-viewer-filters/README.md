# Report Builder viewer filters

**Feature:** `CrestApps.OrchardCore.Reports.Builder`

What a filter that viewers can change offers them, beyond a plain list of values: the calendar periods of a date
filter's **Default period** (**This month**, **Month to date**, **Last month**, **Last 3 months** and the like), a
list whose **Choices** come from **The rows of another data set** (**Data set**, **Value field**, **Text field**) or
from **A list I type**, the box **Let viewers exclude the picked values**, and what viewers see on the report page:
periods in groups, names, the **Exclude** switch and **Reset Filters**. Adding a filter, conditions and the other
controls are in `report-builder-filters`. The video shows the admin only: no code or configuration files. The title,
description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only; the site runs behind a dead proxy and needs no mask script.

1. Set up a site as in `videos/report-builder-visuals` step 1 (the **Blank** recipe, site name **Contoso**, SQLite,
   user `admin`, the Blue admin scheme, the Reports and Contact Center features, the **Omnichannel CRM starter**
   recipe, the five fake users and the fake activities of `videos/reports-run-and-export/seed-reports-data.py`).
2. Import `seed-reports.json` of this folder (Tools, Deployments, JSON Import, signed in as `admin`): the published
   report **Activities by agent and channel**. Copy `App_Data` aside.
3. Narrate, then record `03-periods`, `04-choices`, `05-typed`, `06-exclude` and `07-run` in this order, in one take:
   each continues from the draft the clip before left, `06-exclude` publishes it and opens the report page, and
   `07-run` works on that page. Chapters `01`, `02` and `08` are slides.

The Preview's lists open below the form, so the recorder scrolls the Preview up first (`ScrollPreviewAsync`).

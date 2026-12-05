# Report Builder views

**Feature:** `CrestApps.OrchardCore.Reports.Builder`

Why views, where they are and who may use and change them, and every screen of a view: **Add View**, the **Settings**
tab (**View name**, **Description**), designing it like a report and **Save**; **Refresh** with **Live** and the four
schedules, the status line, **Refresh now**, and the rule that a scheduled view reads data with its owner's access;
the **Report Views** list with its badges, **Edit** and **Delete**, and the message when a view is still in use;
and a view as a data set of the **Report views** source in a report. The video shows the admin only: no code or
configuration files. The title, description and tags YouTube shows are in `video.json`.

## Recording it again

Fake data only; the site runs behind a dead proxy and needs no mask script.

1. Start from the site of `videos/reports-run-and-export` (its README on `public/main`): the **Blank** recipe, site
   name **Contoso**, the Reports features, the **Omnichannel CRM starter** recipe and the fake data of
   `seed-reports-data.py` in that folder (run it the day you record).
2. Enable **Report Builder** (`CrestApps.OrchardCore.Reports.Builder`), plus the **Omnichannel** users, and import
   `seed-views.json` (a `ReportDesigns` step with the view **Completed activities**, owner `admin`). Copy `App_Data`
   aside; every take restores it.
3. Narrate, then record `03-create`, `04-refresh`, `06-use` and `05-list` in this order: `06-use` publishes the
   report **Workload by agent** that makes the view **Activities with agents** impossible to delete in `05-list`,
   and `04-refresh` needs the view `03-create` saves. Chapters `01` and `02` are slides.

Notes from the recording:

- The calculated field **Agent** (`IFNULL([Users.UserName], 'Unassigned')`) and some of the column drags are done
  off camera to keep the clip near the narration; on camera: the data sets, the join type and one column drag.
- `03-create` ends with the name left empty, so the red "The design was not saved" message is shown; the name is
  typed again off camera and saved.
- The recorder accepts the browser confirmation boxes without drawing them.

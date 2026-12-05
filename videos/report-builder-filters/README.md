# Report Builder filters

**Feature:** `CrestApps.OrchardCore.Reports.Builder`

Why filters, how row filters, result filters and viewer filters differ, and every setting of a filter under
**Properties**: adding one by drag, by the field's filter icon or by **Filter on this field**; **Condition** and
**Value** for text, with **is one of**; the date filter a report starts with and its **Default period**; **is
between**, **is in the last number of days** and the number conditions; a filter on the result (**Applies to**,
**Column**); **Let viewers change this filter**, **Filter label** and every **Control**; the controls in the
**Preview** and on the report page, with **Show** and **Reset Filters**. The video shows the admin only: no code or configuration files.
The title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only; the site runs behind a dead proxy and needs no mask script.

1. Start from the site of `videos/reports-run-and-export` (its README on `public/main`): the **Blank** recipe, site
   name **Contoso**, the Reports features, the **Omnichannel CRM starter** recipe and the fake data of
   `seed-reports-data.py` in that folder (run it the day you record). The script writes the Contact Center queue
   and verification tables, so enable those features first (see the README of `videos/report-builder`).
2. Enable **Report Builder** (`CrestApps.OrchardCore.Reports.Builder`) and import the report **Activities by agent
   and status** (`seed-designs.json`: **Tools > Deployments > JSON Import**, a `ReportDesigns` step), published. Copy `App_Data` aside.
3. Narrate, then record `03-add`, `04-dates`, `05-result`, `06-viewers` and `07-run` in this order, in one take:
   each continues from the draft the clip before left, and `07-run` publishes it. Chapters `01`, `02` and `08` are
   slides.
   The condition of a date filter is typed as `datetime-local`, so a date is entered as `2026-11-21T00:00`.
   `run-1` picks **Last 30 days**: with the seed data a week has no group of ten activities, and the result filter
   of `res-2` would leave the table empty. The narration of `run-2` says the table is empty and its total is zero,
   because that is what the report page shows when nothing matches.

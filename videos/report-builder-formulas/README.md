# Report Builder formulas

**Feature:** `CrestApps.OrchardCore.Reports.Builder`

Why formulas, adding a calculated field (**Label**, **Name**, **Formula**, the **Fields** and **Functions** lists,
**Search functions**, the common formulas of a field, **Check**, **Apply**, dragging it onto **Columns**), five worked
formulas (minutes from seconds, a Long or Short label, a name or a fallback, the age of a call in days, and an answer
rate worked out once per queue) and what **Check** says when a formula mixes an aggregate with a row-level field. The
video shows the admin only: no configuration files; the formulas a person types are on screen. This is the next
version of the published video of the same slug. The title, description and tags YouTube shows are in `video.json`;
the shot list is in `shots.md`.

## Recording it again

Start from the site of `videos/reports-run-and-export` (fresh Contoso site, the Reports features, the CRM starter
recipe and the fake data of `seed-reports-data.py` in that folder; behind a dead proxy).

1. Turn the Report Builder on and import `seed-reports.json` of this folder on `public/main` (**Calls with formulas**
   and **Queues with formulas**) with **Tools > Deployments > JSON Import**. Copy `App_Data` aside.
2. Record `03-add`, `04-labels` and `05-groups`. Each adds calculated fields as an unpublished draft, so restore the
   copy before recording a clip again, and between the clips that use **Calls with formulas**.
3. Keep the `youtube` block and history of `video.json` on `public/main`.

The recording session completes this section with what it actually did.

## What the recording session did

- Same site as `report-builder-dashboards` (Blank, Contoso, Omnichannel CRM starter, five demo users,
  `seed-reports-data.py`), with the two starting reports imported from `seed-reports.json`. The site is restored from
  a copy before each clip, because `03-add` and `04-labels` both draft on **Calls with formulas**; nothing is published.
- `04-labels` follows the narration: **COALESCE** and **DATEDIFF** are clicked in the **Functions** list (after
  typing in **Search functions**), the fields are clicked in **Fields**, and `lab-4` opens the **ƒ** button of **Talk
  (seconds)** and picks **Average** (the Label and Name fill themselves, as they are empty); the window is closed
  without applying. Text in formulas uses double quotes.
- In `05-groups` the first formula is left with a bare field, **Check** shows the message, then the formula is
  corrected and **Check** shows "The formula is valid. Result type: Decimal (aggregated per group)".
- The Contact Center agent bar ("Offline") is hidden by a style rule in the init script (outside the repository).

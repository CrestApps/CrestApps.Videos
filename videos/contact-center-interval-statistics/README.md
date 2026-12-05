# Contact Center interval statistics

**Feature:** `CrestApps.OrchardCore.ContactCenter.IntervalStatistics` (Contact Center Interval Statistics)

The feature that keeps fifteen-minute statistics of every queue and agent, the **Interval Statistics** page under
**Interaction Center > Management** (the **Progress**, **Today So Far** and **Rebuild** cards), and the **Queue
intervals** and **Agent intervals** data sets of the Report Builder. Workforce forecasting, intraday and adherence,
which read these statistics, have their own videos (`workforce-contact-center-*`), as does building a report
(`report-builder`). The video shows the admin only: no code or configuration files.

## Recording it again

Start from the site of `videos/contact-center-reports` on `public/main`: a fresh Contoso site (setup recipe
**Blank**) with the Contact Center features, filled by that folder's `seed-reports.py` with fake interactions and agent
time over 40 days (dates are relative to the day the script runs, so seed again on the recording day). Add the Report
Builder. The site never takes a call and contacts no provider.

The interval statistics are computed from those seeded interactions by a background task, a few days every five
minutes. If the seed has no interaction dated today, **Today So Far** reads "No queue work today yet."; `shots.md`
says what each step shows in that case.

Clips, in order: `03-feature`, `04-page`, `05-rebuild`, `06-reports`. `03-feature` enables the feature on camera, so
run the seed first and let the background task run (up to five minutes) before `04-page`.

### What the recording did

- Site: Blank recipe, Contact Center, Agents, Queues, Reports and Report Builder enabled (Interval Statistics off), the
  five fake users of `contact-center-reports`, then `seed-reports.py`. The script does not seed today and today is a
  weekend, so a copy of it was run with today included as a weekday (`range(days, 0, -1)` became `range(days, -1, -1)`
  and today's weekday was set to Friday), giving **Today So Far** real totals. Run the seed on the recording day and do
  the same if you want numbers there.
- `03-feature` turns the feature on; the clips after it ran once the background task had run (the Progress card
  then reads "N of 30" days). `05-rebuild` posts a rebuild, so wait until it finishes (a few cycles of five minutes)
  before recording that clip again.
- Narration change: reb-1 no longer says the service level of a day is worked out with the threshold of the time it
  was computed (not confirmed on screen); it says to compute the earlier days again after changing a threshold.
- The Interval Statistics page reads days in UTC and run times in the site time zone (America/New_York here).

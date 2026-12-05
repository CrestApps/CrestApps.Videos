# Workforce Reports: Time and Attendance

**Feature:** `CrestApps.OrchardCore.Workforce.TimeClock`

The four Report Builder data sets of the Workforce data source that come from the time clock and the labor rules:
Punches, Timesheet lines, Attendance exceptions and Predictability pay, with the fields of each and one example report
from each. Building a report (columns, sums, filters, saving) is taught by the Report Builder videos; the Workers data
set is in `workforce-reports-and-automation`. The title, description, tags and chapters YouTube shows are in
`video.json`.

## Recording it again

Fake data only; the site is a Blank Orchard Core site (admin / Password1!) with the Workforce features of
`workforce-attendance` plus **Labor Rules**, **Report Builder** and **Data Pipelines** enabled.

1. Seed as for `workforce-attendance` and `workforce-labor-rules`: a Customer Support team with Marcus Hill (manager),
   Jamie Chen and Priya Patel; a Warehouse team with Daniel and a front-desk kiosk (so From shows Manager and Kiosk);
   a time clock policy with attendance points; a labor rule set; a published shift change inside the notice window so
   the predictability pay list has one entry.
2. In the previous pay period (9 to 22 Nov 2026) add punches, corrections and approvals for the workers, so the
   timesheet lines report has approved hours to sum, and raise a few late-start, no-show and long-meal exceptions.
3. Take a snapshot of this state. Record `03-punches`, `04-lines`, `05-exceptions` and `06-pay` in that order from it;
   chapters 01 and 02 are slides. Each clip starts a new draft report from Reports, Report Builder, New Report, so a
   restored snapshot is needed only once per take.

Notes from the take: the Pay code ID and Activity ID fields print raw ids, so the lines report groups by Team only;
the exception names print as code names (Late, NoShow, LongMeal); the report is never published.

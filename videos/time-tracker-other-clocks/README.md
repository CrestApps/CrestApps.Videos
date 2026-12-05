# Time Tracker and the Other Clocks

**Feature:** `CrestApps.OrchardCore.Workforce.ContactCenter.TimeTracker`

How the Workforce time clock, approved time off and the Contact Center keep a person's day in Time Tracker: the Time
Tracker card of an activity code, the read-only entries and the time clock's buttons on My Time, the Contact Center
Stages page with its agent states and reasons, the deployment plan step of Time Tracker, and its events in the Audit Trail. The basics of Time
Tracker (stages, categories, My Time, corrections, the report) are in the `time-tracker` video. The title,
description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Recorded on the site of the video `time-tracker` (Blank recipe, Contoso, site time zone Europe/London) with fake data
only (Contoso, Customer Support, Marcus Hill, Jamie Chen, Priya Patel), so it needs no mask script.

1. On that site, enable **Workforce Time Clock**, **Workforce My Work Portal**, **Contact Center Time Tracker**,
   **Deployment** (`OrchardCore.Deployment`) and **Audit Trail** (`OrchardCore.AuditTrail`). The team Customer Support
   has the time clock policy **Contoso hourly staff** and Priya Patel is a worker linked to her user (a `Workforce` and
   `WorkforceTimeClock` recipe).
2. Seed, off camera: the deployment plan **Time Tracker setup**; Priya Patel clocks in, starts and ends a meal on My
   Work, and stays clocked in (so My Time shows Start Meal, Start Break and Clock Out); Jamie Chen clocks in and out
   on My Time and Marcus Hill edits one of his entries with a reason, so the Audit Trail has Time Tracker events.
   The Contact Center reasons (Short break, Lunch, ...) exist when the feature is turned on.
3. Record the clips in order: `03-activity`, `04-entries`, `05-states`, `06-deploy`, `07-audit`. Chapters 01 and 02
   are slides.

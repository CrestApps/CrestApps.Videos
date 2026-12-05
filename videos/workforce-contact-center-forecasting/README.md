# Contact Center Forecasting

**Feature:** `CrestApps.OrchardCore.Workforce.Forecasting`

Why a contact center needs a forecast, how planning groups, forecast events and forecasts fit together, and how to
set up a planning group with its service goal and shrinkage, add a holiday as a forecast event, make a forecast and
read its days and 15-minute intervals, adjust it, and make it the team's coverage so the schedule planner and the
auto-scheduler work from it. It ends with the Workforce for Contact Center sample recipe, run from Tools, Recipes,
and one slide on the Forecast intervals report data set and the Forecast summary AI tool. The video shows the admin
only: no code or configuration files. The intraday page, offers and capacity plans are in
`workforce-contact-center-intraday`.

## Recording it again

Fake data only (the company Contoso, made-up people, no provider contacted). The full shot list, with the seed
script's details, is in the content package's `shots.md`.

1. **Site:** setup recipe Blank, site name Contoso, user `admin`. Enable **Workforce Forecasting**
   (`CrestApps.OrchardCore.Workforce.Forecasting`; it brings Workforce for Contact Center, Workforce Shift Planning,
   Contact Center Interval Statistics and Contact Center Work Distribution), **Recipes** and **Background Tasks**.
2. **Seed:**
   - Run the **Workforce for Contact Center sample** recipe, then delete the planning group Support voice, both
     forecast events and the capacity plan, so the team Customer Care and the queue Support remain.
   - Staff in Customer Care: Marcus Hill (manager), Jamie Chen, Priya Patel, Sofia Garcia, Daniel Kim.
   - A draft schedule for Customer Care for the week of the next Monday, with Jamie Chen 09:00 to 17:00 and
     Priya Patel 12:00 to 20:00, Monday to Friday.
   - Switch off the background task Contact Center Interval Statistics, then insert eight weeks of
     `QueueIntervalStatistics` documents for the Support queue (no screen writes them; a forecast cannot be made
     without them): 15-minute intervals in the team's time zone, Monday to Friday 5 contacts from 08:00 to 10:00 and
     18:00 to 20:00 and 10 from 10:00 to 18:00, weekends 5 from 08:00 to 20:00, 180 seconds of handle time, and the
     last two weeks 20% more and 20% less so the model's error shows real percentages.
3. **Clips, in order** (each builds on the one before): `03-planning-group` (adds Support voice), `04-events` (adds
   New Year's Day), `05-forecast` (makes a two-week draft from the next Monday), `06-adjust` (10% more on the first
   Wednesday, "Billing mailing"), `07-coverage` (makes it active, then Calendars, Coverage and the planner board),
   `08-sample` (runs the sample recipe on camera). Chapters 01, 02 and 09 are slides.

The Workforce menu items Forecasting, Intraday and Adherence open their pages from the menu only on a build that
includes the Workforce menu links fix (a missing feature requirement left their links empty); on an older build,
type the page's address for those clips.

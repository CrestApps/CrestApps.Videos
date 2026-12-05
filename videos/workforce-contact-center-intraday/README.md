# Contact Center Intraday and Capacity Plans

**Feature:** `CrestApps.OrchardCore.Workforce.Intraday`

Why a forecast needs watching on the day, where the intraday numbers come from, and how to read the intraday page of
a planning group (the cards and the 15-minute rows), reforecast the rest of the day, find the best time for a meeting
or training, offer extra hours or time off, take an offer as a worker under Offers in My Work, and close an offer.
The last chapter plans headcount for the months ahead with a capacity plan: work, agents, attrition and hiring
classes, and the plan's week-by-week table. The video shows the admin only: no code or configuration files. Planning
groups, forecasts and forecast events are in `workforce-contact-center-forecasting`.

## Recording it again

Fake data only (the company Contoso, made-up people, no provider contacted). The full shot list, with what the
seeding script inserts and why, is in the content package's `shots.md`.

1. **Site:** setup recipe Blank, site name Contoso, user `admin`. Enable **Workforce Intraday**
   (`CrestApps.OrchardCore.Workforce.Intraday`; it brings Workforce Forecasting, Workforce for Contact Center,
   Workforce Shift Planning and Contact Center Interval Statistics), **Workforce My Work Portal**
   (`CrestApps.OrchardCore.Workforce.Portal`) and **Background Tasks**. Keep Workforce Labor Rules off.
2. **Seed:**
   - Run the **Workforce for Contact Center sample** recipe, then delete the capacity plan Support voice 2027.
   - Staff in Customer Care with user accounts: Marcus Hill (manager), Jamie Chen, Priya Patel, Sofia Garcia,
     Daniel Kim; `jamie.chen` can use My Work.
   - Published shifts today: Sofia Garcia 08:00 to 16:00, Jamie Chen 09:00 to 17:00, Daniel Kim 10:00 to 18:00,
     Priya Patel 12:00 to 20:00.
   - Background task Contact Center Interval Statistics off; eight weeks of queue interval statistics for the Support
     queue; an active two-week forecast of Support voice from this week's Monday (Weighted history); today's actual
     intervals at about 20% over the forecast; today's agent intervals for the Available column.
3. **When:** between 11:00 and 14:00 in the team's time zone, or with the team's time zone moved so that it is.
4. **Clips, in order:** `03-day`, `04-reforecast`, `05-meeting`, `06-offer` (Extra hours 17:00 to 19:00, 2 people,
   "Busy afternoon"), `07-take` (as `jamie.chen`, then back as `admin` to close the offer), `08-capacity-edit` (adds
   Support voice 2027 with the sample recipe's values), `08-capacity-plan`. Chapters 01 and 02 are slides.

`07-take` signs in as the worker `jamie.chen`: run the recorder's `setup` once more with `VIDEO_USER_NAME=jamie.chen`
in another workspace folder (`VIDEO_ROOT`) and point `VIDEO_WORKER_STATE` at the `state.json` it writes. On a build
without the Workforce menu links fix, type the page's address for the Forecasting and Intraday clips.

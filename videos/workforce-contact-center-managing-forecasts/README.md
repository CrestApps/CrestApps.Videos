# Contact Center Forecasting: Managing Forecasts, Events and Plans

**Feature:** `CrestApps.OrchardCore.Workforce.Forecasting`

The upkeep of the four lists under Workforce, Forecasting. The Forecasts list with its Planning group filter and the
Draft, Active and Superseded badges; making a superseded forecast the team's coverage again; deleting a forecast.
The Planning Groups list with its badges and what deleting a group leaves in place. The Forecast Events list,
changing an event (with the kinds Outage and Other) and which forecasts follow the change. The Capacity Plans list,
the plan page's warnings, and a plan whose planning group was removed. The video shows the admin only: no code or
configuration files. Creating these records is in `workforce-contact-center-forecasting` and
`workforce-contact-center-intraday`.

## Recording it again

Fake data only (the company Contoso, no provider contacted). The full shot list and seed are in the content
package's `shots.md`.

1. **Site:** setup recipe Blank, site name Contoso, user `admin`: the site of `workforce-contact-center-forecasting`
   with its eight weeks of queue interval statistics. Enable **Workforce Forecasting**
   (`CrestApps.OrchardCore.Workforce.Forecasting`).
2. **Seed:** the sample recipe; planning groups Billing voice (no team) and Pilot chat beside Support voice; three
   forecasts of Support voice (a Draft, a Superseded and an Active one, two models); the event Office move (Closure,
   -100) beside the recipe's two; capacity plans Support voice 2027, Billing voice 2027 (no handle hours) and Pilot
   chat plan.
3. **Clips, in order:** `03-forecasts` (activates the superseded forecast, deletes the draft), `04-groups` (deletes
   Pilot chat), `05-events` (changes Office move to Outage, cancels a delete), `06-plans` (shows both warnings,
   deletes Pilot chat plan). Chapters 01 and 02 are slides.

## Notes from the take

- Site: `newsite` Blank, site name Contoso, time zone America/New_York, on CrestApps.OrchardCore `a7373af70` (origin/main of
  15 December 2026; the Workforce menu links work on it). Features **Workforce Forecasting**, **Recipes** and **Background
  Tasks**; the background task **Contact Center Interval Statistics** was switched off before seeding.
- Seed as it was done: the sample recipe was run on the Recipes page; eight weeks of queue interval statistics for the Support
  queue (12 October to 14 December 2026, the pattern of `shots.md`, the last two weeks 20% more and 20% less) were inserted
  into the stopped site's database; the rest (queue **Billing**, planning groups Billing voice and Pilot chat, the three
  forecasts of Support voice, the event Office move, the capacity plans) was made through the admin forms by a script.
  Billing voice has its own queue **Billing**, which has no history, so Billing voice 2027 shows the warning about no handled
  work. Support voice 2027 got 600 handle hours a week.
- On screen: the Delete questions are the admin's confirmation dialog with the buttons **Cancel** and **Ok** (the narration says
  "Confirm"); the group Billing voice shows "80% in 20 s" and "Answer in 30 s on average" together, because the form kept
  80% when the answer percent is left empty; the Kind list is shown open for a moment (the clip lists its five options, as
  the narration says); each message is a green notice at the top right.
- No narration was changed.
- Possible bugs, seen on screen: in Add Planning Group, leaving both **Answer %** and **within (seconds)** empty is refused with
  "The value '' is invalid."; with only **Answer %** empty the group is saved and shows "80% in 20 s", so a group can't be
  saved with only an average answer time (**Average answer (seconds)**) as its goal.

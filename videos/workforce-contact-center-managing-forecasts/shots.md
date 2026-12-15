# Shot list: workforce-contact-center-managing-forecasts

Written against CrestApps.OrchardCore `origin/main` at `de69f2ee7` (`C:\cavideo\r4\oc-main`). `WCC/` is
`src/Modules/CrestApps.OrchardCore.Workforce.ContactCenter`. Admin routes are under `/Admin/`.

The upkeep of the four lists under Workforce, Forecasting: their badges, filters and row buttons, activating a
superseded forecast again, changing an event, the warnings of a capacity plan, and each delete with its question.
Creating a planning group, an event, a forecast and a capacity plan is in `workforce-contact-center-forecasting` and
`workforce-contact-center-intraday`; this video names those forms in a clause.

## Site

- **Setup recipe:** `Blank`, site name **Contoso**, time zone America/New_York, user `admin`: the site of batch
  `1-07-wf-cc` after `workforce-contact-center-forecasting` is seeded (its `shots.md`, Seed data, steps 1 and 4: the
  sample recipe and eight weeks of queue interval statistics, with the background task **Contact Center Interval
  Statistics** off).
- **Features** (Tools, Features): `CrestApps.OrchardCore.Workforce.Forecasting` **Workforce Forecasting** (brings
  Workforce for Contact Center, Workforce Shift Planning and Contact Center Interval Statistics). Nothing else.
- No settings. No provider is contacted.

## Seed data

| Record | Values |
| --- | --- |
| Team, queue | **Customer Care** (America/New_York) and **Support**, from the recipe **Workforce for Contact Center sample** |
| Planning groups | **Support voice** (queue Support, Voice, team Customer Care, 80% within 20 seconds, 32% shrinkage; from the recipe); **Billing voice** (queue Support, Voice, **no team**, Average answer 30 seconds, 30% shrinkage), so one row shows **No team** and "Answer in 30 s on average"; **Pilot chat** (queue Support, Chat, team Customer Care), deleted on camera in `grp-2` |
| Forecasts of Support voice | Made in this order with Make a Forecast, 1 week each, model Weighted history unless said: (1) the week three weeks ahead, left a **Draft** (the row deleted in `del-1`); (2) next week, made the team's coverage; (3) next week again with model **Holt-Winters**, made the team's coverage, so (2) reads **Superseded** and (3) **Active**. The list then has Draft, Superseded and Active rows with both model badges |
| Forecast events | **New Year's Day** (Holiday, 2027-01-01, -70, Every year on the same dates) and **Spring promotion** (Promotion, 2027-03-15 to 2027-03-19, 25, Support voice only), from the recipe; **Office move** (Closure, a single day next month, -100), so one row reads **No work** |
| Capacity plans | **Support voice 2027** (from the recipe: First week 2027-01-04, 52 weeks, two hiring classes; set **Handle hours a week** 600); **Billing voice 2027** (planning group Billing voice, First week 2027-01-04, 26 weeks, Handle hours a week **empty**, no hiring classes): Billing voice shares the Support queue, so if its page shows numbers from the seeded history instead of the warning, give Billing voice a queue without history (add a queue **Billing** under the Contact Center's queues); **Pilot chat plan** (planning group Pilot chat, 12 weeks, Handle hours a week 100) |

`snap seeded` after seeding. Changed on camera: forecast (2) is made active again (`list-3`), forecast (1), the
group Pilot chat and nothing else are deleted; the event Office move is changed to Outage (`evt-2`).

## Clips

### 03-forecasts

Source: `WCC/Views/Forecasts/Index.cshtml`, `WCC/Views/ForecastsFilter.cshtml`,
`WCC/Views/Items/ForecastRow.*.SummaryAdmin.cshtml`, `WCC/Views/Forecasts/Details.cshtml`,
`WCC/Controllers/ForecastsController.cs` (`Activate`, `Delete`). Route `/Admin/workforce/forecasts`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `list-1` | Workforce, Forecasting, Forecasts (page **Forecasts**) | Three rows named Support voice with their dates. Highlight on one row the badges: status, **Weighted history** or **Holt-Winters**, and "N contacts". Open the **Planning group** list (Every planning group, Billing voice, Pilot chat, Support voice), choose Support voice, then back to Every planning group. | The list with the three rows. |
| `list-2` | Same | Highlight the badges **Draft**, **Active**, **Superseded** in turn. | The three statuses. |
| `list-3` | Click **Open** on the Superseded row (page **Forecast of Support voice**) | Highlight the status badge **Superseded** and the button **Make It the Team's Coverage**; click it. Message "The forecast is active. Its staffing is now the team's coverage, which the planner and the auto-scheduler use." The badge reads **Active**. | The forecast, Active. |
| `del-1` | Back to Workforce, Forecasting, Forecasts | The earlier Active row now reads Superseded. Click **Delete** on the **Draft** row. The question "Delete this forecast? If it is active, the team's coverage stays until another forecast is activated." Hold on it, confirm with **Delete**. Message "The forecast was deleted." | The list with two rows. |

### 04-groups

Source: `WCC/Views/PlanningGroups/Index.cshtml`, `WCC/Views/Items/PlanningGroup.*.SummaryAdmin.cshtml`,
`WCC/Controllers/PlanningGroupsController.cs`. Route `/Admin/workforce/forecasting/planning-groups`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `grp-1` | Workforce, Forecasting, Planning Groups | On Support voice highlight **1 queue**, **80% in 20 s**, **32% shrinkage**, **Customer Care**. On Billing voice highlight "Answer in 30 s on average" and **No team**. | The three rows. |
| `grp-2` | Same | Highlight the buttons **Forecast**, **Edit**, **Delete** of a row. Click **Delete** on **Pilot chat**: the question "Delete this planning group? Its forecasts stay, and its team's forecast coverage stays until you change it." Confirm with **Delete**. Message "The planning group was deleted." | The list with two rows. |

### 05-events

Source: `WCC/Views/ForecastEvents/Index.cshtml`, `WCC/Views/Items/ForecastEvent.*.SummaryAdmin.cshtml`,
`WCC/Views/ForecastEventDetails.Edit.cshtml`, `WCC/Views/ForecastEventPlanningGroups.Edit.cshtml`,
`WCC/Controllers/ForecastEventsController.cs`. Route `/Admin/workforce/forecasting/events`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `evt-1` | Workforce, Forecasting, Forecast Events | Highlight New Year's Day with **70% less work** and **Every year**; Spring promotion with its two dates and **25% more work**; Office move with **No work**. | The three rows. |
| `evt-2` | Click the name **Office move** (page **Edit Office move**) | Card **Details**: open **Kind** and let the list show Holiday, Closure, Promotion, Outage, Other; choose **Outage**. The card **Planning Groups** stays as it is. Click **Save**. Message "The event was saved. Forecasts made from now on use it." | The list after saving. |
| `evt-3` | Same list | Click **Delete** on Office move and hold on the question "Delete this event? Forecasts made before keep it."; **cancel** it. | The question, then the list unchanged. |

### 06-plans

Source: `WCC/Views/CapacityPlans/Index.cshtml`, `WCC/Views/Items/CapacityPlanRow.*.SummaryAdmin.cshtml`,
`WCC/Views/CapacityPlans/Details.cshtml`, `WCC/Controllers/CapacityPlansController.cs`. Route
`/Admin/workforce/capacity-plans`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `plan-1` | Workforce, Forecasting, Capacity Plans | On Support voice 2027 highlight **From** its date, **52 weeks**, **2 hiring classes**; highlight the buttons **View**, **Edit**, **Delete**. Click the name. | The plan page **Capacity Plan Support voice 2027**. |
| `plan-2` | The plan page | Highlight **Edit** and **All Plans**. Click All Plans, open **Billing voice 2027**: the warning "There's no handled work in the planning group's last four weeks. Edit the plan and enter the handle hours of a week." | The warning. |
| `plan-3` | All Plans | The row **Pilot chat plan** shows the badge **Planning group removed**; open it: "This plan's planning group was removed. Edit the plan and choose another." Back on the list click **Delete** on it: "Delete this capacity plan?"; confirm. Message "The capacity plan was deleted." | The list with two plans. |

## Verify on screen

- `list-1`: the order of the rows (newest first is expected) and that the filter submits when a group is chosen.
- `list-3`: the superseded forecast shows the button (the view hides it only on the active forecast). After the
  click the forecast that was active reads Superseded on the list.
- `del-1`, `grp-2`, `evt-3`, `plan-3`: the questions are shown in the admin's confirmation dialog; the confirm
  button's text is expected to be **Delete** (the row button's `data-ok-text` or the dialog default). The narration
  says "Confirm".
- `grp-1`: a planning group can be saved with no team (the controller stores an empty **Team that staffs it** as
  none) and then shows **No team**; making its forecast the team's coverage is refused with "Give the planning group
  the team that staffs it first."
- `evt-2`: the page title **Edit Office move**; the Kind list order Holiday, Closure, Promotion, Outage, Other.
- `plan-2`: that Billing voice 2027 shows the "no handled work" warning. It appears when the plan has no **Handle
  hours a week** and the group's queues have no handled work in the last four weeks; see the seed note about the
  shared queue.
- `plan-3`: the wording of the badge on the row and the alert on the plan page for a removed group.

## Docs fixes

- `user-manual/workforce/contact-center-forecasting.md`, "Use the forecast for scheduling": says a draft forecast is
  made the team's coverage; a **Superseded** forecast can be made active again the same way. The page does not
  describe the Forecasts list, its **Planning group** filter or the three statuses.
- Same page: nothing says what deleting leaves in place: a deleted forecast or planning group leaves the team's
  forecast coverage until another forecast is activated or the coverage is changed; forecasts made before an event
  was changed or deleted keep it; a capacity plan outlives its planning group and shows **Planning group removed**.
- Same page, "Plan for holidays and promotions": the kinds **Outage** and **Other** are not listed.
- Same page, "Plan headcount for the months ahead": the two warnings of the plan page (no handled work in the last
  four weeks; planning group removed) are not mentioned.

## Possible bugs

- Deleting the **active** forecast (or its planning group) leaves the team's coverage requirement "Forecast: <group>"
  in place with nothing on the Forecasts page pointing to it any more (`ForecastsController.Delete`, the question's
  own text). The only way to drop it is Calendars, Coverage. A planner can't tell from the Forecasts list that the
  team is still planned against a deleted forecast.
- `WCC/Views/Forecasts/Index.cshtml` writes its apostrophes as `\u0027` inside `T["..."]` ("planning group\u0027s"),
  unlike every other view; the localization key then differs from the text translators see elsewhere.
- Capacity plan row: a plan whose group was removed still offers **View**, which opens a page with only an alert;
  the list has no filter by planning group, unlike Forecasts.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/workforce/contact-center-forecasting.md`: chapter `forecasts` (03) on "Use
  the forecast for scheduling"; chapter `events` (05) on "Plan for holidays and promotions"; chapter `capacity-plans`
  (06) on "Plan headcount for the months ahead"; chapter `planning-groups` (04) on "Set up a planning group".

# Time Off: What Happens to a Request: shot list

Source paths are relative to `src/Modules/CrestApps.OrchardCore.Workforce/` of CrestApps.OrchardCore; `WC/` is
`src/Core/CrestApps.OrchardCore.Workforce.Core/`. Admin routes are relative to the site root.

## Site

- **Setup recipe:** `Blank` (`newsite wfshifts2 Blank`), site name **Contoso**, user `admin`, Blue admin scheme.
  The four videos `workforce-open-shift-rules-and-swaps`, `workforce-time-off-outcomes`, `workforce-scheduling-agent`
  and `workforce-requests-agent` share one site and one base seed, and are recorded in that order; each starts from
  the base snapshot (`snap base`, `restore base`) plus its own "For this video" records, so they can also be recorded
  alone.
- **Time zone:** Settings, General, the site's time zone is Pacific (`America/Los_Angeles`); record with the browser
  in that time zone.
- **Features** (Tools, Features; `enable` with the ids), turned on **before** any team is made:
  - **Workforce** `CrestApps.OrchardCore.Workforce` (turns on Calendars, Skills, Staff and Teams).
  - **Workforce Shift Planning** `CrestApps.OrchardCore.Workforce.ShiftPlanning`.
  - **Workforce Time Off** `CrestApps.OrchardCore.Workforce.TimeOff`.
  - Keep **off**: **Workforce Labor Rules**, **Workforce Time Clock**, **Workforce My Work Portal**, **OR-Tools Shift
    Scheduling**, Payroll, Time Tracker.
- **Sample recipe:** none (the Workforce sample seeds a clinic with other names and turns on other features).

## Seed data

### Base records (made once, then `snap base`)

"Next Monday" is the Monday after the recording day; "week 1" and "week 2" are the two weeks of the published
schedule, which starts next Monday.

Teams (Content, Teams, **Add Team**; card **General**), in this order: **Contoso** (Kind Organization, top level),
**West Region** (Region, part of Contoso, Time zone Pacific), **Seattle Depot** (Site, part of West Region),
**Service Desk** (Team, part of Seattle Depot). Leave every **Shift Planning** card on "As the parent team ...".

Staff members (Staff, All Staff, **Add Staff Member**; cards **Person**, **Employment**, **Teams**, **Workforce
Shifts**), all Status Active, Employment Full time, no user account:

| Name | Employee number | Job title | Hire date | Teams card (Team, Role) | Workforce Shifts card |
| --- | --- | --- | --- | --- | --- |
| Priya Patel | 1001 | Operations manager | 1 March, six years back | Seattle Depot, Manager | empty |
| Jamie Chen | 1002 | Service agent | 1 June, three years back | Service Desk, Member | Most hours a week `40` |
| Sofia Reyes | 1004 | Service agent | 1 September, two years back | Service Desk, Member | empty |
| Daniel Okafor | 1005 | Service agent | 1 February, five years back | Service Desk, Member | empty |

Shift templates (Calendars, Shift Templates): **Day**, Hours `09:00` to `17:00`, Breaks and activities
`13:00-13:30 Meal`, green; **Late**, Hours `12:00` to `20:00`, Breaks and activities `16:30-17:00 Meal`, blue.

Coverage requirement **Phones** (Calendars, Coverage, team Service Desk): Rows `Monday 09:00-17:00 1 2` and the same
line for Tuesday to Friday.

Schedule (Calendars, Shift Schedules, **Start a Schedule**): Team Service Desk, First day next Monday, Weeks `2`,
Name empty. Add these shifts with the board's **Add** link (Template, **Use Its Times**, **Save**), then **Publish**:

| Worker | Week 1 | Week 2 |
| --- | --- | --- |
| Jamie Chen | Day, Monday to Thursday | Day, Monday to Friday |
| Sofia Reyes | Day, Tuesday to Friday | Day, Monday to Friday |
| Daniel Okafor | Late, Monday to Friday | Late, Monday to Wednesday |

Time off (Workforce, Time Management): type **Vacation** (Counted in Hours, Hours in a day `8`, Paid, every Request
Rules box as proposed); type **Sick time** (the same, with **Needs a balance** and **Takes a place in allotments** unticked, so it needs no policy and waits for a manager); policy
**Vacation** (Time-off type Vacation, Workers earn "Nothing; balances change only by hand", Teams Seattle Depot). On
the Time Off page of Jamie Chen, Sofia Reyes and Daniel Okafor (Staff, All Staff, Actions, **Time Off**), **Change a
balance**: Policy Vacation, Kind **Opening balance**, Amount `40`, **Change the Balance**.

### For this video

- Allotment **Service Desk time off** (Workforce, Time Management, Time-Off Allotments, **Add Allotment**): Team
  Service Desk; Time-off types empty; People who may be off `1` for Mon to Fri and `0` for Sat and Sun; **Approve
  requests that fit with no manager** ticked; **When it's full**: Put the request on the waitlist.
- Blackout dates **Year-end rush** (Workforce, Time Management, Blackout Dates, **Add Blackout Dates**): Days a
  two-week range at least two months after the recording day (such as 18 to 31 December); Team Every team; Message
  `No time off during the year-end rush.`
- Two requests left **Pending** (Workforce, Time Management, Time-Off Requests, **Request Time Off**), both of the
  type **Sick time**, which takes no place in allotments and so waits for a manager: **Daniel Okafor**, the
  **Wednesday** of week 2, Reason `Dentist.`; **Sofia Reyes**, the **Thursday** of week 2, Reason `Clinic visit.`
- Service Desk's **Shift Planning** card: **Shifts under approved time off** on "As the parent team (flag them)".

Made on camera: three refused requests, Sofia Reyes's Monday approved at once, Jamie Chen's Monday waitlisted and
then approved, Sofia's Monday canceled, the team setting changed to Take them off the schedule, Sofia's Tuesday
approved and canceled, Daniel's Sick time declined and Sofia's withdrawn. All days are in week 2.

## 03-refused

Renders: `Views/TimeOff/Index.cshtml`, `Views/TimeOff/Create.cshtml` with the card **Request**
(`Views/TimeOffRequestDetails.Edit.cshtml`); the refusals are `WC/Services/DefaultTimeOffRequestService.cs`
(ValidateAsync, CheckBlackoutsAsync). Route `/Admin/workforce/time-off/new`.

- **ref-1** Click **Workforce**, **Time Management**, **Time-Off Requests** (page title "Time Off"; the two Sick time
  requests are listed). Click **Request Time Off**. **Worker** Jamie Chen; **Type** Vacation; **Days** two days
  inside Year-end rush. Click **Submit**. The form comes back with the message `No time off during the year-end
  rush.` Highlight it. End frame: the form with the message.
- **ref-2** Change **Days** to the Monday of the week after week 2 through the Friday of the week after that (ten
  working days, 80 hours). Click **Submit**: "Jamie Chen doesn't have the balance for this: 40 available, 80 asked
  for." Highlight it. End frame: the form with the message.
- **ref-3** Change **Worker** to Daniel Okafor and **Days** to the **Wednesday** of week 2 through the **Thursday**
  of week 2. Click **Submit**: "Daniel Okafor already has time off or a request from" the Wednesday "to" the
  Wednesday. Highlight it, then click **Cancel**. End frame: the list, with still two requests.

## 04-auto

Renders: `Views/TimeOffRequestPreview.Edit.cshtml` (card **What This Request Would Do**), `Views/TimeOff/Details.cshtml`,
`Views/Items/TimeOffRequest.Tags.SummaryAdmin.cshtml`.

- **auto-1** **Request Time Off**: **Worker** Sofia Reyes; **Type** Vacation; **Days** the **Monday** of week 2 to the
  same day. Click **Check First**. The card **What This Request Would Do** shows the green badge **Approved at once**
  with "It fits the allotment, which approves on its own.", the day and what it counts, and the balance before and
  after. End frame: that card.
- **auto-2** Click **Submit**: the request's page opens with "The time off is approved: it fits the allotment.", the
  status **Approved** and the badge **Approved by the allotment**. Click **Time Off** in the breadcrumb, set the
  status filter to **Approved**: Sofia's row has the badge **Within allotment**. End frame: the Approved list.

## 05-waitlist

Renders: the same views; the promotion is `WC/Services/DefaultTimeOffRequestService.cs` (CancelAsync, PromoteAsync).

- **wait-1** **Request Time Off**: **Worker** Jamie Chen; **Type** Vacation; **Days** the same **Monday** of week 2.
  Click **Check First**: the badge **Waitlisted** with "As many people as may be off already are on some of these
  days.", and **Full** beside the Monday. Click **Submit**: the request's page with the message that ends "so the
  request is on the waitlist." and the status **Waitlisted**. End frame: that page.
- **wait-2** Workforce, Time Management, Time-Off Requests, status filter **Approved**, **View** on Sofia Reyes's
  Monday. In the card **Plans changed?** type the note `Trip postponed.` and click **Cancel the Time Off**. The
  message "The time off has been canceled and the balance given back." shows, and the status reads **Canceled**. End
  frame: the canceled request.
- **wait-3** Back in the list, status filter **Approved**: Jamie Chen's Monday is there. Click **View**: the status
  reads **Approved**. End frame: Jamie's approved request.

## 06-removed

Renders: `Views/WorkforceTeamShifts.Edit.cshtml` (team card **Shift Planning**), `Views/TimeOff/Details.cshtml` (card
**Shifts on these days**), `Views/Schedules/Changes.cshtml`, `Views/Items/ScheduleChange.*.SummaryAdmin.cshtml`,
`Views/Schedules/Plan.cshtml`; the removal and the putting back are `WC/Services/TimeOffShiftRemover.cs`.

- **rem-1** Click **Content**, **Teams**, **Edit** on **Service Desk**, card **Shift Planning**. Open **Shifts under
  approved time off** ("As the parent team (flag them)", **Keep them, flagged for cover**, **Take them off the
  schedule**), choose **Take them off the schedule**, highlight the hint under it, and click **Save**. End frame: the
  Teams list with "The team has been saved."
- **rem-2** Workforce, Time Management, Time-Off Requests, **Request Time Off**: **Worker** Sofia Reyes, **Type**
  Vacation, **Days** the **Tuesday** of week 2; **Submit** (approved at once: Tuesday has a place). On the request's
  page scroll to the card **Shifts on these days**: "No published shifts." End frame: that card.
- **rem-3** Click **Calendars**, **Shift Schedules**, open the **Actions** menu of the published schedule and click
  **Change Log**. The newest row reads "**Removed** Sofia Reyes" with Tuesday 09:00–17:00 and the badges **Version
  1**, `admin`, the time, **Worker's request** and `Approved time off`. Then click the schedule's name in the
  breadcrumb, go to **Week 2 of 2**: Sofia's Tuesday cell is empty. End frame: week 2 of the board.
- **rem-4** Workforce, Time Management, Time-Off Requests, status **Approved**, **View** on Sofia's Tuesday, **Cancel
  the Time Off**. Then Calendars, Shift Schedules, Actions, **Change Log**: the newest row reads "**Added** Sofia
  Reyes" with Tuesday 09:00–17:00 and `Time off canceled`. End frame: the Change Log with both rows.

## 07-decide

Renders: `Views/TimeOff/Details.cshtml` (card **Decide**), `Views/Shared/_TimeOffStatus.cshtml`,
`Views/WorkforceTeamStatusFilter.cshtml`.

- **out-1** Workforce, Time Management, Time-Off Requests (status **Waiting**): Daniel Okafor's and Sofia Reyes's
  Sick time requests, both **Pending**. **View** on Daniel's. In the card **Decide** type `Please book this outside
  your shift.` and click **Decline**. The message "The request has been declined." shows, the status reads
  **Declined**, and the line under the bar ends "Note: Please book this outside your shift." End frame: the declined
  request.
- **out-2** Back in the list, **View** on Sofia Reyes's Sick time request and click **Withdraw**. The status reads
  **Withdrawn**. End frame: the withdrawn request.
- **out-3** Back in the list, open the status filter and choose **Declined** (Daniel's row), then **Canceled**
  (Sofia's Monday and Tuesday), then **Withdrawn** (Sofia's Sick time). On one row highlight the days, the hours it
  counted and the team. End frame: the list on Withdrawn.

## Verify on screen

- **ref-1 to ref-3**: where the refusal shows (the validation summary at the top of the form is expected) and its
  exact text. The blackout message is the dates' own **Message**; with no Message it reads "Time off can't be
  requested from ... to ... (Year-end rush)."
- **ref-2**: the two numbers (40 available, 80 asked for) depend on the days counting 8 hours each; the narration
  names no number.
- **auto-2**: the badges **Approved by the allotment** (request page) and **Within allotment** (list).
- **wait-3**: that Jamie Chen's request is **Approved** as soon as Sofia's is canceled (the promotion runs inside the
  cancel). If it still reads Waitlisted, reload the list once.
- **rem-2**: that an approval made by the allotment at Submit removes the shift the same way a manager's **Approve**
  does (`WC/Services/TimeOffApprovals.cs` calls the approval handlers on both paths). If the shift is still listed,
  approve a request by hand instead: make the request for a Sick time day over a shift and click **Approve**.
- **rem-3**, **rem-4**: the exact rows of the Change Log, and that Sofia's Tuesday shift is back on the board after
  the cancel.
- **out-2**: the message after **Withdraw** (see "Possible bugs").
- Jamie Chen's Monday shift of week 2 keeps a **Needs cover** flag from `05-waitlist` (the team still flagged shifts
  then); it is not shown.

## Docs fixes

- `user-manual/workforce/time-off.md`, "Requesting time off": the list of refusals does not say that a blackout
  refusal shows the blackout's own **Message** when it has one, and the generic sentence with the dates and the name
  otherwise.
- Same page, "Deciding on requests": the request page of time off approved by an allotment carries the badge
  **Approved by the allotment**, and its row the badge **Within allotment**; the page names neither.
- Same page, "Shifts under approved time off": the change log rows carry the reasons **Approved time off** and **Time
  off canceled** and the badge **Worker's request**; the page says only that the shifts show as Removed and Added.

## Possible bugs

- **Withdraw** on a pending request posts to the same action as **Cancel the Time Off**
  (`Controllers/TimeOffController.cs`, Cancel), so the message after withdrawing reads "The time off has been
  canceled and the balance given back." although nothing was approved and no balance was taken.
- The hint under **Cancel the Time Off** says "Shifts already taken off the schedule are not put back", while
  `WC/Services/TimeOffShiftRemover.cs` (CanceledAsync) puts back the removed shifts that are still to come, and the
  user manual says so.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/workforce/time-off.md`: `workforce-time-off-outcomes-refused` on "Requesting
  time off" under the list of refusals; `-approved-at-once` and `-waitlist` on "Allotments"; `-shifts` on "Shifts
  under approved time off"; `-decline` on "Deciding on requests". The whole video is linked from the introduction,
  after `workforce-time-off-requests`.

# Open Shift Rules and Shift Swaps: shot list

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

- Staff member **Elena Rossi**: Employee number `1006`, Job title Service agent, Hire date 1 April four years back,
  Teams card Service Desk, Member (From and Until empty for the moment).
- A draft schedule (Calendars, Shift Schedules, **Start a Schedule**): Team Service Desk, First day the Monday **five
  weeks after next Monday**, Weeks `1`, Name `Later draft`. With **Add**, give **Elena Rossi** and **Jamie Chen** a
  Day shift on its Monday. Do not publish.
- Then edit Elena Rossi (Staff, All Staff, **Edit**), card **Teams**, the Service Desk row: **Until** = the recording
  day. She is then off the team in the week of Later draft, and her draft shift remains.
- Service Desk's **Shift Planning** card stays on "As the parent team (a manager approves)" for both settings.
- No open shift and no trade exists.

Made on camera: three saves of the team's Shift Planning card, a Saturday open shift filled by Daniel Okafor's claim,
a Sunday open shift with two waiting claims, the swap of Jamie Chen's Monday for Sofia Reyes's Friday (week 1), and
two give-away trades of Daniel's Saturday shift, one turned down and one taken back.

## 03-first

Renders: `Views/WorkforceTeamShifts.Edit.cshtml` (card **Shift Planning**, `Drivers/WorkforceTeamDisplayDriver.cs`),
`Views/OpenShifts/Index.cshtml`, `Views/OpenShifts/Create.cshtml` (cards **Where And When** and **Shift**),
`Views/Items/OpenShift.Tags.SummaryAdmin.cshtml`, `Views/OpenShifts/Details.cshtml`; the claim is
`Controllers/OpenShiftsController.cs` (Claim) and `WC/Services/DefaultOpenShiftService.cs`.

- **first-1** Click **Content**, **Teams** (`/Admin/teams`), **Edit** on **Service Desk**. Scroll to the card **Shift
  Planning**, open **Open shifts go to** and choose **The first eligible worker to claim**. Click **Save** ("The team
  has been saved."). End frame: the Teams list with the message.
- **first-2** Click **Calendars**, **Open Shifts** (`/Admin/workforce/open-shifts`; empty), then **Post an Open
  Shift** (`/Admin/workforce/open-shifts/create`). **Team** Service Desk; **Day** the **Saturday** of week 1;
  **Hours** `10:00` to `14:00`; **Notes** `Saturday phone line.` Click **Post** ("The open shift has been posted.";
  the shift's page opens). Click **Open Shifts** in the breadcrumb: the row shows the badges **Service Desk**,
  **Open**, **First to claim** and **Posted on its own**. End frame: the list with the row.
- **first-3** Click **View**. In the card **Give it to someone** choose **Daniel Okafor** and click **Record a
  Claim** (beside Give the Shift). The message "The claim filled the shift." shows; the bar reads **Filled** and
  "Given to Daniel Okafor"; under **Claims**, Daniel Okafor reads **Got the shift**. End frame: the filled shift.

## 04-seniority

Renders: the same views; the Awarded badge and the Seniority date are in `Views/OpenShifts/Details.cshtml`; the
deadline is `WC/Services/OpenShiftPosting.cs` (Deadline, 24 hours); the award is
`BackgroundTasks/OpenShiftAwardBackgroundTask.cs`.

- **sen-1** Content, Teams, **Edit** on Service Desk, card Shift Planning: **Open shifts go to** = **The most senior
  claimant, after a day**; **Save**. Calendars, Open Shifts, **Post an Open Shift**: Team Service Desk, Day the
  **Sunday** of week 1, Hours `10:00` to `14:00`; **Post**. On the shift's page highlight the badge "Awarded" with
  its date and time (tooltip "The most senior eligible claimant gets it then"). End frame: the page with the badge.
- **sen-2** In **Give it to someone** choose **Sofia Reyes** and click **Record a Claim** ("The claim has been
  recorded."); then choose **Jamie Chen** and click **Record a Claim** again. The bar reads **Claimed**. Under
  **Claims** highlight, on each row, **Waiting**, "Claimed" with the time, and "Seniority" with the date (Sofia's is
  two years back, Jamie's three). End frame: the Claims card with both rows.
- **sen-3** Point at **Approve** and at **Decline** with its box "Why (optional)" on one claim; do not click. Hold on
  the Awarded badge while the narration says what happens then. End frame: the Claims card.

## 05-swap

Renders: `Views/ShiftTrades/Index.cshtml`, `Views/ShiftTrades/Create.cshtml` with the card **Trade**
(`Views/ShiftTradeDetails.Edit.cshtml`), `Views/ShiftTrades/Details.cshtml`, `Views/Shared/_ShiftTradeSummary.cshtml`,
`Views/Shared/_ShiftTradeStatus.cshtml`; `WC/Services/DefaultShiftTradeService.cs`.

- **swap-1** Content, Teams, **Edit** on Service Desk, card Shift Planning: open **Shift trades** and choose **They
  apply when the colleague accepts**; **Save**. End frame: the Teams list with the message.
- **swap-2** Click **Calendars**, **Shift Trades** (`/Admin/workforce/shift-trades`; empty), then **Offer a Trade**
  (`/Admin/workforce/shift-trades/create`). **Worker** Jamie Chen (the page refreshes). **Trade**: **Swap it for a
  colleague's shift** (refresh). **Shift**: Jamie's **Monday** of week 1, 09:00-17:00. **Colleague**: Sofia Reyes
  (refresh). **Their shift**: Sofia's **Friday** of week 1, 09:00-17:00. If a refresh cleared Shift, choose it
  again. **Note**: `Jamie has an appointment on Monday.` Click **Offer** ("The trade has been offered."). End frame:
  the trade's page.
- **swap-3** Highlight the summary ("Jamie Chen swaps Mon ... for Sofia Reyes's Fri ..."), the badges **Service
  Desk** and **Offered** (there is no "A manager approves it" badge), and the card **Accept for the colleague** with
  **Sofia Reyes**, **Can take it**. Click **Accept for Sofia Reyes**. The message "The trade was accepted and the
  shifts changed hands." shows, and the status reads **Approved**. End frame: the approved trade.

## 06-back

Renders: `Views/ShiftTrades/Details.cshtml` (the bar's buttons), `Views/ShiftTrades/Index.cshtml`,
`Views/WorkforceTeamStatusFilter.cshtml`, `Views/Items/ShiftTrade.Tags.SummaryAdmin.cshtml`.

- **back-1** Calendars, Shift Trades, **Offer a Trade**: **Worker** Daniel Okafor; **Trade** Give the shift away;
  **Shift** his **Saturday** 10:00-14:00 (the open shift he got in `03-first`); **Colleague** Jamie Chen; **Offer**.
  On the trade's page highlight the summary ("Daniel Okafor gives Sat ... to Jamie Chen") and the buttons in the bar:
  **Turn Down for Jamie Chen**, **Take Back for Daniel Okafor**, **Decline**. Click **Turn Down for Jamie Chen**:
  "The trade has been turned down." and the status **Turned down**. End frame: the turned-down trade.
- **back-2** Offer the same shift again (Worker Daniel Okafor, Give the shift away, the Saturday shift, Colleague
  **Sofia Reyes**, **Offer**), and on its page click **Take Back for Daniel Okafor**: "The trade has been canceled."
  and the status **Canceled**. Click **Shift Trades** in the breadcrumb: three rows (**Approved**, **Turned down**,
  **Canceled**). Open the status filter (**Any status**, Offered, Waiting for approval, Approved, Declined, Turned
  down, Canceled), choose **Canceled** to show one row, then go back to **Any status**. End frame: the list.

## 07-log

Renders: `Views/Items/SchedulePeriod.ActionsMenu.SummaryAdmin.cshtml`, `Views/Schedules/Changes.cshtml`,
`Views/Items/ScheduleChange.Fields.SummaryAdmin.cshtml`, `Views/Items/ScheduleChange.Tags.SummaryAdmin.cshtml`,
`Views/Schedules/Plan.cshtml` (the **Off team** badge).

- **log-1** Click **Calendars**, **Shift Schedules** (`/Admin/workforce/schedules`). Open the **Actions** menu of the
  published schedule ("Service Desk, week of ...") and click **Change Log**. Two rows of the swap: "**Swapped** Jamie
  Chen (was Sofia Reyes)" with the Friday time and "**Swapped** Sofia Reyes (was Jamie Chen)" with the Monday time,
  each with **Version 1**, `admin`, the time, **Worker's request** and the reason `Shift swap`. End frame: the Change
  Log.
- **off-1** Calendars, Shift Schedules, **Plan** on **Later draft**. The rows read Daniel Okafor, Jamie Chen, Sofia
  Reyes, then **Elena Rossi** with the yellow badge **Off team** (tooltip "Not on the team this week"), then the
  italic **Open shifts** row. Hover the badge, then click Elena's Monday shift to show the editor (**Worker**, and
  **Delete** at the bottom); click **Cancel**. End frame: the board with the Off team row.

## Verify on screen

- **first-2**: that the list shows the badge **First to claim** (the rule is copied to the shift when it is posted,
  `WC/Services/DefaultOpenShiftService.cs`, PostAsync) and **Posted on its own**.
- **first-3**: that **Record a Claim** under First to claim fills the shift and shows "The claim filled the shift."
- **sen-1**: the Awarded time (24 hours after posting, in the team's time zone). **sen-2**: the Seniority dates are
  the staff members' hire dates here (no Seniority date was entered); the narration names both sources.
- **swap-2**: the order in which the selects refresh the page, and the text of each shift option ("Mon d MMM
  09:00-17:00").
- **swap-3**: that Sofia Reyes reads **Can take it**. Jamie Chen has Most hours a week 40 and 30 paid hours in week
  1; a swap of equal shifts keeps that.
- **back-1**: that Daniel's Saturday shift, which came from an open shift, is offered under **Shift** ("Their
  published shifts in the next 60 days."). If it is not, use his **Friday** Late shift of week 1 instead; the card
  **Accept for the colleague** then shows why Jamie Chen cannot take it, which does not change the narration.
- **log-1**: the exact rows. If the list also has a row "**Open shift filled**", leave it; the narration names the
  swap only. Shifts posted on their own belong to no schedule, so their claims are not expected in this log.
- **off-1**: that Elena Rossi's row shows **Off team**. If she is still listed as a member, her **Until** date on
  the Teams card is not before the Monday of Later draft.

## Docs fixes

- `user-manual/workforce/shift-planning.md`, "Open shifts": it does not say that an open shift keeps the rule its
  team had when the shift was posted, so changing **Open shifts go to** does not change shifts already offered; the
  same holds for a trade and **Shift trades** (`WC/Services/DefaultOpenShiftService.cs`,
  `WC/Services/DefaultShiftTradeService.cs`, RequiresApproval).
- Same section: the shift page shows the award time as a badge, **Awarded** with the date and time, and each claim's
  **Seniority** date; the page names neither.
- Same page, "Shift trades": the buttons are written **Turn down** and **Take back**; the screen reads "Turn Down for
  {name}" and "Take Back for {name}", and the card over the candidates is headed **Accept for the colleague** when
  the trade names a colleague, **Who can pick it up** otherwise.

## Possible bugs

- A trade page keeps **Decline** (the manager's refusal, with a reason) beside **Turn Down for** and **Take Back
  for** while a trade is only offered; three buttons end the trade with three different statuses (Declined, Turned
  down, Canceled), and only Decline takes a reason (`Views/ShiftTrades/Details.cshtml`).
- The team editor has no hint under **Shift trades**, while the two selects beside it have one
  (`Views/WorkforceTeamShifts.Edit.cshtml`).

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/workforce/shift-planning.md`: `workforce-open-shift-rules-and-swaps-first-claim`
  and `-seniority` on "Open shifts", under the table of the three rules; `-swap` and `-turn-down` on "Shift trades";
  `-change-log` on "Publish" beside the change log paragraph. The whole video is linked from "Team settings".

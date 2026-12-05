# Shot list: Workforce Roles and Permissions

Paths are relative to the CrestApps.OrchardCore repository root. Permissions are defined in
`src/Abstractions/CrestApps.OrchardCore.Workforce.Abstractions/WorkforcePermissions.cs` and
`src/Abstractions/CrestApps.OrchardCore.TimeTracker.Abstractions/TimeTrackerPermissions.cs`, and given to roles by the
`*PermissionsProvider.cs` files of `src/Modules/CrestApps.OrchardCore.Workforce`,
`src/Modules/CrestApps.OrchardCore.Workforce.ContactCenter` and `src/Modules/CrestApps.OrchardCore.TimeTracker`. The
role and user editors are OrchardCore's (no view in this repository).

## Site

- Setup recipe **Blank**, site name **Contoso**, user `admin`.
- Features (Tools, Features), so that every permission is listed: **Workforce** `CrestApps.OrchardCore.Workforce`,
  **Workforce Shift Planning** `.Workforce.ShiftPlanning`, **Workforce Time Off** `.Workforce.TimeOff`, **Workforce
  Labor Rules** `.Workforce.LaborRules`, **Workforce Time Clock** `.Workforce.TimeClock`, **Workforce My Work Portal**
  `.Workforce.Portal`, **Time Tracker** `CrestApps.OrchardCore.TimeTracker`, **Workforce Adherence**
  `CrestApps.OrchardCore.Workforce.Adherence`, **Workforce Forecasting** `CrestApps.OrchardCore.Workforce.Forecasting`
  (the last two need the Contact Center features).

## Seed data

| What | Values |
| --- | --- |
| Roles | Only OrchardCore's own (Administrator, Authenticated, Anonymous, ...): **no** Team Manager, Payroll or Workforce Planner |
| User | `marcus.hill` (marcus.hill@example.com), no role |
| Team and staff | **Customer Support**; staff member **Marcus Hill** linked to the user and set as the team's **manager** (off camera; the Teams video teaches it) |

Permissions and what the code gives by default:

| Permission (as listed) | Default roles | Includes / included by |
| --- | --- | --- |
| Use the My Work portal | Administrator, Authenticated | |
| Request time off | Administrator, Authenticated | |
| Clock in and out | Administrator, Authenticated | |
| Manage time clock policies, Approve timesheets, Edit punches, Lock timesheets for payroll | Administrator | each included by Manage the whole workforce |
| Manage pay setup, Export payroll data (feature **Pay Setup** `CrestApps.OrchardCore.Payroll.PaySetup`, which Workforce Time Clock turns on; `src/Modules/CrestApps.OrchardCore.Payroll/PayrollPermissionProvider.cs`) | Administrator | not included by Manage the whole workforce |
| Manage staff pay rates (Staff; `src/Modules/CrestApps.OrchardCore.Staff/StaffPermissionsProvider.cs`) | Administrator | not ticked in this video |
| Manage labor rules, Override labor rules, Approve predictability pay | Administrator | each included by Manage the whole workforce |
| Plan team schedules | Administrator | included by Publish team schedules |
| Publish team schedules, Manage open shifts, Approve shift trades, Approve time off | Administrator | each included by Manage the whole workforce |
| Manage forecasts | Administrator | included by Manage the whole workforce |
| View adherence | Administrator | included by Manage adherence rules and exceptions |
| Manage adherence rules and exceptions | Administrator | included by Manage the whole workforce |
| Track one's own time < View anyone's time and the time report < Edit anyone's time < Manage time stages and categories | Administrator | each includes the ones before it |
| Manage the whole workforce | Administrator | includes every managing permission above (not the three worker ones, nor Time Tracker's) |

## Clips

### 03-workers: What every worker has

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `wkr-1` | Access Control, Roles; **Edit** on Authenticated | Type `my work` in **Search permissions**: **Use the My Work portal** is ticked. | The filtered list. |
| `wkr-2` | Same | Search `time off`: **Request time off** ticked. Search `clock`: **Clock in and out** ticked. | The filtered list. |
| `wkr-3` | Same | Point at one of the ticked boxes without changing it; leave without saving. | The role unchanged. |

### 04-managers: A role for team managers

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `mgr-1` | Access Control, Roles; **Add Role**, name `Team Manager`, **Create**; edit it | Search `timesheets`: tick **Approve timesheets**. Search `punches`: tick **Edit punches**. | Both ticked. |
| `mgr-2` | Same | Search `time off`: tick **Approve time off**. Search `shift`: tick **Approve shift trades** and **Manage open shifts**. Search `schedules`: tick **Publish team schedules** (highlight **Plan team schedules** next to it). | The schedule permissions. |
| `mgr-3` | Same | Search `labor`: tick **Override labor rules**. Search `predictability`: tick **Approve predictability pay**. Search `adherence`: tick **View adherence**. Click **Save**. | The saved role. |
| `mgr-4` | Content, Teams; edit Customer Support | Show Marcus Hill as the team's manager in the members card (do not change it). | The team's manager. |

### 05-payroll: Payroll and planners

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `pay-1` | Access Control, Roles; **Add Role** `Payroll`, **Create**; edit it | Search `payroll`: tick **Lock timesheets for payroll** and **Export payroll data**. | Both ticked. |
| `pay-1b` | Same | Search `pay setup`: tick **Manage pay setup**. Search `time clock`: tick **Manage time clock policies**. **Save**. | The saved role. |
| `pay-2` | **Add Role** `Workforce Planner`, **Create**; edit it | Search `labor`: tick **Manage labor rules**. Search `forecasts`: tick **Manage forecasts**. | Both ticked. |
| `pay-3` | Same | Search `adherence`: tick **Manage adherence rules and exceptions**; highlight **View adherence** under it. **Save**. | The saved role. |

### 06-tracker: Time Tracker

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `tt-1` | Edit the role Team Manager | Search `time`: among the results highlight **Track one's own time** and **View anyone's time and the time report**; tick the second. | The Time Tracker permissions. |
| `tt-2` | Same | Highlight **Edit anyone's time** and **Manage time stages and categories**. **Save**. | The saved role. |

### 07-users: Give people their roles

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `usr-1` | Access Control, Users; edit `marcus.hill` | In **Roles**, tick **Team Manager**; **Save**. | The saved user. |
| `usr-2` | Access Control, Roles; edit Workforce Planner | Search `whole`: highlight **Manage the whole workforce** (do not tick). | The permission. |

## Verify on screen

- A person's **Time clock** page (kiosk PIN, attendance points) needs **Manage workers**, a permission of the base Workforce feature that this video does not tick: add it to Team Manager in `mgr-1` if managers set PINs.
- Every label of the role and user editors (**Access Control, Roles**, **Add Role**, **Create**, **Search
  permissions**, **Save**, **Access Control, Users**, **Roles**) is OrchardCore's and was taken from the published
  `contact-center-roles-and-permissions` video, not from this repository.
- `how-2` (slide): how the role editor groups permissions (by feature name or by module) and under which headings
  the Workforce ones appear.
- `wkr-1`/`wkr-2`: the three permissions are ticked on Authenticated on a fresh site (default stereotypes of
  `PortalPermissionsProvider`, `TimeOffPermissionsProvider`, `TimeClockPermissionsProvider`).
- `mgr-2`: an included permission (Plan team schedules) may show as ticked and greyed once Publish team schedules is
  ticked; say what the screen shows.
- `mgr-4`: "these permissions cover that team and the teams under it": the lists of Timesheets, Attendance, Time-Off
  Requests and Predictability Pay say "the teams you manage"; confirm by signing in as `marcus.hill` after
  `usr-1` and opening Workforce, Time Management, Timesheets.
- `pay-1`: **Lock timesheets for payroll** guards the **Lock** button of Workforce, Time Management, Timesheets (`TimesheetsController`); **Export payroll data** guards Workforce, Time Management, Past Payroll Exports (`PayrollExportController`) and, like Staff's **Manage staff pay rates**, shows the pay rates on a person's Time clock page (`WorkerTimeClockController`: `CanViewRates`). Check that both are listed with only Pay Setup on (the full Payroll feature is not needed), and under which heading.
- `pay-1b`: **Manage pay setup** opens Payroll, Management, Pay Schedules and Pay Codes (`Payroll/Navigation/PayrollAdminMenu.cs`); time clock policies and kiosks stay under Workforce, Time Management with **Manage time clock policies**.
- `tt-2`: "no role but Administrator has them from the start" (`TimeTrackerPermissionsProvider`): Track one's own
  time is **not** given to Authenticated, so nobody but administrators sees My Time until a role has it.

## Docs fixes

- `user-manual/workforce/time-tracker.md`: say that **Track one's own time** is not given to any role by default
  (only Administrator has it), unlike **Use the My Work portal**, **Request time off** and **Clock in and out**,
  which every signed-in user has.
- `user-manual/workforce/my-work-portal.md`: add that the three worker permissions come with the Authenticated role.
- `user-manual/workforce/time-clock.md` and `labor-rules.md` list their permissions but not which ones a team manager
  needs together; a short "roles" table per page (manager, payroll, planner) would save a reader this video.

## Possible bugs

- None found. Note for product: with **Clock in and out** on Authenticated, every signed-in user linked to a staff
  member on a team with a policy can punch; a site that wants only some people to clock must untick it there.

## Docs embeds

- `src/CrestApps.Docs/docs/modules/workforce.md`: the whole video on the section that lists the permissions.
- `src/CrestApps.Docs/docs/user-manual/workforce/time-clock.md`: chapter `payroll` (05) near the header table's
  Permission row; `src/CrestApps.Docs/docs/user-manual/workforce/labor-rules.md`: chapter `managers` (04) on
  "Permissions".

# Workforce: Workers and Teams

**Feature:** `CrestApps.OrchardCore.Workforce`

Why scheduling has to start from the staff directory and the team tree, how staff, teams, activity codes and
Workforce calendars fit together, and what the Workforce feature adds: the Workforce card and the Members card of a
team, the Workforce shifts card of a staff member (hours and availability), activity codes, the Workforce calendar of
a team and who can read or change it, and the Workforce permissions. The video shows the admin only: no code or
configuration files. The title, description and tags YouTube shows are in `video.json`; the shot list is in
`shots.md`.

## Recording it again

The video is recorded on the site the Staff, Teams, Skills and Workforce videos share, with fake data only (the
company Contoso and made-up people), so it needs no mask script.

1. Start a fresh site that reaches no outside provider (in the December 2026 round: `newsite staff Blank`).
2. The site is set up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`, Blue admin scheme.
3. Enable the features **Workforce**, **Workforce Shift Planning** and **Workforce Time Off**
   (`CrestApps.OrchardCore.Workforce`, `CrestApps.OrchardCore.Workforce.ShiftPlanning`,
   `CrestApps.OrchardCore.Workforce.TimeOff`). Workforce turns on Staff, Teams, Skills and Calendars. Shift Planning
   and Time Off are on so that the team calendar of `06-calendar` has shifts and time off on it.
4. Seed the data of `shots.md`, "Seed data": the team tree, the six staff members, a published schedule for Service
   Desk over the recording week, and Daniel Okafor's approved vacation day. The activity code **Toolbox talk** and
   Jamie Chen's hours and availability are entered on camera.
5. Copy the site's `App_Data` aside, narrate, and record the clips in order: `03-team`, `04-person`, `05-codes`,
   `06-calendar`, `07-permissions`. Record `06-calendar` in the week the seeded schedule covers.

### What the December 2026 recording did

- The site is the one shared by the Staff group (`newsite staff Blank`) with Workforce, Addresses, Workforce Shift
  Planning, Workforce Time Off and Workforce Time Clock on, all switched on before the teams were made. Teams and staff
  are seeded by recipe; Seattle Depot's address, the shift template **Day**, and the time-off type **Vacation** (needs
  no balance) come from a second recipe (`Teams`, `WorkforceShiftPlanning` and `WorkforceTimeOff` steps).
- The schedule of Service Desk (Monday 30 November to Sunday 6 December 2026, one week) is planned from the Day
  template for Jamie, Sofia and Daniel (Daniel Monday to Wednesday), published, and Daniel's one-day Vacation on Friday
  4 December is requested and approved, all off camera with the admin pages' own forms. Record `06-calendar` in that
  week, or shift the dates of the seed to the week of the recording day.
- Jamie is linked to the user `jamie`, so the staff list, the profile and the calendar show `jamie`, not "Jamie Chen".
- The calendar's week view shows the 09:00 to 17:00 shifts as narrow columns under 'Daniel', 'jamie' and 'Sofia R.'
  and "Daniel Okafor: Vacation" in the all-day row; the page is scrolled between the two. **New Event** lists the types
  of each calendar: Service Desk offers Shift, Time off, Training, Meeting and On call.
- The team editor's selects are plain selects (they cannot be opened on camera), so the Shift Planning card is shown
  and **Open shifts go to** is highlighted instead of opened. The Time Clock card only offers **As the parent team**.
- Get Started With Workforce reads Done for the team tree, Add workers (Workers: 6 · Linked to a user: 3) and Plan
  shifts (Shift templates: 1 · Schedules: 1); Labor rules and My Work read **Feature off**.
- Possible bugs left as they are (see `shots.md`): the permissions **View sensitive worker details** and **View
  workers** are listed but barely used; the Members card hint says "from their worker pages" and that sub-teams count,
  but the list shows only the team's own members.


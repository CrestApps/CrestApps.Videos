# Learning Classes: Sessions Learners Attend: shot list

Source paths are relative to `src/Modules/CrestApps.OrchardCore.Learning.Classes/` of CrestApps.OrchardCore. Admin
routes are relative to the site root.

## Site

- **Setup recipe:** Blank, site name **Contoso**, SQLite, user `admin`, time zone Pacific (`America/Los_Angeles`):
  the Learning site of batch `2-13` (`_coverage/W8-seed.md`). Run the recipe **Learning setup** (Tools, Recipes).
- **Features for this video** (Tools, Features):
  - **Learning Classes** (`CrestApps.OrchardCore.Learning.Classes`): the Class content type and the Sessions pages.
    It turns on **Scheduling** (`CrestApps.OrchardCore.Scheduling`): Calendars, Appointment Types and Calendars,
    Scheduling Resources.
  - Notifications is on from **Learning setup** (the "session moved" and "session cancelled" notifications).
  - Workforce off (the Training segment on shifts is not shown here).
- No sample recipe seeds classes.

## Seed data

- **People** (Security, Users; password `Password1!`, email `<user name>@example.com`): Priya Patel `priya.patel`
  (Instructor), Elena Novak `elena.novak` (Training Manager), Jamie Chen `jamie.chen`, Marcus Hill `marcus.hill`,
  Sofia Reyes `sofia.reyes`, Daniel Okafor `daniel.okafor` (Learner).
- **Course** (Learning, Courses) **Workplace Safety Basics**: Course code `SAFE-101`, enrollment Open, published;
  sections **Getting Started** and **On the Floor**; lessons page **Welcome to the Course**, video **Lifting
  Safely**, file **Safety Handbook**, link **Report a Hazard**, acknowledgement **Safety Policy**, all published.
  Course staff: Priya Patel under **Instructors**.
- **Enrollments** (Learning, Enrollments): Jamie Chen, Marcus Hill, Sofia Reyes and Daniel Okafor, each active in
  Workplace Safety Basics.
- **Appointment type** (Calendars, Appointment Types) **Classroom Training**: no confirmation needed, every other
  option as the form proposes it.
- **Scheduling resources** (Calendars, Scheduling Resources): **Priya Patel** (a person, linked to the user
  `priya.patel` if the form asks) and **Training Room A** (kind Room; the class editor lists it as "Training Room A
  (room)").

Made on camera: the class **Hands-On Fire Drill**, the session **Fire Drill, Morning Group**, and a second session
**Fire Drill, Afternoon Group** that is cancelled.

Dates: use real dates in the week after the recording day (below "next Tuesday" and "next Thursday").

## 03-class

Renders: `Views/ClassPart.Edit.cshtml` (`Drivers/ClassPartDisplayDriver.cs`); the Course item card is
`../CrestApps.OrchardCore.Learning/Views/CourseItemPart.Edit.cshtml`.

- **class-1** Click **Learning**, **Courses**, open **Workplace Safety Basics**; in the course's list of items use
  its create button and choose **Class** (content type `Class`). **Title**: `Hands-On Fire Drill`. The Class card
  shows the hint "Save the class first, then add its dated sessions." End frame: the title typed, the Class card in
  view.
- **class-2** On the **Class** card open **Appointment type** (placeholder "Choose an appointment type") and choose
  **Classroom Training**. Highlight the hint "The Scheduling appointment type whose rules (confirmation, cancel
  notice) the registrations follow. Sessions need one." End frame: the select on Classroom Training.
- **class-3** Open **Instructors and rooms** ("Choose instructors and rooms") and tick **Priya Patel**, then
  **Training Room A (room)**. Highlight the hint "Scheduling resources new sessions use. The first one's calendar
  holds the session." End frame: both chosen.
- **class-4** In the card **Defaults of new sessions**: **Capacity** `2`; **Location** `Training Room A, Building
  2`; **Meeting link** `https://meet.example.com/fire-drill` (hint "An online meeting link to paste. Only learners
  with a place see it."). End frame: the three fields filled.
- **class-5** Open **When a session is full** and point at its three options: "Offer the place to the next person,
  held for a while", "Tell the next person, who registers themselves", "No waitlist: a full session refuses". Leave
  the first. End frame: the open select.
- **class-6** In the card **Attendance**: **Minimum minutes** `60`; highlight the hint "A partial attendance of at
  least these minutes completes the class. Leave it empty so only full attendance completes it." End frame: the
  Attendance card.
- **class-7** Scroll to the card **Course item: Class**: **Completed** reads **When the learner attends**. Click
  **Publish**. End frame: the saved class (or the course's list of items with Hands-On Fire Drill).

## 04-session

Renders: `Views/ClassSessions/Index.cshtml`, `Views/ClassSessions/Edit.cshtml`, `Views/ClassSessionGeneral.Edit.cshtml`,
`Views/ClassSessionWhere.Edit.cshtml`, `Views/ClassSessionRegistration.Edit.cshtml`
(`Drivers/ClassSessionEditDisplayDriver.cs`: cards **Session**, **Where**, **Registration**).

- **sess-1** Open **Hands-On Fire Drill** for editing: the Class card has the button **Sessions** ("The dated
  sessions learners register for, their rosters and attendance."). Click it
  (`/Admin/learning/classes/{classItemId}/sessions`, title "Sessions", breadcrumb Hands-On Fire Drill): the bar reads
  "The dated sessions learners of the course register for. Places, the waitlist and offers are kept by Scheduling."
  and the list "Nothing here! The class has no sessions yet." Click **Add Session** (title "New Session"). End frame:
  the empty session editor with its three cards.
- **sess-2** Card **Session**, **Name**: `Fire Drill, Morning Group`. Highlight the hint "The name learners see,
  such as the class name with its month. Empty uses the class name." End frame: the name typed.
- **sess-3** Under **Meetings** (columns **Date**, **Starts**, **Ends**, **Ends on**): next Tuesday, `09:00`,
  `11:00`, Ends on empty. Click **Add a Meeting** to show a second row; fill it with next Wednesday `09:00` to
  `10:00`, then clear its date again so the session keeps one meeting (the hint: "One registration covers every
  meeting. Times are in your time zone. Leave Ends on empty for a meeting that ends the day it starts. Clear a
  meeting's date to remove it."). End frame: the Meetings table with the hint.
- **sess-4** Card **Where**: **Capacity** `2`, **Location** `Training Room A, Building 2`, **Meeting link**
  `https://meet.example.com/fire-drill`, all filled from the class. Highlight them. End frame: the Where card.
- **sess-5** Card **Registration**: highlight **Opens** ("Empty opens registration at once.") and **Closes** ("Empty
  closes registration when the first meeting starts."); leave both empty. End frame: both fields with their hints.
- **sess-6** **When it is full**: leave "Offer the place to the next person, held for a while". **Offer held for
  (hours)**: `24`; highlight its hint. Click **Save**. End frame: the Sessions list with "The session was added." and
  the row Fire Drill, Morning Group.

Off camera, before `05-list`: add a second session **Fire Drill, Afternoon Group** (next Thursday `14:00` to
`16:00`, capacity 2), then, signed in as each learner on the front end, register **Sofia Reyes** and **Daniel
Okafor** for the Morning Group and **Marcus Hill** on its waitlist, and **Jamie Chen** for the Afternoon Group.

## 05-list

Renders: `Views/ClassSessions/Index.cshtml`, `Views/Items/ClassSessionRow.Fields.SummaryAdmin.cshtml`,
`...Dates...`, `...Places...`, `...Status...`, `...Buttons...`, `...ActionsMenu...`.

- **list-1** On the Sessions page move across the columns **Session**, **Dates**, **Places**, **Status**. The
  Morning Group row shows the badge "2 / 2" (tooltip "Places taken of the capacity") and "1 waiting"; the Afternoon
  Group "1 / 2". End frame: both rows.
- **list-2** Highlight the Status badges: **Full** on the Morning Group, **Scheduled** on the Afternoon Group. Point
  at the buttons **Edit** and **Roster** of a row. End frame: the list.
- **list-3** Click **Edit** on **Fire Drill, Afternoon Group** (title "Edit Session"), change **Starts** to `15:00`
  and **Ends** to `17:00`, click **Save** ("The session was saved."). End frame: the list with the changed time on
  the Afternoon Group. (Jamie Chen gets the notification "Your session of Fire Drill, Afternoon Group has moved"; it
  is not shown.)

## 06-cancel

Renders: `Views/ClassSessions/Cancel.cshtml`, `Views/ClassSessionCancel.Edit.cshtml`
(`Drivers/ClassSessionCancelDisplayDriver.cs`: card **Cancellation**).

- **cancel-1** On the row **Fire Drill, Afternoon Group** open the **Actions** menu and click **Cancel the
  Session** (`/Admin/learning/class-sessions/{id}/cancel`, title "Cancel Fire Drill, Afternoon Group"). Highlight
  the warning "Cancelling the session cancels the place of 1 learner and empties its waitlist. It cannot be undone."
  End frame: the page with the warning and the Cancellation card.
- **cancel-2** **Reason**: `The training room is closed for repairs that day.` (hint "Kept on each cancelled
  registration."). Click the red **Cancel the Session**. End frame: the Sessions list with "The session was
  cancelled, with its registrations and waitlist." and the Afternoon Group row with the badge **Cancelled**, its name
  no longer a link and no Edit button.

Off camera afterwards, for `learning-class-registration-and-attendance`: on the Morning Group, sign in as Marcus
Hill and **Leave the Waitlist**, and as Daniel Okafor **Give Up My Place**, so the Morning Group has Sofia Reyes
only (1 / 2, nobody waiting).

## Verify on screen

- **class-1**: how the course's list of items names its create button and the **Class** entry (the list is Orchard
  Core's list part on the Course, `../CrestApps.OrchardCore.Learning/Views/Course-ListPart.Detail.cshtml`; the
  narration says "in its list of items create a Class").
- **class-3**: how a person resource is listed (plain name) and a room ("{name} (room)").
- **class-7**: the Course item card's header is "Course item: Class", and **Completed** is preset to **When the
  learner attends** on a Class.
- **how-1**: the permission's name under Security, Roles is **Manage learning classes**.
- **how-3**: the menu labels **Calendars**, **Appointment Types** and **Scheduling Resources**
  (`../CrestApps.OrchardCore.Scheduling/Navigation/SchedulingAdminMenu.cs`).
- **list-3**: saving changed meeting times on a session with a registration succeeds and moves the registration.
- **cancel-2**: the cancelled row's layout.
- The Appointment type and Scheduling resource forms used for the seed belong to Scheduling; seed them as those
  forms allow.

## Docs fixes

- `user-manual/learning/classes.md`, "Add sessions": says "Select **Add session**" and "**Add a meeting**"; the
  buttons read **Add Session** and **Add a Meeting**. "choose **Cancel the session**" is **Cancel the Session**.
- Same page, "Take attendance": "Select **Save attendance**" is **Save Attendance**; "How learners register":
  **Join the waitlist**, **Accept the place**, **Give up my place**, **Leave the waitlist** are **Join the
  Waitlist**, **Accept the Place**, **Give Up My Place**, **Leave the Waitlist**; **Decline the Place** is missing.
- Same page, "Add sessions" does not mention the **Ends on** column of a meeting (a meeting that ends on a later
  day) or that a session's name falls back to the class name only when left empty (it does say the latter).

## Possible bugs

- `Views/ClassSessionRegistration.Edit.cshtml`: **Offer held for (hours)** stays visible and editable when **When it
  is full** is "Tell the next person..." or "No waitlist...", where it has no effect. Cosmetic.
- `Controllers/ClassSessionsController.cs` validation text "Say why the session is cancelled. The learners are
  told." while the hint on the field says only "Kept on each cancelled registration.": the hint could say that the
  learners see it.

## Docs embeds

- `user-manual/learning/classes.md`: the whole video under the introduction; chapter `03` (`class`) on "Add a
  class"; chapters `04` to `06` (`sessions`, `sessions-list`, `cancel`) on "Add sessions".
- `modules/learning-classes.md`: the whole video under the introduction.

# Learning Classes: Registration, Waitlist and Attendance: shot list

Source paths are relative to `src/Modules/CrestApps.OrchardCore.Learning.Classes/` of CrestApps.OrchardCore. Routes
are relative to the site root.

## Site

- **Setup recipe:** Blank, site name **Contoso**, time zone Pacific: the same site as `learning-classes`, in the
  state that video leaves (recipe **Learning setup** run).
- **Features** (Tools, Features): **Learning Classes** (`CrestApps.OrchardCore.Learning.Classes`) with
  **Scheduling** (`CrestApps.OrchardCore.Scheduling`); **Learner Pages**, **Self Enrollment** and Notifications from
  **Learning setup**. Workforce off: the Training segment of chapter 07 is a slide.
- Front end in TheTheme. The learner pages: `/learning` (My learning) and the course player
  `/learning/courses/{courseId}/play/{itemId}`.

## Seed data

Everything of `learning-classes/shots.md` "Seed data" (the six people, the course Workplace Safety Basics with
Priya Patel as instructor, the four active enrollments, the appointment type **Classroom Training** without
confirmation, the resources **Priya Patel** and **Training Room A**), and:

- Class **Hands-On Fire Drill** in Workplace Safety Basics, published: Appointment type Classroom Training,
  Instructors and rooms Priya Patel and Training Room A, Capacity `2`, Location `Training Room A, Building 2`,
  Meeting link `https://meet.example.com/fire-drill`, When a session is full "Offer the place to the next person,
  held for a while", Minimum minutes `60`.
- Session **Fire Drill, Morning Group**: one meeting next Tuesday `09:00` to `11:00` (120 minutes), Capacity `2`,
  the class's location and meeting link, registration window empty, Offer held for (hours) `24`.
- A second session **Fire Drill, Late Group**: next Friday `13:00` to `15:00`, capacity 2, nobody registered (so
  the panel lists two sessions and "register for another session" has somewhere to go). The cancelled session of
  `learning-classes` may stay: cancelled sessions are not listed to learners.
- **Sofia Reyes** registered for the Morning Group (sign in as `sofia.reyes`, open the class, **Register**): 1 of 2
  places taken, nobody waiting.

Record order of the people: Jamie Chen registers (03), Marcus Hill joins the waitlist, Sofia Reyes gives up her
place, Marcus accepts the offer (04), Priya Patel opens the roster and marks attendance (05, 06). Before `05-roster`,
off camera: Sofia Reyes registers again and so joins the waitlist (the session is full with Jamie and Marcus), so
the Waitlist of the roster is not empty.

## 03-register

Renders: `Views/ClassPart.Learner.cshtml` (`Drivers/ClassPartLearnerDisplayDriver.cs`),
`Controllers/ClassRegistrationController.cs`.

- **reg-1** Signed in as `jamie.chen`: open `/learning` (**My learning**), open **Workplace Safety Basics** and its
  item **Hands-On Fire Drill**. The panel has the heading **Sessions** and two entries; **Fire Drill, Morning
  Group** shows its meeting (date, 9:00 AM - 11:00 AM), "Training Room A, Building 2" and "1 place left". End frame:
  the panel with both sessions and their **Register** buttons.
- **reg-2** Click **Register** on Fire Drill, Morning Group. End frame: the notice "You have a place in the
  session.", the green box "You have a place in Fire Drill, Morning Group.", and the badge **Yours** beside the
  session name; the session reads **Full**.
- **reg-3** Highlight the link **Join the meeting** in the Morning Group entry, then the button **Give Up My
  Place** above the list. Do not click. End frame: both in view.

## 04-waitlist

Renders: `Views/ClassPart.Learner.cshtml`, `Services/ClassNotificationObserver.cs`.

- **wait-1** Signed in as `marcus.hill`: open Workplace Safety Basics, **Hands-On Fire Drill**. The Morning Group
  entry reads **Full** and its button is **Join the Waitlist** (outlined). End frame: that entry.
- **wait-2** Click **Join the Waitlist**. End frame: the notice "The session is full, so you are on its waitlist.
  You are told when a place is free.", the blue box "You are on the waitlist of Fire Drill, Morning Group." with
  "When a place is free, it is offered to the next person waiting.", and the button **Leave the Waitlist**.
- **wait-3** Cut to `sofia.reyes` on the same item: click **Give Up My Place** ("You gave up your place."). Cut
  back to `marcus.hill`: open the notifications (bell) to show "A place is free in Fire Drill, Morning Group", then
  the class item: the box "A place in Fire Drill, Morning Group is offered to you." with "Accept it before
  {date and time}. After that, it passes to the next person." End frame: the offer with the buttons **Accept the
  Place** and **Decline the Place**.
- **wait-4** Point at **Decline the Place**, then click **Accept the Place**. End frame: "You accepted the place in
  the session." and "You have a place in Fire Drill, Morning Group." with the badge **Yours**.

## 05-roster

Renders: `Views/ClassSessions/Roster.cshtml`, `Views/Items/ClassRosterRow.Fields.SummaryAdmin.cshtml`,
`...ClassRosterRow.Status...`, `...ClassWaitlistRow.Fields...`, `...ClassWaitlistRow.State...`.

- **roster-1** Signed in as `priya.patel` in the admin: **Learning**, **Courses**, **Workplace Safety Basics**,
  open the item **Hands-On Fire Drill**, click **Sessions**, then **Roster** on Fire Drill, Morning Group
  (`/Admin/learning/class-sessions/{id}/roster`, title "Roster of Fire Drill, Morning Group"). Under **Registered**
  (columns **Learner**, **Status**, **Attendance**): Jamie Chen and Marcus Hill, each with their email and the badge
  **Registered**. Highlight the sentence "Mark each learner Attended, Partly attended with the minutes, or Absent,
  then save. An attendance that counts completes the class item for the learner." End frame: the Registered list.
- **roster-2** Scroll to **Waitlist** (columns **Person**, **State**): "1. Sofia Reyes" with the badge **Waiting**
  and the date she joined (tooltip "Joined the waitlist"). End frame: the Waitlist.

## 06-attendance

Renders: `Views/Items/ClassRosterRow.Attendance.SummaryAdmin.cshtml`, `Views/ClassSessions/Roster.cshtml`,
`Views/ClassPart.Learner.cshtml`.

- **att-1** In the **Attendance** column open the select of Jamie Chen and point at **Not marked**, **Attended**,
  **Partly attended**, **Absent**; choose **Attended**. End frame: Jamie on Attended.
- **att-2** For Marcus Hill choose **Partly attended** and type `45` in the minutes box beside it ("of 120 min").
  Click **Save Attendance**. End frame: "The attendance of 2 learners was saved.", Jamie with the badge
  **Attended** and Marcus with **Partly attended (45 min)**.
- **att-3** Hold on the two badges; then open the class's editor for a moment to show **Minimum minutes** `60` on
  the Attendance card (45 is under it, so Marcus's class is not complete). End frame: the Minimum minutes field.
- **att-4** Signed in as `jamie.chen`: the class item reads "You attended Fire Drill, Morning Group." and the
  outline marks Hands-On Fire Drill complete. Cut to `marcus.hill`: "You attended part of Fire Drill, Morning
  Group." with "It was not enough to complete the class. You can register for another session." and a **Register**
  button on Fire Drill, Late Group. End frame: Marcus's panel.

## Verify on screen

- **reg-1**: the path from My learning to the class item (the course card, then the outline), and that the class
  item shows its panel in the player (`Location("Detail", ...)` of the learner driver).
- **reg-2** / **reg-3**: with an appointment type that needs no confirmation the place is Confirmed at once, so
  **Join the meeting** shows; **Give Up My Place** shows while the session has not started (and as the appointment
  type's cancel notice allows).
- **wait-3**: that giving up a place with "Offer the place to the next person, held for a while" creates the held
  offer at once (it may take a background pass of Scheduling), the wording of the notification in the bell, and the
  "Accept it before" time.
- **roster-1**: an Instructor who is on the course's staff may open the Sessions and Roster pages
  (`Services/ClassesAdminScope.cs`: Manage learning classes, or Manage the courses you teach plus course staff). If
  not, record as `admin`.
- **att-2**: attendance can be saved for a session whose meeting is still in the future (the controller does not
  check the date; Scheduling's `RecordAttendanceAsync` might). If it refuses, give the Morning Group a meeting
  earlier on the recording day and register the learners before it starts, or seed it with a past date after the
  registrations.
- **att-4**: the outline's completion mark, and the wording after a partial attendance under the minimum.
- **note-1**: Notifications lists the types "Class place given", "Class place free", "Class session moved" and
  "Class session cancelled" in a user's notification preferences.
- **how-2**: the "Waiting for confirmation" state needs an appointment type with confirmation; it is named, not
  shown. The docs also say places are given up when an enrollment ends before the course is complete: not confirmed
  in this module's code, so the narration does not say it.

## Docs fixes

- `user-manual/learning/classes.md`, "How learners register" and "Take attendance": button labels are Title Case on
  screen (**Join the Waitlist**, **Accept the Place**, **Decline the Place**, **Give Up My Place**, **Leave the
  Waitlist**, **Save Attendance**); the page writes them in sentence case and leaves out **Decline the Place**.
- Same page, "Take attendance": does not say that a partial attendance needs the minutes ("One partial attendance
  was not saved: enter the minutes attended.") or that the roster shows the waitlist's state (**Waiting**, **Told a
  place is free**).
- Same page: no mention of the notifications a learner gets (place given by staff, session moved, place free,
  session cancelled).

## Possible bugs

- `Views/ClassPart.Learner.cshtml`: for a waitlisted learner under "Tell the next person, who registers
  themselves", the box still says "When a place is free, it is offered to the next person waiting.", which is the
  wording of the other mode.
- `Views/Items/ClassRosterRow.Attendance.SummaryAdmin.cshtml`: the minutes box is shown for every choice, not only
  for **Partly attended**; minutes typed beside **Attended** are ignored without a message.
- `Services/ClassNotificationObserver.cs`: a learner who registers themselves gets no "place given" notification
  (by design), but a learner whose requested place is confirmed by staff gets "You were given a place", which reads
  as if they had not asked.

## Docs embeds

- `user-manual/learning/classes.md`: chapters `03` and `04` (`register`, `waitlist`) on "How learners register";
  chapters `05` and `06` (`roster`, `attendance`) on "Take attendance". The whole-video embed under the
  introduction is `learning-classes`.
- `modules/learning-classes.md`: the whole video under the section on registration and attendance (or after the
  `learning-classes` embed).

# Learning Classes: Sessions Learners Attend

**Feature:** `CrestApps.OrchardCore.Learning.Classes`

Why some training is a class, how a class, its sessions, its meetings and Scheduling fit together, and how to set one
up: the Class course item with its appointment type, instructors and rooms, the defaults of its sessions and the
minimum minutes of a partial attendance; a session with its name, meetings, capacity, location, meeting link,
registration window and waitlist; the Sessions list with its places and status; and cancelling a session with a
reason. How learners register, the waitlist, the roster and attendance are the
`learning-class-registration-and-attendance` video. The video shows the admin only: no code or configuration files.
The title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the Learning site of batch `2-13` (see `_coverage/W8-seed.md`), with fake data only (Contoso and made-up
people), so it needs no mask script.

1. `newsite learning Blank`, site name **Contoso**, time zone Pacific. Run the recipe **Learning setup**.
2. Enable **Learning Classes** (`CrestApps.OrchardCore.Learning.Classes`); it turns on **Scheduling**
   (`CrestApps.OrchardCore.Scheduling`) and Calendars.
3. Seed the data of `shots.md`, "Seed data": the six people, the course Workplace Safety Basics with its lessons and
   the four enrollments, the appointment type **Classroom Training** and the Scheduling resources **Priya Patel** and
   **Training Room A**. The class **Hands-On Fire Drill** and its sessions are made on camera.
4. Snapshot, narrate, and record the clips in order: `03-class`, `04-session`, `05-list`, `06-cancel`. After the
   take, add the session **Fire Drill, Morning Group** again off camera as `shots.md` says:
   `learning-class-registration-and-attendance` builds on it.

The recording session completes this section with what it actually did.

### What the December 2026 recording did

- Recorded on a **Blank** site named Contoso (time zone Pacific) with the **Learning setup** recipe, **Learning
  Classes**, **Learning Coursework** and **User Display Name** on. The six people were made on the Create user page
  (`Password1!`, roles Instructor, Training Manager and Learner), not by a recipe: a user imported by a recipe has no
  security stamp, cannot be edited and cannot sign in.
- The course Workplace Safety Basics (Open enrollment, Priya Patel under Instructors, sections **Getting Started** and
  **On the Floor**) has its five lessons placed in its outline, and the four learners enrolled themselves.
- The appointment type **Classroom Training** has **Needs confirmation** cleared; the resources **Priya Patel**
  (Staff member, linked to her user) and **Training Room A** (Room) use the time zone America/Los_Angeles.
- On the course page the **New** menu offers **Class**; the type behind it is `LearningClass`.
- `03-class` ends by placing the class in the course outline (off camera, **On the Floor**): a new item is not in the
  outline until then, and a learner cannot see it.
- `04-session` types the dates as a value (the browser's date picker cannot be filmed). The meeting dates are the
  Tuesday and Wednesday of the week after the recording day, so a take on another day shows other dates. After the
  clip, off camera: the session **Fire Drill, Afternoon Group** (Thursday, 14:00 to 16:00), Sofia Reyes and Daniel
  Okafor registered, Marcus Hill on the waitlist, Jamie Chen in the Afternoon Group.
- `06-cancel` cancels the Afternoon Group; the Morning Group stays for the next video. The list is under the menu
  group **Learning**, which the Grading item highlights, since the sessions pages belong to no menu item.
- Learners are listed by user name (`sofia.reyes`) on the admin pages, not by display name.
- OCR of the finished MP4 (1 fps and scene changes) found only the fake example.com addresses.

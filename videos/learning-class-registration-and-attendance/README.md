# Learning Classes: Registration, Waitlist and Attendance

**Feature:** `CrestApps.OrchardCore.Learning.Classes`

How learners and instructors use a class once it has sessions: the class panel in the course player, registering for
a session, the place and the meeting link, giving a place up, joining the waitlist of a full session, the offered
place and accepting or declining it, the roster of a session with its registered learners and its waitlist, marking
attendance (attended, partly attended with minutes, absent), how attendance completes the class, the notifications
learners get, and the Training segment on a staff member's shift. Setting up the class and its sessions is the
`learning-classes` video. No code or configuration files are shown. The title, description and tags YouTube shows are
in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded right after `learning-classes`, on the same site and its end state, with fake data only.

1. The site of `learning-classes` (Blank, Contoso, **Learning setup**, **Learning Classes** with Scheduling), with
   the people, the course, the enrollments, the class **Hands-On Fire Drill** and its session **Fire Drill, Morning
   Group** (capacity 2, a date next week, offers held for 24 hours).
2. Off camera before recording: **Sofia Reyes** registers for the session, so one place of two is taken.
3. Snapshot, narrate, and record the clips in order: `03-register` (signed in as `jamie.chen`), `04-waitlist`
   (`marcus.hill`, then `sofia.reyes`, then `marcus.hill`), `05-roster` and `06-attendance` (`priya.patel`, then
   `jamie.chen` for the last step). Sign in as each person with a saved browser state made outside the capture.

The recording session completes this section with what it actually did.

### What the December 2026 recording did

Recorded on the Learning site of batch `2-13` (port 5503) as the second of the eight Learning videos, from the end
state of `learning-classes` (snapshot taken after its last clip), with fake data only.

- The learner pages use the theme **The Default Theme**, so the front end is styled; the admin uses the Blue scheme.
- The people were made with the admin **Create user** page (display names need the feature
  `CrestApps.OrchardCore.Users.DisplayName` turned on first). Priya Patel is the course instructor and works in the
  admin (Courses, Sessions, Roster); the admin lists learners by user name, not display name.
- Off camera before the clips: Sofia Reyes and Daniel Okafor registered for the Morning Group, Marcus Hill joined its
  waitlist, Daniel gave up his place and Marcus accepted the offer, so the first clips show a full session. A Late Group
  session was added.
- The clips that switch person (`04-waitlist`, `06-attendance`) sign the same browser in as each person off camera, so
  the header name changes on the cut.
- Known product bug, not shown in the video: a learner who presses **Leave the Waitlist** gets "You have no place in this
  class." and stays on the waitlist (the cancel action only looks at registered places), and the panel marks the
  waitlisted session "Yours". The video narrates the waitlist and the offer only; see the batch `DONE.md`.
- The bell of the learner pages keeps the earlier "You are enrolled" notices; the clip opens the bell and marks them read
  before the offer arrives.
- Checked the finished video with OCR (the on-screen text of every frame): only the fake `example.com` addresses of the
  seed users appear; no key, token, secret or real name.

# Enrollments: Enroll, Find and Follow Learners

**Feature:** `CrestApps.OrchardCore.Learning`

Why enrollments exist and how they are organized, then the admin screens: enrolling a learner by hand with an
access end and a due date, the Enrollments list with its badges, filters and number search, the enrollment page
(summary, progress per course item, access grants, history), and the Learning card on a user and on a staff profile.
Approving, suspending, extending and completing are the `learning-enrollment-changes` video. The video shows the admin
only: no code or configuration files. The title, description and tags YouTube shows are in `video.json`; the shot list
is in `shots.md`.

## Recording it again

Recorded on the site of batch `2-12-learning-enrollment-and-learners` (Blank recipe, site name **Contoso**, time zone
Pacific, the **Learning setup** recipe run), with fake data only, so it needs no mask script. The people sign in
with the password `Password1!`.

1. `newsite learning Blank`, then run the recipe **Learning setup** under Tools, Recipes (it turns on Learning, Learner
   Pages, Self Enrollment, Secure Media and Notifications, and adds the roles and the catalog). Turn on **User Display
   Name** (`CrestApps.OrchardCore.Users.DisplayName`, display name *Required*) and make **TheTheme** the site theme:
   without it the learner pages have no styles and the lists show user names instead of "Jamie Chen". Set the time
   zone under Settings, General.
2. Add the six people through Security, Users (a user made by a recipe has no security stamp and cannot be edited):
   `priya.patel` (Instructor), `elena.novak` (Training Manager), and `jamie.chen`, `marcus.hill`, `sofia.reyes`,
   `daniel.okafor` (Learner), each with a display name.
3. Create the four courses of `shots.md` "Seed data" (Learning, Courses; **Publish**), then their items from the
   course page's **New** menu (Page lesson, Video lesson with a short MP4, File lesson with a one-page PDF, Link
   lesson, Text and Acknowledgement), and in the course's editor put each item in its section (**Section** and
   **Order** in the Outline card). **Report a Hazard** opens after completing **Safety Handbook** (its
   **After completing** box).
4. Make the six enrollments in the order of `shots.md`: the learners sign in and enroll (the player needs the front
   end styles to record the opening of an item), Sofia Reyes's **Lifting Safely** is marked complete by `admin` with
   the reason, Daniel Okafor's two enrollments are made by `admin` (Skip prerequisites for Forklift Operation).
   Then `snap seeded`: the next videos of the batch start from it.
5. Record `03-enroll`, `04-find` and `05-follow`. Before `06-record` turn on **Staff**
   (`CrestApps.OrchardCore.Staff`) and add a staff member **Jamie Chen** (job title *Warehouse Associate*) linked to
   the user `jamie.chen`; then record `06-record`.

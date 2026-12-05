# The My Work Portal

**Feature:** `CrestApps.OrchardCore.Workforce.Portal`

Why workers need one place for their schedule and requests, how the My Work menu is organized, and every page of it:
the home page with the next shift, today and notifications; the schedule and availability; asking for time off with
Check first; claiming open shifts and trading shifts; the settings for notifications, reminders, quiet hours, push
notifications on this device and the calendar feed; and the Approvals and Who's Working pages managers get. The video
shows the admin only: no code or configuration files. The title, description, tags and chapters YouTube shows are in
`video.json`.

## Recording it again

Recorded on a **fresh site** with fake data only (the company Contoso, the team Customer Support, the staff members
Jamie Chen, Priya Patel and Marcus Hill with `@example.com` addresses), so it needs no mask script.

1. Set the site up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`.
2. Enable **Workforce My Work Portal**, **Workforce Shift Planning**, **Workforce Time Off** and **Workforce Time
   Clock** (ids in `shots.md`).
3. Seed, off camera, what `shots.md` lists under "Seed data": the team, three staff members linked to user accounts,
   a time clock policy on the team, a Vacation type and policy, published shifts that cover the recording day and the
   next two weeks, one open shift, one trade offered to Jamie Chen, and a changed shift so the inbox has unread
   notifications.
4. Record the clips in order. `03-home` to `07-settings` are recorded signed in as `jamie.chen`; `08-managers` is
   recorded signed in as `marcus.hill`, after `05-timeoff` (it approves the request made there). Record during the
   hours of the seeded shifts, so Who's Working is not empty. Chapters 01 and 02 are slides.

Recorded on 5 December 2026 with these specifics (the site name Contoso, time zone of the site and team the same):

- Site, Blank recipe, plus the features of `shots.md`, and **Email Notifications** (`OrchardCore.Notifications.Email`),
  so the **Email** channel is listed on the Settings page. The role **Authenticated** was given the permission
  *Track one's own time*, so the **My time** shortcut shows on My Profile.
- Seed (off camera, before `03-home`): team Customer Support with the time clock policy and Vacation; users `jamie.chen`,
  `priya.patel` and `marcus.hill` (password `Password1!`), linked to their staff members, Marcus as manager of the
  team (role Manager); Jamie's balance 80 hours. A three-week published schedule starting on the Monday of the week
  of the recording (Jamie 09:00 to 17:00 with Break 11:00 to 11:15 and Meal 13:00 to 13:30, Priya 12:00 to 20:00,
  Marcus 08:00 to 16:00, Monday to Friday, and Saturday shifts for Priya and Marcus 11:00 to 23:00), plus one Jamie
  shift on the recording day (19:00 to 23:00 with a break and a meal) so **Next Shift** and **Today** both show it.
  Open shifts: next Monday 10:00 to 14:00 (inside Jamie's shift) and the Saturday after next 09:00 to 13:00.
  Jamie's Friday moved to 10:00 to 18:00 with **Change the Hours Now**; Priya offered Jamie her Thursday shift with
  the note `Dentist appointment`. The notifications of the schedule changing again while seeding were deleted, so
  Jamie has three unread ones. Jamie's **Push notifications** and **Email** channels were switched off before
  `07-settings`, which switches them on.
- Record `03-home` to `07-settings` as `jamie.chen` (sign-in files `state-jamie.json`, made off camera; never commit
  them) and `08-managers` as `marcus.hill`, after `05-timeoff`. The private address of the calendar feed is blurred on
  screen in `07-settings`. Record while the Saturday shifts of Priya and Marcus are in progress, so Who's Working
  lists them.
- The forms of Time Off, Availability and Settings need the fix of CrestApps.OrchardCore pull request 1455 (before
  it, Check First, Send Request and Save did nothing); record with a build that has it.

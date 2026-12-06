# Courses: Create a Course

**Feature:** `CrestApps.OrchardCore.Learning`

Why a course keeps its own rules, how the course editor is organized, and how to create a course from start to
finish: title, body, cover image and category; the **Course** card (code, summary, level, effort); the **Dates** card;
the **Enrollment** card (Closed, Open, Enrollment key, Approval, access length, prerequisites); **Completion and
grade** (pass mark, minimum grade, minimum time, final assessment, staff approval, who approves, a course that never
completes); the **Course staff** card and who may change it; publishing; and the list of courses with its filters.
Lessons are the `learning-lessons` video; the outline, release rules and grade categories are
`learning-course-outline-and-release-rules`. The video shows the admin only: no code or configuration files. The
title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the Learning batch's site after `learning-setup`, with fake data only (Contoso and made-up people), so it
needs no mask script.

1. Start from the end state of `learning-setup` (Blank site **Contoso**, the **Learning setup** recipe run, **Course
   Categories** enabled with the categories Safety, Warehouse and Compliance, the six people with their roles).
2. Seed the data of `shots.md`, "Seed data": the person Aisha Khan, the courses **Data Privacy Essentials** and
   **Forklift Operation**, and a cover picture in the media library.
3. Record the clips in order: `03-create`, `04-dates`, `05-enrollment`, `06-completion`, `07-staff`, `08-list`.
   **Workplace Safety Basics** is created on camera; keep the end state for `learning-lessons`.

What the recording session did:

- The seed was made through the admin forms with scripts (never the content of the video): the person `aisha.khan`
  with the **Instructor** role, the picture `safety-cover.jpg` (a yellow hard hat on a flat background, drawn by the
  lane) uploaded to the root of the media library, and the two published courses of `shots.md` with their category,
  enrollment choice, key `privacy-2026` and staff. The terms Safety, Warehouse and Compliance come from the
  `learning-setup` video.
- The clips `03-create` to `06-completion` open the course editor on its own and change nothing that is saved.
  `07-staff` fills in what the earlier clips showed (title, body, cover, category, code, summary, level, effort,
  Open enrollment, pass mark 70) quickly and off camera, then shows the staff cards on camera and publishes, so the
  course that exists afterwards is **Workplace Safety Basics** as the other Learning videos expect it.
- The second browser session of `staff-4` and `list-2` is the same recording signed in again as `aisha.khan` off
  camera. A person with an Instructor role is listed by user name (the people have no display name).
- Open native select lists are drawn as list boxes for a moment, because a headless browser draws none.

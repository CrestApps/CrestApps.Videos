# Course Outline: Sections, Order and Release Rules

**Feature:** `CrestApps.OrchardCore.Learning`

Why a course needs an order, and how to give it one: the sections of the Outline card, the place of every item, required
and optional items, the course's "Learners take the items in order" switch, and the two cards on every item, When it
opens and Who can open it. Creating the course is the `learning-courses` video and the lesson kinds are
`learning-lessons`; grades are `learning-course-grades`. The video shows the admin and one learner page: no code or
configuration files. The title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fourth video of batch `2-11-learning-courses`, on the site of `learning-setup`, `learning-courses` and
`learning-lessons`, with fake data only (Contoso and made-up people), so it needs no mask script.

1. Blank site named **Contoso** with the **Learning setup** recipe run and **Course Categories** on (the end state of
   `learning-lessons`), plus the feature **User Audiences** (`CrestApps.OrchardCore.Users.Audiences`).
2. Seed of `shots.md`, "Seed data": the course Workplace Safety Basics with its six published items and no section,
   one item in draft, the audience Warehouse Team, and Jamie Chen enrolled in the course.
3. Record the clips in order: `03-sections`, `04-items`, `05-order`, `06-release`, `07-people`. `05-order` ends on a
   learner page signed in as `jamie.chen`.
4. Off camera afterwards: clear the rules made on Report a Hazard in `06-release` and `07-people`.

What the recording session did:

- The seed was made through the admin forms with scripts (never the content of the video): **User Audiences** turned on
  from the Features page, the audience **Warehouse Team** (rule: in the role Learner), the Page lesson **Seasonal
  Hazards** saved with Save Draft, and Jamie Chen enrolled from Learning, Enrollments, Enroll a Learner.
- A blank site has only the Safe Mode theme, which draws the course page without styles. The theme **The Theme** was
  made current (Design, Themes) before recording, so the course page of `item-4` and `ord-3` is a normal page. The
  admin looks the same.
- The editor lists the sections that exist and always one or two empty "New section" boxes; the empty box is filled
  in, and a saved section is titled "Section 1", "Section 2". The course is published to save the first section, which
  returns to the list of courses; the editor is opened again from there.
- The people of the **People** picker are listed by user name (`sofia.reyes`): the seeded people have no display name.
- `ord-3` is the same recording signed in again as `jamie.chen` off camera (the cookies are cleared, then the course
  page is opened). The lock text reads: Complete "Welcome to the Course" first.
- Off camera afterwards: **Report a Hazard** got no People, No audience and After completing on Opens with the course
  again, and was published; **Learners take the items in order** stays ticked for `learning-course-grades`.
- Open native select lists are drawn as list boxes for a moment, because a headless browser draws none.

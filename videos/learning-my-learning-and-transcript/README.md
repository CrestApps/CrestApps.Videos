# My Learning and the Transcript

**Feature:** `CrestApps.OrchardCore.Learning.LearnerPages`

A learner's own pages: My Courses in the user menu, My Learning with a card for each course (progress, Start,
Continue, Review, View the Course), its filters, search and the Cards and List views, the badges for due dates,
start dates, paused enrollments and ended access, the empty page, and My Transcript. The catalog, the course page and
the player are the `learning-learner-pages` video. The video shows the site as a learner sees it: no code or
configuration files. The title, description and tags YouTube shows are in `video.json`; the shot list is in
`shots.md`.

## Recording it again

Recorded on the site of batch `2-12-learning-enrollment-and-learners`, from its `seeded` snapshot (see `shots.md`,
"Seed data"), with fake data only, so it needs no mask script.

1. `restore seeded`, `startsite`. The front end runs TheTheme.
2. Off camera, as `admin`: set **Starts** on First Aid Refresher to 09:00 on the first day of next month and publish;
   enroll Daniel Okafor in it (**Enroll a Learner**); and suspend Daniel Okafor's Forklift Operation enrollment with the
   reason `On leave until next month.` Then take a snapshot of this state (the lane called it `seeded-v5`) and start
   each recording from it.
3. Sign in as `sofia.reyes` and record `03-my-learning` and `04-filters`; as `daniel.okafor` then `marcus.hill`
   (a sign-in inside the step) record `05-states`; as `sofia.reyes` again record `06-transcript`. The recorder signs in
   before the capture starts, so the first frame is the page itself.
4. `04-filters` clicks the status pills, searches for `PRIV` and switches to List and back to Cards. Search is a page
   load, so the clip opens `/learning` again to clear it.
5. `restore seeded` afterwards.

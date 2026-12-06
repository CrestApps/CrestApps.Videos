# Learner Pages: Find a Course and Take It

**Feature:** `CrestApps.OrchardCore.Learning.LearnerPages`

A learner's way through a course on the front end: the course catalog, the course page (summary, progress, the
next step, the outline with completion conditions, locks and free previews), the player for each kind of lesson
(video, file, link, text between lessons, acknowledgement), and the completion panel. My learning and the transcript are the
`learning-my-learning-and-transcript` video, notifications the `learning-enrollment-workflows-and-notifications`
video; enrolling on the course page is in
`learning-enrollment-by-cohort-and-self-enrollment`. The video shows the site as a learner sees it: no code or
configuration files. The title, description and tags YouTube shows are in `video.json`; the shot list is in
`shots.md`.

## Recording it again

Recorded on the site of batch `2-12-learning-enrollment-and-learners`, from its `seeded` snapshot (see `shots.md`, "Seed
data"), with fake data only, so it needs no mask script.

1. `restore seeded`, `startsite`. Jamie Chen is enrolled in Workplace Safety Basics with only **Welcome to the Course** done
   (20%), and **Lifting Safely** has a short MP4 (about six seconds), so the video plays to the end while recording.
2. Record `03-catalog`, `04-page`, `05-player` and `06-done` as `jamie.chen` (the recorder signs in before the capture
   starts; `04-page` signs out for its last step). `05-player` completes the course, so `06-done` starts from the state it
   leaves.
3. The locked lesson **Report a Hazard** is not a link in the outline, so the clip opens its address
   (`/learning/courses/<course>/play/<item>`) to show "This item opens once you complete ..." and its button.
4. `restore seeded` afterwards.


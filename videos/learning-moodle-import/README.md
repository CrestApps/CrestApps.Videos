# Moving Courses from Moodle

**Feature:** `CrestApps.OrchardCore.Learning.Assessments.MoodleImport`

Why a school moves its Moodle courses by import, how the Moodle backup is a file format of Bulk Import on the Course
content type, and how to use it: back up the course in Moodle (slides), what each Moodle activity becomes (slides),
turn on Learning Moodle Import, upload the backup on the Course import page, read the result and the errors by reason,
download the errors file, check the imported course (code, category, outline, lessons, enrollment key), and import the
same course again to update it. Bulk Import itself is the `content-transfer` video. The video shows the admin only: no
code or configuration files, and never the contents of the backup. The title, description and tags YouTube shows are
in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the site of batch `2-11-learning-courses`, with fake data only, so it needs no mask script.

1. Set the site up with the **Blank** recipe (site name **Contoso**, SQLite, user `admin`) and run the recipe
   **Learning setup**.
2. Leave **Learning Moodle Import** (`CrestApps.OrchardCore.Learning.Assessments.MoodleImport`) off: it is enabled
   on camera in `05-feature`. Record this video last in the batch, because the feature turns on Learning Assessments,
   Learning SCORM Packages, Course Categories, Content Transfer and Media.
3. Build the backup file `warehouse-housekeeping.mbz` with the script of `shots.md`, "Seed data" (the lane writes the
   files itself; no Moodle site and no downloaded backup is used). No course named Warehouse Housekeeping may exist.
4. Record the clips in order: `05-feature`, `06-import`, `07-result`, `08-course`, `09-again`. Chapters 01 to 04 are
   slides (Moodle itself is never on screen).

What the recording session did:

- The backup `warehouse-housekeeping.mbz` was made by `recorder/make-assets.py` (a hand-made archive in the layout of a
  Moodle backup: the course Warehouse Housekeeping with the code HOUSE-101 and the category Safety, two sections, a page,
  a link, a forum that is not imported, and a self enrolment with a key). It is built outside the repository and holds
  only fake data. The slides `01` to `04` (what a backup is, how to make one in Moodle, what becomes what) show no Moodle.
- **Publish imported content** is ticked by default on the Import page. It is unticked on camera in `imp-3` (and again in
  `agn-1`), so the course and its lessons are saved as drafts and the narration holds. The course is published in
  `crs-3` after the enrollment key is set; the lessons stay drafts.
- The result of the import is one row with 3 records imported and 2 with errors: the forum (Not imported from Moodle) and
  the enrollment key (Needs attention after the Moodle import). The Download Errors file is downloaded in `res-4`, but
  a headless browser shows no download, so only the menu and the click are visible.
- Imported lessons come out with Completed set the way Moodle completed them: the page "When the learner opens it" and
  the link "When the learner marks it done".
- Possible bug seen at the end of this video: importing the same backup a second time with **Publish imported content**
  off leaves two documents flagged Latest for each lesson (ContentItemIndex rows for the same ContentItemId), so the
  course editor lists each lesson twice under Items in the outline. The video therefore shows only the Outline card
  after the second import.

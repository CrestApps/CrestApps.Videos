# Lessons: Pages, Videos, Files, Links and Acknowledgements

**Feature:** `CrestApps.OrchardCore.Learning`

Why a course has several kinds of lessons, how lessons belong to a course, and how to add each kind: a **Page
lesson** with attached files, the **Course item** card (the completion setting, minimum time, estimated time, free
preview), a **Video lesson** (video file, captions, video-site link, share to watch, length, transcript), a **File
lesson**, a **Link lesson**, an **Acknowledgement** with its statement, a **Text** item, and the course's list of
items with drafts and published lessons. The outline, release rules, "Who can open it" and the Grade card are the
`learning-course-outline-and-release-rules` video. The video shows the admin only: no code or configuration files.
The title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the Learning batch's site after `learning-courses`, with fake data only, so it needs no mask script.

1. Start from the end state of `learning-courses`: the published course **Workplace Safety Basics** (`SAFE-101`)
   with no items.
2. Make the three files of `shots.md`, "Seed data" (a short MP4 the lane records itself, a WebVTT captions file and a
   one-page PDF handbook) and keep them on disk for the uploads.
3. Record the clips in order: `03-page`, `04-video`, `05-file-link`, `06-ack`, `07-text`, `08-items`. The six items
   are created on camera; keep the end state for `learning-course-outline-and-release-rules`.

What the recording session did:

- The three files were made by the lane (`recorder/make-assets.py`, nothing downloaded): `lifting-safely.mp4` (about
  twenty seconds, three slides), `lifting-safely.vtt` (three cues matching the slides) and the one-page
  `safety-handbook.pdf`, plus a floor-plan PDF for the page lesson's attached files. They stay outside the repository
  and the recorder reads them from the folder in the `LEARNING_ASSETS` environment variable.
- A fresh site refuses `.vtt` files: the **Captions** field would accept none. The site's media limits
  (`Allowed file extensions`, on Media, Options) got `.vtt` added to the site settings before the recording, off
  camera, as the docs' "Media limits" describe. The uploads then work as shown: Add media opens the file chooser at
  once and the file is listed in the field.
- The attached-file fields (Attached files, Video file, Captions, Files) upload straight from **Add media**; no media
  library window opens. The file chooser is driven off camera, the click on **Add media** is on camera.
- The **Safety Handbook** is saved as a draft on camera in `08-items` to show a draft in the list, and published again
  off camera, so the course ends with six published items for `learning-course-outline-and-release-rules`.
- Open native select lists are drawn as list boxes for a moment, because a headless browser draws none.

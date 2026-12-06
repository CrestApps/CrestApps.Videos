# Digital Credentials: Define and Award Open Badges

**Feature:** `CrestApps.OrchardCore.Learning.Credentials`

Why a site issues digital credentials, how definitions, awards, My Credentials and the signing key fit together, and
how to set one up: turning the feature on, the site's Base URL, the signing key in Secrets, the three permissions, a
credential definition with every field of its Achievement, Award rules and Alignments cards, publishing it, and the
first award a learner earns by completing a course. The awards list, awarding by hand, revoking, My Credentials, the
verification page and automation are the `learning-credential-awards-and-verification` video. The video shows the
admin and the learner's pages only: no code or configuration files. The title, description and tags YouTube shows are
in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the Learning site of batch `2-15` with fake data only (Contoso and made-up people), so it needs no mask
script.

1. `newsite learning Blank` (site name **Contoso**, SQLite, user `admin`), then the recipe **Learning setup**.
2. Enable **Skills**, **Learning Paths**, **Learning Certifications** and **Learning Assessments** so the Award rules
   list has its four groups and the Alignments card its two selects. Leave **Digital Credentials** off: it is turned
   on on camera in `03-ready`.
3. Seed the data of `shots.md`, "Seed data": the six people, the course **Workplace Safety Basics** with its five
   lessons, a quiz, a learning path, a certification, a skill, the badge picture in the media library, and Jamie
   Chen's enrollment with every lesson done but the acknowledgement **Safety Policy**. Leave the Base URL empty.
4. Snapshot, narrate, and record the clips in order: `03-ready`, `04-define`, `05-rules`, `06-align`, `07-first`.
   Keep the end state: `learning-credential-awards-and-verification` builds on it.

### What the recording did

- The site needed a front-end theme for the learner pages: after the seed, **The Default Theme** was made the current
  site theme (Design, Themes), otherwise the player, the completion page and the notification bell have no styling.
- `03-ready` was recorded from the seeded site (Digital Credentials off, Base URL empty). `04-define`, `05-rules` and
  `06-align` each start on a new definition and fill the fields of the earlier clips off camera, because nothing is
  saved until `06-align` publishes. `07-first` signs in as `jamie.chen` and back as `admin` off camera.
- A headless browser draws no open drop-down list, so the lists (Achievement type, Awarded when, Certification) are
  shown as list boxes with the page's own groups and options; the option under the pointer is the selected one.
- Confirming the acknowledgement leads straight to the completion page ("You Completed This Course"), so there is no
  separate **See Your Completion** click.
- Keep the end state: `learning-credential-awards-and-verification` builds on it (the published definition and Jamie
  Chen's award).

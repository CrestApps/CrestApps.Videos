# Credential Awards, My Credentials and Verification

**Feature:** `CrestApps.OrchardCore.Learning.Credentials`

What happens to a digital credential after it is defined: the Credential Awards list with its search, filters and
statuses, an award's page with the site's own check, awarding by hand, revoking (from the list, from the award and
from an enrollment under review), the learner's My Credentials page with its downloads, share link and name switch,
the public verification page, and the workflow event and task, deployment step and Report Builder data set. What
wallets read, automatic revocations, notifications and personal data are narrated slides. Defining a credential and
its award rules is the `learning-digital-credentials` video. The video shows the admin and the public pages only: no
code, and the credential's text as issued is kept out of frame. The title, description and tags YouTube shows are in
`video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the Learning site of batch `2-15`, right after `learning-digital-credentials`, on its end state, with
fake data only (Contoso and made-up people), so it needs no mask script.

1. The site of `learning-digital-credentials` after its last clip: Digital Credentials on, the Base URL set, the
   definition **Safety Basics Badge** published, Jamie Chen's award made.
2. Enable **Workflows**, **Deployment** and **Report Builder**.
3. Seed the data of `shots.md`, "Seed data": the second definition **Forklift Operator Certificate**, Sofia Reyes's
   award by completing the course, Daniel Okafor's award by hand, and, if the lane can, Sofia Reyes's enrollment
   flagged for review.
4. Snapshot, narrate, and record the clips in order: `03-list`, `04-hand`, `05-revoke`, `06-mine`, `07-verify`,
   `09-automate`.

The recording session completes this section with what it actually did.

### What the recording did

- Seeded off camera, with scripts, from the video 1 end state: the second definition, Sofia Reyes's award (course
  completion), Daniel Okafor's award by hand, and a workflow (**Credential Follow-Up**), a deployment plan and the
  Report Builder feature switched on. **The Default Theme** is the current site theme, as in video 1.
- Anonymous was given the media permission *View media in the root folder*: under Secure Media the badge image of an
  award gave a learner a 404 otherwise.
- The award page's **Credential as issued** card (the credential's text) is hidden by script in every clip, so no code
  or JSON is in frame. The picker lists (person, credential, status) are shown as the page draws them; the person
  picker's search box is typed on camera.
- Marcus Novak's award is made on camera in `04-hand` (the list has 3 rows in `03-list` and 4 after it).
- `05-revoke` revokes Daniel Okafor's award from the list. The shot list's third revoke, from an enrollment under
  review, could not be seeded (no flagged enrollment), so that step stays on the revoked award's page (Revoked, Why).
- `09-automate` adds the **Credential Awarded** event and the **Award Credential** task to the workflow (Apply on
  each), adds the **Credential awards** deployment step to the plan, and adds the **Credential awards** data set in a
  new report (a draft, never published). Each clip restores the snapshot of the earlier state first.

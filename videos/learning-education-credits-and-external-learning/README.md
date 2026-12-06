# Education Credits and External Learning

**Feature:** `CrestApps.OrchardCore.Learning.Certifications`

Why learning is counted in credits and how the pieces fit together, then: credit types (Learning, Education
Credits), awarding credits for a course, the learner's My Education Credits page with the Record External Learning
form, reviewing external learning (Learning, External Learning), credits as a certification requirement, taking
credits back from an enrollment under review, and the workflow events and task, the Record external learning data
pipeline step and the Education credit types deployment step. Certification paths themselves are the
`learning-certification-paths` video. The video shows the site only: no code or configuration files. The title,
description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded third in batch `2-14-learning-programs-and-certifications`' certification videos, on the same site, from the end
state of `learning-certificates-renewal-and-verification`, with fake data only.

1. The site and seed of the two earlier videos: the credit type **CPD Hours**, Workplace Safety Basics awarding 1
   CPD hour, Daniel Okafor's completed enrollment under review.
2. Enable **Data Pipelines** as well (the feature that adds the data pipeline designer), with Workflows and
   Deployment already on.
3. Prepare the evidence file `first-aid-certificate.pdf` (any one-page PDF the lane makes itself, with only fake
   names) and the seed of `shots.md`.
4. Record `03-types` and `04-course`; off camera, enroll Jamie Chen in Data Privacy Essentials and complete it;
   then `05-learner`, `06-review`, `07-certifications`, `08-automation`.

What the recording session did:

- Site: the learning site of the batch, with the six people and five courses from the earlier videos. Made off camera before recording: the data pipeline **Import external learning** (a Read a media file source on a CSV with the fields `UserId`, `Title`, `Provider`, `Credits`, `CompletedOn`; not run), the empty workflow type **Credits automation**, the deployment plan **Learning setup**, and the evidence file `first-aid-certificate.pdf`.
- Data Privacy Essentials has no lessons, so `jamie.chen`'s enrollment in it is marked completed off camera from the enrollment page (**Mark completed**, with a reason); the course awards 3 CPD hours, so she holds them when `05-learner` starts. In this site Workplace Safety Basics awards no credits, so the list shows one entry before the external learning is accepted (the shots expected a second one).
- The first event of the workflow, and the moving of the new pipeline step next to the source and its connection, are done off camera; the rest is on camera.
- `cert-2`: the review card of a flagged enrollment could not be produced (the quiz is not part of the course outline, so there is no attempt to void). The step shows **Learning**, **Enrollments** with the status list open and **Needs review** chosen, which lists nothing, and the narration says what the Needs review card offers.
- Native drop-down lists are not drawn by the capture; their choices are named in the narration.
- Narration changed where the screen differs: `cert-2` (it says the Enrollments list can show the enrollments under review, and that the Needs review card can take back the credits).
- On screen: the button text on the take-back confirmation reads "the 1 credits", the credit amounts on My Education Credits print the credit type name ("3 CPD Hours") and the menu is Access Control, Roles (not Security).

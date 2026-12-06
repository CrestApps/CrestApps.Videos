# Enrollments: Approve, Suspend, Extend and Complete

**Feature:** `CrestApps.OrchardCore.Learning`

The changes a training manager makes to an enrollment on its page: approving or rejecting a request to enroll,
suspending, reactivating and withdrawing, changing the access end and the due date, marking a single item complete,
approving a completion for a course that needs staff approval, completing a course by hand, and clearing a review
after a result changed. Enrolling and reading an enrollment are the `learning-enrollments` video. The video shows the
admin only: no code or configuration files. The title, description and tags YouTube shows are in `video.json`; the
shot list is in `shots.md`.

## Recording it again

Recorded on the site of batch `2-12-learning-enrollment-and-learners`, from its `seeded` snapshot (see `shots.md`, "Seed
data"), with fake data only, so it needs no mask script.

1. `restore seeded` (the six enrollments of `shots.md`), `startsite`, and turn on **Audit Trail**
   (`OrchardCore.AuditTrail`) under Tools, Features. `snap seeded-audit`.
2. Record, in this order and each from the state the one before left: `03-approve` (Sofia Reyes's request for Forklift
   Operation is approved), `04-status` (Jamie Chen's enrollment is suspended and made active again; the clip ends on
   Tools, Audit Trail, which lists the two events), `05-dates` (Daniel Okafor's Workplace Safety Basics gets an access
   end and a due date), `06-complete` (`admin` marks **Lifting Safely** complete for Jamie Chen; the clip then signs
   in off camera as `priya.patel`, an Instructor, because only the course staff may press **Approve the Completion** on
   Daniel Okafor's Forklift Operation, and ends on Jamie Chen's status form with **Mark completed** chosen but not
   sent), `07-review`.
3. `07-review` needs an enrollment flagged for review, which only a quiz regrade can raise; the clip shows the **Needs
   review** filter with its empty list and the card is only described.
4. `restore seeded` afterwards.


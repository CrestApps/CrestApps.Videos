# Learning: Course Seats for Business Accounts

**Feature:** `CrestApps.OrchardCore.Learning.Commerce`

Why a business buys seats instead of single enrollments, how a seat product, the account's pool of seats and the
Course seats page fit together, and how to use them: make a course grant seats, buy seats as an admin of a business
account, give a seat to a member, see their progress, invite someone by e-mail, take a seat back, and see what a
refund does. It ends with the seat workflow events, the Give Course Seat task and the Report Builder data sets.
Selling a course to one buyer is the `learning-selling-courses` video. The video shows the admin and the storefront
only: no code or configuration files. The title, description and tags YouTube shows are in `video.json`; the shot
list is in `shots.md`.

## Recording it again

Recorded on the store site of `learning-selling-courses`, after it, with fake data only.

1. The site and features of `learning-selling-courses` (Online store recipe, **Learning setup**, **Learning
   Commerce**, **Learning Paths**, **Test payments**), plus **Workflows** (`OrchardCore.Workflows`) and **Report
   Builder** (`CrestApps.OrchardCore.Reports.Builder`).
2. Seed the data of `shots.md`, "Seed data": the user `nora.blake`, and the account **Fabrikam Supply** with Nora as
   Admin and Sofia Reyes and Daniel Okafor as members.
3. Snapshot, narrate, and record the clips in order: `03-sell`, `04-buy`, `05-give`, `06-invite`, `07-after`.
   The pool that `07-after` shows as Refunded comes from a second order that is canceled off camera.

The recording session completes this section with what it actually did.

What the recording session did:

- The site is the store of `learning-selling-courses` before its price and grants were made, with a default currency on
  the Course and Learning Path product settings and **Bank transfer** on (Settings, Pay Later), because a store with no
  payment provider offers only the unconfigured card method. The seed above was made through the pages: the account
  **Fabrikam Supply** (Nora Blake admin, Sofia Reyes and Daniel Okafor members), **Workflows** and **Report Builder**
  turned on.
- Orders are paid by bank transfer, so in `buy-3` and in the second order of `07-after` the administrator marks the
  transaction as paid off camera. The second order is canceled with **Refund everything paid** unticked (an offline
  payment cannot be refunded online); the pool then shows **Refunded** on the Course seats page and its seats (Daniel's
  too) are taken back, so the card has no rows.
- The seat count and a person's row are right after the page reloads. The select lists user names (`sofia.reyes`).
- The workflow designer has no **Add Event** and **Add Task** buttons: events and tasks are in one list on the left,
  grouped by category (**Learning**); a click on the group opens it and an item is dragged to the canvas, which opens its
  editor. The narration does not name the buttons, so it holds.
- The invitation e-mail is not sent (dead proxy), but the invite succeeds and the row is listed. The workflow and the
  report draft are never saved or published.
- Possible bugs: user names instead of names on the Course seats page; "Licence" spelling; **Give Course Seat** asks for
  raw ids; the notification text says "My courses" while the page is **My learning**; the page title is "Course seats"
  in the account frame and "Course Seats" in the breadcrumb.

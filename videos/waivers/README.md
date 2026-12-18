# Waivers and Consent Forms

**Feature:** `CrestApps.OrchardCore.Waivers`

Why waivers, and how documents, signatures and **My waivers** fit together; adding a waiver (**General**, **Signing**
with the ways to sign, the guardian option and **Signed again**, **Text**); signing it for yourself from **My waivers**;
signing as a parent for a child with **Sign for someone in my care**, which walks through each document the child
needs; publishing another version with **Everyone signs the new version again** and **What changed**, and the
**Versions** card; the **Signed waivers** list with its badges (**Counts**, **Older version**, **Expired**), filters
and the signature page; withdrawing a signature; and retiring a signed document that can't be deleted. Admin and
front-end screens only: no code, recipes or configuration on screen.

## Recording it again

Fake data only (Contoso, Jamie Chen, Noah Chen, Priya Patel, Marcus Hill, `name@example.com`). No outside service.

1. Site: setup recipe **Blank** (site name **Contoso**, time zone America/New_York), user `admin`, Blue admin
   scheme, TheTheme on the front end. The batch site of `3-01-waivers-attachments` (shared with `attachments`).
   Code: CrestApps.OrchardCore `f7028ac5ca` (main, 17 December 2026).
2. Feature: **Waivers and Consent Forms** (`CrestApps.OrchardCore.Waivers`).
3. Seed (see `shots.md`): users `jamie`, `priya`, `marcus`; the document **Media consent** (made in the admin, off
   camera); Priya's signature of it (signed as `priya` on the site); Marcus's expired signature (one Import JSON
   recipe, off camera). `snap seeded`.
4. Clips in order: `03-add` (admin), `04-self` and `05-care` (`jamie`, front end), `06-version` (admin, then one
   cut to `jamie`), `07-who` and `08-end` (admin). Chapters `01` and `02` are slides. Every clip changes data:
   restore `seeded` before each full take.


## Notes for the docs pull request

See `shots.md`, "Docs fixes": the user manual says registrations or check-ins can ask whether a person has signed;
nothing on `main` does that yet (the service exists, no screen uses it).

## What the recording session did

- Built a Blank site named Contoso (America/New_York), the Blue admin scheme, and turned on **The Default Theme**
  (TheTheme) as the front-end theme, which the Blank recipe leaves off. The Features page is now one form with
  switches, so **Waivers and Consent Forms** was turned on there (**Apply**, then **Apply and restart**).
- Seed, off camera: users `jamie`, `priya` and `marcus` (no role; every signed-in user may sign); the document
  **Media consent** (typed signatures only, guardians may sign, every 12 months); Priya's signature, signed as
  `priya` on the site; Marcus's expired signature (10 November 2025) from one Import JSON on **Deployment**. Snapshot
  `seeded`.
- Recorded all six clips in one run from `seeded`, in order, because each builds on the one before.
- What the screen showed that the storyboard did not say: after a signature the site goes straight on to the next
  document the person still needs, so in `04-self` the clip clicks **Cancel** on the Media consent page to come back
  to **My waivers**; in `05-care` the page that follows is Noah's Media consent, as the narration says.
- The drawn signature in `05-care` is made with the mouse on the signature box.
- **Older version** shows on both Liability waiver rows after version 2; the tooltips on the badges are not shown.

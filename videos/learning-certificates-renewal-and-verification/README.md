# Certificates: Print, Verify, Renew and Revoke

**Feature:** `CrestApps.OrchardCore.Learning.Certifications` (with `CrestApps.OrchardCore.Skills.IssuedCertificates`)

What happens after a certification path issues a certificate: the holder's My Certifications page, the printed
certificate, the public Verify a Certificate page, the Certificate Template that designs the print, renewal as a new
cycle and what lapsing means, and taking a certificate back by withdrawing it or from an enrollment under review.
Setting the path up is the `learning-certification-paths` video. The video shows the site only: no code or
configuration files. The title, description and tags YouTube shows are in `video.json`; the shot list is in
`shots.md`.

## Recording it again

Recorded right after `learning-certification-paths`, on the same site and from its end state, with fake data only.

1. The site, features and seed of `learning-certification-paths` (Jamie Chen holds `CFO-000001`, Marcus Hill is In
   progress), plus the **Background Tasks** feature to run the upkeep by hand.
2. Add the seed of `shots.md`, "Seed data": the certification type **Safety Awareness Card** with its path, Sofia
   Reyes and Daniel Okafor certified on it, the upkeep run that opens Sofia's renewal, and Daniel's voided quiz
   attempt.
3. Record the clips in order: `03-learner`, `04-verify`, `05-design`, `06-renewal` (complete Sofia's renewal
   course off camera between rnw-2 and rnw-3 as the shot list says), `07-revoke` last: it withdraws Jamie Chen's
   certificate.

What the recording session did:

- Site: the learning site of the batch, from the end of the certification-paths video, with **Background Tasks** switched on only to run **Learning certification upkeep** off camera. Made off camera before recording: the certification type **Safety Awareness Card** (Contoso, valid 1 month, certificates numbered with the prefix `SAC`, all three Earned Through Learning boxes ticked, requirements all of them, first certificate and renewal both Workplace Safety Basics, renewal opens 60 days before expiry, grace period 30 days, holders enrolled again when renewal opens); `sofia.reyes` and `daniel.okafor` certified on it; the upkeep run, which opened renewal for both and enrolled each in Workplace Safety Basics a second time. `marcus.hill` also holds a Safety Awareness Card (he had completed the course before the path existed), so he shows as Certified on that path.
- A certificate lasts one month and was issued today, so the "Valid until" date of Sofia's second certificate is the same as the first one's; the narration of `rnw-3` does not name a date. Her second enrollment is completed off camera with the same requests the learner's pages send.
- The printed certificate opens in a PDF viewer. The capture cannot draw a viewer tab, so on camera the cursor goes to **Certificate** (and to **Preview a Certificate**), the click and the loading of the viewer happen off camera, and the viewer is shown as a still picture of what the tab displays, for the length of the narration.
- The native color picker and drop-down lists are not drawn by the capture: **Accent color** is set to a blue by script after a click on the field, and the choices of the lists are named in the narration only.
- `rev-3`: the review card of a flagged enrollment could not be produced (the quiz is not part of the course outline, so there is no attempt to void). The step shows **Learning**, **Enrollments** with the status list open and **Needs review** chosen, which lists nothing, and the narration says what the flagged enrollment offers.
- Narration changed where the screen differs: `rev-3` (it says the Enrollments list can filter by Needs review, and that the flagged enrollment has the card with Revoke the certificate).
- On screen, certificate numbers have no dash (`CFO000001`, `SAC000001`), the Holder is the user name (`jamie.chen`), and the verification result shows **Revoked** with **Revoked on** for a withdrawn certificate.

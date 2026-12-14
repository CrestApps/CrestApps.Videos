# Skills: Issued Certificates

**Feature:** `CrestApps.OrchardCore.Skills.IssuedCertificates`

What the Skills: Issued Certificates feature adds: the Issued Certificates card of a certification type (numbering,
number prefix, certificate template, preview), the Certificate Template content type, the Certificate and Verification
Page buttons of an issued certificate under Content, Certificates, the public Verify a Certificate page with its
Valid, Expired and Revoked states, withdrawing an issued certificate, and the workflow and webhook events for issued,
renewed and revoked certificates. Recording certificates by hand is the `workforce-skills-and-certifications` video.
The video shows the admin and the public page only: no code or configuration files. The title, description and tags
YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (the company Contoso and made-up people), so it needs no mask script. No outside service is used (the
webhook's address is never reached).

1. Shared site of batch 2-24 (see `shots.md`, "Site"): `newsite staffai Blank`, site name **Contoso**, SQLite, user
   `admin`, Blue admin scheme. Code: CrestApps.OrchardCore `de69f2ee7`.
2. Enable the features of `shots.md`; for this video **Skills**, **Skills: Issued Certificates**, **Workflows** and
   **Webhooks** matter.
3. Add the users `priya`, `sofia`, `jamie` and `marcus`, then import `seed.recipe.json` (teams, staff, the
   certification types First aid and Gas safety, skills, and the issued certificates FA-000001 and FA-000002 with
   their verification codes). Add the webhook **Training records** by hand. `snap seeded`.
4. Narrate, and record the clips in order: `03-numbering`, `04-template`, `05-list`, `06-verify`, `07-withdraw`,
   `08-automation`. The verification page is recorded in a browser context that is not signed in.

The recording session completes this section with what it actually did.

## What the recording session did

- Started from the shared batch 2-24 site: a fresh Blank site (Contoso, Blue admin scheme, The Default Theme on the front end, time zone America/Los_Angeles) with Staff, Teams, Skills, Skills: Issued Certificates, Workflows and Webhooks on. The four users and the one seed recipe were imported once, then the webhook **Training records**; `restore seeded` ran before this video. The site's **Base URL** is set to `https://contoso.example.com` so the address printed on a certificate is not a localhost one.
- The seed holds the two certificates the site issued, with fixed verification codes: Jamie Chen FA-000001 (valid) and Sofia Reyes FA-000002 (expired). Nothing on this site issues a certificate, so they come from the recipe.
- The printed certificate is a PDF opened in a new tab, and the recording browser cannot draw a PDF. The recorder fetches the real PDF from the site, draws its first page to a picture and shows that picture on the grey of a PDF viewer in the new tab. What is on the page is the real certificate of the site.
- The public verification page is recorded signed out: the sign-in cookies are dropped off camera and the page is opened again, so the cut hides it.
- The webhook **Training records** starts with **Every event**: the site refuses a webhook with no event, so the clip first clears that box, then ticks **Certificate issued** and **Certificate revoked** and points at **Certificate renewed**.
- The workflow **Send the certificate** is created off camera, and the clip starts in its designer.
- The clips run in order on one copy of the site: the template made in `04-template` is the one the later clips print, and `07-withdraw` withdraws Jamie Chen's certificate.

# Messaging: Email Sending Limits and Suppressions

**Feature:** `CrestApps.OrchardCore.Omnichannel.Messaging.Email`

How an email address of the messaging workspace sends at volume without being blocked: the **Sending limits** of the Email card (per hour, per day, per receiving domain, seconds between emails), **Warm up this address**, **Sending health, last 7 days**, pauses and **Resume bulk sending when I save**, the unsubscribe link and why bulk mail needs the address's own SMTP server, a broadcast by email with its **Sent**, **Queued**, **Failed** and **Skipped** counts, and the **Email Suppressions** list with **Add an Address** and **Remove**. The video shows the admin only: no code or configuration files.

## Recording it again

Site: the site of `messaging-email-setup` (`restore email-ready`): Blank recipe, **Contoso**, **Email Messaging Channel**. Behind the dead proxy: no email provider is contacted.

Seed data: a second address **Contoso News** (`news@example.com`) that sends through its own SMTP server `smtp.example.com` (which does not exist), the contacts **Jamie Chen**, **Dana Brooks** and **Morgan Lee** (marked **Do not email**), and four suppressed addresses imported with a recipe (one per reason). The values are in `shots.md` of the content package. Copy `App_Data` aside after seeding (`snap email-limits`).

Clips, in order: `03-limits`, `04-health`, `05-unsubscribe`, `06-broadcast`, `07-suppressions`. The paused address and the unsubscribe page are slides. The broadcast's emails stay queued on this site, and one recipient is skipped.

## What the recording session did

- The site is the Blank-recipe site left by `messaging-email-setup` (queue **Support**, address **Contoso Support**, entry point **Support email**) with **Deployment** enabled.
- Seed (off camera): the send-only address **Contoso News** (`news@example.com`) on its own SMTP server `smtp.example.com`, port 587, STARTTLS, no user name and no password, **Default subject** `News from Contoso`; the contacts Jamie Chen, Dana Brooks and Morgan Lee (an **Email Address** each, **Do not email** ticked on Morgan Lee after turning on **Use Do not email** in the Omnichannel Contact part settings); the deployment plan **Contoso settings** with no steps; and the four suppressions of `shots.md`, imported with the Import JSON page.
- The server `smtp.example.com` does not exist, so nothing leaves the machine. The broadcast list shows the counts of the first pass after about a minute: the status reads **Sending**, **Queued** 2 and **Failed** 1 (no **Skipped** badge appeared although Morgan Lee is marked **Do not email**: the badge only shows above zero). `06-broadcast` waits for those counts off camera.
- The clips run in one pass on the same site: `03-limits` saves the limits and warm-up, so the health panel in `04-health` and `05-unsubscribe` reads **Warming up: 50 today**. `07-suppressions` shows the plan step added but never executes or downloads it.
- Narration changed: `bro-1` now also says the name, the recipients, the subject and the message are filled in, so the narration covers the typing.

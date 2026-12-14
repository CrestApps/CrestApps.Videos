# Messaging: Email in the Inbox

**Feature:** `CrestApps.OrchardCore.Omnichannel.Messaging.Email`

How an agent works email in the messaging inbox: the **Channel** filter and the envelope tab, the **Customer** card, the subject on each message, **Show quoted text**, attachments, the **Automatic message** badge, replying with a **Subject**, a canned response, a file and Ctrl+Enter, the delivery status, and **New Conversation** from an email address. Claiming, transferring, closing, favorites and notices are in `messaging-inbox`. The video shows the admin only: no code or configuration files.

## Recording it again

Site: the site of `messaging-email-setup` (`restore email-ready`): Blank recipe, **Contoso**, **Email Messaging Channel**, the queue **Support**, the address **Contoso Support** (`support@example.com`, receiving by webhook) and the entry point **Support email** without auto-replies. Enable **SMS Messaging Channel** off camera too (no provider, no number), so the inbox filter menu shows its **Channel** section. Behind the dead proxy: no email provider is contacted.

Seed data: the contacts **Jamie Chen** and **Dana Brooks**, the template **Return policy**, and four incoming emails posted off camera to the site's own inbound email webhook (`POST /api/omnichannel/email/inbound/json?key=...`, the key from Settings, Communication, Email, **Inbound Email**): one from an unknown sender, one automatic reply, one with a PDF and a picture, and one reply that quotes the earlier email. The payloads are in `shots.md` of the content package. Copy `App_Data` aside after seeding (`snap email-inbox`).

Clips, in order: `03-find`, `04-read`, `05-reply` (claims and answers Jamie Chen's conversation), `06-compose` (starts an email to Dana Brooks). The reply's delivery status shows what the site shows without an email provider.

## What the recording session did

- The site is the Blank-recipe site of `messaging-email-setup` after its last clip (queues **Support** and **Sales**, **Office hours**, the email address **Contoso Support** and the entry point **Support email**), with the **SMS Messaging Channel** feature enabled so that the **Channel** section shows in the inbox filter menu. No SMS provider, number or address was added.
- Seed (off camera): the contacts Jamie Chen and Dana Brooks (an **Email Address** each), the template **Return policy**, the entry point's **Auto-reply** and **Closed auto-reply** cleared and **Business hours** set to **Always open**, and the four incoming emails posted to the JSON inbound webhook (Alex Rivera, Dana Brooks' out-of-office reply with the `Auto-Submitted` header, and Jamie Chen's two emails, the first with `invoice-1042.pdf` and `damaged-box.png`). The files are made-up (one-page PDF, a drawn picture).
- So that **Send** works without a mail server, the site's SMTP provider is on with **Delivery method** = **Specified pickup directory** (mail is written to files and never leaves the machine). That page is never shown. The reply's status therefore shows **Sent** a moment after **Queued**.
- Each clip is recorded from the same snapshot (`email-inbox`), so Jamie's conversation is unclaimed at the start of `05-reply`.
- Possible bugs: none seen. The attach button is labelled **Attach files** while its picture-only form says **Attach Pictures** (title case), as `shots.md` notes.

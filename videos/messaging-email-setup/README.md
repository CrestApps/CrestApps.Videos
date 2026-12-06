# Messaging: Setting Up the Email Channel

**Feature:** `CrestApps.OrchardCore.Omnichannel.Messaging.Email`

Why email belongs in the messaging workspace, and the setup from a fresh site: the **Email Messaging Channel** feature, the **Inbound Email** tab of Settings, Communication, Email (webhook key, inbound webhook addresses, bounce and complaint webhooks), an email address under Omnichannel Addresses with its **Email** card (sender name, **Send through**, **Test Connection**, default subject, signature, **Receive mail by** a webhook or the mailbox), and an email entry point that routes the address to a queue with an auto-reply and business hours. Sending limits and the suppression list, the inbox and AI automation have their own videos. The video shows the admin only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy. No email provider is contacted.

Before recording: enable **Contact Center Queues**, **Contact Center Inbound Entry Points**, **Contact Center Agent Entitlements** and **Contact Center Business Hours**, run the recipe **Omnichannel CRM starter**, add the queues **Support** and **Sales**, the business hours **Office hours**, an agent entitlement for `admin` on both queues, and the users Priya Patel and Marcus Hill. **Email Messaging Channel** is enabled on camera. Copy `App_Data` aside (`snap email-base`).

Clips, in order: `03-feature`, `04-webhooks`, `05-address`, `06-receiving`, `07-entry-point`. The address **Contoso Support** (`support@example.com`) and the entry point **Support email** are made on camera; the SMTP and IMAP fields are filled to show them and switched back before saving. Keep the site after the last take (`snap email-ready`): the other videos of the batch start from it. The exact values are in `shots.md` of the content package.

## What the recording session did

- The queues **Support** and **Sales** and the business hours **Office hours** (Monday to Friday, 9:00 to 17:00) were made off camera before recording; the entitlement for `admin` is not needed by this video.
- Priya Patel and Marcus Hill were made as the users `priya.patel` and `marcus.hill` (the role **Agent** was added for them).
- **Email Messaging Channel** is enabled on camera; the Email capability is ticked by default on a new address, so it is unticked and ticked again to show it.
- `ent-1` narration changed: with only the email channel on, **Add inbound entry point** opens the email form at once (no kind to choose).
- The SMTP and IMAP fields are typed to show them, **Test Connection** gives the "mail server could not be reached" answer (nothing is contacted), and the fields are put back before saving.
- Possible bugs: the **Auto-reply** hint of an email entry point talks about "numbers"; with one channel the kind step is skipped.

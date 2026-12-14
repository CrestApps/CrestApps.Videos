# Omnichannel AI Email Automation

**Feature:** CrestApps.OrchardCore.Omnichannel.Email

How an AI profile works the email channel: enabling **Email Omnichannel Automation**, creating a profile from the
**Customer care by email** starting point (the **Opening message** whose first line becomes the subject, and the
**About the business** facts), routing an email entry point to an **AI agent** and reviewing the AI's answer with
**Review AI Conversation**, an **Automatic** activity load on the **Email** channel with its **Address**,
**Re-engagement** and **Business hours**, and the safeguards around automated replies (no tools but the handoff,
automatic mail, unsubscribe requests, five emails an hour, dispositions from the inbound subject). The video shows the
admin only: no code or configuration files.

## Recording it again

- Site: the batch `2-19-messaging-email` site, restored to `email-ready` (after `messaging-email-setup`, before the
  inbox seed). Azure OpenAI connection on (chat deployment).
- Features: AI Chat (`CrestApps.OrchardCore.AI.Chat`) and SMTP (`OrchardCore.Email.Smtp`) off camera; Email
  Omnichannel Automation (`CrestApps.OrchardCore.Omnichannel.Email`) on camera.
- Settings: Email settings with the SMTP provider on **Specified pickup directory** (`/`), so the AI's replies are
  "sent" to files in `App_Data` and kept in the transcript. Entry point **Support email** always open, without
  auto-replies.
- Seed: contact Jamie Chen (`jamie.chen@example.com`), campaign Spring Check-In, cadence Gentle follow-up, outbound
  subject Check-In Email; the customer's email is posted to the site's JSON email webhook after `ai-1`.
- Clips, in order: `03-profile`, `04-entry-point` (post the email after `ai-1`, wait a minute before `ai-3`),
  `05-load`. Chapters `01`, `02`, `06`, `07` are slides.

## What the recording session did

- The site is the Blank-recipe site left by `messaging-email-setup` (`email-ready`: queues, address **Contoso Support**, entry point **Support email**), not the site of `messaging-email-inbox`.
- Seed (off camera): **AI Chat**, **Azure OpenAI Chat** (the live connection of the site) and **SMTP** enabled, with `gpt-4.1-mini` as the default utility deployment; the SMTP provider is the default and sends through a pickup directory, so the AI's email is delivered to a file and never leaves the machine (that page is never shown); the contact Jamie Chen with an **Email Address**; the campaign **Spring Check-In**; the cadence **Gentle follow-up** (one defined message two days later); the content type **Check-In Email** with the Omnichannel Subject part (outbound, default campaign **Spring Check-In**); the entry point's **Auto-reply** and **Closed auto-reply** cleared and **Business hours** left on **Always open**.
- Also seeded, because an AI conversation only appears under **Completed Activities** once it ends with a disposition: the disposition **Resolved**, and the inbound subject **Email Enquiry** (Omnichannel Subject part: **Direction** Inbound, **Channel** Email, **Address** Contoso Support) with a **Finish** action for **Resolved**. Without an inbound subject the AI answers but the conversation never completes, so **Review AI Conversation** is not offered.
- **Email Omnichannel Automation** is enabled on camera in `pro-1`; no dependency dialog appears because the AI features it builds on are already on. The narration of `pro-1` says so.
- Between `ai-1` and `ai-3` the recorder posts Jamie's email ("Returning a kettle") to the site's JSON inbound webhook, waits for the AI's answer (the email file written to the pickup directory), posts his thanks ("Thanks, that is all I needed"), and waits for the conversation to complete. Those waits are cut out of the video. The AI's answer on screen is real.
- On `05-load` the load also needs **Record type** (Contact), which `shots.md` did not list; the recording picks it just before **Save**.

# Shot list: Omnichannel AI Email Automation

Written against `C:\cavideo\r4\oc-main` (CrestApps.OrchardCore `de69f2ee7`). Module paths are relative to `src/Modules/`.
This is the last video of batch `2-19-messaging-email`: it starts from the snapshot `email-ready` that
`messaging-email-setup` leaves (address **Contoso Support** and entry point **Support email**), **not** from the site
after `messaging-email-inbox` (Jamie Chen's open conversation there would send his email to people, see `ai-4`).

## Site

- `restore email-ready`. Blank recipe, site name **Contoso**, Blue admin scheme, the live Azure OpenAI connection
  (chat deployment) that `newsite` copies: the AI answer on screen is real.
- Already on from the setup video: Contact Center Queues, Inbound Entry Points, Agent Entitlements, Business Hours,
  Omnichannel Management and the CRM (recipe **Omnichannel CRM starter**), **Email Messaging Channel**
  (`CrestApps.OrchardCore.Omnichannel.Messaging.Email`).
- Enable **before** recording (off camera): **AI Chat** (`CrestApps.OrchardCore.AI.Chat`, so **Review AI
  Conversation** opens the chat transcript page) and **SMTP** (`OrchardCore.Email.Smtp`).
- **Not** enabled before recording: **Email Omnichannel Automation** (`CrestApps.OrchardCore.Omnichannel.Email`). It is
  enabled on camera in `pro-1`. Take 1 is the only take that shows the switch; for retakes, `snap ai-feature` after
  `pro-1` and record the rest from there.
- **Sending without a mail server.** The AI's reply is recorded in the transcript **only when its email is sent**
  (`Core/CrestApps.OrchardCore.Omnichannel.Automation.Core/AutomatedConversationHandler.cs`: a refused or failed send
  keeps no reply). So, off camera, open **Configuration, Settings, Email** (Settings, Communication, Email in the
  setup video), turn on the **SMTP** provider with **Delivery method** = **Specified pickup directory** and **Pickup
  directory location** = `/`, sender `support@example.com`, and make SMTP the default provider. Mail is then written
  as files under the site's `App_Data\Sites\Default\Emails` and never leaves the machine. Never show this page.
  The address **Contoso Support** keeps **Send through** = **Orchard Core email service**.
- Entry point **Support email**: before the take, clear **Auto-reply** and **Closed auto-reply** and set **Business
  hours** to **Always open** (the AI answers only while the entry point is open).

## Seed data (off camera, after `restore email-ready`, then `snap ai-seeded`)

| Record | Values |
| --- | --- |
| Contact (Content, New, Contact) | **Jamie Chen**: First name `Jamie`, Last name `Chen`; under **Contact Methods** an **Email Address** `jamie.chen@example.com` |
| Business hours | **Office hours** (from the setup video's seed): Monday to Friday, 9:00 to 17:00 |
| Campaign (Interaction Center, Management, Campaigns) | **Spring Check-In** |
| Cadence (Interaction Center, Management, Cadences) | **Gentle follow-up**: one email step two days after no answer (fill in the editor as its hints say; it is only picked, never run) |
| Subject (Interaction Center, Management, Subject Flows, **Add Subject**) | content type **Check-In Email** with the **Omnichannel Subject** part, **Direction** = Outbound, **Default campaign** = Spring Check-In (`Views/OmnichannelSubjectPartSettings.Edit.cshtml`) |
| AI profile | made on camera in `03-profile`: **Contoso customer care** from the starting point **Customer care by email** |

Facts typed into **About the business** in `pro-4` (replace the bracketed lines of the template):

- Business name: Contoso
- What the business offers: kitchen appliances, sold online
- Hours: Monday to Friday, 9:00 to 17:00
- How customers can reach the team: support@example.com or 555-0100
- Answers to common questions: Returns are free within 30 days of delivery; reply with the order number and we send a
  prepaid return label.

The customer's email (posted off camera between `ai-1` and `ai-2`, through the site's own JSON webhook exactly as
`messaging-email-inbox/shots.md` "Incoming email" does: `POST /api/omnichannel/email/inbound/json?key=<key>`, with its
own `messageId`):

- from `Jamie Chen <jamie.chen@example.com>`, to `support@example.com`, subject `Returning a kettle`, messageId
  `<ai-1@mail.example.com>`, text: `Hi, the kettle I ordered last week is the wrong colour. Can I send it back? Order
  2087. Jamie`

Wait about a minute (15 seconds of settle, then the AI call) and check the activity has **Review AI Conversation**
before recording `ai-3`. If it does not appear, see Verify on screen.

## Per clip, per step

### `03-profile`

Sources: `CrestApps.OrchardCore.Omnichannel.Email/Manifest.cs`, `CrestApps.OrchardCore.AI/Views/Profiles/Index.cshtml`,
`CrestApps.OrchardCore.AI/Views/Profiles/_NewProfileModal.cshtml`, `CrestApps.OrchardCore.AI/Views/AIProfileInteractionFields.Edit.cshtml`,
`CrestApps.OrchardCore.Omnichannel.Email/Templates/Profiles/email-customer-care.md`.

| Step | Action | End frame |
| --- | --- | --- |
| `pro-1` | Tools, Features; filter `Email Omnichannel`; click **Enable** on **Email Omnichannel Automation** (category Contact Center) and confirm the dependencies dialog. | The feature enabled. |
| `pro-2` | Artificial Intelligence, Profiles; **Add Profile**. In the **New AI Profile** window click the category **Email** on the left: two cards, **Qualify leads by email** and **Customer care by email**. Click **Start** on **Customer care by email**. | The New Profile page. |
| `pro-3` | Title `Contoso customer care`; pick the chat deployment. Scroll to **Start the conversation automatically** (ticked) and the **Opening message**; highlight its first line `Subject: Following up on your request`. Save. | The saved profile. |
| `pro-4` | Edit the profile; in the instructions scroll to **About the business**; replace the bracketed lines with the facts above. Save. | The filled-in section. |

### `04-entry-point`

Sources: `CrestApps.OrchardCore.ContactCenter/Views/EntryPoints/Edit.cshtml`,
`CrestApps.OrchardCore.ContactCenter/Views/ContactCenterEntryPointRouting.Edit.cshtml`,
`CrestApps.OrchardCore.Omnichannel.Email/Views/EmailEntryPointAIAgent.Edit.cshtml`,
`CrestApps.OrchardCore.Omnichannel.Managements/Views/ContactNavigationAdmin.cshtml`,
`CrestApps.OrchardCore.Omnichannel.Managements/Views/Items/OmnichannelActivityContainer.Buttons.SummaryAdmin.cshtml`.

| Step | Action | End frame |
| --- | --- | --- |
| `ai-1` | Interaction Center, Management, Inbound Entry Points; edit **Support email**. On the **Routing** card set **Route to** = **AI agent**; the **AI agent** list appears: pick **Contoso customer care**; highlight its hint. Save. | Saved entry point. |
| `ai-2` | (Email posted off camera.) Hold on the saved entry point while the narration plays, or show Messaging, Inbox with no conversation for Jamie (the AI conversation stays out of the inbox). | Entry point or empty inbox. |
| `ai-3` | Open Jamie Chen's contact (the **Contacts** menu item of `Omnichannel.Managements/Services/AdminMenu.cs`); click **List Activities**; on the email activity click **Review AI Conversation**. Scroll the transcript: Jamie's email, then the AI's answer. | The AI's answer to Jamie. |
| `ai-4` | Back on the entry point editor: point at its **Business hours** field (`ContactCenterEntryPointHours.Edit.cshtml`) while "closed" is spoken; no change. | Entry point editor. |

### `05-load`

Sources: `CrestApps.OrchardCore.Omnichannel.Managements/Views/ActivityBatches/Index.cshtml`,
`CrestApps.OrchardCore.Omnichannel.Managements/Views/OmnichannelActivityBatchFields.Edit.cshtml`.

| Step | Action | End frame |
| --- | --- | --- |
| `load-1` | Interaction Center, Management, Load Activities; **Add Activity Load**; in **Available Activity Load Sources** choose **Automatic**. | The new load form. |
| `load-2` | Title `Spring check-in by email`; **Subject content type** = Check-In Email; **Campaign** = Spring Check-In; **AI profile** = Contoso customer care. Scroll: **Channel** = Email; **Address** = Contoso Support. | Channel and Address filled. |
| `load-3` | Scroll up to **Re-engagement** = Gentle follow-up and **Business hours** = Office hours; highlight the business hours hint. Save the load; do **not** load it. | The saved load in the list. |

Chapters `01`, `02`, `06` and `07` are slides; `00` and `99` are cards.

## Verify on screen

- `pro-2`: the window title **New AI Profile**, the category name **Email** in the list, and the **Start** button on
  each card. Whether **Start** opens the New Profile page with the deployment already chosen.
- `pro-3`: the field labels for the title and the chat deployment on the profile editor (not read in this pass).
- `ai-3`: that **Review AI Conversation** shows on the activity in **List Activities** (it shows when the activity has
  an AI profile and session) and that the transcript page shows both emails. If the AI's answer is missing, the send
  failed: check the SMTP pickup settings, the address's sending limits (a fresh address allows 50 emails on its first
  day) and that **Email Omnichannel Automation** was on before the email was posted.
- `ai-2`: whether Messaging, Inbox shows anything for Jamie (the docs say the AI conversation does not appear in the
  workspace unless it is handed over).
- `load-2`: that **Channel** lists **Email** and **Address** lists **Contoso Support** once Email is picked.
- `load-3`: the cadence editor's fields (Interaction Center, Management, Cadences) for the seed.
- **Email Omnichannel Automation**'s dependency dialog: the list of features it turns on (AI, AI Chat Core, Omnichannel
  Management, Email Messaging Channel, Contact Center Business Hours per `Manifest.cs`); `pro-1` names three of them.

## Docs fixes

- `src/CrestApps.Docs/docs/user-manual/automated-ai.md`: has "Let the AI answer incoming calls" and "Let the AI answer
  incoming texts" but no section for email. The code (`AutomatedEntryPointConversationStarter.cs`,
  `EmailEntryPointAIAgentDisplayDriver.cs`) works the same for email: add "Let the AI answer incoming email" with the
  **Customer care by email** starting point, **Route to** = **AI agent**, the inbound subject, and the same four cases
  where a person takes the email.
- `src/CrestApps.Docs/docs/omnichannel/email.md` "Automate email (AI)": says the AI "concludes with a disposition and
  hands the customer to a person"; on an entry point that is only true when an inbound **Email** subject is set up for
  the address (without one the AI has no dispositions and no handoff, `CreateConversationAsync`).
- Same page, line 64: "Create → Email" (already listed by `messaging-email-setup`).

## Possible bugs

- The **Allow the AI to hand off to a live agent** hint (`Views/OmnichannelSubjectAIHandoff.Edit.cshtml`) says "SMS
  threads move into the Messaging inbox" and names phone calls, but not email, although email handoffs work the same.
- The **Address** hint on Load Activities says "The number used to reach contacts" also for the Email channel (already
  listed by `messaging-email-setup`).
- An automated reply whose send fails leaves no trace in the transcript (only a log line), so an administrator who
  reviews the conversation sees the customer's email with no answer and no reason.

## Docs embeds

- `src/CrestApps.Docs/docs/omnichannel/email.md`: under the introduction (whole video), and on "Automate email (AI)"
  with chapters `04` to `06`.
- `src/CrestApps.Docs/docs/user-manual/automated-ai.md`: under the introduction, and on the new email section (see Docs
  fixes) with chapter `04`.

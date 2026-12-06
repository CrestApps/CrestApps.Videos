# Shot list: Messaging: setting up the email channel

Written against `C:\cavideo\r4\oc-main` (CrestApps.OrchardCore `de69f2ee7`). Module paths are relative to `src/Modules/`.
This is the first video of batch `2-19-messaging-email`; the three others start from the site this one leaves behind.

## Site

- Setup recipe **Blank**, site name **Contoso**, SQLite, user `admin`, Blue admin scheme, behind the dead proxy. No email
  provider is contacted: nothing in this video sends or receives a real email.
- Features enabled **before** recording (Tools, Features):
  - **Contact Center Queues** (`CrestApps.OrchardCore.ContactCenter.Queues`)
  - **Contact Center Inbound Entry Points** (`CrestApps.OrchardCore.ContactCenter.EntryPoints`)
  - **Contact Center Agent Entitlements** (`CrestApps.OrchardCore.ContactCenter.AgentEntitlements`)
  - **Contact Center Business Hours** (`CrestApps.OrchardCore.ContactCenter.BusinessHours`)
  - the recipe **Omnichannel CRM starter** (`OmnichannelCrmStarter`,
    `CrestApps.OrchardCore.Omnichannel.Managements/Recipes/omnichannel-crm-starter.recipe.json`), which enables
    Omnichannel Management and the CRM and adds the **Contact** and **Lead** types.
- **Not** enabled before recording: **Email Messaging Channel** (`CrestApps.OrchardCore.Omnichannel.Messaging.Email`).
  It is enabled on camera in `03-feature` (it brings Omnichannel Messaging Workspace, the provider webhook inbox, Consent
  and Orchard Core's Email feature). **Email Omnichannel Automation** (`CrestApps.OrchardCore.Omnichannel.Email`) stays
  off in this video, so **Route to** offers only **Queue** and **Specific agent**.
- Settings: none. Leave Settings, Communication, Email without a provider.
- `snap email-base` after seeding and before the first take; `restore email-base` before each full take. After the last
  good take, keep the site as it is (address and entry point made on camera) and `snap email-ready` for the other three
  videos of the batch.

## Seed data

| Record | Values |
| --- | --- |
| Queues (Interaction Center, Queues, **Add Queue**) | **Support**, **Sales** |
| Business hours (Content, Business Hours) | **Office hours**: Monday to Friday, 9:00 to 17:00 |
| Agent entitlement (Interaction Center, Agent entitlements) | `admin`: queues **Support** and **Sales** |
| Users | `priya` (Priya Patel, `priya.patel@example.com`) and `marcus` (Marcus Hill, `marcus.hill@example.com`), role **Agent** or any role with **Use the messaging workspace**, so the agent picker in `rcv-4` is not empty |
| Made on camera | Address **Contoso Support**, `support@example.com`; entry point **Support email** |

Values typed on camera:

| Field | Value |
| --- | --- |
| Name (address) | `Contoso Support` |
| Email address | `support@example.com` |
| Sender name | `Contoso Support` |
| SMTP server / port / security (shown, then switched back) | `smtp.example.com` / `587` / **STARTTLS** |
| SMTP user name / password (shown, then switched back) | `support@example.com` / any made-up text |
| Default subject | `A message from Contoso Support` |
| Signature | `Contoso Support` on one line, `support@example.com` on the next |
| IMAP server / port / security (shown, then switched back) | `imap.example.com` / `993` / **SSL/TLS** |
| Folder / Once received / On first connect | `INBOX` / **Mark it as read and move it to a folder**, `Processed` / `3` days |
| Entry point Name | `Support email` |
| Auto-reply | `Thanks for writing to Contoso. We answer within one business day.` |
| Closed auto-reply | `We are closed right now and will answer when we open.` |

The address is **saved** with **Send through** = **Orchard Core email service** and **Receive mail by** = **My email
provider posts it to a webhook** (the other videos seed incoming email through the JSON webhook). The SMTP and IMAP
fields are filled only to show them: switch back before saving, because a server name that does not exist would be
kept on the address and read every minute.

## Per clip, per step

### `01-why`, `02-how`, `08-use` (slides: `slides.py`, no recording)

### `03-feature` (admin: Tools, Features)

Source: `CrestApps.OrchardCore.Omnichannel.Messaging.Email/Manifest.cs`, `CrestApps.OrchardCore.Omnichannel.Email/Manifest.cs`

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `fea-1` | Open **Tools > Features**, type `email` in the search box. Point at **Email Messaging Channel**, click **Enable** and confirm. Then point at **Email Omnichannel Automation** without enabling it. | The feature list filtered on `email`, Email Messaging Channel enabled. |

### `04-webhooks` (admin: Settings, Communication, Email, tab **Inbound Email**; `/Admin/Settings/email`)

Source: `CrestApps.OrchardCore.Omnichannel.Messaging.Email/Views/EmailInboundSettings.Edit.cshtml`,
`Drivers/EmailInboundSettingsDisplayDriver.cs` (placed at `Content:10#Inbound Email`)

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `key-1` | Open **Settings > Communication > Email**, click the **Inbound Email** tab. The notice "Save this page to create the webhook key; the webhook addresses then show here." shows. Click **Save**, reopen the tab. | The Inbound Email tab with the two tables of webhook addresses. |
| `key-2` | Move the pointer down the first table (columns **Provider**, **Webhook address**), one row per format, named `sendgrid`, `mailgun`, `postmark`, `ses`, `mime`, `json` (`EmailChannelConstants.Providers`); each address is `<site>/api/omnichannel/email/inbound/<format>?key=...`. | The first table. |
| `key-3` | Scroll to **Bounce and complaint webhooks** and move down its table (five rows: `sendgrid`, `mailgun`, `postmark`, `ses`, `json`; addresses `.../api/omnichannel/email/events/<format>?key=...`). | The second table and its paragraph. |
| `key-4` | Point at **Create a new webhook key** (do not tick it), then at **Mailgun HTTP webhook signing key** and **Allowed Amazon SNS topics**. | The three fields at the bottom of the tab. |

The webhook addresses on screen end in `?key=...`: it is the throwaway key of this recording site, not a secret of any
provider. If the lane prefers, blur the key with the mask script; do not show a real key from another site.

### `05-address` (admin: Interaction Center, Management, Omnichannel Addresses)

Source: `CrestApps.OrchardCore.Omnichannel.Managements/Views/ChannelEndpoints/Index.cshtml`,
`Views/OmnichannelChannelEndpoint.Edit.cshtml`, `CrestApps.OrchardCore.Omnichannel.Messaging.Email/Views/EmailAddressSettings.Edit.cshtml`

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `adr-1` | Open **Interaction Center > Management > Omnichannel Addresses**, click **Add Address**. The window **What kind of address?** shows one card per kind (badge **Email** on the **Email address** card); click **Add** on **Email address**. | The page **New Email address** (title "New {0}", `Views/ChannelEndpoints/Create.cshtml`). |
| `adr-2` | Type the **Name** and the **Email address**. Under **Used for** tick **Email**; the **Email** card appears below. | The form with the Email card visible. |
| `adr-3` | In the Email card, heading **Sending**: type **Sender name**; open **Send through** and show the two choices **Orchard Core email service** and **The address's own SMTP server**. Leave it on Orchard Core email service for a moment so **Email provider** ("Use the site's default email provider") shows. | The Send through list open or just chosen. |
| `adr-4` | Choose **The address's own SMTP server**: fill **SMTP server**, the port, the security list (**Automatic**, **STARTTLS**, **SSL/TLS**, **None**), **SMTP user name**, **SMTP password**. Point at **Test Connection** (clicking it shows "The mail server could not be reached..." on this site: click it only if the lane wants that notice in the frame). Then switch **Send through** back to **Orchard Core email service**. | The SMTP fields with Test Connection. |
| `adr-5` | Type **Default subject** and **Signature** (hint "Added below every email this address sends."). Do not stop on **Sending limits**: that part of the card belongs to `messaging-email-sending-limits-and-suppressions`. | Default subject and Signature filled in. |

### `06-receiving` (same page, heading **Receiving** of the Email card)

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `rcv-1` | Scroll to **Receiving**. Open **Receive mail by**: **Not receiving (send only)**, **My email provider posts it to a webhook**, **Reading the mailbox (IMAP)**. Choose the webhook: the table of webhook addresses shows inside the card. | The webhook table inside the Email card. |
| `rcv-2` | Choose **Reading the mailbox (IMAP)**: fill **IMAP server**, port, security, **IMAP user name**, **IMAP password**; point at **Test Connection**. | The IMAP fields. |
| `rcv-3` | Point at **Folder**, **Once received** (choose **Mark it as read and move it to a folder**, type `Processed`), **On first connect** ("Receive unread mail from the last [3] days"). | The three mailbox options. |
| `rcv-4` | Point at **Trusted authentication server**. Switch **Receive mail by** back to **My email provider posts it to a webhook**. Scroll to the card with **Agents who send from this address**, open the picker and tick **Priya Patel**. Click **Save**. | The Omnichannel Addresses list with **Contoso Support**, `support@example.com`, type Email address. |

### `07-entry-point` (admin: Interaction Center, Management, Inbound Entry Points)

Source: `CrestApps.OrchardCore.ContactCenter/Views/EntryPoints/Index.cshtml`, `Views/ContactCenterEntryPointGeneral.Edit.cshtml`,
`Views/ContactCenterEntryPointRouting.Edit.cshtml`, `Views/ContactCenterEntryPointHours.Edit.cshtml`,
`CrestApps.OrchardCore.Omnichannel.Messaging/Views/MessagingEntryPoint.Edit.cshtml`, `MessagingEntryPointClosed.Edit.cshtml`

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `ent-1` | Open **Interaction Center > Management > Inbound Entry Points**, click **Add inbound entry point**. In **What does the entry point answer?** choose **Email** ("Answers email sent to its addresses..."). | The new email entry point form. |
| `ent-2` | Type the **Name**. Under **Addresses** pick **Contoso Support**. In the **Routing** card, **Route to**: show **Queue** and **Specific agent**, keep **Queue**; **Target queue**: **Support**. | Routing card with Queue and Support. |
| `ent-3` | Point at **Queue distribution**: **Shared pool (claim to own)** is its only choice on this site (**Routed (assign to an available agent)** needs the Omnichannel Messaging Routed Distribution feature, which stays off). Type the **Auto-reply**. | Queue distribution and Auto-reply. |
| `ent-4` | In the **Hours** card choose **Business hours**: **Office hours**, and type the **Closed auto-reply**. Click **Save**. | The entry point list with **Support email**, column **Answers**. |

## Verify on screen

- `fea-1`: the search word `email` also lists Orchard Core's own Email features; scroll so both CrestApps features are in view.
- `key-1`: whether the page must be reopened after **Save** for the tables to appear (the driver re-renders the editor after the update, so they should show at once). The tab label **Inbound Email** is set in `EmailInboundSettingsDisplayDriver` (`Content:10#Inbound Email`); check that Orchard Core's own email settings show as a tab beside it.
- `adr-1`: the page title after choosing the kind ("New Email address").
- `adr-4`: that **Test Connection** shows its result under the password ("The mail server could not be reached..." or similar on this site).
- `rcv-4`: the **Agents who send from this address** picker uses the user picker's **Staff** audience. If Priya Patel is not offered, give her a role that the Staff audience includes (see `staff-user-audiences`) before recording.
- `ent-2`: with Email Omnichannel Automation off, **Route to** has no **AI agent** choice (the option is added only by that feature).

Confirmed in the code (no need to check): the provider names in the tables are lowercase format names; **Port; 0 for the default** is the port box's tooltip; the agents picker sits in the same **Email** card (`MessagingLineEndpointDisplayDriver` places it on the capability's card name); the entry point list button reads **Add inbound entry point**, its window **What does the entry point answer?**, and the cards are **General**, **Routing** and **Hours**.

## Docs fixes

- `docs/user-manual/channel-endpoints.md`: "Add an address" describes only phone numbers. Add the **Email address** kind, the **Email** box under **Used for** and the **Email** card (Sending, Receiving), with a link to `omnichannel/email.md`.
- `docs/user-manual/messaging.md`: "Before you start (administrator)" lists only the SMS setup. Add the email channel: the feature, the address and the email entry point.
- `docs/omnichannel/email.md`, "Add an email address", step 4: says "**Inbound Entry Points**, then **Create** > **Email**"; the button is **Add inbound entry point** and the window asks **What does the entry point answer?**.
- `docs/omnichannel/email.md`, same section: "With **Auto** security"; the choice on screen is **Automatic**.

## Possible bugs

- `ContactCenter/Views/EntryPoints/Index.cshtml`: the title **Inbound entry points** and the button **Add inbound entry point** are sentence case; the menu item and the other admin lists are Title Case (**Inbound Entry Points**, **Add Address**).
- `Omnichannel.Messaging/Views/MessagingEntryPoint.Edit.cshtml`: the **Auto-reply** hint says "sent to a contact who writes to these numbers" on an email entry point too (the General card says **Addresses** for email).
- `Omnichannel.Messaging.Email/Views/EmailAddressSettings.Edit.cshtml` line 42: the warning under **Orchard Core email service** says bulk email "goes out without" the one-click unsubscribe header, but `EmailBulkSendCheck` refuses bulk mail from such an address (as `omnichannel/email.md` says). One of the two texts is out of date.

## Docs embeds

- `src/CrestApps.Docs/docs/omnichannel/email.md`: the whole video under the introduction; chapter `03` on "Enable the features"; chapters `05` and `06` on "Add an email address" and "Receive mail" (chapter `04` on the "Webhook" subsection); chapter `07` beside step 4 of "Add an email address".
- `src/CrestApps.Docs/docs/user-manual/channel-endpoints.md`: chapter `05` on "Add an address".
- `src/CrestApps.Docs/docs/user-manual/messaging.md`: the whole video on "Before you start (administrator)".

# Shot list: Messaging: email sending limits and suppressions

Written against `C:\cavideo\r4\oc-main` (CrestApps.OrchardCore `de69f2ee7`). Module paths are relative to `src/Modules/`.
Third video of batch `2-19-messaging-email`.

## Site

- Start from `restore email-ready` (the site `messaging-email-setup` leaves behind: Blank recipe, **Contoso**, user
  `admin`, Blue admin scheme, dead proxy, **Email Messaging Channel** `CrestApps.OrchardCore.Omnichannel.Messaging.Email`,
  queue **Support**, address **Contoso Support** `support@example.com`, entry point **Support email**, CRM starter).
  Recorded alone: seed those first as `messaging-email-setup/shots.md` lists them.
- **Deployment** (`OrchardCore.Deployment`) enabled, for `sup-5`.
- `admin` (Administrator) has **Send group messages** and **Manage omnichannel addresses**.
- No email provider is contacted. The bulk address below points at `smtp.example.com`, which does not exist: its
  emails stay **Queued** and are retried, then fail. That is what the broadcast list shows in `bro-2`.

## Seed data

| Record | Values |
| --- | --- |
| Address (Omnichannel Addresses, **Add Address**, Email address) | Name **Contoso News**, `news@example.com`, **Used for** Email; **Sender name** `Contoso News`; **Send through** **The address's own SMTP server**, **SMTP server** `smtp.example.com`, port `587`, **STARTTLS**, no user name and no password; **Default subject** `News from Contoso`; **Receive mail by** **Not receiving (send only)**; limits as saved by default |
| Contacts (Content, New, Contact; email under **Contact Methods**, **Email Address**) | **Jamie Chen** `jamie.chen@example.com`, **Dana Brooks** `dana.brooks@example.com` (both may already exist from `messaging-email-inbox`), **Morgan Lee** `morgan.lee@example.com` |
| Opt-out | On **Morgan Lee**, tick **Do not email** (Contact editor, **Communication preferences**; first tick **Use Do not email** in the settings of the Contact type's Omnichannel Contact part, Design, Content Definition, Contact), so the broadcast skips one person |
| Deployment plan (Tools, Deployments, Plans, **Add Deployment Plan**) | Name `Contoso settings`, no steps |
| Suppressions | Import the recipe below with the Import JSON page (`recipe`), off camera |

```json
{ "steps": [ { "name": "EmailSuppressions", "Suppressions": [
  { "Address": "old.address@example.com", "Reason": "HardBounce", "Detail": "5.1.1 User unknown" },
  { "Address": "full.mailbox@example.com", "Reason": "RepeatedSoftBounces", "Detail": "4.2.2 Mailbox full" },
  { "Address": "not.interested@example.com", "Reason": "Complaint", "Detail": "Reported as spam" },
  { "Address": "former.customer@example.com", "Reason": "Manual", "Detail": "Asked by phone not to be emailed" } ] } ] }
```

Values typed on camera:

| Field | Value |
| --- | --- |
| Emails per hour / Emails per day | `200` / `2000` (the saved defaults: leave them) |
| Emails per hour to one domain / Seconds between emails | `100` / `5` (defaults `0` / `2`) |
| Warm up this address / First day's emails | ticked / `50` (the default) |
| Broadcast Name / Subject / Message | `December news` / `Holiday opening hours` / `Our shop is open every day until December 24. We look forward to seeing you.` |
| Broadcast recipients | Jamie Chen, Dana Brooks, Morgan Lee |
| Add an Address | `wrong.person@example.com`, Note `Wrote to us by mistake` |

`snap email-limits` after seeding; `restore email-limits` before each full take.

## Per clip, per step

### `01-why`, `02-how`, `04-paused`, `05-optout`, `08-outside` (slides: `slides.py`, no recording)

`04-paused` is a slide because a pause needs a mail server's refusal or a week of bounces, which the recording site
cannot produce. `05-optout` is a slide: the e-mail preferences page has its own video (`email-preferences-page`).

### `03-limits` (admin: Interaction Center, Management, Omnichannel Addresses, edit **Contoso News**)

Source: `CrestApps.OrchardCore.Omnichannel.Messaging.Email/Views/EmailAddressSettings.Edit.cshtml` (lines 114 to 240)

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `lim-1` | Open **Interaction Center > Management > Omnichannel Addresses**, click **Edit** on **Contoso News**. Scroll the **Email** card to the heading **Sending limits** and its paragraph. | The Sending limits heading and fields. |
| `lim-2` | Point at **Emails per hour** (`200`) and **Emails per day** (`2000`), then type **Emails per hour to one domain** `100` and **Seconds between emails** `5`. | The four fields filled in. |
| `lim-3` | Hold on the paragraph under **Sending limits** ("...are held to these limits and wait their turn instead of failing..."). | The paragraph and the fields. |
| `lim-4` | Tick **Warm up this address**; **First day's emails** shows: type `50`. | Warm-up ticked with 50. |

### `04-health` (same page)

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `hlt-1` | Scroll to the panel **Sending health, last 7 days**: the badge, the line of counts ("... sent · ... bounced ..."), and "Last hour: ... Last 24 hours: ...". | The health panel. |
| `hlt-2` | Point at **Pause bulk sending when bounces or spam complaints run high** and its hint. Click **Save**. | The checkbox and hint, then the saved list. |

### `05-unsubscribe` (same page, reopened)

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `uns-1` | Edit **Contoso News** again. Point at **Add an unsubscribe link to bulk and campaign email** (ticked) and its hint. | The checkbox and hint. |
| `uns-2` | Scroll up to **Send through**: it reads **The address's own SMTP server**. Open the list and choose **Orchard Core email service**: the warning about the one-click unsubscribe header shows. Switch back and leave the page with **Cancel**. | The warning under Orchard Core email service. |

### `06-broadcast` (admin: Messaging, Broadcasts)

Source: `CrestApps.OrchardCore.Omnichannel.Messaging/Views/Broadcasts/Create.cshtml`, `BroadcastGeneral.Edit.cshtml`,
`BroadcastMessage.Edit.cshtml`, `BroadcastRecipients.Edit.cshtml`, `Views/Items/MessagingBroadcast.Progress.SummaryAdmin.cshtml`

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `bro-1` | Open **Messaging > Broadcasts**, click **New Broadcast**. Type the **Name**. Under **Send from** choose **Contoso News**: the **Subject** line appears above **Message**. Under **Recipients** pick the three contacts. Type the Subject and the Message. | The form filled in, with Subject. |
| `bro-2` | Click **Queue Broadcast**. On the list, highlight the row: **Channel** Email, **From**, **Status**, and the progress counts (**Recipients**, **Sent**, **Queued**, **Failed**, **Skipped**; hover Queued and Skipped for their tooltips). | The Broadcasts list with the row and its counts. |

Expected on this site: three recipients, Morgan Lee **Skipped** (opted out), two **Queued** (the server cannot be
reached), status **Queued** or **Sending**. Record what shows; if the counts differ (for example Failed instead of
Queued after the retries), keep the frame and leave the narration, which names all four counts.

### `07-suppressions` (admin: Interaction Center, Management, Email Suppressions)

Source: `CrestApps.OrchardCore.Omnichannel.Messaging.Email/Views/Suppressions/Index.cshtml`,
`Views/Items/EmailSuppression.DefaultTags.SummaryAdmin.cshtml`, `EmailSuppression.Buttons.SummaryAdmin.cshtml`,
`Controllers/SuppressionsController.cs`, and for `sup-5` `Views/Items/EmailSuppressionsDeploymentStep.Thumbnail.cshtml`, `.Summary.cshtml`

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `sup-1` | Open **Interaction Center > Management > Email Suppressions**. Highlight the paragraph at the top and the four rows. | The Email Suppressions list. |
| `sup-2` | Move down the reason badges (tooltip **Reason**) and the date badges (tooltip **Suppressed since**); in the Grid layout these are the columns **Address**, **Reason**, **Since**. The reasons: **Bounced**, **Kept bouncing**, **Spam complaint**, **Added by hand**. | The rows with their reasons. |
| `sup-3` | Click **Add an Address**. In the window, type the **Email address** and the **Note**, click **Suppress**. The row joins the list as **Added by hand**. | The list with five rows. |
| `sup-4` | On `wrong.person@example.com` click **Remove**: the confirmation **Remove From the List** asks "Send to ... again? Only take an address off when you know it works."; confirm. Then tick two rows to show the bulk action **Remove From the List** in the selection bar, and untick them. | The list with the bulk action shown. |
| `sup-5` | Open **Tools > Deployments > Plans**, open the plan **Contoso settings** (seeded), click **Add Step**, filter on `email`: the card **Email Suppression List** ("Exports every suppressed email address with its reason and detail, so another site stops sending to the same addresses.", category **Omnichannel**). Click **Add**; the plan shows the step with the badge **Every suppressed address**. Do not execute or download it. | The plan with the Email Suppression List step. |

## Verify on screen

- `lim-4`: **First day's emails** appears only when **Warm up this address** is ticked; after saving, the card says "Warming up since ...".
- `hlt-1`: which badge the health panel shows (**Healthy** expected with nothing sent, and **Warming up: 50 today** once warm-up is saved; `EmailSendingGovernor.GetHealthAsync` gives the panel to every saved address).
- `bro-1`: the button reads **New Broadcast**, and **Send to** (mailing lists) shows only with the Mailing Lists feature.
- `bro-2`: the status and the counts of the row on this site. The counts are icon badges with tooltips (**Recipients**, **Sent**, **Queued: ...**, **Failed**, **Skipped: ...**); Queued and Skipped show only when above zero.
- `sup-5`: the menu path **Tools > Deployments > Plans** and the **Add Step** button come from Orchard Core, not from this repository.
- `sup-2`: whether the list shows in the List layout (badges) or the Grid layout (columns **Address**, **Reason**, **Since**); the narration fits both.

Confirmed in the code: the defaults of a fresh address (200 an hour, 2,000 a day, 0 to one domain, 2 seconds, first
day 50, **Pause bulk sending when bounces or spam complaints run high** ticked, **Add an unsubscribe link to bulk and
campaign email** ticked); the health panel shows on every saved address; the warning text under **Orchard Core email
service**; the bulk action and the confirmation title **Remove From the List**; the broadcast statuses **Draft**,
**Queued**, **Sending**, **Completed**, **Failed**.

## Docs fixes

- `docs/user-manual/messaging.md`, "Broadcasts": does not say that an email address adds a **Subject**, that a broadcast by email needs an address with its own SMTP server, or where the suppression list is. Add them, with a link to `omnichannel/email.md#send-email-at-volume`.
- `docs/omnichannel/email.md`, "Sending health": the box is labelled **Resume bulk sending when I save** (the page says "ticks **Resume bulk sending**").
- No user-manual page describes **Email Suppressions**; `docs/omnichannel/email.md` is the only place. Add a section to `user-manual/messaging.md` (the list, the four reasons, **Add an Address**, **Remove**).

## Possible bugs

- `Omnichannel.Messaging.Email.Core` `EmailBulkSendCheck.cs` line 54: the refusal says "Give the address its own SMTP server under **Messaging > Email Addresses**". No such menu exists; addresses are under **Interaction Center > Management > Omnichannel Addresses**.
- `Omnichannel.Messaging.Email/Views/EmailAddressSettings.Edit.cshtml` line 42: the warning says bulk email from an address on Orchard Core's email service "goes out without" the unsubscribe header, but `EmailBulkSendCheck` refuses a broadcast or campaign from it. The warning should say bulk mail cannot be sent from the address.
- `Omnichannel.Managements/Views/OmnichannelActivityBatchFields.Edit.cshtml` line 217: the **Address** hint says "The number used to reach contacts" for every channel, email included.

## Docs embeds

- `src/CrestApps.Docs/docs/omnichannel/email.md`: the whole video at the top of "Send email at volume"; chapter `07` beside the "Suppression list" bullet; chapter `04` beside "Sending health".
- `src/CrestApps.Docs/docs/user-manual/messaging.md`: chapter `06` on "Broadcasts", with one sentence saying it shows a broadcast by email.

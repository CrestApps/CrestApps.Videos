# Mailing lists in Mailchimp

**Feature:** `CrestApps.OrchardCore.MailingLists.Mailchimp` (Mailing Lists Mailchimp (Preview))

The **Mailchimp** card under **Settings > Mailing Lists** (**API key secret**, **Server prefix**, **Test the
Connection**), a list's **Provider** card set to **Mailchimp**, and its **Mailchimp** card (**Audience**, **Tags**,
**Send the name in the FNAME and LNAME merge fields**, the merge field rows with **Create the Merge Field in
Mailchimp**, **Confirmation e-mail**, **Webhook** with **Register the Webhook**), then the sync states on the list and
on its members (**Syncing**, **Waiting for the provider**, **Not synced**, **Retry sync**). The site cannot reach
Mailchimp while recording: every step shows what the site shows without it (the settings, the error of the test, the
audience typed as an ID, the waiting states). The admin only; the secret's value is never shown.

## Recording it again

Setup recipe **OnlineStore**, site name **Contoso**; enable **Mailing Lists**, **Mailing Lists Mailchimp (Preview)**
(it turns on Secrets and the webhooks provider inbox) and **Mailing List Welcome Coupon** (for the merge field rows);
set the site's base URL. Seed (values in `shots.md`): a text secret `Mailchimp.ApiKey` with a made-up value, the list
**Weekly News** with members.

Clips, in order: `03-connect`, `04-list`, `05-webhook`, `06-sync` (chapters 01, 02 and 07 are slides).

## What the recording session did

- Site: the OnlineStore site "Contoso" of the other Mailing Lists videos, with **Mailing Lists Mailchimp (Preview)** turned on and a text secret `Mailchimp.ApiKey` with a made-up value (never shown). Mailchimp cannot be reached from the recording machine, as intended: **Test the Connection** answers with the red message "Mailchimp could not be reached from this server at us21.api.mailchimp.com." and **Register the Webhook** with "Mailchimp could not be reached from this server." The answers take about twenty seconds, which are cut out of the recording. Edit pages of the list take as long to open because the site tries to list the audiences; the clips cut that wait too, and the card shows the warning with a plain **Audience** box.
- Members of **Weekly News**: Jamie Chen, Priya Patel (added with **Add Member**) and Marcus Hill (footer widget, confirmed). For `06-sync`, Morgan Diaz was added and Marcus Hill unsubscribed after the list moved to Mailchimp. Because nothing reaches Mailchimp, every member shows **Syncing** and the list shows a red "4 not synced" count; **Not synced** in **Show** lists the same members.
- The drop-downs (**API key secret**, **Where the list lives**) are opened as lists, because the browser draws a drop-down outside the page.
- `sync-3` turns the Mailchimp feature off outside the capture and waits (off camera, a few minutes) until the site's background work notices; then the list shows **Provider not available** and the members **Waiting for the provider**. The feature is turned on again after that step.
- `lst-5` types `WCODE` in **Welcome code merge field** (the rows appear because the welcome coupon feature is on). `sync-4` opens the bulk actions with two members ticked and marks **Retry sync** without choosing it.

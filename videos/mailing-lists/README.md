# Mailing lists

**Feature:** `CrestApps.OrchardCore.MailingLists` (Mailing Lists)

Creating a mailing list under **Mailing Lists > Lists**: the **General** card (**Name**, **Technical name**,
**Description**, **Consent text**, **Offer the list to people**, **Show on the e-mail preferences page**, **Send a
welcome e-mail**), the **Confirmation** card (**Confirm sign-ups**, **Confirmation link works for (days)**, **Skip the
confirmation for signed-in users with a confirmed e-mail**) and the **Provider** card (**Where the list lives**), then
the **Mailing Lists** page: search, badges, counts, **Members**, **Edit** and **Delete**. The sign-up form, the
members, the settings, the welcome coupon and Mailchimp have their own videos (`mailing-lists-sign-up-form`,
`mailing-lists-members`, `mailing-lists-emails-and-consent-settings`, `mailing-lists-welcome-coupon`,
`mailing-lists-mailchimp`). The admin only: no code or configuration files.

## Recording it again

Setup recipe **OnlineStore**, site name **Contoso**; enable **Mailing Lists** and **Mailing List Sign-up Widget**; set
the site's base URL. Seed (exact values in `shots.md`): the lists **Product Updates** (single opt-in) and **Trade Fair
Contacts** (off), with a few members, so the Mailing Lists page has rows with different badges before **Weekly News**
is created on camera.

Clips, in order: `03-general`, `04-confirmation`, `05-provider`, `06-lists` (chapters 01, 02 and 07 are slides). The
three editor clips are one take of the **New Mailing List** page, top to bottom, ending with **Save**.

## What the recording session did

- The site: `newsite` with the OnlineStore recipe, then **Mailing Lists**, **Mailing List Sign-up Widget** and **Timeline** enabled, the **Base URL** set to the site's own address, and the lists **Product Updates** (single opt-in, three members added with **Add Member**) and **Trade Fair Contacts** (single opt-in, **Offer the list to people** off) created off camera. **Weekly News** is created on camera in `05-provider` and is the third row in `06-lists`.
- The clips `04-confirmation` and `05-provider` start on the **New Mailing List** page with the General card filled off camera, so each clip is a take of its own.
- A drop-down list is drawn by the browser outside the page and does not show in a recording: in `04-confirmation` the **Confirm sign-ups** select is opened as a list of its three choices.
- **Skip the confirmation for signed-in users with a confirmed e-mail** is ticked by default, so the narration of `conf-5` says so instead of "tick".
- Searching the Mailing Lists page fails in the shared build of this round (error 500, fixed on main on 6 December), so `list-1` shows the **Search** box without using it.
- The page uses the List layout (badges beside the name).

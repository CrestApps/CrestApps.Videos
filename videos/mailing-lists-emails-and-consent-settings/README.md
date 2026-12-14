# Mailing list e-mails and proof of consent

**Feature:** `CrestApps.OrchardCore.MailingLists` (Mailing Lists)

The **Settings > Mailing Lists** page: the **Proof of Consent** card (**Keep the address of a sign-up**: **Hashed
(recommended)**, **Encrypted**, **Plain text**, **Disabled**), the **E-mail Layout** card (**Layout**) and the cards
**Confirm a Sign-Up**, **Welcome** and **Confirm the Address of a Subscriber** (**Use my template**, **Subject**,
**Body**), plus the base-URL warning of the Mailing Lists pages and **Settings > General**. The **Mailchimp** card of
the same page is in `mailing-lists-mailchimp`; the e-mail preferences page belongs to the Consent videos. The admin
only. The templates are typed in the page's own boxes; no file or code editor is shown.

## Recording it again

Setup recipe **OnlineStore**, site name **Contoso**; enable **Mailing Lists**. For `03-baseurl` the site's base URL
must be **empty** at the start (take a snapshot before setting it, or clear it for this clip). One list, **Weekly
News**, must exist so the Mailing Lists page has a row.

Clips, in order: `03-baseurl`, `04-proof`, `05-layout`, `06-templates` (chapters 01, 02 and 07 are slides). Clips 04
to 06 are one take of the settings page, top to bottom, ending with **Save**.

## What the recording session did

- Site: the OnlineStore site "Contoso" of the other Mailing Lists videos, with the SMTP provider and the three lists seeded, and **no Base URL** in **Settings > General** (snapshot `seed4`), so `base-1` shows the warning on **Mailing Lists > Lists**. `base-2` types `http://localhost:5504` and saves; the warning is gone.
- The **Keep the address of a sign-up** drop-down is drawn by the browser outside the page and does not show in a recording, so `04-proof` opens it as a list (`size=4`) and clicks the four choices (nothing is saved), ending on **Hashed (recommended)**. The two hints under the select run together in one paragraph on the real page; the recording separates them with a margin so each can be marked on its own.
- `05-layout` pastes the layout from `shots.md` into **Layout** and does not save it (the layout stays empty, so `06-templates` shows the placeholder text).
- `06-templates` ticks **Use my template** on **Confirm a Sign-Up**, types the Subject, pastes the Body, saves, then removes the closing `}}` of `{{ Links.Verify }}` and saves: the page answers "The Liquid can't be used: End of tag '}}' was expected at (1:111) ..." under **Body** and saves nothing. The Body is restored and saved again ("Site settings updated successfully.").

# The e-mail preferences page

**Feature:** `CrestApps.OrchardCore.Consent` (E-mail Preferences; turned on by Mailing Lists, Marketing and the Email
Messaging Channel)

The public page every unsubscribe link opens (`/email-preferences?token=...`): a mailing list link (**Unsubscribe**,
**Stop All Marketing E-mail**, the confirmation and its second offer), **Your Subscriptions** with a switch per list
and **Save Preferences**, a link for all marketing e-mail and what the site keeps (the customer's **Accepts
marketing**), and a link that does not work or whose list was deleted. Creating mailing lists, sign-up forms and
campaigns is in their own videos. The video shows the public page and one admin record: no code or configuration files.

## Recording it again

Setup recipe **OnlineStore**, site name **Contoso**, base URL set under **Settings > General**. Enable **Mailing
Lists** (`CrestApps.OrchardCore.MailingLists`), **Mailing List Sign-up Widget**
(`CrestApps.OrchardCore.MailingLists.SignupWidget`) and **Marketing** (`CrestApps.OrchardCore.Marketing`); they turn on
E-mail Preferences.

Seed data (exact values in `shots.md`): three mailing lists (**Weekly News**, **Product Updates**, **Monthly Offers**)
and a fourth to delete (**Spring Sale**), the members Jamie Chen and Priya Patel, the customer Priya Patel who accepts
marketing, and four unsubscribe links taken from e-mails the site wrote to a pickup folder (no e-mail leaves the site).

Clips, in order: `03-list`, `04-subscriptions`, `05-stopall`, `06-oldlink` (chapters 01, 02 and 07 are slides). Each
click on the page changes data: `restore seeded` before every take.

## What the recording session did

- Started from a fresh OnlineStore site (Contoso, Blue scheme) with Mailing Lists, the Mailing List Sign-up Widget, Marketing and Layers turned on, the site's Base URL set, and the site's e-mail written to a pickup folder, so every e-mail became a file outside the capture.
- Seed, off camera: the lists Weekly News, Product Updates (single opt-in, welcome e-mail), Monthly Offers (double opt-in, shown on the preferences page) and Spring Sale (deleted after its link was read); Jamie Chen (Weekly News, Product Updates), Marcus Hill (Spring Sale) and Priya Patel (Weekly News) signed up through the sign-up widget on the home page; Priya is also a customer who accepts marketing.
- The four links were read from the e-mails and kept outside the repository: link A (Jamie, Weekly News welcome e-mail), link B (Priya, all marketing), link C (Marcus, the deleted list) and link D (link A with the end of its token cut off). They are never shown on screen.
- Link B comes from the **Send a Test** e-mail of a campaign to a segment. A real send is refused on this site because the address sends through the site's Email settings, and a campaign to a segment is the only kind whose link means "all marketing e-mail". The campaign and its segment were not shown.
- The visitor clips (`03-list`, `04-subscriptions`, `06-oldlink`) are recorded signed out; in `05-stopall` the person signs in off camera before the admin part. The clips run in order: `04-subscriptions` starts from the page after Unsubscribe (it is repeated off camera), and `05-stopall` changes Priya's data, so restore the seeded copy before a new take.
- The page lists **Weekly News** switched off after Unsubscribe, as the narration says. After **Save Preferences** the double opt-in list shows "We sent an e-mail to jamie.chen@example.com: confirm it to get Monthly Offers again." (the word "again" is used although Jamie was never on that list) and the hint "Waiting for you to confirm by the e-mail we sent."

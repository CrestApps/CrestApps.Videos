# The newsletter sign-up form

**Feature:** `CrestApps.OrchardCore.MailingLists.SignupWidget` (Mailing List Sign-up Widget)

The **Mailing List Sign-up** widget: its **Sign-up form** card (**Mailing lists**, **Heading**, **Text**, **Button
label**, **Ask for the person's name**, **Sign-up place**, **After signing up**), the form on the storefront with one
list and with several, the message after a sign-up, and the public confirmation page (**Confirm Your Subscription**,
**Confirm**, **Thank you, you're subscribed**, **Send Me a New Link**). The protections (trap field, challenge, rate
limits) are slides. Creating the lists is in `mailing-lists`; the members page is in `mailing-lists-members`. Admin and
storefront only: no code or configuration files.

## Recording it again

Setup recipe **OnlineStore**, site name **Contoso**; enable **Mailing Lists**, **Mailing List Sign-up Widget**,
**Layers** and **Timeline**; set the site's base URL. Seed: the lists **Weekly News** (double opt-in) and **Product
Updates** (single opt-in), a layer **Always** and the zone **Footer**. To follow the confirmation link, point the
site's SMTP settings at a mail sink on `localhost` (outside the capture; never shown), copy the link from the captured
e-mail and open it in the recording browser.

Clips, in order: `03-widget`, `04-form`, `05-confirm` (chapters 01, 02 and 06 are slides).

## What the recording session did

- Site: the one of `mailing-lists` plus **Layers**, **SMTP** and a seed (snapshot `seed2`): the lists **Product Updates** (single opt-in, consent text `I agree to receive Contoso product updates by e-mail.`), **Trade Fair Contacts** (off) and **Weekly News** (double opt-in); the zones **Header**, **Footer** and **Content** (Settings > Zones); the layer **Always** (a Boolean rule that is true) and the layer **Home** (an Url rule, equals `/`), which holds the seeded one-list widget `Weekly News only` (**Weekly News** only, sign-up place `blog`); Priya Patel signed up twice to Weekly News, so her first confirmation link is replaced.
- E-mail: the SMTP provider is the default and sends to a pickup directory, so the confirmation e-mail is a file the recorder reads (never shown); the confirmation page link is `/mailing-lists/verify?token=...`.
- The widget of the footer is created on camera in `03-widget`; its editor lists the lists in alphabetical order, and **Add Widget** in a zone is a menu (one entry: **Mailing List Sign-up**).
- `04-form` is a visitor who is not signed in; `05-confirm` is signed in as the admin (the admin's e-mail pre-fills the footer form on the public pages).
- Clip order matters: `04-form` signs Marcus Hill up, and `05-confirm` reads his link; record the three clips in one pass from `seed2`.
- The first widget of the clip `04-form` hides a trap field named `website`; the recorder types the name in the field named `name`.

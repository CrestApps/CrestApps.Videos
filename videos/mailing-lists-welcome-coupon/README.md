# The welcome coupon

**Feature:** `CrestApps.OrchardCore.Checkout.MailingLists` (Mailing List Welcome Coupon, module Checkout for Mailing Lists)

The **Welcome Coupon** card of a mailing list (**Give each new address a welcome coupon**, **Coupon**, **Code prefix**,
**Valid for (days)**, **Issue the code**, **Delivered by**), the coupon's **Only the generated codes work** option, the
confirmation page with **Your welcome offer** and **Use My Offer**, the member's **Welcome code** and **Welcome code
end**, and the coupon's generated-codes line with **Download them (CSV)**. Coupons themselves are in the published
`coupons` video; delivery by Mailchimp is in `mailing-lists-mailchimp`. Admin and storefront only: no code.

## Recording it again

Setup recipe **OnlineStore**, site name **Contoso**; enable **Mailing Lists**, **Mailing List Sign-up Widget**,
**Layers**, **Timeline** and **Mailing List Welcome Coupon**; set the site's base URL. Seed (values in `shots.md`): the
coupon **Welcome 15**, the list **Weekly News** (double opt-in) with the footer sign-up widget, and a mail sink on
`localhost` to read the confirmation link (as in `mailing-lists-sign-up-form`).

Clips, in order: `03-coupon`, `04-card`, `05-subscriber`, `06-codes` (chapters 01, 02 and 07 are slides).

## What the recording session did

- Site: the OnlineStore site "Contoso" of the other Mailing Lists videos, with **Checkout** and **Mailing List Welcome Coupon** turned on. The coupon was made off camera: the customer enters the code `WELCOME15`, description `Welcome 15` (the coupon's list shows it under the code), 15 % off, no end date. The list **Weekly News** (double opt-in) is offered in the footer widget; Priya Patel had been erased from the list so that her sign-up on camera is the first.
- `03-coupon` opens **Welcome 15** from **Commerce > Coupons**, ticks **Only the generated codes work** and saves. `04-card` fills the **Welcome Coupon** card as in `shots.md` (the three drop-downs are opened as lists, because the browser draws a drop-down outside the page; the first choice stays in each).
- `05-subscriber` is an anonymous visitor: signs Priya Patel up in the footer form, opens the link from the e-mail (read from the pickup folder of the site, outside the capture), clicks **Confirm** and sees **Your welcome offer** with a `WELCOME-` code. **Use My Offer** opens the store with the message "The code ... will be taken off at checkout." The store has no products in this seed, so its list says "No products match".
- `06-codes` shows **Welcome code** and **Welcome code end** on Priya Patel's page and the line "1 unique codes generated, 0 used." with **Download them (CSV)** on the coupon (the file is not opened).
- Not recorded: **The list's provider sends it from the member's profile** (it needs Mailchimp and is refused on a list kept on this site).

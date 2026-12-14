# Mailing list members

**Feature:** `CrestApps.OrchardCore.MailingLists` (Mailing Lists)

The **Members of '<list>'** page (search, the filters **Show**, **Joined through** and **Signed up at**, the row
badges), a member's page (**Membership**, **Evidence of consent**, **History**, and the buttons **Send a New Link**,
**Unsubscribe**, **Erase**, **Download Proof of Consent**, **Back**), **Add Member** (**E-mail**, **Name**, **Where the
person agreed**, the consent checkbox), the bulk actions and the **Erase** confirmation. **Retry sync** and the
**Not synced** state are in `mailing-lists-mailchimp`; importing members from a file is in
`mailing-lists-import-and-reports`. The admin only: no code, and the downloaded proof file is not opened.

## Recording it again

Setup recipe **OnlineStore**, site name **Contoso**; enable **Mailing Lists**, **Mailing List Sign-up Widget**,
**Layers** and **Timeline**; set the site's base URL. Seed (exact values in `shots.md`): the list **Weekly News** with
members in every status and from several sources, including one confirmed through the confirmation link (a mail sink on
`localhost`, as in `mailing-lists-sign-up-form`).

Clips, in order: `03-find`, `04-details`, `05-add`, `06-actions`, `07-erase` (chapters 01 and 02 are slides).
`restore seeded` before each take: `06-actions` and `07-erase` change members.

## What the recording session did

- Site: the one of `mailing-lists-sign-up-form` (snapshot `seed3`, taken from `seed2`): the footer widget **Newsletter** (lists Product Updates and Weekly News, sign-up place `footer`) and the one-list widget with sign-up place `blog` exist. Members of **Weekly News**: Marcus Hill (signed up in the footer widget and confirmed through his link: Subscribed, Verified), Priya Patel and Alex Rivera (Pending, sign-up place `blog`; Alex gave no name because the one-list widget has no name box), Jamie Chen, Dana Brooks, Chris Wong and Taylor Kim (added with **Add Member**, the last also on **Product Updates**), Sam Lee (added, then unsubscribed).
- Priya Patel signed up through the `blog` widget, so **Signed up at** `footer` matches Marcus Hill only.
- The **Show**, **Joined through** and **Signed up at** filters are pickers drawn in the page, so the open menus show in the recording; **Signed up at** appears once a member has a sign-up place.
- The member page of Marcus Hill has no **Tags** and no **Last unsubscribed**, so `det-2` highlights **Last subscribed** and **Provider**.
- Record the five clips in one pass from `seed3`: `05-add` adds Morgan Diaz, `06-actions` unsubscribes Dana Brooks and Chris Wong, and `07-erase` erases Taylor Kim (two memberships).

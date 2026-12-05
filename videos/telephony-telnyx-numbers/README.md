# Telnyx Numbers

**Feature:** `CrestApps.OrchardCore.Telnyx`

The **Telnyx Numbers** page under **Settings > Communication**: the list of the numbers on the Telnyx account, **Buy a
Number** with its search (**Country**, **Area code**, **City**, **State**, **Contains**, **Can text**), the **Caller
name** box with **Set**, **Release**, the **Texts** badge and the **spam rejections** badge. Connecting Telnyx
(`telephony-telnyx-settings`) and phone addresses (the channel endpoints videos) have their own videos. The video
shows the admin only: no code or configuration files.

## Recording it again

A fresh Contoso site (**Blank** recipe, `admin`) with **Telephony** and **Telnyx** enabled, behind the dead proxy. Under
**Settings > Communication > Telephony**, tick **Enable Telnyx provider** and type a made-up API key (`demo-key-not-real`),
so the page tries to list the numbers and the provider message shows. Telnyx Numbers is recorded as the admin, with
`Password1!`. Take the snapshot of the site before recording.

The list and the search results only show on a build with the fix of CrestApps.OrchardCore pull request 1456 (the Telnyx
views were missing the admin list tag helpers, so the page had no empty-list message): the video was recorded on that
build. On a build without it the page shows only its description and the **Buy a Number** button.

The red message hides the **Buy a Number** button until it is closed, so `lst-1` closes it and `lst-3` opens the page
again to show it, and `04-buy` closes it before the clip starts.

**What cannot be recorded:** the site has no Telnyx account, contacts no provider, and buying a number is a real
purchase. The two pages are recorded as they open on such a site: the list is empty with its message and the error
notification, and the search returns nothing. A row of the list (Caller name, Set, Release, the badges) and a search
result (the cost badge, **Buy**) cannot be shown, so chapters 05 and 06 are slides and step `buy-3` is narrated over
the empty search. Do not click **Buy**, **Set** or **Release** on any site with a real key.

No seed data. Clips, in order: `03-list`, `04-buy`.

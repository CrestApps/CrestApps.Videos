# Finding your way

**Feature:** `CrestApps.OrchardCore.ContactCenter` (with Omnichannel Management, Messaging, Telephony and Reports)

A tour of the admin for someone on their first day: signing in, what each section of the menu holds (Interaction
Center, Management, Messaging, Reports, then the administrator's sections), and the user menu with the profile, the
password and the sign-out. It replaces the silent "Find your way around" reel chapter. The video shows the admin only:
no code or configuration files. It opens menus and lists and saves nothing.

## Recording it again

What the recording did (the steps below are the plan it followed):

1. `newsite tour Blank` (site name **Contoso**, SQLite, user `admin`, Blue admin scheme).
2. Enable the features listed in `shots.md` (Contact Center, Omnichannel Management and CRM, Messaging, Telephony,
   Reports, Skills, Business Hours, Content Transfer and the AI menus; the admin chat widget stays off).
3. Seed the data of `shots.md` (contacts, activities, queues, a campaign, dispositions, an agent entitlement, two
   inbox conversations) so that no list the tour opens is empty, then `snap seeded`.
4. Narrate, then record the clips in order: `03-signin`, `04-interaction-center`, `04-management`,
   `04-messaging-reports`, `05-admin`, `06-profile`. `03-signin` starts signed out; every other clip starts on the
   admin dashboard with the menu collapsed. No clip saves anything, so they can be recorded again in any order.

## What the recording did

- Features were enabled in this order: the AI features first, then Contact Center, Omnichannel and Telephony. (Enabling
  Contact Center Supervision before the AI features makes every request fail on the version recorded; see the docs notes.)
- The CRM starter recipe (Tools, Recipes, "Omnichannel CRM starter") adds the Contact, Lead and Sales Opportunity types.
  Without a contact type the **Contacts** item is a heading with no list, and **Leads** and **Opportunities** are absent.
- Seeded: three contacts, queues Sales and Support, the Spring Promotion campaign, three dispositions, one business
  hours schedule, and the admin agent entitlement with both queues under **Allowed queues**, so **Live Dashboard**
  shows a tile for each queue. Activities and the messaging inbox were left empty: both need a subject type or a live
  channel, and the tour only opens them.
- The Reports menu groups reports by category (Agent Performance, Queue & Routing, and so on); there is no category
  named Contact Center, so the narration names **Agent Performance**.
- Recorded with the site name Contoso and no real names on screen.

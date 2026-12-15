# Omnichannel Accounts and Opportunities

**Feature:** `CrestApps.OrchardCore.Omnichannel.Crm` (Omnichannel CRM)

Why accounts and opportunities exist, the account's page with its sections (**Overview**, **Contacts**,
**Opportunities**, **Leads**, **Activities**), joining contacts and deals to an account with the **Account** field,
finding opportunities with search terms, adding one, deleting an account, and the three CRM reports. This is the next
version of the published video of this slug: chapter 02 is recorded again on the account's page as it is today
(sections down the left instead of one list of contacts and opportunities), and the other chapters have their labels
corrected. Members, locations and the store's sections of the account's page are in `accounts`. The video shows the
admin only: no code or configuration files.

## Recording it again

Setup recipe **Online store** (`newsite <name> OnlineStore`), site name **Contoso**, behind the dead proxy. Enable
**Omnichannel CRM** (`CrestApps.OrchardCore.Omnichannel.Crm`) and run its starter recipe (the types Contact, Lead and
Sales Opportunity, stages, lead sources).

Seed data (exact values in `shots.md`): four accounts, eight contacts, five opportunities, one converted lead and a
few activities; `make-data.py` of the published video on `public/main` builds the import files.

Clips, in order: `02-accounts`, `03-join`, `04-find`, `05-opportunity`, `06-delete` (deletes an account: restore the
snapshot before another take). Chapters 01, 07 and 08 are slides.

`published-youtube.json` holds the `youtube` block of the published `video.json` on `public/main`: the recording
session puts it back into `video.json` (the release then becomes v2 and unlists v1).

## What the recording session did

- Built an Online store site named Contoso and ran the **Omnichannel CRM starter** recipe (it turns on the CRM, adds
  the Contact, Lead and Sales Opportunity types and lets an account list contacts and opportunities).
- Seeded with `make-data.py` (Tomas Novak is imported without an account) through **Content > Import**: four accounts,
  eight contacts and five opportunities. Then by hand: **Summit towel service** moved to **Closed Won**, the lead
  Dana Whitfield converted into a contact of Summit Fitness Group without an opportunity, and three activities (a
  scheduled sales call and a completed inquiry for Priya Patel, a completed inquiry for Aisha Khan), using the
  disposition, campaign and subject recipes of the `omnichannel-activities` seed.
- Clip `06-delete` removes Pinecrest Realty, so restore the seeded copy before another take.
- The `account:` search term compares the account's content item id, not its name (typing the name finds nothing), so
  `04-find` shows `stage:`, `closed:` and `won:` on screen and the narration's "Account finds the deals of one account"
  is not demonstrated.
- The account's page of this site has no Members or Locations cards (Account Members and Locations are off), so
  `accounts-4` highlights **Edit Account** and then the **Notes** and **All records** sections.

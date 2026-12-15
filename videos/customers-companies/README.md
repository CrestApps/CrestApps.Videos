# Customers

**Feature:** `CrestApps.OrchardCore.Customers` (Customers)

The **Customers** list under **Commerce** with its search and filter, adding and editing a customer (the **General**,
**Business** and **Contact** cards), the address book, **Settings > Commerce > Customers** and the address
suggestions key, a privacy request (**Download Data**, **Erase Personal Data**), and what a signed-in customer
manages under **Account details** and **Addresses**. A slide chapter says when a business is a customer and when it
is an account that buys on terms. This is the next version of the published video of this slug: v1 also taught
companies, price lists, approvals and punchout (chapters 10 to 13), which are accounts today and have their own
videos (`b2b-accounts`, `b2b-price-lists-approvals-quotes`), and store credit, loyalty and referrals, which
`store-credit-loyalty-referrals` covers. The video shows the admin and the storefront only: no code or configuration
files.

## Recording it again

Setup recipe **Online store** (`newsite <name> OnlineStore`), site name **Contoso**, behind the dead proxy. No extra
feature is needed (Customers is part of the recipe).

Seed data (exact values in `shots.md`): customers with accounts (**Jamie Chen**, **Priya Patel**), a guest (**Marcus
Hill**), a business (**Contoso Supplies**), a disabled customer, **Avery Stone** with one paid order (erased on
camera), and the storefront user `jamie` for the account clip.

Clips, in order: `03-find`, `04-edit`, `05-addresses`, `06-settings`, `07-privacy` (erases Avery Stone: restore the
snapshot before another take), `08-account`. Chapters 01, 02, 09 and 10 are slides.

`published-youtube.json` holds the `youtube` block of the published `video.json` on `public/main`: the recording
session puts it back into `video.json` (the release then becomes v2 and unlists v1).

## What the recording session did

- Built a Blank-free OnlineStore site named Contoso (the Online store recipe, then the **Product listing: online store
  sample** recipe after deleting the setup recipe's Shop listing) and turned on the Test payment provider and the address
  suggestions feature. No Google Places key is saved.
- Seeded through the storefront with fake buyers: Jamie Chen, Priya Patel and Avery Stone as signed-in buyers with one
  paid order each, Marcus Hill as a guest, plus Contoso Supplies and Sam Carter (guest customers of the sample recipe)
  and the disabled customer Dana Reed. Jamie's address is the default for billing and shipping.
- Recorded the clips in order on one copy of the site: `04-edit` adds Ortiz Outfitters, which `05-addresses` opens, and
  `07-privacy` erases Avery Stone, so restore the seeded copy before another take. `08-account` signs Jamie in by itself.
- The new customer is listed under its company name, **Ortiz Outfitters**, because a business shows its company.

# The store profile

**Feature:** `CrestApps.OrchardCore.Commerce.StoreProfile` (Store Profile)

The **Store** settings page under **Settings > Commerce**, card by card: **The Store** (**Name**, **Logo**,
**Tax ID**), **How Customers Reach the Store** (**Email**, **Phone**), **Website and Policies** (**Website**, **Terms
of service**, **Privacy policy**, **Return policy**, **Shipping policy**, **Frequently asked questions**, **Contact
page**, **About page**) and **Address**, and where the profile is used (a receipt, the ship-from address, the tax
origin). The setup guide's short form (`set-up-your-store`, step `det-1`) and what AI agents do with the policy links
(`agentic-commerce-setup`, step `pre-2`) are in their own videos. The video shows the admin and one receipt only: no
code or configuration files.

## Recording it again

Fake data only; the site is `newsite <name> OnlineStore` (site name **Contoso**, Blue admin scheme, behind the dead proxy).

1. Off camera: three products (Safety Helmet HELMET-200 32.00, Work Gloves GLOVE-100 12.00, Hi-Vis Vest VEST-300 18.00), a
   shipping zone **Everywhere** (rest of the world) with one flat rate of 5, **Bank transfer** turned on under Settings,
   Commerce, Offline Payments, and the user `jamie.chen`.
2. Turn on **Receipts** (`CrestApps.OrchardCore.Transactions.Receipts`). As Jamie Chen, buy one product by bank transfer
   (the storefront cart and checkout), then in the admin open Commerce, Transactions, the transaction, **Mark as Paid**.
3. The setup guide (**Set Up Your Store**) saves the name, email, phone and address into the **Receipts** settings, not
   into the Store page. So empty the four Receipts fields (business name, address, contact email, contact phone) and
   type the store's details into **Settings, Commerce, Store**: Name `Contoso Outdoor`, Email `hello@example.com`, Phone
   `+1 555 0100`, address 100 Main Street, Springfield, IL 62701, United States. Leave the logo, tax ID and every
   link empty.
4. Put a small logo at `App_Data/Sites/Default/Media/contoso-logo.png` so that `/media/contoso-logo.png` answers.
5. Take a snapshot. The clips, in order: `03-store`, `04-contact`, `05-policies`, `06-address`, `07-used` (chapter 08 is
   slides). Only `06-address` saves (it types the earlier cards' values off camera first, so the one **Save** keeps the
   whole page), so restore the snapshot before recording `06-address` and `07-used` again.

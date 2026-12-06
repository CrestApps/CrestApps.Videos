# Knowledge Base Articles and Categories

**Feature:** `CrestApps.OrchardCore.KnowledgeBase`

How to start a knowledge base: the Knowledge Base recipe and feature, the Knowledge Base Categories taxonomy with sub-categories, the Knowledge Article editor (Title, Summary, Category, Body, Permalink), Which roles can see this content (Any role, Authenticated, staff roles), drafts and the article list, and the permissions writers need. The video shows the admin and the site only: no code or configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Record on the batch's shared site after the service-level videos. Seed the users `jamie` and `priya`, the categories **Billing** and **Orders** and the seven articles of `shots.md` (one for Authenticated, one for Editor) and snapshot. The categories **Accounts** and **Passwords** and the article **Reset your password** are made on camera; add the two extra articles of `shots.md` afterwards for the next videos.

Clips, in order: `03-start`, `04-categories`, `05-write`, `06-readers`, `07-drafts`, `08-permissions`.

What the recording did:

- The site is the batch's shared site after the service-level videos. Before the clips (off camera): the users `jamie` and
  `priya`, the categories **Billing** and **Orders**, and the seven articles of the seed list (**Member discounts** for
  Authenticated, **Refund exceptions** for Editor).
- `03-start` runs the **Knowledge Base** recipe under **Tools**, **Recipes** and shows the feature under **Tools**,
  **Features**. `04-categories` adds the categories **Accounts** and **Passwords**, nests **Passwords** under
  **Accounts** with a horizontal drag and publishes the taxonomy.
- `05-write` writes **Reset your password** in the **Passwords** category (summary, a numbered Markdown body, the
  permalink `help/reset-your-password`) and publishes it. Two more articles (**Unlock your account**, **Change your
  email address**) are added off camera afterwards for the next videos.
- `06-readers` shows the article for a signed-in reader, then clears the browser's cookies and opens **Refund
  exceptions** as a visitor, who is sent to the sign-in page.
- `07-drafts` edits **Reset your password** (a fourth step), clicks **Save Draft**, filters the content items by
  **Knowledge Article** and publishes the draft. The article stays on the site with its fourth step.
- `08-permissions` opens **Access Control**, **Roles**, the **Editor** role, and searches the permissions for
  **Knowledge Article** and **knowledge base**. The role is not saved: the Editor role already has everything, so the
  boxes are shown, not changed.

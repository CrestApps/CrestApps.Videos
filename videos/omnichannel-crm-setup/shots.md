# Shot list: `omnichannel-crm-setup` (next version of the published video)

This is the next version of the published video `omnichannel-crm-setup` (v1, `https://youtu.be/LuZ6Yjl9ikM`). When you
copy the package into `videos/omnichannel-crm-setup/`, **keep the `youtube` block and history that `public/main` has in
its `video.json`** (`"youtube": {"id": "LuZ6Yjl9ikM", "url": "https://youtu.be/LuZ6Yjl9ikM", "version": "v1"}`); the
package leaves it out only because `validate.py` requires that. Start `Scenes.cs` from the published recorder
(`videos/omnichannel-crm-setup/recorder/Scenes.cs` on `public/main`): clips and step ids are the same, chapter 04 has
two more steps. The chapters keep their `short` names (`recipe`, `statuses`, `stages`, `sources`, `types`), which the
docs sections play.

Compared with v1: chapter 04 shows the second box of an open status, **A lead moves to this status once it is
contacted**, and the **Contacted** badge (`statuses-4`, `statuses-5`); the buttons are **Add Lead Status** and **Add
Opportunity Stage** (v1 said Add Status and Add Stage); `types-2` and `types-3` name the settings (**Converts into**,
**Opportunity type**, **Stages**); `what-4` says the statuses and stages come with the feature; slide cards are
shortened to the size limits.

## Site

- Setup recipe: **Blank** (`newsite crm Blank`), site name **Contoso**. (v1 used Blog; nothing in the video needs it.)
- Features: none enabled beforehand. The recipe **Omnichannel CRM starter** (Tools, Recipes) enables
  `CrestApps.OrchardCore.Omnichannel.Managements` (**Omnichannel Management**) and
  `CrestApps.OrchardCore.Omnichannel.Crm` (**Omnichannel CRM**) on camera in `03-recipe`.
- No settings, no outside service.

## Seed data

Nothing before `03-recipe`. After it, the site has (from the recipe and the feature's own seeding,
`Services/CrmCatalogSeeder.cs`):

- Lead statuses, in order: **Open - Not Contacted** (badge Default), **Working - Contacted** (badge Contacted),
  **Nurturing**, **Closed - Not Converted** (badge Closed), **Converted** (badges Closed and Converted, or Converted).
- Opportunity stages: **Prospecting** 10, **Qualification** 20, **Proposal** 50, **Negotiation** 75, **Closed Won**
  100 (closed, won), **Closed Lost** 0 (closed).
- Lead sources: Web form, Referral, Trade show, Purchased list, Advertisement, Cold call.
- Content types **Lead**, **Contact**, **Sales Opportunity** (plus **Account** and **Lead Source** from the feature).

`snap after-recipe` here. Records made on camera: lead status **Callback requested** (description "The lead asked to
be called back.", order 25, type Open), opportunity stage **Verbal agreement** (order 45, probability 90), lead source
**Partner event**.

## Per clip

Views are in `src/Modules/CrestApps.OrchardCore.Omnichannel.Managements/Views/`; the menu is
`Services/CrmAdminMenu.cs`.

### `03-recipe` (Tools > Recipes)

Recipe: `Recipes/omnichannel-crm-starter.recipe.json` (display name **Omnichannel CRM starter**).

- `recipe-1`: open **Tools > Recipes**, type `CRM` in the search box. Highlight the card **Omnichannel CRM starter** and
  its description ("Enables the Omnichannel CRM and adds a ready-to-use Lead type and a Contact type ... a Sales
  Opportunity type and a starter set of lead sources ...").
- `recipe-2`: click **Run**, confirm the dialog. Wait off camera for the page to come back.
- `recipe-3`: open the **Interaction Center** menu: highlight **Leads**, **Accounts**, **Opportunities**, then open
  **Management** and highlight **Lead Statuses**, **Lead Sources**, **Opportunity Stages**. End frame: the open menu.

### `04-statuses` (Interaction Center > Management > Lead Statuses, `LeadStatuses/Index.cshtml`)

Rows: `LeadStatus.SummaryAdmin.cshtml`, `Items/LeadStatus.DefaultTags.SummaryAdmin.cshtml` (badges **Default**,
**Contacted**, **Closed**, **Converted**); form: `LeadStatusFields.Edit.cshtml`.

- `statuses-1`: the list of five statuses. Highlight the **Name** and **Type** columns, then the badges **Default**
  (on Open - Not Contacted), **Contacted**, **Closed** and **Converted** in turn.
- `statuses-2`: stay on the list; highlight an open row, then **Closed - Not Converted**, then **Converted**.
- `statuses-3`: click **Add Lead Status** (page title **New Lead Status**). Type **Name** `Callback requested`,
  **Description** "The lead asked to be called back.", **Order** `25`. Open **Type** (Open, Closed, Converted) and
  leave **Open**. Highlight the box **A new lead starts in this status** (leave it clear).
- `statuses-4`: highlight the box **A lead moves to this status once it is contacted** and its hint (leave it clear:
  Working - Contacted has it). Switch **Type** to **Closed** to show both boxes disappear, and back to **Open**. Click
  **Save**.
- `statuses-5`: back on the list, highlight the **Contacted** badge of **Working - Contacted** and hover it for its
  tooltip ("A lead in the default status moves to this status once an activity for it is completed."). End frame: the
  list with six statuses.

### `05-stages` (Interaction Center > Management > Opportunity Stages, `OpportunityStages/Index.cshtml`)

Form: `OpportunityStageFields.Edit.cshtml`; badges: `Items/OpportunityStage.DefaultTags.SummaryAdmin.cshtml`,
probability: `Items/OpportunityStage.DefaultMeta.SummaryAdmin.cshtml`.

- `stages-1`: the list of six stages with their probabilities.
- `stages-2`: highlight the **Closed** and **Won** badges of **Closed Won**, then **Closed Lost** (Closed only).
- `stages-3`: click **Add Opportunity Stage** (title **New Opportunity Stage**). Type **Name** `Verbal agreement`,
  **Order** `45`, **Probability** `90`; highlight the boxes **Opportunities in this stage are closed** and
  **Opportunities in this stage are won** (clear). **Save**. End frame: the list with seven stages.

### `06-sources` (Interaction Center > Management > Lead Sources: the content items list filtered to Lead Source)

- `sources-1`: the list with the six sources of the recipe.
- `sources-2`: click the list's create button, type the title `Partner event`, click **Publish**. End frame: the
  list with seven sources.

### `07-types` (Design > Content Definition > Content Types)

Views: `LeadPartSettings.Edit.cshtml`, `OpportunityPartSettings.Edit.cshtml`.

- `types-1`: search `Lead`, click **Edit** on the **Lead** type, then the edit button of its **Lead** part.
- `types-2`: highlight **Converts into** (open the list: **Choose when converting**, **Contact**), then
  **Opportunity type** (**None**, **Sales Opportunity**). Cancel without saving.
- `types-3`: edit the **Sales Opportunity** type, open the settings of its **Opportunity** part: the **Stages**
  checklist with the seven stages; highlight the hint "The stages an opportunity of this type moves through, in
  pipeline order. Leave every stage cleared to use them all." Cancel.

`01-why`, `02-what`, `08-use` are slides.

## Verify on screen

- Orchard Core's own labels and paths: **Tools > Recipes**, the recipe card's **Run** button and its confirmation,
  **Design > Content Definition > Content Types**, **Publish**. The create button of the Lead Sources list (v1 said
  "Click New"; the narration of `sources-2` avoids naming it: caption what the screen shows).
- `statuses-1`: which badges the **Converted** row carries (Converted alone, or Closed and Converted).
- `statuses-4`: both boxes hide when **Type** is not Open; saving with both boxes ticked, or a second contacted status,
  shows a validation message (not narrated).
- `stages-3`: "A new opportunity starts with its stage's probability" (from the docs; `OpportunityPartDisplayDriver`
  sets the stage's probability when the stage changes and the probability field was left as it was).
- `types-2`: the choices of **Converts into** and **Opportunity type** on the Lead part.
- `recipe-3`: **Leads**, **Accounts** and **Opportunities** appear in the menu only when a content type of each kind
  exists; after the recipe all three do.

## Docs fixes

- `user-manual/leads-accounts-opportunities.md`, "Lead statuses and opportunity stages": does not name the buttons;
  when it is next edited use **Add Lead Status** and **Add Opportunity Stage**, and mention the badges **Default**,
  **Contacted**, **Closed**, **Converted** (lead statuses) and **Closed**, **Won** (stages) the lists show.
- Same page, line 183: the path to the Opportunity part is written "**Content Definition** → **Content Parts**" without
  **Design** (line 180 has it): one of the two near-identical paragraphs is a leftover duplicate.
- The embed on that section uses `start={129} end={201}` of v1: update to the times of chapters 04 and 05 of this
  version.

## Possible bugs

- None found in these screens. (The recipe's description says "afterward"; fine.)

## Docs embeds

Unchanged places, with the times of the assembled chapters:

- `user-manual/leads-accounts-opportunities.md`: whole video under the introduction (if v1 is embedded there), chapter
  03 (`recipe`) on "Turn it on" beside the recipe step, chapters 04 and 05 on "Lead statuses and opportunity stages",
  chapter 06 on "Lead sources", chapter 07 where the Lead part and Opportunity part settings are described.
- `omnichannel/crm.md`: whole video under the introduction.

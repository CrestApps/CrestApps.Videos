# Omnichannel CRM Setup

**Feature:** `CrestApps.OrchardCore.Omnichannel.Crm`

Why leads are kept apart from contacts, how to run the Omnichannel CRM starter recipe from Tools, Recipes, and how to
set up lead statuses (with the status a contacted lead moves to), opportunity stages, lead sources and the Lead and
Opportunity part settings. The video shows the admin only: no code or configuration files. The title, description,
tags and chapters YouTube shows are in `video.json`.

This is the next version of the published video `omnichannel-crm-setup`: `video.json` keeps the `youtube` block and
history of `public/main` (the release makes it the next version).

## Recording it again

Fake data only (the site name Contoso and the made-up lead source "Partner event"); no provider is contacted and no
mask script is needed.

1. `newsite crm Blank` (site name **Contoso**). Enable nothing by hand: the recipe turns the CRM on, on camera.
2. Record the clips in order: `03-recipe` first (it runs **Omnichannel CRM starter**, which enables **Omnichannel CRM**
   and adds the Lead, Contact and Sales Opportunity types and six lead sources; the feature itself seeds five lead
   statuses and six opportunity stages), then `04-statuses`, `05-stages`, `06-sources`, `07-types`. The later clips
   need the Interaction Center menu the recipe adds, so take `snap after-recipe` once `03-recipe` is good.
3. `04-statuses` adds the status **Callback requested** and opens **Working - Contacted**; `05-stages` adds the stage
   **Verbal agreement**; `06-sources` adds and publishes **Partner event**. `restore after-recipe` before another take.

## Notes from the take

- No narration change: every step matches the screen.
- The take was recorded on a Blank site named Contoso: `03-recipe` ran the recipe on camera, the later clips ran on a copy of the site where the recipe had been run off camera. The recorder was rewritten for the current admin (the published one drove an older menu), keeping the clip and step ids.
- Checked on screen: the recipe card **Omnichannel CRM starter** under the search "CRM"; the menu after the recipe (Leads, Accounts, Opportunities; Lead Statuses, Lead Sources, Opportunity Stages under Management); the five statuses with the badges **Default** (Open - Not Contacted), **Contacted** (Working - Contacted, tooltip "A lead in the default status moves to this status once an activity for it is completed."), **Closed** (Closed - Not Converted) and **Closed** plus **Converted** (Converted); the form of an open status with the boxes **A new lead starts in this status** and **A lead moves to this status once it is contacted**, both hidden when **Type** is Closed; six stages with their probabilities (Closed Won carries Closed and Won, Closed Lost Closed); the buttons **Add Lead Status**, **Add Opportunity Stage** and **New Lead Source**; **Converts into** (Contact) and **Opportunity type** (Sales Opportunity) on the Lead part; the **Stages** checklist of the Sales Opportunity part with the seven stages and its hint.
- Not checked: the validation message of a second contacted status, "a new opportunity starts with its stage's probability", and that a new lead source appears in the pickers of leads, opportunities, loads and imports.
- Possible bugs seen: none.

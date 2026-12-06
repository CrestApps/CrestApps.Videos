# Sales Tax Settings and Use Tax

**Feature:** `CrestApps.OrchardCore.Taxation` (with `CrestApps.OrchardCore.Taxation.TaxJar` for chapter 06)

Why a store needs one rounding rule, a tax origin and products classified for tax, and how to choose where tax is
rounded (Settings, Commerce, Tax Calculation), set where the store sells from (Tax Origin), set the Taxation part's
default category, classification and editor options and see them on a product, look at the TaxJar settings, and see
where use tax fits: the UseTax type, a registration for every tax type, and the use tax boxes of a return. The video
shows the admin only: no code or configuration files. The title, description, tags and chapters YouTube shows are in
`video.json`.

## Recording it again

Fake data only (Contoso, a made-up Seattle address). Second of the four tax videos of batch
`2-05-taxes-and-ledger`, on the site `tax-registrations-and-filing-schedules` left.

1. The **OnlineStore** site **Contoso** with Sales Tax and Tax Returns on, and the registrations and returns seeds
   imported (`tax-registrations-and-filing-schedules/shots.md`, `tax-returns/shots.md`).
2. Enable **TaxJar** (`CrestApps.OrchardCore.Taxation.TaxJar`); never save a token.
3. Seed, off camera: the three tax categories (Import JSON in `shots.md`) and the Taxation part on Product.
4. Record the clips in order: `03-rounding`, `04-origin`, `05-part`, `06-taxjar`, `07-usetax`. Chapters 01 and 02
   are slides.

What the recording did:

- The three tax categories were imported as a recipe **without** their `ItemId`s: the site keeps an id only when it is a
  generated-style id, so reading the ids it gave is the way to refer to them. The **Taxation** part was added to
  **Product** with a recipe step (`AddPartsTo`), and **TaxJar** was enabled before the clips (a step of a feature
  switched on in the same recipe is skipped). A snapshot of the site was taken before `03-rounding`.
- `05-part` sets the part's defaults to the category **Drinkware** and the classification **Insulated drinkware**, then
  opens a new product (**Contoso Travel Mug**, SKU `MUG-TRAVEL`) to show the fields; it is published.
- `06-taxjar` shows the settings page only: no token is typed or saved.
- The top-level **Commerce** group of the menu and the **Settings** > **Commerce** group have the same name, so the
  recorder opens the second one (the last button of that name).
- The OCR scan flags the made-up registration number (`600-555-0142`) as a phone number: it is the fake data.

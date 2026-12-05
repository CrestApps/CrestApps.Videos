# Assets: The Equipment You Service and Use

**Feature:** `CrestApps.OrchardCore.Assets`

Why each piece of equipment needs a record, how asset types, assets and owners fit together, and how to add an asset
type (category, attributes, meters), add an asset (details, state, owner and place, the asset it is part of,
installation, warranty, documents, and a vehicle's plate and VIN), find assets by category, type and state and reach them from a contact or an account, open an asset's work
orders, add a part, what stops a delete, and record meter readings. Fleet (booking vehicles, van stock, the driver) is in
`field-service-fleet-and-van-stock`. The title, description, tags and chapters YouTube shows are in `video.json`; the
shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso Heating and Air, the account Fabrikam Apartments, Priya Patel at example.com). No outside
service is contacted.

1. Site: **Blank site** recipe, site name **Contoso Heating and Air**, run with the dead proxy.
2. Features: **Assets** (`CrestApps.OrchardCore.Assets`), **Work Orders**, **Accounts**
   (`CrestApps.OrchardCore.Accounts`), **Omnichannel Management**
   (`CrestApps.OrchardCore.Omnichannel.Managements`). Fleet stays off.
3. Seed: from the `field-service-work-orders-setup` site (type Furnace repair, Furnace has **not** been made), run the
   recipe **Omnichannel CRM starter** (it makes the CRM's Contact type) and import a recipe with the account Fabrikam
   Apartments (a location at 40 Maple Avenue, Cambridge, MA 02139), the contact Priya Patel (in the account) and an
   `Assets` step with the types **Service van** (Vehicle, meter Odometer, mi, only goes up) and **Boiler**
   (CustomerUnit). The step's assets can't be seeded: an `Assets` step that holds an asset fails with
   `RecipeExecutionException`, and it can't carry an owner ("the owner itself is not carried by this step"). So
   `Recorder prepare` (`VIDEO_PREPARE=van`, then `boilers`) makes **Van 1** and **Fabrikam boiler 1 to 11** (owned by
   the account, with its address) in the UI.
4. Record `03-type` and `04-asset`; then seed, off camera (`VIDEO_PREPARE=workorders`), two work orders that name
   Alder Street furnace (both left open: completing one needs the checklist, the signature and the photos); then
   record `05-owners` and `06-readings`.

Notes from the recording:

- The asset numbers follow the order of creation (Van 1 is A-00001, Alder Street furnace A-00013).
- The delete confirmations are the admin's Bootstrap dialog (**Ok**); the refusal toast covers the Edit button of
  the asset's page, so `own-4` opens the editor by its address.

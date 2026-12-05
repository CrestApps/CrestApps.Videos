# Work Orders from Bookings, Calls and Service Agreements

**Feature:** `CrestApps.OrchardCore.WorkOrders.Agreements` (with `CrestApps.OrchardCore.WorkOrders`)

Why work orders should make themselves, and the places they come from: the appointment types a work order type lists
under Bookings, the Work Orders card of a contact and of an account's Service tab, the Create Work Order action of a
subject flow, and a service agreement: an agreement with an account, with the Visits, Pricing and Who and
Where cards Field Service adds, up to the work order it makes with Make Due Work Orders Now. The video shows the admin only. The title, description, tags and chapters YouTube shows are in
`video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso Heating and Air, the account Fabrikam Apartments, Priya Patel and Marta Ruiz at example.com,
555 numbers). No outside service is contacted.

1. Start from the site of the `field-service-work-orders` video (`Blank` recipe, site name **Contoso Heating and
   Air**), run with the dead proxy. Code: CrestApps.OrchardCore `de69f2ee7`.
2. Features: **Work Orders**, **Service Agreements** (`CrestApps.OrchardCore.WorkOrders.Agreements`, which turns on
   **Agreements**), **Assets**,
   **Geo, Maps and Territories**, **Skills**, **Scheduling** (`CrestApps.OrchardCore.Scheduling`), **Accounts**
   (`CrestApps.OrchardCore.Accounts`) and **Omnichannel Management**
   (`CrestApps.OrchardCore.Omnichannel.Managements`). Dispatch stays off.
3. Seed (see `shots.md`), off camera: a recipe with the account's location (40 Maple Avenue, Cambridge, MA 02139), the
   type **Furnace service**, a **Calendars** step with one calendar and a **Scheduling** step with the resource Tom
   Rivera (Staff, open every day 08:00 to 17:00, with that calendar: a resource without a calendar can't take a
   booking, "The resource has no calendar to put the appointment on.") and the appointment type **Furnace repair
   visit**; a recipe with the disposition **Needs a technician** and the content type Service Call (the part
   `OmnichannelSubjectPart`, so Subject Flows lists it). `Recorder prepare` (`VIDEO_PREPARE=asset|tick-on|book|tick-off`)
   makes, in the UI, the asset **Fabrikam boiler room furnace** (owned by the account), then ticks Furnace repair visit
   on the type Furnace repair, books Marta Ruiz (tomorrow 10:00, 555-0177, the note) at Calendars, Appointment Types,
   Book, and unticks it, so the booking's work order exists and clip step `book-1` ticks the box.
4. Record the clips in order: `03-bookings`, `04-contacts`, `05-agreement`. `05-agreement` starts the agreement on the
   recording day so that Make Due Work Orders Now makes the first work order, and makes the draft agreement **Boiler
   room check** in a second browser window while `agr-7` plays.

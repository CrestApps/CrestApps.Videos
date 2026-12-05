# Work Orders: Set Up the Jobs You Do

**Feature:** `CrestApps.OrchardCore.WorkOrders`

Why a field service company describes its jobs once, how the three lists under Field Service and the service level
policies under Content fit together, and how to set up a service level policy for work orders (business hours, the
warning, minutes to respond and resolve by priority, the statuses that pause the timers), a checklist (sections, kinds
of answer, required questions, a question shown only after a given answer), a work order type (duration, crew,
priority, billing, skills and certifications, signature, photos, checklists and lines) and a sub-status, what can't be
deleted while it is in use, then how a work order starts from its type. The video shows the admin only: no code or
configuration files. The title, description, tags and chapters YouTube shows are in `video.json`; the shot list is in
`shots.md`.

## Recording it again

Fake data only (the company Contoso Heating and Air); no outside service is contacted.

1. `newsite fs Blank` (CrestApps.OrchardCore at `de69f2ee7`): site name **Contoso Heating and Air**, time zone
   America/New_York, SQLite, user `admin`, Blue admin scheme.
2. Enable **Work Orders** (`CrestApps.OrchardCore.WorkOrders`; it turns on Service Levels, Business Hours and
   Timeline), **Skills** (`CrestApps.OrchardCore.Skills`), **Geo, Maps and Territories** (`CrestApps.OrchardCore.Geo`)
   and **Assets** (`CrestApps.OrchardCore.Assets`). Leave Inventory and Scheduling off.
3. Seed, off camera, with one recipe (`Skills` and `BusinessHoursSchedules` steps): the skill **Gas heating**, the
   certification type **Gas safety**, and the business hours schedule **Office hours** (Monday to Friday, 08:00 to
   17:00), which the **Counted on** select of step `sl-2` picks. Copy `App_Data` aside.
4. Narrate (`scripts/narrate.py`) and record the clips in order: `03-service-level`, `04-checklist`, `05-type`,
   `06-sub-status`, `07-together`. Each clip creates the record the next one picks, so they can't be reordered.
   `07-together` opens the New Work Order form and leaves it with Cancel.
5. `snap` the site: the policy, checklist, type and sub-status are the seed of the other Field Service videos of the
   batch.

Notes from the recording:

- A number box keeps the value it holds when typed into, and the mouse wheel changes a focused number box, so the
  recorder clears it first and presses Tab after it (Warn at, Targets, Photos needed, line Quantity and Unit price).
- The delete confirmations of the Field Service lists and of Service Levels are a Bootstrap dialog with **Ok**.
- `07-together` ends with **Cancel** and creates nothing.

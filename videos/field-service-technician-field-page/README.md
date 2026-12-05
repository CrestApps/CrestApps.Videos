# The Technician's Field Page: The Day's Visits on a Phone

**Feature:** `CrestApps.OrchardCore.Dispatch.Mobile`

Why technicians need the job on a phone, how the Field page of My Work is organized, and a technician's day on it: the
list of visits and the badge, directions, call and text, On my way and Arrived, the equipment and its history, the
checklist, parts, notes, photos, the customer's signature, Finish the visit, Can't finish and a follow-up, working
without a connection, a visit given to someone else, and sharing a location. Recorded at a phone-sized viewport. The
title, description, tags and chapters YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso Heating and Air; the technician Jamie Chen; customers with 555 numbers). Nothing is sent
outside the machine; Directions, Call and Text are pointed at, never tapped.

1. `restore seeded`: the snapshot taken before `field-service-dispatch-board` was recorded (Blank site,
   CrestApps.OrchardCore `de69f2ee7`, the seed of that package's `shots.md`); run the site with the dead proxy.
2. Enable **Technician Mobile** (`CrestApps.OrchardCore.Dispatch.Mobile`; it brings **Workforce My Work Portal** and
   **Media**) and **Assets**. Create a role **Technician** with **Access admin panel** and **Use the My Work portal**
   and give it to the users `jamie` and `marcus`. Tick **Technician** on Jamie Chen and set a home base.
3. Asset type **Furnace** and the asset **Alder Street furnace** (Northwind Heating, model `NW-24`, serial
   `NW-24-0451`, 12 Alder Street). On the work order **No heat upstairs**: the asset, the access notes `Side door.
   Ring the bell twice.`, the description `Furnace runs but the upstairs rooms stay cold.`, and the lines Labor 1 and
   Furnace filter 1 (each line needs an id when the form is posted without its scripts). A work order **Annual
   furnace service** on that asset, its visit completed, and the work order completed with **Complete**.
4. Visits for Jamie Chen: **No heat upstairs** 11:00, **Noisy blower** 13:00, **Filter change** 15:00 on the day and
   **Burner inspection** 09:00 the next day; the other visit of Annual furnace service goes to Marcus Hill. Keep the
   location question of Jamie unanswered, and have a neutral picture of a furnace data plate for the file chooser
   (set `VIDEO_PHOTO` to it).
5. The Field page shows times in the device's zone: the recorder sets the browser to the site's time zone. The page
   is drawn in a 390 x 820 phone frame inside the 1536 x 864 screen (a page of the site's own address holds one
   frame, `/__phone`), and the admin parts (`fin-3b`, the board of `loc-2`) use the whole screen. Geolocation is
   granted at 42.3736, -71.1097 for `07-location` only; the other clips hide the location feature so that its
   question doesn't show.
6. Record `07-location` first on the seeded copy (the dot needs a visit still to come today), then restore the copy
   and record `03-visits`, `04-work`, `05-finish` in that order, and `06-offline` (it can start from the copy). The
   admin is signed in with the form between steps; `06-offline` gives tomorrow's Burner inspection to Marcus Hill
   from a second browser context, since a visit under way can't be given to someone else.

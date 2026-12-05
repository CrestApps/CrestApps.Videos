# Dispatch: Schedule Visits and Run the Dispatch Board

**Feature:** `CrestApps.OrchardCore.Dispatch`

Why dispatch, how visits, technicians, the board and the settings fit together, then the tasks in order: what to set
up before the first visit (the Get Started checklist, the Technician capability, shifts, skills, territories, a place
for each job), scheduling a visit with Find Technicians and Assign, reading and using the dispatch board (rows, shifts,
travel, the unscheduled visits, the map, drag and drop, Find technician), optimizing a day, and assigning a crew of two
with its equipment. The video shows the admin only. The title, description, tags and chapters YouTube shows are in
`video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso Heating and Air; technicians Jamie Chen, Marcus Hill, Dana Brooks, Sam Rivera; customers with
555 numbers). The site contacts no provider: geocoding is off, travel uses the built-in estimate. The browser asks for
map tiles; without them the maps are grey with their markers.

1. `newsite <name> Blank` (CrestApps.OrchardCore `de69f2ee7`), site name **Contoso Heating and Air**, time zone
   America/New_York, Blue admin scheme, run with the dead proxy.
2. Features: **Dispatch** (`CrestApps.OrchardCore.Dispatch`), **Workforce Shift Planning**
   (`CrestApps.OrchardCore.Workforce.ShiftPlanning`), **Workforce Time Off**
   (`CrestApps.OrchardCore.Workforce.TimeOff`), **Skills**, **Assets** and **Fleet**
   (`CrestApps.OrchardCore.Assets.Fleet`), **SignalR** (`OrchardCore.SignalR`). **OR-Tools Dispatch**
   (`CrestApps.OrchardCore.OrTools.Dispatch`) is optional for `06-optimize`.
3. Seed with a recipe modeled on the **Field service sample** (`FieldServiceSample`), with the names of `shots.md`
   and `"capabilities": ["Technician"]` on each technician: the team Field Service with its Site coordinates, the
   staff, the territories Boston and Cambridge, the skill Gas heating and the certification Gas safety, the checklist
   Furnace safety check, the three work order types (Furnace installation with People needed
   2 and the Lift as required equipment), the asset Lift 1, and the day's ten work orders, each placed on the map.
   Publish the team's schedule for the recording day and the two days after.
4. `snap seeded`: `field-service-dispatch-in-the-field` and `field-service-technician-field-page` start from it.
5. Record the clips in order: `03-before`, `04-schedule`, `05-board`, `06-optimize`, `07-crews`. They change the same
   day's visits one after the other, so a retake of one clip means restoring the copy and replaying the clips
   before it.

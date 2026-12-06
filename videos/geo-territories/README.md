# Territories and Maps

**Feature:** `CrestApps.OrchardCore.Geo`

Why a service company needs territories, how territories, places and the map settings fit together, and the tasks: add
a territory (the Details, Area and Time and Travel cards: draw its area, list its postal codes, time zone, travel
speed), say who serves it, find the territory of
a place, read the list and delete a territory, set up geocoding, travel times, the built-in estimate and map tiles,
and turn on a map provider (Azure Maps, Google Maps or OSRM). The title, description, tags and chapters YouTube shows
are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso Heating and Air; Jamie Chen, Marcus Hill). No provider is contacted by the site: geocoding
stays on None, and no real key is entered. Map tiles are fetched by the browser; without them the maps are grey with
their shapes (see `shots.md`, "Outside services").

1. Site: **Blank** recipe, site name **Contoso Heating and Air**, run with the dead proxy.
2. Features: **Geo, Maps and Territories** (`CrestApps.OrchardCore.Geo`) and **Dispatch**
   (`CrestApps.OrchardCore.Dispatch`). The provider features **Azure Maps** (`CrestApps.OrchardCore.Geo.AzureMaps`),
   **Google Maps** (`CrestApps.OrchardCore.Geo.GoogleMaps`) and **OSRM** (`CrestApps.OrchardCore.Geo.Osrm`) are
   turned on in clip `07-providers`.
3. Settings, Maps and Geocoding: **Maps start at** 42.3601, -71.0850, zoom 12.
4. Seed: the territory **Boston** (postal codes `021*`, time zone America/New_York, travel speed 35, drawn as a
   rectangle from -71.20, 42.28 to -70.98, 42.42, imported with the `Geo` recipe step), the team Field Service with
   the staff members Jamie Chen and Marcus Hill (Technician capability), and a work order **Radiator stays cold**
   (3 Mill Lane, Cambridge, MA 02142, no pin), made by the recorder's `VIDEO_PREPARE=wo-radiator`. The Geocoding line
   counts every address waiting on the site, so it showed "8 waiting" at the recording (not 1).
5. Record in order: `03-territory` then `04-who-serves`. `03-territory` saves Cambridge off camera at its end (after
   `ter-6`), and `04-who-serves` opens it from the list to show **Who Serves It**. Then `05-find`, `06-settings`,
   `07-providers` (it turns the three provider features on under Tools, Features: Azure Maps and Google Maps are
   ticked after searching `Maps`, OSRM after searching `OSRM`; then a made-up Azure Maps key `not-a-real-key` is
   saved off camera, so that **Remove the key** shows, and OSRM is chosen for Travel times and Routes on maps).
6. The mouse wheel zooms a map: the recorder scrolls with the pointer beside the map. The rectangle is drawn with
   two clicks (corner, then the opposite corner), not a drag.

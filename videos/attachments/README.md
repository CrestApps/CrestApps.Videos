# Attachments

**Feature:** `CrestApps.OrchardCore.Attachments`

Why attachments, and where the file area appears; attaching files to a note on a work order's **Notes and history**
card by **browse**, drag and drop, and paste, removing a wrong pick, and **Add note**; opening a picture in its own tab
and downloading other files; notes that are only files; the kinds, size and number the site accepts, the messages of
refused files (a ZIP, a renamed text file, a file over the limit), and the text kept after a refusal; who may open a
file (a signed-out browser is sent to sign in); redacting to remove files for good; and where else files are attached
(tickets, certificate copies, survey answers). The timeline card itself (notes, mentions, redacting) is the
`timeline-notes-and-attachments` video; this one is about the files. No settings page exists: the limits are named,
never shown as configuration.

## Recording it again

Fake data only (Contoso, Sam Ortiz, `name@example.com`). No outside service.

1. Site: the batch site of `3-01-waivers-attachments` (Blank, **Contoso**, America/New_York, `admin`, Blue admin
   scheme), after `waivers`. Code: CrestApps.OrchardCore `f7028ac5ca` (main, 17 December 2026).
2. Features: **Attachments** (`CrestApps.OrchardCore.Attachments`) and **Work Orders**
   (`CrestApps.OrchardCore.WorkOrders`, which turns on Service Levels, Business Hours and Timeline).
3. Seed (see `shots.md`): the work order type **Boiler service**, the work order **No heat in the east wing**, and
   the test files on the recorder's disk. `snap seeded`.
4. Clips in order, as `admin`: `03-attach`, `04-open`, `05-accept`, `06-access` (the sign-in page in a second,
   signed-out browser context). Chapters `01`, `02` and `07` are slides. Restore `seeded` before each full take.


## What the recording session did

- Same Blank site as `waivers`, restored to its clean seeded copy; turned on **Attachments** and **Work Orders** on the
  Features page (one form with switches: **Apply**, then **Apply and restart**).
- Seed, off camera: the work order type **Boiler service** (the defaults) and the work order **No heat in the east
  wing** (contact Sam Ortiz, `555-0148`, 4 Birch Lane, Cambridge, MA 02139), then `snap aseeded`. The made-up files
  are on the recorder's disk: a boiler label picture, a one-page quote PDF, a gauge picture, a ZIP, a text file
  named `.png`, a 22 MB PDF, and a thermostat picture for the paste.
- Recorded the four clips in one run from the seeded copy, in order, because each adds entries to the work order.
- A recording cannot show the browser's own windows, so: the file dialog of **browse** is not on screen (the files
  are set in it and the list shows them); the picture opens in its own tab, which is recorded; the PDF download is
  shown by a caption on the link; the paste is the browser's paste event with the picture; the drop onto the area is
  the browser's drop event with the file; **Copy link address** is a caption on the link, and the signed-out visit
  shows the sign-in page without the address bar.

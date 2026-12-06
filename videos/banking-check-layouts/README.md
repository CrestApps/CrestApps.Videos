# Check Layouts

**Feature:** `CrestApps.OrchardCore.Banking.Checks`

Why a business needs a check layout for each kind of check paper, how a layout is organized, and how to add one: the
name, the notes, the paper and the sheet, the Check Designer (drag, resize, exact positions, fields left off, the band
kept clear for the check line), the payer and the signatures with a second signature above an amount, the check line
(MICR) with its font, symbol characters and business check format, the calibration, and the default check layout on
the Checks card of a bank account. Writing and printing checks, the register and the automation each have their own
video. The video shows the admin only: no code or configuration files. The title, description, tags and chapters
YouTube shows are in `video.json`.

## Recording it again

Recorded on a **fresh site** with fake data only (the company Contoso Ltd, the account Contoso Operating at Woodgrove
Bank with test numbers, a made-up signature picture), so it needs no mask script.

1. Set the site up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin` (the site of batch
   `2-01-banking`).
2. Enable **Bank Accounts** and **Checks** (ids in `shots.md`), and **Audit Trail** for the videos that follow.
3. Seed, off camera: the account **Contoso Operating**, the layout **Woodgrove pre-printed**, and a made-up signature
   PNG (`shots.md`, "Seed data").
4. Record the clips in order: `03-layout`, `04-designer`, `05-payer`, `06-micr`, `07-calibrate` (one visit of the page
   New Check Layout, saved in `07-calibrate`), then `08-default`. Chapters 01 and 02 are slides.
5. Take a snapshot: `banking-writing-and-printing-checks` starts from this state.

The recording session completes this section with what it actually did.

## Notes from the take

- No narration was changed.
- The page **New Check Layout** is one visit in the script, but each clip is recorded on its own: every clip opens the
  page again and, off the camera, fills in what the clips before it did (the name and notes, then the payer, then the
  signature and the check line), so the last clip, `07-calibrate`, saves a layout that has all of it.
- The signature is a made-up scribble ("J. Chen") drawn for the take, kept outside the repository.
- The **Paper** and **Sheet** lists are native lists, which the browser does not draw while it is recorded: the take
  steps through the options and the closed box shows each choice.
- **Woodgrove pre-printed** is made off the camera before the first clip.

## Seen on screen, not fixed

- The hint under the canvas of the **Check Designer** ends "The calibration above moves everything.", but the
  **Calibration** card is the last card of the page, below the designer.
- Typing in **Top** of the designer's bar moves the field with each digit, so a field flies up while `216` is typed.


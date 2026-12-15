# Open Shift Rules and Shift Swaps

**Feature:** `CrestApps.OrchardCore.Workforce.ShiftPlanning`

Why each team sets its own rule for open shifts and trades, where the two settings are, and what each rule does on
the real screens: an open shift filled by the first eligible claim, an open shift awarded by seniority after a day
(the Awarded time and each claim's Seniority date), a swap of two shifts that applies when the colleague accepts,
Turn Down for and Take Back for on a trade, the schedule's Change Log after a swap, and the Off team badge on the
planner board. Posting and approving with a manager are the `workforce-open-shifts-and-trades` video. The video
shows the admin only: no code or configuration files. The title, description and tags YouTube shows are in
`video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (the company Contoso and made-up people), so it needs no mask script.

1. Start a fresh site from the shared Release build with the **Blank** setup recipe (`newsite wfshifts2 Blank`): site
   name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy. Set the site's time zone to Pacific.
2. Enable **Workforce**, **Workforce Shift Planning** and **Workforce Time Off** (`CrestApps.OrchardCore.Workforce`,
   `CrestApps.OrchardCore.Workforce.ShiftPlanning`, `CrestApps.OrchardCore.Workforce.TimeOff`) before any team is
   made. Labor Rules, Time Clock, My Work and OR-Tools stay off.
3. Seed the base records of `shots.md` (four teams, four staff members, two shift templates, one coverage
   requirement, the published two-week schedule of Service Desk, the time-off types, policy and balances), `snap
   base`, then the records "For this video" (Elena Rossi and the draft schedule **Later draft**).
4. Narrate, and record the clips in order: `03-first`, `04-seniority`, `05-swap`, `06-back`, `07-log`. Record while
   week 1 of the schedule is still ahead.

## Notes from the take

- No narration change: every step matches the screen. The recorder follows `shots.md` ("Next Monday" was 21 December 2026, so week 1 is 21 to 27 December and the draft **Later draft** is the week of 25 January 2027).
- Seed, as it was done: the four teams, the five staff members (Elena Rossi added for this video, her **Until** set to the recording day), the **Day** and **Late** templates, the **Phones** requirement, the published two-week schedule (26 shifts), the **Vacation** and **Sick time** types, the **Vacation** policy and the 40-hour opening balances were made by a script that drives the admin forms (nothing is typed on camera). The shifts were added with the board's **Add** link, **Use Its Times** and **Save**.
- Checked on screen: the list row of the first shift carries **First to claim** and **Posted on its own**; **Record a Claim** under the first-to-claim rule shows "The claim filled the shift." and the claim reads **Got the shift**; the seniority shift shows **Awarded** with a date (a day after posting), and each claim **Waiting**, the time it was made and **Seniority** (the hire date here); Sofia Reyes reads **Can take it**; the buttons read **Turn Down for ...**, **Take Back for ...** and **Decline**; the swap's Change Log has the two **Swapped** rows (**Version 1**, **Worker's request**, **Shift swap**) and no other row; Elena Rossi's row carries **Off team**.
- Daniel Okafor's Saturday shift (filled in `03-first`) is offered under **Shift** in `06-back`, so the Friday fallback of `shots.md` was not used.
- The mouse is moved by the recorder; the date and time fields are filled, not typed.
- Possible bugs, both seen on screen: a trade page keeps **Decline** beside **Turn Down for** and **Take Back for**; the team editor has no hint under **Shift trades** while the selects beside it have one.

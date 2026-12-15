# Time Off: What Happens to a Request

**Feature:** `CrestApps.OrchardCore.Workforce.TimeOff`

Why rules answer a time-off request before a manager does, where the limits are, and every outcome on the real
screens: a request refused for blackout dates, for the balance and for time off already there; a request an
allotment approves at once; a waitlisted request that is approved when a place frees up; shifts taken off the
schedule by approved time off and put back when it is canceled, with the Change Log rows; and a request declined
and one withdrawn. Setting up allotments and blackout dates, and approving by hand, are the
`workforce-time-off-requests` video. The video shows the admin only: no code or configuration files. The title,
description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (the company Contoso and made-up people), so it needs no mask script.

1. Start a fresh site from the shared Release build with the **Blank** setup recipe (`newsite wfshifts2 Blank`): site
   name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy. Set the site's time zone to Pacific.
2. Enable **Workforce**, **Workforce Shift Planning** and **Workforce Time Off** (`CrestApps.OrchardCore.Workforce`,
   `CrestApps.OrchardCore.Workforce.ShiftPlanning`, `CrestApps.OrchardCore.Workforce.TimeOff`) before any team is
   made.
3. Seed the base records of `shots.md`, `snap base`, then the records "For this video": the allotment **Service Desk
   time off**, the blackout dates **Year-end rush**, and two pending Sick time requests.
4. Narrate, and record the clips in order: `03-refused`, `04-auto`, `05-waitlist`, `06-removed`, `07-decide`. Record
   while week 2 of the schedule is still ahead.

## Notes from the take

- No narration change: every step matches the screen.
- Seed as it was done: the base records and the records of this video were made by a script that drives the admin forms (nothing is typed on camera). "Next Monday" was 21 December 2026, so week 2 is 28 December to 1 January. The blackout dates **Year-end rush** are 18 to 31 December **2027** (the recording day was 15 December 2026, so a range "two months ahead" that still reads as year-end is a year ahead); the refused request of `03-refused` asks for 20 and 21 December 2027.
- Checked on screen: the blackout refusal shows the dates' own message; Jamie Chen's balance refusal reads "40 available, 80 asked for"; the overlap refusal for Daniel Okafor reads "already has time off or a request from 12/30/2026 to 12/30/2026"; **Check First** gives **Approved at once** and, for the second person, **Waitlisted** with the day marked full; the page of an allotment approval carries **Approved by the allotment** and its list row **Within allotment**; Jamie Chen's waitlisted request is **Approved** right after Sofia Reyes's is canceled; with **Take them off the schedule** the approved Tuesday leaves the schedule (change log row **Removed**, **Worker's request**, **Approved time off**) and comes back after the cancel (**Added**, **Time off canceled**).
- Sofia Reyes's and Jamie Chen's Monday shifts carry **Needs cover** while the team still flags shifts (the first part of the video); it is not mentioned.
- Possible bugs, both seen on screen: **Withdraw** shows the message "The time off has been canceled and the balance given back." although nothing was approved; the hint under **Cancel the Time Off** says shifts already taken off the schedule are not put back, yet they are (the change log row **Added** says so).

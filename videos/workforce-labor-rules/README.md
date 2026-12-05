# Workforce Labor Rules

**Feature:** `CrestApps.OrchardCore.Workforce.LaborRules`

Why schedules need their limits checked before they go out, how rule sets, overrides and predictability pay fit
together, and how to create a rule set for a team, add rules that warn, block or need an override, read the broken
rules above the planner board, fix the one that blocks and publish with an override, review the Rule Overrides list,
and approve or waive the predictability pay of a late change. The video shows the admin only: no code or configuration
files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Recorded on a **fresh site** with fake data only (the company Contoso, the team Customer Support, the workers Jamie
Chen, Priya Patel and Marcus Hill), so it needs no mask script.

1. Set the site up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`.
2. Enable **Workforce Labor Rules** (`CrestApps.OrchardCore.Workforce.LaborRules`); it turns on Workforce Shift
   Planning, Workforce, Staff, Teams, Skills and Calendars. Import a recipe that sets the site time zone
   (America/Chicago) and a `Workforce` step with the team **Customer Support** (time zone America/Chicago) and the
   workers Jamie Chen and Priya Patel (members) and Marcus Hill (manager). No user accounts are needed: the video
   is recorded as `admin`.
3. Seed, off camera, the draft schedule of the team for next week (Monday to Sunday) with the shifts of `shots.md`
   ("Seed data"): **Start a Schedule** and **Edit Shift** on the board, or post the same forms. The editor adds no
   breaks; leave "Breaks and activities" as it is. No rule set exists before the first clip.
4. Record the clips in order, without restoring between them: `03-ruleset` and `04-rules` create and save the rule set
   **Contoso hourly staff**; `05-check` fixes Priya Patel's Tuesday shift and publishes the schedule with an override;
   `06-overrides` shows the override; `07-pay` moves Priya Patel's published Wednesday shift (13:00 to 21:00) and
   approves the entry. Chapters 01, 02 and 08 are slides. The optional insert of `check-5` (signed in without the
   Override labor rules permission) is not recorded.

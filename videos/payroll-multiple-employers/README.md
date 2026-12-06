# Payroll for Multiple Employers

**Feature:** `CrestApps.OrchardCore.Payroll.MultipleEmployers` (with `CrestApps.OrchardCore.Payroll`)

How a payroll administrator runs payroll for several employers on one site: turning on Multiple Employers, the
Employers list with the Your company badge, adding an employer that starts from the New Employers settings, the
Employer field and filter on pay runs and pay profiles, the Payroll card of a person paid by two employers, the
employer filters of Liabilities, Filings and Year End, the per-employer permissions in the role editor, and making an
employer inactive instead of deleting it. The video shows the admin only: no code or configuration files. The title,
description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

1. Site of batch `2-02-payroll-setup` (setup recipe **Blank**, site name **Contoso**), after every other video of
   the batch. Off camera: turn on **Multiple Employers**, and set Settings, Payroll, **New Employers** to `US` and
   `USD`.
2. Seed as `shots.md` lists: the bank account *Contoso Logistics Operating*, the empty role *Logistics Payroll
   Clerk*, a draft pay run of Contoso; after `03-employers`, Diego Ramirez's pay profile with Contoso Logistics.
3. Record the clips in order: `03-employers`, `04-runs`, `05-filters`, `06-permissions`, `07-inactive`.
4. This is the last video of the batch: Multiple Employers stays on and changes the screens of the other videos.

### What the December 2026 recording did

- Recorded on the `payroll` site of batch `2-02-payroll-setup` after the pay items video. **Multiple Employers** was
  turned on off camera, then **Settings, Payroll, New Employers** was saved with `US` and `USD` (the **Least net pay**
  of Calculation was already empty). Seeded off camera: the bank account *Contoso Logistics Operating* (no owner), the
  role *Logistics Payroll Clerk* (no permission) and a draft regular pay run of Contoso (its own page says #1).
- `03-employers` types the name, legal name and tax id on camera, then the signatory and the contact. The
  registrations, **Where people work**, the address and the funding account are filled in off camera, and the clip
  scrolls through them before **Save** ("The employer has been added."), so the step is not as long as typing it all.
  **Logo** shows `payroll/logo.png` as a placeholder, not a value.
- Between `03-employers` and `04-runs`, Diego Ramirez got a pay profile with Contoso Logistics off camera (employer
  and **Every two weeks** only, so it still reads Not ready to pay). He already had a pay profile with Contoso from the
  earlier videos, which is why Add Pay Profile found Contoso Logistics preselected.
- `04-runs` adds a draft regular pay run of Contoso Logistics (#2). The employer list of the filter on **Pay Runs**
  and the employer lists of the pay run editor, Liabilities, Filings and Year End are native selects and cannot be
  filmed open; the captions name their entries. The filter only shows once there are two employers.
- On Jamie Chen's Payroll card **Add Pay Profile** stays (she has no profile with Contoso Logistics). Year End starts
  on the year 2025, Liabilities and Filings on 2026.
- `06-permissions` ticks **Prepare pay runs for Contoso Logistics** and **Manage pay profiles for Contoso Logistics**
  and saves (the page returns to the Roles list, so `per-3` opens the role again). The role keeps both permissions.
- `07-inactive`: Delete is refused with "It is in use and can't be removed: one pay profile. Make it inactive
  instead." as a red message in the top right; clearing **Runs payroll** and saving gives the **Inactive** badge. The
  site ends with Contoso Logistics inactive, Multiple Employers on.
- The password is confirmed off camera at the start of the clips of the Pay and Liabilities pages.

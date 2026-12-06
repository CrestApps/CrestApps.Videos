# Income Tax Rules

**Feature:** `CrestApps.OrchardCore.Taxation.IncomeTax` (with `CrestApps.OrchardCore.Taxation.IncomeTax.UnitedStates`)

How a payroll or tax user keeps the taxes of every pay as dated income tax rules: the United States federal rules for
2026 added by a recipe, the list with its tags and search, adding a flat rate rule card by card (The Tax, Rate, When),
the fields for state and local taxes, the other kinds of rule (share of another tax, tax table or brackets, fixed
amount, the Form W-4 rule) and the tax tables they read, dated versions of a tax with the overlap check, verifying a
rule, turning a version off and deleting one. The video shows the admin only: no code or configuration files. The
title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

1. Site of batch `2-02-payroll-setup` (setup recipe **Blank**, site name **Contoso**), after
   `payroll-settings-teams-and-access`: Payroll, United States Income Tax, United States Payroll Filings, Bank
   Accounts and Teams on, Canada Income Tax off. The federal rules recipe was run when the site was set up; running it
   again on camera updates the same rules and tables.
2. Nothing else to seed: the rules of the recipe and `US-WA-SUI` (from the company video) are listed.
3. Record the clips in order: `03-recipe`, `04-flat-rate`, `05-local`, `06-kinds`, `07-verify`. The rule
   `US-WA-PFML` is made in `04-flat-rate`, given a second version in `07-verify`, and both versions are deleted
   (one on camera, one off camera) so the later videos' pay previews are unchanged.
4. Fourth of the batch: `payroll-pay-profiles` follows.

### What the December 2026 recording did

- Recorded on the `payroll` site of batch `2-02-payroll-setup` as the settings video left it. The federal rules recipe
  had been run at set-up; running it again on camera (Tools, Recipes, filter `federal`, **Run**, the dialog "Are you
  sure you want to run the recipe?", **Yes**) left the nine rules as they were (eight federal ones and *Washington
  unemployment (SUI)*), all **Not verified**.
- **Verify** acts at once: the row's Actions menu has no confirmation dialog for it (only **Delete** asks), so the
  narration of `ver-3` says "click Verify" and the take does not confirm. The message "The income tax rule ... is
  marked as verified." appears and the tag reads **Verified**, with the tooltip "Verified by admin".
- The federal tax tables are **not** open ended: each has Effective from 01/01/2026 and Effective to 12/31/2026.
- The three native lists (Income taxed, Paid by, Applies to, Worked out as, Tax table) cannot be filmed open, so their
  entries are named in a caption. The Tax table list reads "None" until a table is chosen.
- The rule `US-WA-PFML` was added in `04-flat-rate` (0.74 %, wage base 184500, from 1/1/2026), given the last day
  2026-06-30 in `07-verify` and followed by a second version (0.80 % from 2026-07-01, first typed as 2026-06-01, which
  the form refused with the "Another version of US-WA-PFML is in effect on some of the same days" message). The
  second version was turned off and deleted on camera and the first one deleted off camera at the end, so the rule
  list is back to the nine rules; only `US-FIT` stays **Verified**.
- Clips `03-recipe` to `07-verify` were recorded in one take from the settings video's site, except that `07-verify`
  and `04-flat-rate` were recorded again after the first take's confirm step failed.

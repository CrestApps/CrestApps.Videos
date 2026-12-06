# Shot list: Payroll, Calculate, Review and Approve

Source paths are relative to the CrestApps.OrchardCore repository root. `Payroll/` is
`src/Modules/CrestApps.OrchardCore.Payroll/`, `Payroll.Core/` is `src/Core/CrestApps.OrchardCore.Payroll.Core/`.

Second video of batch `2-03-payroll-runs`, recorded on the site `payroll-pay-runs` left.

## Site

- The site of `payroll-pay-runs/shots.md`: setup recipe **Blank**, site name **Contoso**, the **Payroll sample** recipe
  run, user `admin` / `Password1!`. It already has **Approvals** on (Payroll needs it) and the approval policy **Pay
  run approval** that Payroll seeds (`Payroll/Services/PayRunApprovalPolicySeeder.cs`).
- Settings, Payroll, card **Separation of Duties**: **The person who prepared a pay run may approve it** must be
  **off** (the default). `sub-3` only points at it.
- A second user who approves: see Seed data. Record the clips as `admin` except `07-decide`, whose steps `dec-1` and
  `dec-3` are recorded signed in as `priya.patel` (sign out and in off camera, between takes).
- Every pay page asks for the password: confirm it off camera before each clip (for both users).
- Record while the run's pay date is in 2026 (see `payroll-pay-runs/shots.md`).

## Seed data

Expects from `payroll-pay-runs`: the regular run (Draft) with the inputs Jordan Smith REG 80 hours, Jordan Smith OT 4
hours, Riley Chen BONUS 500; the supplemental run *Quarterly bonus* (Draft, no input).

Before `03-calculate`, off camera, in this order:

| What | Where | Values |
| --- | --- | --- |
| Roles | Tools, Recipes, **Payroll: sample roles**, **Run** | Adds the roles Payroll administrator, Payroll clerk and Payroll approver (`Payroll/Recipes/payroll-sample-roles.recipe.json`). |
| User | Access Control, Users, **Add User** | User name `priya.patel`, Email `priya.patel@example.com`, Password `Password1!`, role **Payroll approver** (Access admin panel, Approve pay runs, View pay runs, View payroll reports). Not a staff member. |
| A blocker | Staff, All Staff, **Sam Rivera**, section **Pay** (confirm the password), card **Payroll**, **Open**; card **Tax ID** | Tick **Remove the tax id**, **Save**. The profile then reads *Not ready to pay* ("Enter the tax id."). |

Between `iss-2` and `iss-3` (off camera): on Sam Rivera's pay profile, card **Tax ID**, type `987-65-4323` under
**New tax id**, **Save** (the sample's own value). The narration of `iss-2` says it; the clip need not show the profile.

Between `dec-2` and `dec-3`: `dec-2` is recorded as `admin` (the run back to Calculated, then **Submit for Approval**).

What this video leaves: the regular run **Approved** (approved by Priya Patel), with the four draft statements; the run
*Quarterly bonus* **Cancelled**; the user `priya.patel`; the setting still off. The next video processes the approved
run.

## Clips

### 03-calculate: Calculate the run

Source: `Payroll/Views/PayRuns/Details.cshtml` (button **Calculate**, card **Totals**: Statements, Gross, Employees'
taxes, Deductions, Net pay, Employer's taxes, Employer contributions, Cash needed; line "Calculated {date} by {user}."),
`Payroll/Controllers/PayRunsController.cs` (`Calculate`, message "{run} has been calculated."),
`Payroll.Core/Services/PayRunServices.cs` (`CalculateAsync`). Route `/Admin/payroll/pay-runs/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `calc-1` | Menu Payroll, Pay Runs; **Open** on the regular run | The run's page (password confirmed off camera): highlight the three inputs. Click **Calculate** in the bottom bar. | The message after calculating. |
| `calc-2` | Same | Highlight the badge **Calculated** and the line "Calculated … by admin." | The first card. |
| `calc-3` | Card **Totals** | Highlight Gross, Employees' taxes, Deductions, Net pay, then Employer's taxes and Employer contributions. | The Totals card. |
| `calc-4` | Same | Highlight **Cash needed**. | Cash needed. |

### 04-issues: Blockers and warnings

Source: `Payroll/Views/PayRuns/Details.cshtml` (the issues alert: "1 blocker: fix it and calculate again before
submitting.", lines "⛔ {name}: {message}"; **Submit for Approval** disabled while a blocker is listed),
`Payroll.Core/Services/PayProfileServices.cs` (blocker "Enter the tax id."), `Payroll/Views/PayProfileTaxId.Edit.cshtml`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `iss-1` | The run's page | Highlight the yellow box: "1 blocker: fix it and calculate again before submitting." and "⛔ Sam Rivera: Enter the tax id." | The blocker line. |
| `iss-2` | Same, bottom bar | Highlight the disabled **Submit for Approval**. (Off camera after the step: enter Sam's tax id, see Seed data.) | The disabled button. |
| `iss-3` | Same | Click **Calculate**. The yellow box is gone; if warnings are listed (blue box, no stop sign), highlight one. | The page without blockers. |
| `iss-4` | Card **Inputs of this run** | Highlight Jordan's OT row (no change made). | The inputs. |

### 05-register: The register

Source: `Payroll/Views/PayRuns/Details.cshtml` (card **Register**), `Payroll/Views/Items/PayStatement.Fields.SummaryAdmin.cshtml`
(name and employee number), `PayStatement.Tags.SummaryAdmin.cshtml` (badges "Gross …", "Net …", "1 warning"),
`PayStatement.Buttons.SummaryAdmin.cshtml` (**Open**), `Payroll/Views/PayRuns/Statement.cshtml`,
`Payroll/Views/Shared/PayStatementLines.cshtml`. Route `/Admin/payroll/pay-runs/statements/{id}`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `reg-1` | Card **Register** | Highlight the four rows (Avery Lee P101, Jordan Smith P102, Riley Chen P103, Sam Rivera P104) with their Gross and Net badges. | The register. |
| `reg-2` | **Open** on Jordan Smith | Page **Jordan Smith**: badge **Draft**; in **Lines** highlight `REG` Regular (Hours 80, Rate 24) and `OT` Overtime (Hours 4, Rate 36), then the tax lines. | Jordan's lines. |
| `reg-3` | Same | Scroll to **Gross** and **Net pay**; click the breadcrumb back to the run. | The run's page. |

### 06-submit: Submit for approval

Source: `Payroll/Views/PayRuns/Details.cshtml` (**Submit for Approval**; "Approval: Pending." with the link **Open the
approval request**; the info box with the refusal), `src/Core/CrestApps.OrchardCore.Approvals.Core/Services/ApprovalService.cs`
("You asked for this approval, so you can't decide it."), `Payroll/Views/PayrollSettings.Edit.cshtml` (card
**Separation of Duties**). Routes `/Admin/payroll/pay-runs/{id}`, `/Admin/settings/payroll`.

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `sub-1` | The run's page | Click **Submit for Approval**. Message "{run} has been submitted for approval."; badge **Waiting for approval**; highlight "Approval: Pending." and **Open the approval request** (do not click). | The first card. |
| `sub-2` | Same | Highlight the blue box "You asked for this approval, so you can't decide it." | The box. |
| `sub-3` | Menu Settings, Payroll | Card **Separation of Duties**: highlight **The person who prepared a pay run may approve it** (unticked) and its hint. Do not save. | The checkbox. |
| `sub-4` | Same card | Highlight **People may change their own pay in the admin pages** and **Employees review their coming pay before the run is submitted** with their hints. Leave the page without saving. | The card. |

### 07-decide: Reject or approve

Source: `Payroll/Views/PayRuns/Details.cshtml` (card **Your approval**: **Note**, **Approve**, **Reject**; the
**Calculate Again** dialog "Calculate the run again? Its approval is withdrawn, and the run must be submitted for
approval again."), `Payroll/Controllers/PayRunsController.cs` (`Decide`: "Your approval has been recorded." / "Your
decision has been recorded."), `Payroll.Core/Services/PayRunServices.cs` (issue "The approval was rejected: {note}").

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `dec-1` | Signed in as `priya.patel`: Payroll, Pay Runs, **Open** on the run | Card **Your approval**: **Note** `Check Jordan's overtime`, click **Reject**. Message "Your decision has been recorded." | The run, Calculated. |
| `dec-2` | Signed in as `admin`: the run's page | Highlight "The approval was rejected: Check Jordan's overtime" in the box; click **Submit for Approval**. | Waiting for approval. |
| `dec-3` | As `priya.patel`: the run's page | Click **Approve** (no note). Message "Your approval has been recorded."; the green badge **Approved**; "Approval: Approved." | The approved run. |
| `dec-4` | As `admin`: the run's page | Click **Calculate Again** to show its dialog; click the dialog's cancel button. | The run still Approved. |

### 08-cancel: Cancel a run

Source: `Payroll/Views/PayRuns/Details.cshtml` (**Cancel the Run**, dialog "Cancel the pay run? Its draft statements are
removed and it can't be calculated again.", buttons **Cancel the Run** and **Keep It**), message "{run} has been
cancelled.".

| Step | Page | Do | End frame |
| --- | --- | --- | --- |
| `can-1` | Payroll, Pay Runs, **Open** on *Quarterly bonus* | Click **Cancel the Run**; the dialog. | The dialog. |
| `can-2` | Same | Point at **Keep It**, click **Cancel the Run**. The badge reads **Cancelled**. Back on Pay Runs: the regular run Approved, *Quarterly bonus* Cancelled. | The list. |

## Verify on screen

- `calc-1`: the run has no blocker other than Sam's (the sample's profiles are complete); the bottom bar shows
  **Calculate**, **Cancel the Run**.
- `iss-1`: the box shows the bold count line and the stop sign `⛔` in front of the blocker.
- `iss-3`: whether the sample produces any warning. If none, the box disappears and the narration's second sentence is
  said over the clean page (it describes what a warning would be).
- `reg-2`: the overtime rate shows `36` (24 × 1.5, `OT` multiplier 1.5 in `Payroll.Core/Services/PayCodeSeeder.cs`).
- `sub-1`: "Approval: Pending." prints the Approvals status name (see "Possible bugs").
- `dec-1`: Priya sees **Your approval** only if the Approvals policy lets her decide (she has Approve pay runs and View
  pay runs). If the card does not show, read the blue box's reason; she may need the permission Approvals asks for to
  act on requests.
- `dec-1`: the Note is optional for Reject in the form; check that a reject without a note also works (the narration
  types one).
- `dec-3`: the green badge (`text-bg-success`) for Approved.

## Docs fixes

- `user-manual/finance/payroll-pay-runs.md`, "Calculate and review": the totals are named **Statements**, **Gross**,
  **Employees' taxes**, **Deductions**, **Net pay**, **Employer's taxes**, **Employer contributions** and **Cash
  needed**; the page lists them loosely. It does not say that **Submit for Approval** is disabled while a blocker is
  listed.
- Same page, "Approve": the buttons are **Submit for Approval**, **Approve** and **Reject** in a card **Your approval**
  with a **Note**; the page writes "Submit for approval". It does not say that a rejection returns the run to
  Calculated with the note listed, nor that the preparer sees "You asked for this approval, so you can't decide it."
- Same page: "**Cancel the run** removes its statements": the button is **Cancel the Run** and the dialog offers
  **Keep It**.

## Possible bugs

- `Payroll/Controllers/PayRunsController.cs` (`DetailsModelAsync`): `ApprovalStatus = request.Status.ToString()`, so
  the run's page reads "Approval: Pending." with the enum name, never localized.
- `Payroll/Views/PayRuns/Details.cshtml`: after a rejection the issue "The approval was rejected: …" is shown in the
  same box as warnings with no stop sign, but nothing marks it as a rejection (no badge on the list either: the run is
  only *Calculated*).
- `Payroll/Views/PayRuns/Details.cshtml`: the status badge of **Cancelled** uses the neutral style, like Draft; on the
  list, nothing distinguishes a cancelled run but the word.

## Docs embeds

- `src/CrestApps.Docs/docs/user-manual/finance/payroll-pay-runs.md`: the whole video at the top of "Calculate and
  review"; chapters `calculate` (03), `issues` (04) and `register` (05) on "Calculate and review"; `submit` (06) and
  `decide` (07) on "Approve"; `cancel` (08) on the paragraph "Cancel the run".
- `src/CrestApps.Docs/docs/modules/payroll.md`: chapter `decide` (07) on "Pay runs" (approval).

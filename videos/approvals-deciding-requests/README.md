# Approvals: Deciding Requests

**Feature:** `CrestApps.OrchardCore.Approvals`

How a request for approval is made (a pay run submitted for approval), how it reaches the approver (the notification
and Approvals, Requests, Waiting for me), what the request page shows, how to approve or reject with a note, and how
the person who asked follows and withdraws requests under My requests. Admin screens only.

## Recording it again

1. Blank site **Contoso**, then Tools, Recipes: **Payroll sample** and **Payroll: sample roles**. Turn on
   **Notifications**.
2. Users `priya` (Priya Patel) and `marcus` (Marcus Hill) with the role **Payroll approver**.
3. Four pay runs for Contoso (`Regular pay 1` to `Regular pay 4`, consecutive periods), each calculated by `admin`.
4. Clips in order: `03-ask` (admin), `04-inbox`, `05-request`, `06-decide` (priya), `07-mine` (admin). Regular pay 1
   is approved, 2 rejected, 3 withdrawn; 4 is kept for `approvals-policies`.

## Notes from the take

- No narration changed. The screen matched every step.
- The admin confirms the password once off camera before the first pay run is submitted (Payroll asks for it once per
  10 minutes); the recording starts after that.
- Regular pay 2 and 3 are submitted off camera as `admin` before `04-inbox`, so priya sees three requests under
  **Waiting for me**; `priya` signs in with a saved session (no sign-in is shown).
- The status line of the request reads "Waiting: 0 of 1 approvals"; the withdraw button is a link styled as a button. Both
  are shown as they are.
- Regular pay 1 ends **Approved** (Totals match the time sheets.), Regular pay 2 **Rejected** with a note, Regular pay 3
  **Withdrawn**; Regular pay 4 stays calculated for `approvals-policies`.

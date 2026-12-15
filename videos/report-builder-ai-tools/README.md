# Report AI Tools

**Feature:** `CrestApps.OrchardCore.Reports` (with `CrestApps.OrchardCore.Reports.Builder`,
`CrestApps.OrchardCore.Reports.Subscriptions` and `CrestApps.OrchardCore.AI.Agent`)

The AI tools of the Reports modules, used in real conversations in the admin chat: ticking the **Reports** and
**Report Builder** categories on the Capabilities tab of an AI profile; listing, running and exporting a report;
asking the data when no report fits (data sets, their fields and an ad hoc query); building a report (a report group,
a designed report, a change undone by restoring a version); saving, listing and deleting report views; sharing a
report with a role and by an emailed share link, and deleting a report and a group after the approval card; and
scheduling, listing, sending and deleting a report subscription. The two agents that carry the same tools are named on
a slide. The Report Builder, the Reports page, subscriptions, AI profiles and the chat widget have their own videos.

## Recording it again

Fake data only (Contoso, the staff users at example.com). The AI answers are real (the recording site's Azure OpenAI
connection) and differ between takes; no other outside service is contacted.

1. Site: the Report Builder site of batch `1-01-rb-core` (Blank recipe, Contoso, `seed-reports-data.py` run the day of
   the recording, the four ready-made reports imported as admin).
2. Features: add Orchard Core AI Agent, Report Subscriptions, AI Chat, AI Chat Admin Widget, Email and SMTP. Email
   uses the SMTP **Specified pickup directory**, so share links and report emails are written to files.
3. Seed (see `shots.md`): the AI profile **Report assistant** with no tools ticked, set as the admin widget's chat
   profile, and the report view **Calls this month**.
4. Record in order, as `admin`, in one session: `03-tools`, `04-run`, `05-query`, `06-build`, `07-views`, `08-share`,
   `09-subscriptions`. Restore the seeded snapshot before each full take.

The recording session completes this section with what it actually did.

## What the recording session did

- Built a Blank Contoso site with the Reports, Report Builder, Subscriptions, Contact Center and CRM features, the
  seeded call and activity data, four designed reports, a "Calls this month" view, the Sales team and Support team
  roles with five staff users, and a "Report assistant" Chat profile with no tools ticked.
- Recorded the clips in order on one copy of the site; the clips after 03-tools start from a snapshot that has the
  report tools ticked, so each run of a clip can be repeated. The answers are live from the model, so a clip is
  repeated until the answer is clean (a report saved with a design warning is not kept).
- The assistant must be given dates in its prompts (a sub-agent does not know today's date), and a designed report is
  found by searching for it first, then getting it by its id.
- The Excel link the assistant returns is shown, not clicked: the link's host is not reachable from the recording PC.
- The share link is emailed to a pickup directory, never shown. The Sharing tab shows the role that was ticked.

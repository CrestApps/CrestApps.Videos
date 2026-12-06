# Learning Reports, Bulk Enrollment and Export

**Feature:** `CrestApps.OrchardCore.Learning`

Reading and moving the enrollment records: the Course completion, Inactive learners and Learner transcript reports
with their filters and Export, the four data sets of the Learning data source in the Report Builder, the Enroll
learners step of a data pipeline (its three cards, a run, the Rejected output), and the Learning enrollments step of
a deployment plan. Designing a report is covered by the Report Builder videos. The video shows the admin only: no
code or configuration files, and the exported file is never opened. The title, description and tags YouTube shows
are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the site of batch `2-12-learning-enrollment-and-learners`, from its `seeded` snapshot (see `shots.md`,
"Seed data"), with fake data only, so it needs no mask script.

1. Restore the `seeded` snapshot and start the site. Enable **Reports** (`CrestApps.OrchardCore.Reports`), **Report
   Builder** (`CrestApps.OrchardCore.Reports.Builder`), **Data Pipelines** (`OrchardCore.DataPipelines` with
   `OrchardCore.DataPipelines.Core`) and **Deployment** (`OrchardCore.Deployment`).
2. Off camera, as `admin`:
   - Tools, Data Pipelines, Pipelines, **Add Pipeline** `Enroll learners in First Aid`. Add the source **Read a data
     source** with the data set **Users**, title `Learners`, fields **User id** and **User name**, and the filter
     **Roles** **contains** `Learner` (the four learners; **Preview** shows four rows). **Publish** it (a warning that
     nothing uses the output is fine: **Publish anyway**).
   - Tools, Deployments, Plans, **Add Deployment Plan** `Learner records`, and nothing else.
   - Take a snapshot of this state.
3. Record `03-completion`, `04-inactive`, `05-builder`, `06-pipeline`, `07-export` in this order, as `admin`.
   `06-pipeline` enrolls the four learners in First Aid Refresher, so it changes the numbers of the reports: the
   first two clips must come before it. `05-builder` leaves a draft report behind (the designer saves one when a data
   set is added); nothing later needs it.

Differences from the shot list that the recording has to follow:

- The **Inactive learners** report is empty on a site made the same day (the period is 14 days); the clip shows its
  columns only.
- **Include the progress on each course item** is already ticked when the form opens; the clip points at it.
- The pipeline designer puts a new step on top of the source, so the clip moves the diagram off camera before it adds
  **Enroll learners**, then connects the source to it by dragging the output dot to the input dot.
- The step must be published (**Publish**, then **Run**) before a run can use it; the run's delivery line is in the
  History tab of the designer.

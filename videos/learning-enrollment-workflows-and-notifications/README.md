# Learning Notifications, Reminders and Workflows

**Feature:** `CrestApps.OrchardCore.Learning`

What Learning sends and automates around enrollments: the notifications for an enrollment request, an enrollment, a
declined request, a course due soon or overdue and a completion that needs review; the hourly Learning upkeep task
behind the reminders; the Learning events and tasks of the workflow editor, with a workflow that enrolls a learner in
the next course when one is completed; and the two Learning events of a webhook. Changing an enrollment by hand is
the `learning-enrollment-changes` video; the Audit Trail entries are shown there. The video shows the admin only: no
code or configuration files. The title, description and tags YouTube shows are in `video.json`; the shot list is in
`shots.md`.

## Recording it again

Recorded on the site of batch `2-12-learning-enrollment-and-learners`, from its `seeded` snapshot (see `shots.md`,
"Seed data"), with fake data only, so it needs no mask script.

1. `restore seeded`, `startsite`. Enable **Workflows** (`OrchardCore.Workflows`), **Background Tasks**
   (`OrchardCore.BackgroundTasks`) and **Webhooks** (`CrestApps.OrchardCore.Webhooks`), then take a snapshot (the lane
   called it `seeded-v6`) and start each recording from it.
2. Record `03-notifications` (as `priya.patel`; the clip signs in as `sofia.reyes` and back off camera), `04-upkeep`,
   `05-events`, `06-tasks` and `07-webhooks` (as `admin`) in this order: `05-events` creates the workflow and `06-tasks`
   continues it from the saved draft, so snapshot after `05-events` and start `06-tasks` from that snapshot if you
   record them apart.
3. `06-tasks` reads the content item id of First Aid Refresher from the course list before the capture starts, and
   pans the canvas up a little first, because the editor centers the event and a new activity would land on top of it.
   Its last step signs in as `priya.patel` to approve Daniel Okafor's completion, then as `admin` to show the new
   enrollment (the workflow runs in the background, so the clip waits for it off camera).
4. The workflow designer of this build has no **Add Event** and **Add Task** buttons: the activities are cards in the
   **Activities** list (filters **Events** and **Tasks**; the category **Learning**). The recorder clicks a card, drags
   the panel's top edge up so the whole form shows (off camera), and clicks **Apply**.
5. `restore seeded` afterwards.

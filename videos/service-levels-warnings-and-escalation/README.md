# Service Level Warnings and Escalation

**Feature:** `CrestApps.OrchardCore.ServiceLevels`

What happens when a ticket nears or misses a service-level target: the policy's Warn at share, the yellow Due badge and the red Past its target badge, the notifications to the assignee or the team, the escalation workflow of the Help desk starter recipe (Ticket Service Level Breached, Escalate Ticket, Add Ticket Note), the Ticket Service Level Warning event and the Check Ticket Service Level task, the Ticket Service Level Compliance report, the Service levels data set of the Report Builder, and the two Service Levels AI tools. The video shows the admin and the site only: no code or configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Record on the batch's shared site after `service-levels-on-tickets`. The timing matters: create the ticket **VPN keeps disconnecting** (category Network, on the policy **Rapid response**: first response 2 minutes, resolution 10 minutes, warning at 50%, assignee `admin`) six minutes before `03-warning`, and the ticket **Guest Wi-Fi password expired** three minutes before `esc-4`, after the escalation workflow is turned on. Seed the empty workflow **Warn the team lead** and the AI profile **Service desk assistant** with the two Service Levels tools.

Clips, in order: `03-warning`, `04-notify`, `05-escalate`, `06-check`, `07-report`, `08-ai`.

What the recording did:

- The site is the batch's shared site after `service-levels-on-tickets`. The two tickets that need time were created
  while recording, not before: **Conference room screen is blank** for `03-warning` and **Badge reader at the side door
  is down** for `05-escalate`. The recorder waits off camera (the time is cut out) until the Due badge turns yellow, then
  red, so the video shows the badges changing without a pause.
- `03-warning` opens the policy's **Warn at** value and the ticket with the yellow and then the red badge. `04-notify`
  shows the notifications of the assignee and the team.
- `05-escalate` turns the workflow **Escalate a ticket whose target is breached** on and publishes it; it stays enabled
  and published on the site. The ticket **Badge reader at the side door is down** shows the escalation level and the
  note added by the workflow.
- `06-check` edits **Warn the team lead**: it adds the event **Ticket Service Level Warning** and the task **Check
  Ticket Service Level** and publishes it (Version 2); the workflow stays published.
- `07-report` opens **Reports**, **Operations**, **Ticket Service Level Compliance**, then the **Service levels** data
  set in the Report Builder. The Report Builder autosaves a draft called **New Report**; it is never published.
- `08-ai` finds the two Service Levels tools in the tool list and asks the profile **Service desk assistant** a question
  in the admin chat (the answer wait is cut). The profile uses the default deployments set under **Settings**,
  **Artificial Intelligence**; no connection value is shown.
- The tickets T-5 to T-8 stay on the site.

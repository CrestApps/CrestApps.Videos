# Contact Center Workforce: Reports and Automation

**Feature:** `CrestApps.OrchardCore.Workforce.Adherence`

What Workforce for Contact Center adds to the Report Builder, Workflows, AI profiles and deployment plans: the
Adherence days, Adherence segments and Forecast intervals data sets with one example each, the Agent Out Of Adherence
workflow event and its Teams filter, the Who's out of adherence and Forecast summary tools on a profile (the questions an
assistant answers are two slides; the Workforce AI tools have a video of their own), and the Forecasting setup and Adherence rule sets deployment
steps. The builders themselves have their own videos. The title, description, tags and chapters YouTube shows are in
`video.json`.

## Recording it again

Recorded on the site of the adherence and forecasting videos (Contoso, the team Customer Care, the planning group
Support voice), with fake data only.

1. Start from the seeded site of `workforce-contact-center-adherence` (saved adherence days for at least three
   agents) with an active forecast from `workforce-contact-center-forecasting`.
2. Enable the Report Builder, Workflows, the AI features (with Orchard Core AI Agent) and Deployment as well (ids in `shots.md`).
3. Record the clips in order: `03-reports`, `04-workflow`, `05-ai`, `07-deploy`. Chapters 01, 02 and 06 are slides.

### What the recording did

- Site: the adherence site plus saved adherence days (Dec 1 to Dec 4) for Priya, Jamie and Sofia, and the active
  forecast of the forecasting video. Features enabled: Report Builder, Workflows, Deployment, AI Agent, Contact Center
  Time Tracker and an AI provider connection (only so the profile can be created).
- Before `05-ai`: an AI profile "Workforce assistant" (type Chat) with no tools. The clip checks Who's out of
  adherence and Forecast summary and saves; clear both again before re-recording.
- Before `07-deploy`: an empty deployment plan "Contact center workforce" (the clip opens it from the list, Manage Steps).
- Before `04-workflow`: delete every workflow (the clip creates "Out of adherence alert"). The Notify task gets the
  message "An agent is out of adherence." because its Message is required.
- Narration changes: wf-1 now says to open Design, Workflows, create a workflow and add Agent Out Of Adherence from the
  Events tab in the Workforce group, because the designer has no Add Event button.
- The report preview of Forecast intervals (rep-4) is filtered with Status is Active so it shows only the active
  forecast.

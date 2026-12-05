# Speaking Style, Guardrails and Privacy

**Feature:** `CrestApps.OrchardCore.AI.Chat` (the Guardrails card and the Privacy options of an AI profile) with `CrestApps.OrchardCore.AI` (the Speaking Style card, the Speaking Styles and Guardrail Topics lists, the AI Guardrail Triggered workflow event)

Why an assistant needs speaking styles, guardrails and privacy options, where each one is on an AI profile, and how to
use every screen: ticking speaking styles, adding a style of your own, choosing what a guardrail checks and which
topics it refuses, the placeholder reply, a test in the chat, adding a guardrail topic, the workflow event that starts
when a guardrail refuses a message, and the privacy options (what to keep, names to keep, deleting conversations after
a number of days). The video shows the admin only: no code or configuration files. The title, description, tags and
chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only: the company **Contoso**, one made-up AI profile for a bicycle shop. Only `06-try` shows a model's
answer (two short replies), through the site's Azure OpenAI connection; the default chat and utility deployments are
set by the seed. Never show a key field.

1. `newsite aiconv Blank`, then enable `OrchardCore.Workflows`, `OrchardCore.Workflows.Http`,
   `CrestApps.OrchardCore.AI`, `CrestApps.OrchardCore.AI.Chat`, `CrestApps.OrchardCore.AI.ToolInstances`,
   `CrestApps.OrchardCore.OpenAI.Azure` and `CrestApps.OrchardCore.ContactCenter`.
2. Import `seed.recipe.json` (Tools, Deployments, JSON Import): the default deployments, the profile **Contoso
   support** and the empty workflow **Tell a supervisor**.
3. Narrate, then record `03-styles`, `04-own-style`, `05-guardrails`, `06-try`, `07-topics` and `08-privacy` in that
   order: each clip continues from what the clip before it saved (the ticked styles, the new style, the guardrails, the
   new topic).

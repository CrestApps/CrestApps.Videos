# Act on a Live AI Call

**Feature:** `CrestApps.OrchardCore.ContactCenter` (the AI Call Action and Transfer AI Call tasks) with `OrchardCore.Workflows`, `CrestApps.OrchardCore.AI` and `CrestApps.OrchardCore.Omnichannel.Activities` (the Create AI Activity task)

Why a workflow sometimes has to step into a phone call an AI voice agent is holding, how the two tasks find their
call, and how to set up each one in the workflow editor: AI Call Action (message the AI, hand the call to an agent,
transfer it, answer with another AI profile, end the call) and Transfer AI Call (cold, warm and screened transfers,
the briefing, the introduction, the ring time and the hold audio). Slides explain what the caller experiences when
nobody takes a transfer, and how card and account numbers typed on the keypad stay away from the AI. The video ends
with the Create AI Activity task, which starts an AI call or text from a workflow, and four workflows to build first.
The video shows the workflow editor only: no code, and no live call. It is the companion of
`ai-conversation-workflows`, which covers variables, tool workflows, conversation flows and turn events.

## Recording it again

Fake data only: the company **Contoso**, 555 phone numbers, the agent user `priya.patel`. No model is called and no
call is placed: every recorded clip is an activity editor in the workflow designer, so the site needs no AI deployment
and no phone provider. The parts that only exist on a live call (what the caller hears, keypad capture) are slides.

1. `newsite aiconv Blank`, then enable `OrchardCore.Workflows`, `OrchardCore.Workflows.Http`,
   `CrestApps.OrchardCore.AI`, `CrestApps.OrchardCore.AI.Chat.Core` and `CrestApps.OrchardCore.ContactCenter`
   (which turns on Omnichannel Activities, for **Create AI Activity**).
2. Import `seed.recipe.json` (Tools, Deployments, JSON Import): the AI profiles **Contoso assistant** and **Contoso
   billing assistant**, the user `priya.patel`, the workflow **Watch for cancellations** (an AI Conversation Turn event)
   and the workflow **Call back web leads** (an HTTP Request Event).
3. Narrate, then record `03-action`, `04-transfer` and `07-create`. `03-action` and `04-transfer` add their task to
   the same workflow, so record them in that order from the same snapshot.

The designer drags activities from the list on the left onto the canvas and edits them in a panel below it
(**Apply**); **Publish** turns the workflow on. The recorder opens each workflow before the capture starts and makes
that panel tall enough for a form.

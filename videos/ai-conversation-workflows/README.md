# Automate AI Conversations with Workflows

**Feature:** `CrestApps.OrchardCore.AI.Chat.Core` (AI Chat Services) with `OrchardCore.Workflows` and `CrestApps.OrchardCore.AI.ToolInstances`

Why an AI assistant needs workflows around its conversations, how the pieces fit together (the events and tasks under
AI Conversations, conversation variables, Workflow tool instances and conversation flows), and how to build each one in
the workflow editor: a workflow that runs before the conversation starts and sets variables, the variables in the
profile's instructions, a workflow the assistant calls as a tool, a conversation flow of stages chosen on the AI
profile, and workflows that react to each turn and to the end of a conversation. The video shows the admin only: the
workflow editor, the tool instance editor, the AI profile and a chat. No code or configuration files. Acting on a live
phone call, keypad capture and starting a call from a workflow are in the companion video `ai-live-call-actions`.

## Recording it again

Fake data only: the company **Contoso**, the customer **Jamie Chen**, made-up appointment times. Two steps (`var-2`,
`tool-6`) show a real model's answer through the recording site's Azure OpenAI connection (chosen as the default chat
and utility deployment). The video never opens the connections or deployments lists, and never shows a key.

1. `newsite aiconv Blank`: a fresh SQLite site named **Contoso**, user `admin`, Blue admin scheme.
2. Enable `OrchardCore.Workflows`, `OrchardCore.Workflows.Http`, `CrestApps.OrchardCore.AI`,
   `CrestApps.OrchardCore.AI.Chat.Core`, `CrestApps.OrchardCore.AI.Chat`, `CrestApps.OrchardCore.AI.ToolInstances`,
   `CrestApps.OrchardCore.OpenAI.Azure` and `CrestApps.OrchardCore.ContactCenter` (Tools, Features).
3. Import `seed.recipe.json` (Tools, Deployments, JSON Import): it chooses the default chat and utility deployment and
   creates the AI profile **Contoso assistant** and the workflows **Find appointment times** (AI Tool Called, then Set
   Output `slots`), **Booking flow** (AI Conversation Flow Started and a **Book appointment** stage, not connected) and
   **Watch for cancellations** (disabled, empty). **Greet known customers**, the tool instance and the **Verify
   identity** stage are made on camera.
4. Copy the site's `App_Data` aside, narrate, and record the clips in order: `03-starting`, `04-variables`, `05-tool`,
   `06-flow`, `07-react` (each starts from what the one before left). The model's wording changes from take to take:
   check that the reply of `var-2` uses the first name and that the reply of `tool-6` names the times the workflow
   returned.

The workflow designer drags activities from the list on the left onto the canvas, edits them in a panel below the
canvas (**Apply**), and **Publish** turns a workflow on. The Set Output value is a script expression, so the seed
quotes the text.

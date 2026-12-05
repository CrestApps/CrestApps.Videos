# Tool Instance Parameters

**Feature:** `CrestApps.OrchardCore.AI.ToolInstances` (AI Tool Instances), with `OrchardCore.Workflows` for the Workflow kind of tool

Why a tool instance declares its parameters, how Filled by and Send as work, and how to use every part of the
Parameters section of the tool instance editor: a parameter the AI fills in (Name, Type, Description, Required,
Default, Allowed values), a fixed value and a secret, a value taken from the conversation (context keys and
conversation variables), where the value goes for a Workflow tool and for an HTTP API Request (Send as, Target name),
the preview, removing a parameter, and the shortcuts of an empty list. The video shows the admin only: no code,
payloads or configuration files. Creating a tool instance, and giving it to a profile, are in the
`ai-tools-and-tool-instances` and `ai-conversation-workflows` videos.

## Recording it again

Fake data only: the company **Contoso**, a made-up clinic booking tool and order lookup. No step shows a model's
answer, so the site needs no AI deployment.

1. `newsite aiconv Blank`, then enable `OrchardCore.Workflows`, `OrchardCore.Workflows.Http`,
   `CrestApps.OrchardCore.AI`, `CrestApps.OrchardCore.AI.Chat`, `CrestApps.OrchardCore.AI.ToolInstances` and
   `CrestApps.OrchardCore.OpenAI.Azure`.
2. Import `seed.recipe.json` (Tools, Deployments, JSON Import): the workflow **Book appointment** (AI Tool Called, then
   Set Output), the Workflow tool instance `book_appointment` and the HTTP API Request tool instance
   `get_order_status`, both with no parameters.
3. Narrate, then record `03-model`, `04-fixed`, `05-context`, `06-send-as` and `07-check`. Each clip opens its own page
   and adds the parameters of the clips before it off camera, so the clips need no state from each other: the clips
   on `book_appointment` end with all six parameters saved at the end of `05-context`, and `06-send-as` and
   `07-check` start from `get_order_status` with an empty list.

The Preview card of the Parameters section read fields that the editor does not have, so it always showed
`GET https://api.example.com` (and showed it on a Workflow tool instance too). Record the clips with a build whose
`tool-instance-parameters.min.js` reads the request fields of the editor, or set `VIDEO_PREVIEW_JS` to the path of such
a file: the recorder then serves it in place of the site's own.

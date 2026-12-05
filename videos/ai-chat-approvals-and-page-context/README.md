# AI chat: tool cards, approvals and page context

**Feature:** `CrestApps.OrchardCore.AI.Chat.AdminWidget` (with `CrestApps.OrchardCore.AI.Chat` and `CrestApps.OrchardCore.AI.Agent`)

What the AI chat shows while an assistant works: a card for each tool call with its **Input** and **Result**, the
question **Allow this action?** with **Allow** and **Deny** on tools that delete, send, or change access and security,
and the **Tell the AI which page the user is on** box of the **Admin Widget** settings. Setting up the widgets and the
widget's display styles (`ai-chat-widgets` and the admin chat widget video), giving a profile its tools
(`ai-tools-and-tool-instances`) and page tools (the WebMCP video) are named in one clause only. The video shows the
admin only: no code or configuration files.

## Recording it again

`newsite approvals Blog`, then enable AI Services, AI Chat, Azure OpenAI Chat, Orchard Core AI Agent and AI Chat Admin
Widget (ids in `shots.md`). **This video chats with the model** through the site's Azure OpenAI connection: the cards
and the questions appear only when a model really calls a tool. The connection and the deployment are never shown.

Seed data (exact values in `shots.md`): two draft pages (**Old promo** and **Spring sale draft**) and one published
blog post (**Spring sale**), the profile **Contoso admin assistant** with **Search Content Items**, **Retrieve Content
Item** and **Delete Content Item** ticked, chosen as the admin widget's profile.

Clips, in order: `03-cards`, `04-approve`, `06-context`. `04-approve` deletes a page, so `snap seeded` first and
`restore seeded` before each take. The model's wording varies from take to take; the narration describes the cards and
never quotes the answer.

What the recording did: the content list is opened behind the widget (the widget closed, then opened from the round
button). The raw **Result** of an expanded card is blurred by the recorder (a style tag in `Scenes.cs`), because it is a
JSON listing and the videos show no JSON. After **Deny**, the clip waits 14 seconds off camera so the assistant's reply is
complete; **Allow** is asked in a **New Chat** of the widget, because a repeated request in the same chat makes the model
ask a question instead of calling the tool. The widget history is reopened after a page reload (before it, the chat is
still titled "Untitled Chat"). The last clip, `06-context`, unticks the box and saves, so `restore seeded` before a retake.
The deployment's and the connection's names never appear: a mask script (outside the repository) replaces them in the
text of every page.

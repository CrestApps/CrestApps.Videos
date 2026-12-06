# Service Desk AI Assistant: shot list

Source paths are relative to `src/Modules/CrestApps.OrchardCore.Tickets/` of CrestApps.OrchardCore
(`C:\cavideo\r4\oc-main`, `de69f2ee7`) unless they start with `src/`. Admin routes are relative to the site root.

## Site

- **Setup recipe:** Blank, site name **Contoso**, SQLite, user `admin`. Admin theme TheAdmin (Blue scheme), front end
  TheTheme.
- **Features for this video:** **Tickets** (`CrestApps.OrchardCore.Tickets`), **AI Services**
  (`CrestApps.OrchardCore.AI`), **AI Chat** (`CrestApps.OrchardCore.AI.Chat`), **Azure OpenAI Chat**
  (`CrestApps.OrchardCore.OpenAI.Azure`), **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`, needed for the
  ticket tools: `AIToolsStartup.cs`), **AI Chat Admin Widget** (`CrestApps.OrchardCore.AI.Chat.AdminWidget`) and
  **Workflows** (`OrchardCore.Workflows`). The feature names and ids of the AI modules are the ones
  `ai-chat-approvals-and-page-context/shots.md` lists; check them under Tools, Features.
- The site's Azure OpenAI connection (copied by `startsite`) gives real answers. Never show the connection's page
  with its key.

## Seed data

The whole batch `2-08-service-desk-portal-and-more` records on **one site** with one shared seed. The full list
(features, the **Help desk starter** recipe, the users `priya`, `jamie` and `marcus` with password `Password1!`, the
staff records, the account **Contoso**, the **Support team**, the **Order number** field and the tickets T-1001 to
T-1003) is under "Seed data" in `service-desk-portal/shots.md`. Seed it once, off camera, then `snap seeded`. In
short: Blank site **Contoso**; `admin` and Priya Patel are agents and administrators; Jamie Chen and Marcus Hill are
customers of the account Contoso; the desks **Support** (serves Customers) and **IT** (serves People inside the
organization); T-1001 `Invoice shows the wrong address` (Jamie, Solved), T-1002 `Cannot sign in to the customer area`
(Jamie, Open, assigned to admin, High), T-1003 `Export to spreadsheet is empty` (Marcus, New, unassigned). The ticket
numbers are the ones the site gives; if they differ, the captions follow the site.

Additions for this video, off camera, after the shared seed:

1. **AI profile Support assistant** (Artificial Intelligence, Profiles): type Chat, the site's chat deployment, no
   tools. System message: `You are a support agent of Contoso, a company that sells office software. Answer in a
   friendly, short and concrete way. Never promise refunds.`
2. **AI profile Desk helper**: type Chat, the same deployment. On the tab **Capabilities**, card **Agents & Tools**,
   category **Tickets**: tick **List ticket options**, **Search tickets** and **Get ticket** on camera (`tool-1`);
   leave **Create ticket**, **Add ticket reply** and **Update ticket** unticked. System message: `You help the agents
   of the Contoso service desk. Use your tools to answer questions about tickets.`
3. **Admin widget** (Settings, Artificial Intelligence, card **Admin Widget**): **Chat profile** = Desk helper.
4. T-1002 keeps its conversation from the shared seed (Jamie's message, admin's reply, Jamie's follow-up if the
   portal video was recorded first): `04-reply` suggests the next answer on it.
5. Settings, Service Desk: **AI profile for replies** on **None** before `03-setup`; the desk **Support** on **The
   service desk's profile** with **A triage sets the priority it suggests** unticked.
6. A workflow **Triage every ticket** is built on camera in `05-triage` (`tri-4`); delete it after the take, or
   leave it off.

## 03-setup

Renders: `Views/TicketAISettings.Edit.cshtml` (Settings, Service Desk, card **AI Assistant**, `AI/TicketAISettingsDisplayDriver.cs`), `Views/TicketDeskAI.Edit.cshtml` (desk editor, card **AI Assistant**, `AI/TicketDeskAIDisplayDriver.cs`); menu in `Navigation/TicketSettingsAdminMenu.cs`.

- **setup-1** Signed in as `admin`. Click **Settings**, **Service Desk**. In the card **AI Assistant** open **AI profile for replies** (options **None**, **Desk helper**, **Support assistant**) and choose **Support assistant**. End frame: the select on Support assistant.
- **setup-2** Highlight the hint under the select ("...It sends the ticket's conversation, internal notes and the requester's name included, to the profile's AI provider; agents check and send what it writes."). Click **Save**. End frame: the saved message.
- **setup-3** Click **Service Desk**, **Desks**, **Edit** on **Support**. Scroll to the card **AI Assistant**. Open **AI profile**: **The service desk's profile (Support assistant)**, **No AI assistant on this desk**, then the profiles. Leave it on the first. End frame: the open select.
- **setup-4** Tick **A triage sets the priority it suggests** and highlight its hint ("It may lower the priority, or raise it at most one step above the ticket type's default; anything higher it only notes, for an agent to decide, so a requester's own words can't make their ticket the most urgent. Otherwise the triage only notes the priority."). Click **Save**. End frame: the desks list, saved.

## 04-reply

Renders: `Views/TicketPart.Assistant.cshtml` (`AI/TicketAssistantDisplayDriver.cs`, Sidebar:7), `Views/Tickets/Display.cshtml` (the reply box), `AI/TicketAssistant.cs`, `Controllers/TicketsController.cs` (`SuggestReply`).

- **reply-1** Click **Service Desk**, **Tickets**, open T-1002 **Cannot sign in to the customer area**. Scroll the right column to the card **AI Assistant**: the buttons **Suggest a Reply** and **Triage** and the hint "A suggested reply goes into the reply box for you to check, edit and send; whether it is a public reply or an internal note stays your choice. Triage adds an internal note with a summary and a priority." Click **Suggest a Reply**. End frame: the card reading "Writing a reply…".
- **reply-2** Wait for the answer (cut the wait in the edit). The reply box (placeholder "Write a reply or a note") now holds the suggested text; the card reads "Check the reply, then send it." Scroll so both are visible. End frame: the filled reply box.
- **reply-3** Click into the reply box, edit one sentence (for instance add `I have also removed your old phone number.`). Highlight the two toggle buttons **Reply to the Requester** and **Internal Note** above the box; leave **Reply to the Requester** chosen. End frame: the edited text.
- **reply-4** Click **Send**. End frame: the reply at the top of **Conversation**, under admin's name.

## 05-triage

Renders: `Views/TicketPart.Assistant.cshtml`, `AI/TicketAssistant.cs` (the note: "Triage: {0}", "Suggested priority: {0}."), `Controllers/TicketsController.cs` (`Triage`), `AI/TriageTicketTask.cs`, `Views/Items/TriageTicketTask.Fields.Thumbnail.cshtml`, `Views/Items/TicketCreatedEvent.Fields.Edit.cshtml`.

Before the clip, as `admin`, open a ticket on Support for Jamie Chen: subject `Whole office cannot sign in`, message `Since 9 this morning nobody in our office of 40 people can sign in. We cannot invoice our customers. Please help as soon as you can.` Priority as the form proposes.

- **tri-1** Open the ticket **Whole office cannot sign in**. Highlight its priority badge in the bar. In the card **AI Assistant** click **Triage**. End frame: the page reloading.
- **tri-2** Scroll to **Conversation**: the internal note written by **AI assistant**, starting with "Triage:" and a summary, then the line "Suggested priority: ...". End frame: the note.
- **tri-3** Scroll back to the bar and highlight the priority badge (changed, or unchanged with the note's last line "Not set: the assistant lowers a priority, or raises it at most one step above the ticket type's default. An agent decides."). End frame: the bar and the note's last line, whichever the take gave.
- **tri-4** Click **Workflows**, **Create Workflow Type**, name `Triage every ticket`, save. **Add Event**, category **Tickets**, **Ticket Created** (leave its desks and types empty: "Leave none selected to start for every desk."), save. **Add Task**, category **Tickets**, **Triage Ticket With AI** ("Adds an internal note with a summary and a priority from the desk's AI assistant."), save. Drag the event's **Done** to the task, set the event as the start. End frame: the two activities connected on the canvas.

## 06-tools

Renders: `AIToolsStartup.cs` (the six tools, category **Tickets**; requires the Orchard Core AI Agent feature), the AI profile editor of `src/Modules/CrestApps.OrchardCore.AI` (tab **Capabilities**, card **Agents & Tools**), the admin widget `src/Modules/CrestApps.OrchardCore.AI.Chat/Views/AIChatAdminWidget.cshtml`.

- **tool-1** Click **Artificial Intelligence**, **Profiles**, **Edit** on **Desk helper**. Open the tab **Capabilities**, the card **Agents & Tools**, the category **Tickets**. Tick **List ticket options**, **Search tickets** and **Get ticket**; highlight their descriptions. End frame: the Tickets tools.
- **tool-2** Highlight the three unticked tools **Create ticket** ("Opens a ticket on a desk the user may reply in."), **Add ticket reply** ("Sends a public reply or adds an internal note to a ticket.") and **Update ticket** ("Changes a ticket's status, priority, team or assignee."). Click **Save**. End frame: the profiles list.
- **tool-3** On **Service Desk**, **Tickets**, click the round button at the bottom right (title **Open AI Assistant**). Type `Which tickets from Jamie Chen are still open?` and press Enter. Wait for the answer (cut the wait): tool cards for **Search tickets**, then an answer naming Jamie's open tickets. End frame: the answer in the widget.

## Verify on screen

- **setup-1**: that Settings, Service Desk shows the card **AI Assistant** first (Content zone, position 1) and which other cards the page has (the e-mail settings are covered in `service-desk-notifications`).
- **setup-3**: the first option reads "The service desk's profile (Support assistant)" once a profile is chosen, and "The service desk's profile (none chosen)" before.
- **reply-1**: the waiting text "Writing a reply…" and that the button works without a page reload (the suggestion is fetched in the page).
- **reply-2**: that the text lands in the reply box and the card reads "Check the reply, then send it."
- **tri-2**: the note's author name (**AI assistant**) and its two lines; the summary and the priority are whatever the model answers.
- **tri-3**: whether the priority changed. The ticket type's default is Normal, so a suggestion of High is applied and a suggestion of Urgent is only noted ("Not set: ..."). Keep the highlight on what the take shows; the narration covers both.
- **tri-4**: the workflow editor's own labels (**Create Workflow Type**, **Add Event**, **Add Task**) and that the task shows in the category **Tickets** only when an AI feature and Workflows are on (`AIWorkflowsStartup`).
- **tool-1**: the tab and card names of the AI profile editor (**Capabilities**, **Agents & Tools**) and that the category **Tickets** lists exactly six tools.
- **tool-3**: the widget's button title (**Open AI Assistant**), the tool card's title, and that the answer names T-1002; rephrase the question if the model does not call the tool.
- The capitalisation of the card title: **AI Assistant** on the settings page, the desk and the ticket (the docs write "AI assistant").

## Docs fixes

- `user-manual/service-desk/ai-assistant.md`: the card is titled **AI Assistant** and the buttons **Suggest a Reply** and **Triage**; the page writes "AI assistant" and "Suggest a reply".
- Same page, Menu row: "**Service Desk** → **Desks for each desk**" has the bold in the wrong place; it should read **Service Desk** → **Desks**, for each desk.
- Same page: it does not mention the ticket tools an AI profile can be given (category **Tickets**: List ticket options, Search tickets, Get ticket, Create ticket, Add ticket reply, Update ticket), nor that they need the Orchard Core AI Agent feature; `modules/tickets/ai.md` does.
- Same page, "Use it on a ticket": it does not say that a suggestion beyond the limits is marked "Not set: ..." in the triage note.

## Possible bugs

- `AI/TicketAssistant.cs`: the triage note's author is "AI assistant" while every card title is "AI Assistant"; one of the two capitalisations is probably unintended.

## Docs embeds

- `user-manual/service-desk/ai-assistant.md`: the whole video under the introduction; chapter 03 (`setup`) on "Set it up"; chapters 04 (`reply`) and 05 (`triage`) on "Use it on a ticket" and "Triage every new ticket"; chapter 07 on "What it sends".
- `modules/tickets/ai.md`: the whole video under the introduction; chapter 06 (`tools`) on the AI tools section.

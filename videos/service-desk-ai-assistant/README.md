# Service Desk AI Assistant

**Feature:** `CrestApps.OrchardCore.Tickets`

The AI side of the Service Desk: **AI profile for replies** under Settings, Service Desk; a desk's **AI
Assistant** card (**AI profile**, **No AI assistant on this desk**, **A triage sets the priority it suggests**); the
ticket's **AI Assistant** card with **Suggest a Reply** and **Triage**; the internal note a triage writes; the
workflow task **Triage Ticket With AI** after **Ticket Created**; and the **Tickets** tools an AI profile can be
given (List ticket options, Search tickets, Get ticket, Create ticket, Add ticket reply, Update ticket), used from
the admin chat. The answers on screen are real: the site's Azure OpenAI connection is the one outside service the
recording site reaches. The video shows the admin only: no code or configuration files.

## Recording it again

- **Site:** a fresh site from the **Blank** recipe, site name Contoso, with the shared seed of the batch
  `2-08-service-desk-portal-and-more` (see `shots.md` of this package and of `service-desk-portal`: features, the
  **Help desk starter** recipe, the users `priya`, `jamie` and `marcus`, the account Contoso, three tickets).
- **Features:** Tickets, AI Services, AI Chat, Azure OpenAI Chat, Orchard Core AI Agent, AI Chat Admin Widget, Workflows.
- **Seed for this video:** the AI profiles **Support assistant** (for replies and triage) and **Desk helper** (with the Tickets tools, chosen as the admin widget's chat profile); a ticket **Whole office cannot sign in** opened on camera.
- **Clips, in order:** `03-setup` (admin), `04-reply` (admin), `05-triage` (admin), `06-tools` (admin). `07-data` is slides.
- AI answers differ from take to take: the narration never quotes them. Keep a take where the suggested reply is short enough to read on screen and the triage note shows both lines. Never open or show the AI connection's key field.

### What the December 2026 recording did

- Recorded on the `desk` site of batch `2-08-service-desk-portal-and-more`: a **Blank** site named Contoso with the
  shared service desk seed (users `admin`, `priya`, `jamie` and `marcus`, the desk **Support**, tickets T-2 and T-3),
  plus two AI profiles made off camera on the site's Azure OpenAI connection (never shown): **Support assistant** and
  **Desk helper**, and the admin widget set to **Desk helper**. A fourth ticket, **Whole office cannot sign in** from
  Jamie, is T-4, so the captions use that number.
- `03-setup` chooses **Support assistant** under Settings, Service Desk and ticks **A triage sets the priority it
  suggests** on the desk **Support**. The select lists open as native popups that the capture can't show, so the clip
  shows the chosen value instead.
- `04-reply` gets a real answer from the model: the click on **Suggest a Reply** shows *Writing a reply...*, the wait
  is cut, and the reply box holds the text. The edit adds one sentence and **Send** puts the reply under admin.
- `05-triage` triages T-4. The model suggested **Urgent**, which is more than one step above the ticket type's default
  (Normal), so the priority stays Normal and the note's last line reads *Not set: ...*. The clip then builds the
  workflow **Triage every ticket** on camera: **Ticket Created** (the first event is the start), **Triage Ticket With
  AI**, moved apart (a new activity lands on the last one), connected and published.
- `06-tools` ticks the three read tools on **Desk helper** and asks the chat widget which tickets have "sign in" in
  their subject. The tool *Search tickets* takes words, a status category, a desk id and an assignee, not a requester,
  so the question asks about a word in the subject; the answer names T-4 and T-2.
- The model's text differs from take to take; check the summary, the suggested priority and the answer on screen
  before narrating them.

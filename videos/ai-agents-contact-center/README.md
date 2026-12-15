# Contact Center AI Agents: Setup, Supervisor and Workspace

**Feature:** `CrestApps.OrchardCore.ContactCenter` (with `CrestApps.OrchardCore.AI.Agent` and the features listed below)

Why each job in a contact center gets its own AI agent, the three agents of Contact Center (the Workforce Planning Agent is named only: it has its own video), ticking them on an AI profile per role, and real conversations in the admin chat that create a queue, check business hours, change an agent's queues after an approval, give the health and the agents' states and sign the person in to a queue. Live calls cannot be shown: those tools are narrated. The title, description, tags and chapters YouTube shows are in `video.json`; the shot list is in
`shots.md`.

## Recording it again

Fake data only (Contoso, Jamie Chen, Priya Patel, Marcus Hill, `name@example.com`, 555 numbers). The AI answers are
real (the recording site's Azure OpenAI connection); no other outside service is contacted.

1. Site: `Blank` setup recipe (the site of `ai-agents-crm-and-customer-service`, or `newsite ccai Blank`). Code: CrestApps.OrchardCore `de69f2ee7`.
2. Features (AI Chat before Supervision): **AI Services** (`CrestApps.OrchardCore.AI`), **Azure OpenAI** (`CrestApps.OrchardCore.OpenAI.Azure`), **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`), **AI Chat** (`CrestApps.OrchardCore.AI.Chat`), **AI Chat Admin Widget** (`CrestApps.OrchardCore.AI.Chat.AdminWidget`), **Roles** (`OrchardCore.Roles`), **Contact Center** (`CrestApps.OrchardCore.ContactCenter`), **Contact Center Work Distribution** (`CrestApps.OrchardCore.ContactCenter.Queues`), **Contact Center Agents** (`CrestApps.OrchardCore.ContactCenter.Agents`), **Contact Center Agent Entitlements** (`CrestApps.OrchardCore.ContactCenter.AgentEntitlements`), **Contact Center Business Hours** (`CrestApps.OrchardCore.ContactCenter.BusinessHours`), **Contact Center Voice** (`CrestApps.OrchardCore.ContactCenter.Voice`), **Contact Center Supervision & Live Dashboard** (`CrestApps.OrchardCore.ContactCenter.Supervision`).
3. Seed (see `shots.md`): the queues Support and Sales, the business hours calendar Support hours, agent entitlements for admin and Priya Patel, the AI profile **Contoso contact center assistant**, the role **Supervisor**.
4. Record in order: `03-agents`, `04-setup`, `05-supervisor`, `06-workspace`. Restore the seeded snapshot before each full take: the conversations change records.

## What the recording session did

- Recorded on the Blank site with the Contact Center features, Contact Center Entry Points and Interval Statistics, the Telephony Soft Phone (My Workspace needs it, and it adds the small phone button and the Offline bar at the bottom of every page), and **Health Checks** (the Supervisor Agent's health tool joins only while Orchard Core Health Checks is on; without it the agent answers that it has no tool for it). Queues Support and Sales, the Support hours calendar, two agents, a Supervisor role. Live answers from the model; the three agents are ticked on camera.
- The health answer reports the status as degraded, because of how the site's health endpoint is set up on the local test site; the narration says "anything that needs attention".
- The assistant finds an agent by user name, not by the person's name: the prompt says priya.patel. The Support hours calendar runs weekdays 09:00 to 17:00 (the form's default), so it says closed in the evening.
- Nothing places a call or sends a message. The last take is the first of several in which sign-in to the Support queue worked; in two earlier takes the model said it could not, or only set the presence.

# Ticket Web Form and Contact Center Routing

**Feature:** `CrestApps.OrchardCore.Tickets.WebForm` (and `CrestApps.OrchardCore.Tickets.ContactCenter`)

The other ways a ticket starts and how it reaches an agent: the **Ticket Form** widget on a page (ticket type, desk,
the text after sending, the robot warning), what a guest and a signed-in visitor fill in, the ticket the desk
receives, the **Open a Ticket** button of a messaging conversation, and a desk's **Contact Center queue**, which
offers unassigned tickets to available agents. The video shows the admin and the site only: no code or configuration
files.

## Recording it again

- **Site:** the batch's Blank site with the shared seed (see `shots.md`).
- **Features:** Tickets, Ticket Web Form, Tickets for Contact Center (with Contact Center), the messaging workspace
  for chapter 07, Flows, Autoroute and Title for the page.
- **Seed for this video:** a content type **Page** (Title, Autoroute, Flow) and an empty draft page **Contact us**
  at `/contact`; a Contact Center queue **Support queue** with `admin` and `priya` as agents; one messaging
  conversation with Jamie Chen.
- **Clips, in order:** `03-widget`, `04-visitor` (a signed-out browser context, then `jamie`), `05-ticket`,
  `07-conversation`, `08-queue`. `06-robots` is slides.

### What the December 2026 recording did

- Recorded on the `desk` site of batch `2-08-service-desk-portal-and-more`: a **Blank** site named Contoso with the
  shared service desk seed (users `admin`, `priya`, `jamie` and `marcus`, the desk **Support** and its team, a theme
  for the public pages, a page **Contact us**, and the tickets T-1 to T-3). The new ticket is T-4, so captions use
  that number.
- `03-widget` to `06-robots` were recorded with a build that includes the fix of
  CrestApps/CrestApps.OrchardCore#1470: a **Ticket Form** widget placed in a page's flow was answered with a 404 when a
  visitor sent the form, because the controller only looked for the widget as a top-level item of the page.
  Without the fix the form works only for widgets in a layer or zone.
- The visitor form shows **Your name**, **Your e-mail**, **Order number**, **Title** (not Subject) and **How can we
  help?**. The Order number field was made editable for customers off camera. The thank-you text names the new
  request, T-4.
- `07-conversation` is a slide: opening a ticket from a message needs an SMS or chat provider, which a local test site
  has not got. The narration describes the **Open a Ticket** button.
- `08-queue` picks **Support queue** as the desk's Contact Center queue. The admin acted as the agent (signed in to the
  queue in the softphone, **Accept** on the offer). The offer says **Unknown caller** because the offer is voice style
  for a ticket. The ticket T-4 is then assigned to the admin.
- `visitor-1` narration was changed to match the labels on the form.

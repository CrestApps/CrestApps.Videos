# Messaging Routing Rules: Who Gets the Conversation

**Feature:** `CrestApps.OrchardCore.Omnichannel.Messaging` with `CrestApps.OrchardCore.Omnichannel.Messaging.Sms`

The **Who Gets the Conversation** card of a messaging routing rule: the five sources of eligible agents and the fields
each shows (Queue, Teams, Roles, Users), the three picks, **Only agents available for messaging** and **Skip agents at
their conversation limit**, the **Available** switch in the inbox, two rules working as a fallback chain, and what to
check when nobody is picked. It follows `messaging-routing-rules`, which adds the first rule. The video shows the admin
only: no code or configuration files.

## Recording it again

Fake data only; no SMS provider is reached.

1. Use the site of the batch as `messaging-routing-rules` left it, or seed it as `shots.md` says: the rule **Lead
   replies to sales** (order 10) and a second rule **Everything else** (order 20, enabled, **Every agent who works a queue**: the site has no queue
   sign-in). Close the Sales team's sessions so neither is available. `snap seeded`.
2. Record as `admin`, in order: `03-queue`, `04-people`, `05-pick` (all on the edit page of **Everything else**, left
   without saving), `06-available` (Messaging > Inbox), `07-chain` (the Routing Rules list, then the inbox after one
   simulated text to the Sales line with nobody on the Sales team available). `07-chain` opens a second window as
   `admin` with **Messaging > Inbox** open (Available on) off camera, so the second rule can pick `admin`; the text
   comes from a number not used before (`+14155550123`).

## Notes from the take

- No narration changed: every step matches the live screen (`av-1` says the switch is at the top of the inbox across from the name of the list: it is on the line under the search box, at the right of the tab name, which fits).
- Seed details beyond `shots.md`: the role **Sales** was given to Priya Patel; **Everything else** was edited to order 20, enabled, the third moment cleared, **Every agent who works a queue**, **Fewest open conversations**, and its description changed to "Texts no other rule takes go to any agent who works the conversation's queue" (the older text said "signed in to the queue", which the list showed in `07-chain`). Nobody of the Sales team had a session open, so the first rule found nobody available and the second gave the text to Alex Morgan.
- A headless browser draws no open drop-down list of a plain list, so the **Agents**, **Queue** and **Pick** lists are drawn as a list box for the capture (the page script sets the list's `size` for a moment) and each choice is marked in turn; the multiple lists (**Teams**, **Roles**, **Users**) are the page's own open lists. Nothing is saved in `03` to `05`; the **Save** with no team in `04` returns the page with "Choose at least one team." under **Teams** and in the list of problems at the top.
- Expected side effect seen: the waiting moment of **Everything else** gave the seed's older unclaimed conversations to Alex Morgan (and Priya Patel) within minutes, so the inbox in `07-chain` holds more conversations of Alex Morgan; the "Assigned to you" pop-ups of that settled before the take.
- Not checked: that an agent whose inbox is closed stops being picked "after a short while" (`av-2`), that **Agents signed in to a queue** finds nobody on this site (a queue sign-in is made on **Interaction Center, My Workspace**, which needs the soft phone), and that skills of a queue limit the agents (`q-4`).
- Possible bugs seen (not fixed): the three from `shots.md` still stand (a rule left on the default source **Agents signed in to a queue** finds nobody on a messaging-only site and the form does not say so; no hint says whether a queue's skills apply to the team, role and user sources; **Fewest open conversations** has no description in **Pick** while the other two have one).

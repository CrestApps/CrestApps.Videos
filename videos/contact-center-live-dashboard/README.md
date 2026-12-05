# The live dashboard

**Feature:** `CrestApps.OrchardCore.ContactCenter (Supervision & Live Dashboard)`

Why a live dashboard, why a supervisor sees only the queues on their own entitlement record, how to read the summary,
the queue tiles, the dialer panel, the Live AI calls panel and the agent board with its filters, and (as slides,
because they need an agent on a live call) Open activity, listen, whisper, barge, take over, end, transfer, record,
set an agent's state and message an agent. The video shows the admin only: no code or configuration files.

This is the next version of the published video (v1, `https://youtu.be/ROep295X9Rs`). The recording session keeps the
`youtube` block that `public/main` has in `video.json`.

## Recording it again

Fresh site, fake data only; no phone provider is contacted, so no call exists and the site needs no mask script.

1. Use the site of `contact-center-agent-workspace` (same batch): Blank recipe, the Contact Center features, three
   queues (Support, Sales, Billing), an entitlement for `admin` with Support and Sales, and `admin` signed in to both
   from the soft phone's Work tab, so the board has one agent who is Available.
2. Record `03-reading` and `04-board`; they save nothing. Every other clip is slides.

What the take showed: the board has three filters (Agent, Signed-in queue, Status): the Signed-in campaign filter shows only
when the site has campaigns, so the narration of `brd-2` says so; no dialer banner shows with Paced Dialing off; the board header
reads "1 agents". Enable an AI feature first (`CrestApps.OrchardCore.AI.Chat`) until CrestApps.OrchardCore PR 1433 is merged.
Sign `admin` in to Support and Sales on `/softphone` (needs `CrestApps.OrchardCore.Telephony.SoftPhone.Extension`) before recording.

# The agent workspace

**Feature:** `CrestApps.OrchardCore.ContactCenter (Agents, Real-Time, Agent Desktop)`

How an agent signs in to queues from the soft phone Work tab, sets presence, and reads My Workspace and the docked
agent bar, including the two notices the bar shows (no phone open, and an activity still to complete). Offers, calls
and wrap-up are in `contact-center-agent-calls`. The video shows the admin only: no code or configuration files.

This is the next version of the published video (v1, `https://youtu.be/DO8Vd2rmUxc`). The recording session keeps the
`youtube` block that `public/main` has in `video.json` (the content package leaves it out because the release adds the
next version to it).

## Recording it again

Fresh site, fake data only: the agent is `admin`; made-up queue names; no phone provider is contacted, so the site
needs no mask script.

1. `newsite cc Blank`, then enable `CrestApps.OrchardCore.ContactCenter.Agents`,
   `CrestApps.OrchardCore.ContactCenter.AgentEntitlements`, `CrestApps.OrchardCore.ContactCenter.Queues`,
   `CrestApps.OrchardCore.ContactCenter.Voice`, `CrestApps.OrchardCore.ContactCenter.Supervision` and
   `CrestApps.OrchardCore.Telephony.SoftPhone` and `CrestApps.OrchardCore.Telephony.SoftPhone.Extension` (the
   `/softphone` page the video opens belongs to the Extension feature, "Telephony Soft Phone Extension"; the agent desktop
   comes with Agents, Voice and the soft phone). Enable an AI feature first (`CrestApps.OrchardCore.AI.Chat`; `...AI` and
   `...AI.Chat.Core` are on-demand only and ignore a direct enable): until the fix in CrestApps.OrchardCore PR 1433 is
   merged, enabling Supervision without AI makes the whole site answer 500.
2. Seed three queues (**Support**, **Sales**, **Billing**) and an agent entitlement for `admin` with Support and Sales.
   The standard reason codes (Short break, Lunch, Away from desk, Team meeting, Training, Coaching, System issue) are
   created by the feature.
3. Record `03-signin` (signs `admin` in to Support and Sales), then `04-presence`, `05-workspace` and `06-bar`, which
   show the signed-in state. `06-notices` is a slide clip.

What the take showed: the soft phone's Keypad tab warns that no provider is configured, so the presence clip starts on
the Work tab; `admin` has no extension, so My Workspace shows no `#` badge (the narration does not mention one); the
per-queue buttons added after signing in read "Sign out" while the rest of the page is Title Case.

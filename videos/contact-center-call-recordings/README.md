# Call Recordings

**Feature:** `CrestApps.OrchardCore.ContactCenter.Recording`

Why recordings matter, who sees which calls, which calls are recorded, how to search the Call Recordings page (phone
number, date, direction, call type, agent), and, on slides, playing a call, the call page, the share link, the
transcript and erasing a recording. The video shows the admin only: no code or configuration files.

This is the next version of the published video (v1, `https://youtu.be/2Fpqa4djxiA`). The recording session keeps the
`youtube` block that `public/main` has in `video.json`.

## Recording it again

The recording site never places a call (its phone providers are unreachable), so it holds no recordings: the clip
shows the search box, the filters and the empty list as they are, and the call page, the share link, the transcript
and erasing are slides. Fake data only, so the site needs no mask script.

1. Use the site of the batch (`contact-center-agent-workspace`: Blank recipe, Contact Center features) with
   **Contact Center Call Recording** (`CrestApps.OrchardCore.ContactCenter.Recording`) enabled. `admin` has
   **Listen to anyone's call recordings** through the Administrator role, so the Agent picker shows.
2. Record `04-search`; it needs no other seed data and saves nothing.

What the take showed: the list is empty (no call can be recorded on the site), so the row description is narrated only; the date picker
lists Relative days, Calendar periods and Rolling months as well as Custom Range; the Agent picker lists only `admin`; the Clear link
has low contrast on the blue toolbar. Enable an AI feature first (`CrestApps.OrchardCore.AI.Chat`) until CrestApps.OrchardCore PR 1433
is merged, because Supervision comes with Voice on this site.

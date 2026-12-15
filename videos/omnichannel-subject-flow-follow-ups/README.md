# Subject Flows: Who Works the Follow-Up

**Feature:** `CrestApps.OrchardCore.Omnichannel.Managements`

The follow-up settings of a subject flow's **Try Again** and **New Activity** actions: **Campaign** (Keep its campaign
or a named one), **Dial with** (Same as before, Manual: an agent works it, or a dialer profile) and **Assign to** (The
user who completed the activity, The agent the dialer called for, A specific user, A pool of agents with its **Pool**
and **Pick**), and a follow-up created for a team member by a pool. The published `omnichannel-subject-flows` covers the
action types themselves. The video shows the admin only: no code or configuration files.

## Recording it again

Fake data only; no phone or SMS provider is reached, and the dialer never dials: the activity of chapter 06 is
completed by hand.

1. Use the site of the batch (`shots.md`), plus Contact Center Outbound Dialer with one dialer profile, the subject
   **Tune-Up Call**, the dispositions and one open activity for the contact Marcus Hill. `snap seeded`.
2. Record as `admin`, in order: `03-open`, `04-dial`, `05-assign` (one continuous take of the new Try Again action,
   created at the end), `06-result` (completes the activity with **Call Back**, then shows the follow-up).

## Notes from the take

- No narration change: every step matches the screen.
- Seed details beyond `shots.md`: the **Dialer** feature is on; the dispositions are `Call Back`, `No Answer`, `Not Interested`; one dialer profile `Spring power dialer` (Preview mode); `Tune-Up Call` already had a **Finish** action on `Not Interested` (the Complete page lists only dispositions that have an action, so `Call Back` appears only after `05-assign` has created the Try Again action, which is why `06-result` is recorded last). Marcus Hill has two open Tune-Up Call activities (Alex Morgan's, completed on camera, and one owned by Jamie Chen) so that the round robin of the Sales team (Priya Patel, Jamie Chen) gives the new attempt to Priya Patel.
- A headless browser draws no open native list, so for **Campaign**, **Dial with**, **Assign to**, **Pool** and **Pick** the clip opens each list as a list box and marks each entry in turn; the entries are the real ones.
- Checks of `shots.md`: field order on the Action card is Maximum attempts, Urgency level, Default schedule hours, Campaign, Dial with, Assign to; the **Campaign** hint reads "The campaign the follow-up belongs to. A dialer queues it on this campaign's dialer queue."; the user picker shows **Browse users** and **Search users**; choosing a dialer profile for **Dial with** hides **Assign to**; **Pool** offers Members of a team, Users in roles, Specific users, and **Pick** offers "Round robin: the user given an activity longest ago" and "Fewest open activities". After completing with **Call Back** the new attempt (2nd attempt, Call Back, due the next day) shows its owner on **Manage Activities** and on the contact's **List Activities**; the user's own **Activities** list shows nothing until it is assigned to them.
- Not checked: dialer cases of **Dial with** and **Assign to** (no call is placed on the recording site), and **The agent the dialer called for** in action.
- Possible bugs seen (not fixed): the ones in `shots.md` stand (the **Assign to** hint explains only the first two choices; **Assign to** stays visible with **Dial with** on **Same as before**).

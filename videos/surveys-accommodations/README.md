# Surveys: accommodations

**Feature:** `CrestApps.OrchardCore.Surveys`

The **Accommodations** page of a survey: the list (Applies To, Accommodation, Granted), **Grant Accommodation** with its cards **Who** (User name, Audience, Limited to record kind, Record id) and **Accommodation** (Extra minutes, Extra attempts, Opens, Closes, Reason), what an accommodation changes for the person, and **Revoke**.
The video shows the admin and the site only: no code or configuration files.

## Recording it again

Fresh **Blank** site named Contoso, behind the dead proxy. Enable **Surveys** and **User Audiences**; run the **Surveys: samples** recipe; off camera add the users `jamie.chen`, `marcus.hill` and `priya.patel`, the user audience **Night shift** (Priya), a ten-minute time limit, one attempt in total and a closing date on **General knowledge quiz**, and one completed response of Marcus.

Clips, in order: `03-page`, `04-time`, `05-attempt`, `06-dates`, `07-revoke`.

## What the recording did

Site: Contoso on port 5507 with **Surveys** and **User Audiences**, the sample surveys, the users `jamie.chen`, `marcus.hill` and `priya.patel`, and the audience **Night shift** (the people in the role Moderator: Priya). The **General knowledge quiz** has a time limit of 10 minutes, **In total** 1 response recognized by **Their user account**, and closes on the last day of the month (set off camera, version 2 published); Marcus has used his only attempt.
`03-page` opens **Surveys, Surveys**, the **Actions** menu of the quiz and **Accommodations**: "Nothing here! No accommodation has been granted for this survey."; the side menu (**Build**, **Collect**, **Analyze**) is highlighted. `04-time` clicks **Grant Accommodation**, types the User name `jamie.chen`, **Extra minutes** 5 and the Reason `Reads with a screen reader`, **Grant**; the row shows the 5 minutes badge, the reason, the date and `admin`. `05-attempt` grants `marcus.hill` **Extra attempts** 1 with the reason `Lost his connection during the quiz`; signed in as Marcus (off camera), the quiz link shows **Start** and the quiz opens with "Time left: 9:55" (he does not submit). `06-dates` picks the audience **Night shift**, sets **Closes** to 01/07/2027 11:59 PM, leaves **Opens**, **Extra minutes** and **Extra attempts** empty, types the reason `Night shift is back after the closing date`, **Grant**, then opens **Grant Accommodation** again to point at **Limited to record kind** and **Record id** and clicks **Cancel**. `07-revoke` clicks **Revoke** on Marcus's row: the dialog "Are you sure you want to revoke this accommodation?" and **Ok**; "The accommodation has been revoked."
Differences from the shot list: the row of an audience reads "Audience night-shift" (the name of the audience, not its title); the **Opens** and **Closes** fields are plain date boxes; the quiz was changed through the Surveys recipe step instead of the designer (same settings).
The pages take several seconds to load on this machine; the waits are cut from the clips.

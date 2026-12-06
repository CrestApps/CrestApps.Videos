# Surveys: invitations

**Feature:** `CrestApps.OrchardCore.Surveys.Invitations`

Personal survey invitations: **Add Invitations** on the Collect Responses page, the **Invitation Settings** page (Name, Subject, Message, Links expire after (days), Number of reminders, Days between reminders), **Invite People** (User names, Audience, E-mail addresses, Send the invitations now), the invitation list with its statuses (Not sent, Sent, Opened, Started, Completed, Not delivered, Opted out, Expired), **Send Invitations Not Sent Yet**, **Send Reminders Now**, the personal link as the invited person sees it, and, on slides, opt-outs, the unsubscribe page and invitations on anonymous surveys.
The video shows the admin and the site only: no code or configuration files.

## Recording it again

Fresh **Blank** site named Contoso, behind the dead proxy. Enable **Surveys**, **Survey Invitations** (turns on Notifications and Outreach) and **User Audiences**; run the **Surveys: samples** recipe; add the users `jamie.chen`, `priya.patel` and `marcus.hill` and the user audience **Front desk staff** (Priya and Marcus) off camera. No e-mail leaves the site: users of the site are invited by user name (a notification, status **Sent**), the two e-mail addresses are added with **Send the invitations now** cleared (status **Not sent**), and the personal link is opened from Jamie's notification.

Clips, in order: `03-create`, `04-invite`, `05-list`, `06-link`, `07-remind`. Chapter 08 is slides.

## What the recording did

Site: Contoso on port 5507 with **Surveys**, **Survey Invitations**, **User Audiences**, the sample surveys, the users `jamie.chen`, `priya.patel` and `marcus.hill` (password `Password1!`) and the audience **Front desk staff** (the role Contributor: Priya and Marcus), added off camera.
`03-create` opens Collect Responses for the **General knowledge quiz**, clicks **Add Invitations**, types the name **First week quiz**, leaves **Subject**, **Message** and **Links expire after (days)** empty, sets **Number of reminders** to 2 and **Days between reminders** to 3, and saves; a new list opens **Invite People** at once, so `04-invite` starts from the empty list. `04-invite` types the user name `jamie.chen`, picks the audience **Front desk staff**, types two e-mail addresses (`Avery Stone, avery.stone@example.com` and `lee.wong@example.com`), shows **Send the invitations now** (cleared before **Invite**), and invites. `05-list` shows the rows: the users are **Sent**, the e-mail addresses **Not sent**; **Send Invitations Not Sent Yet** is pointed at, not clicked. The list is then shown as a collector on Collect Responses. `06-link` opens Jamie's notification on the front end (a signed-in guest context), ticks Paris, 2, 3 and 5, types Pacific and submits; back in the admin her row reads **Completed**, and **Access and Settings** shows the audience **Only invited people**. `07-remind` opens **Send Reminders Now** (no confirmation in this build), shows the reminder count on Priya's and Marcus's rows and opens **Settings** again.
Differences from the shot list: the **Name** field starts empty (it is not pre-filled), **Number of reminders** starts at 0 with 3 days between reminders, and Jamie opens the invitation from the bell on the front end because a user without the admin permission cannot open the notifications page of the admin. Members of an audience show as user ids in the list in this build.
The editor, the redirects and several pages take a few seconds on this machine; the waits are cut from the clips.

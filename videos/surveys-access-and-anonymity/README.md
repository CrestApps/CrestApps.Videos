# Surveys: access, anonymity and limits

**Feature:** `CrestApps.OrchardCore.Surveys`

The **Access and Settings** page of a survey, card by card: **Survey** (Title, Technical name, Notes, Tags), **Who May Respond** (Audience, Audiences, CAPTCHA, Statement), **Anonymity** (Responses, IP address, Minimum group size), **When** (Opens, Closes, Weekly schedule, Abandon after), **Limits** (Count, In total, A day, A week, A month, Wait between responses, Recognize respondents by, Most responses) and **Retention** (Keep responses for, Then); then the site defaults under **Settings, Surveys** (cards **New Surveys** and **Responding**). Links and kiosks (`surveys-share-links-and-kiosk`) and invitations (`surveys-invitations`) have their own videos.
The video shows the admin and the site only: no code or configuration files.

## Recording it again

Fresh **Blank** site named Contoso, behind the dead proxy. Enable **Surveys** and **User Audiences**, run the **Surveys: samples** recipe, and add the user audience **Front desk staff** off camera. The video edits the access of **Customer satisfaction**, which has no responses yet (so **Responses** under Anonymity is not locked); record before seeding responses on this site, or restore a snapshot taken before them.

Clips, in order: `03-survey`, `04-audience`, `05-anonymity`, `06-when`, `07-limits`, `08-retention`, `09-settings`.

## What the recording did

Site: Contoso on port 5507, with **Surveys** and **User Audiences** enabled and the **Surveys: samples** recipe run; the user audience **Front desk staff** (rule **In a role**) was added off camera. Every clip opens **Access and Settings** of **Customer satisfaction** (no responses yet) off camera.
Who may respond: the Audience list was opened, **Members of chosen audiences** was picked and the audience **Front desk staff** ticked and unticked, then **Anyone with the link** was picked again; the CAPTCHA box was highlighted and the statement typed ("I agree that my answers are used to improve the service."). Anonymity: the list, **IP address** and **Minimum group size** were shown, nothing changed. When: opens 2026-12-06 08:00 and closes 2027-01-31 18:00 typed; the weekly schedule was switched on with Saturday and Sunday **Closed** and Monday **Between** 08:00 and 18:00, then switched off again; **Abandon after** shown. Limits: **In total** 1, **Most responses** 500 typed; the day, week, month, wait and recognize-by fields were shown. Retention: 365 days typed, the list of actions shown, the page saved.
Settings, Surveys: the minimum group size floor and the **Responding** card were shown, nothing changed. Only the retention clip saved the page, so the survey keeps only the 365 days; the values typed in the other clips were not saved.

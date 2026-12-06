# Surveys: links, QR codes, kiosks and pages

**Feature:** `CrestApps.OrchardCore.Surveys` (with `CrestApps.OrchardCore.Surveys.Embedding` for the last chapter)

The **Collect Responses** page of a survey: the default **Public link**, **Copy** and **QR Code**, **Add Web Link** with every field of the form (Name, Opens, Closes, Most responses, Password, Hidden variables, Language), **Add Kiosk** and how a kiosk behaves, **Close** and **Open** on a collector, and the **Survey** part and widget of the Survey Embedding feature (Survey, Link, Show as, Button or link text). Invitations (`surveys-invitations`) and who may respond (`surveys-access-and-anonymity`) have their own videos.
The video shows the admin and the site only: no code or configuration files.

## Recording it again

Fresh **Blank** site named Contoso, behind the dead proxy. Enable **Surveys** and **Survey Embedding** (plus **Contents** and **Title**), then run the **Surveys: samples** recipe: the video uses its **Customer satisfaction** survey. Off camera, add a content type **Survey Page** (Title part and Survey part, creatable and listable) and a draft item **Tell us how we did**. The web link **Newsletter**, the kiosk **Front desk tablet** and the embed settings are made on camera. `05-kiosk` answers the survey once in a signed-out browser context.

Clips, in order: `03-collect`, `04-weblink`, `05-kiosk`, `06-close`, `07-embed`.

## What the recording did

Site: Contoso on port 5507 with the sample surveys, a **Survey Page** content type (Title and Survey parts) and the page **Tell us how we did**; all clips use **Customer satisfaction**, its web link **Public link** and the sample kiosk and web-link data.
Collect Responses was opened from the survey's **Actions** menu. A web link **Newsletter** was added with a name and dates; the QR code was shown full screen as an overlay (the build downloads the code as an SVG file instead of opening it). The kiosk was added with a reset time and opened signed out; its address was read off camera and the browser's cookies cleared first. Closing a collector asks for no confirmation in this build, so the clip clicks **Close** and shows the collector closed; **Newsletter** was reopened off camera first if it was already closed.
The last clip opens the content type's part list, picks the survey on the page, then chooses **Public link** and **Show as**, publishes, and opens the page signed out; the survey was already chosen from an earlier take.

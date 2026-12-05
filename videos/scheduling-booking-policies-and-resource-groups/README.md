# Scheduling: resource groups and booking rules

**Feature:** `CrestApps.OrchardCore.Scheduling` (the customer pages need `CrestApps.OrchardCore.Scheduling.SelfService`)

Resource groups on an appointment type (the **Who** card: **Group 1**, **Add a Group**, **Name**, **Resources**,
**Pick**, **Share of appointments**), booking an appointment that needs a resource from every group, and the booking
rules added next to the daily limit: **Most per resource per week**, **Most upcoming per customer**, **Customers can
cancel up to (minutes before)** and **Customers can move up to (minutes before)**, with what the customer sees on the
**Your Appointment** page and on the booking page. It follows `scheduling-people-rooms-appointment-types` (resources
and the rest of the appointment type editor) and `scheduling-online-booking-and-waitlist` (the booking page and the
manage link), and repeats neither. The video shows the admin and the public pages only: no code or configuration
files.

## Recording it again

Start from a Blank site (setup recipe **Blank**, site name **Contoso**, user `admin`) with the site time zone
`America/Los_Angeles`. Features: **Calendars**, **Scheduling** and **Scheduling Self-Service**.

Seed data: the staff **Omar Hassan** and **Lena Ortiz** and the rooms **Treatment
room 1** and **Treatment room 2** (all in `America/Los_Angeles`, working hours Monday to Saturday 09:00 to 17:00; the
Saturday hours let the two-hour appointment of `07-notice` be booked on a Saturday), and the appointment type
**Physiotherapy session** (45 minutes, slots every 30, notice 30 minutes, horizon 60 days, self-service on) with the
booking page address `physiotherapy`. Two appointments of the customers **Jamie Chen** (three days ahead, 14:00) and
**Marcus Hill** (about two hours ahead) are made off camera by posting the booking form on `/book/physiotherapy`
before `07-notice`; Marcus Hill's must be inside the notice window at the moment of recording, so seed it just before
that clip.

Clips, in order: `03-groups`, `04-shares`, `05-book`, `06-limits`, `07-notice`. `05-book` books one appointment
(Priya Patel) and `07-notice` tries one on the public page, so copy the site's `App_Data` aside before recording and
restore it before another take. The recorder picks the next Tuesday for the day it opens on the booking page
(`NextTuesday`). The public pages are the module's own markup, so on a Blank site (no front-end theme) they appear
unstyled.

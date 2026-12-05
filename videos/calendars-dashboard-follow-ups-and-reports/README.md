# Calendars on the dashboard, in follow-ups and in reports

**Feature:** `CrestApps.OrchardCore.Calendars` (with `OrchardCore.AdminDashboard`, `CrestApps.OrchardCore.Omnichannel.Managements` activities, and the Report Builder)

Three places the calendar reaches beyond its own page: the **Calendar** widget of the admin dashboard (**Calendars to
show**, **Open on**, what a viewer sees, **Open the calendar**), **Add to my calendar** and **Choose on my calendar**
on a follow-up activity of the **Complete** page, and the **Calendars** and **Scheduling** data sources of the Report
Builder. The calendar page itself (`calendars-getting-started`), the dashboard's other widgets
(`reports-dashboard-widgets`), completing activities (`omnichannel-activities`) and building a report
(`report-builder`) each have their own video and are named in one clause only. The video shows the admin only: no code
or configuration files.

## Recording it again

A fresh **Blank** site named Contoso (site time zone Eastern Time) behind a dead proxy, with fake people only.
Features: **Calendars**, **Resource Calendars**, **Admin Dashboard**, **Scheduling**, **Omnichannel Activities**,
**Omnichannel Management**, **Omnichannel CRM** (the **Omnichannel CRM starter** recipe gives the **Contact** type) and
the **Report Builder**. The clips are recorded signed in as **Maria Lopez**, not as `admin`.

Seed data:

- A role **Manager** that may open the admin and the dashboard and manage it, use calendars, create calendars, list
  and view calendar events, list and complete activities, view the omnichannel reports, manage own report designs,
  manage appointments and view appointments, and view, list, edit and publish content. **Maria Lopez**
  (`maria.lopez`, in the role Manager) with her personal calendar and, for this week and next (Monday to Thursday),
  the events **Team stand-up** 09:00, **Customer lunch** 14:00, **Budget review** 10:00 and **One to one with Priya
  Patel** 15:00.
- Calendars: **Company** (General, Public) with the all-day event **Office party** on Friday; the Room calendars
  **Boardroom** and **Studio** (Public), each with two bookings today; the Room calendar **Board only** (visibility
  Shared, owned by `admin`) with an event today at 11:30, which Maria sees as **Busy**. Board only is a Room so that
  the **Meeting rooms** widget (Every calendar of a type, Room) shows it.
- The dealership setup of `videos/omnichannel-activities/seed` (dispositions, campaign, subject flows: **No Answer** on
  a **Sales Call** creates the follow-up), the contact **Jamie Chen** (555 0142) and a manual activity load, assigned
  to Maria Lopez, that gives her one **Sales Call**.
- Scheduling: the resource **Dr. Maya Chen**, the appointment type **Initial consultation**, and twelve appointments
  (booked in the next week, then set with **Took Place** for 8, **No-Show** for 2 and **Cancel Appointment** for 2),
  so the report counts Completed 8, NoShow 2, Cancelled 2 under **This month**.

Clips, in order: `03-widget`, `04-dashboard`, `05-followup`, `06-reports`. `03-widget` publishes one widget and
`04-dashboard` adds a second one (**Meeting rooms**, Every calendar of a type: Room, Open on Day) off camera before it
records. `05-followup` completes the activity and moves the event, so copy `App_Data` aside before recording each clip
and restore it before another take. `Recorder prepare` signs Maria Lopez in. The recorder clicks Monday the 7th of December 2026 in
the week picker (`FollowUpAsync`); change that day, and the seeded events and appointments, when recording on another day.

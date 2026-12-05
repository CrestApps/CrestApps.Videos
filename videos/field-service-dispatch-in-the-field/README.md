# Dispatch: Keep Customers Informed and Visits on Track

**Feature:** `CrestApps.OrchardCore.Dispatch`

What happens after a visit is scheduled, from the dispatcher's desk: turning on customer notices and reading what the
customer was told, the tracking page, visits at risk on the board and on the visit's page, the visits list with Make Their Visits and Add a Visit, moving a visit along
(Dispatched, En route, On site, Incomplete with a return visit, Pin and Unschedule), the Field Service KPIs, and the
three cards of the dispatch settings. The technician's phone page is in `field-service-technician-field-page`. The
title, description, tags and chapters YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso Heating and Air; Jamie Chen, Marcus Hill, Dana Brooks; customers with 555 numbers). No text
or email leaves the machine: SMS uses Orchard Core's Log provider.

1. `restore seeded`: the snapshot taken before `field-service-dispatch-board` was recorded (Blank site, CrestApps.OrchardCore
   `de69f2ee7`, the seed of that package's `shots.md`). Run the site with the dead proxy; the SMS Log provider is
   offered in the Development environment.
2. Enable **SMS** (`OrchardCore.Sms`), **Reports** (`CrestApps.OrchardCore.Reports`) and **Service Levels**
   (`CrestApps.OrchardCore.ServiceLevels`) on top of that video's features; tick **Technician** on Jamie Chen (the
   other video does it on camera); run the site with `ASPNETCORE_ENVIRONMENT=Development` (the SMS **Log** provider
   is offered only there) and choose it under Settings, Communication, SMS; set the site's Base URL to the recording
   address.
3. Arrange the day:
   - Create a service level **Same-day repair** (Field Service, Service Levels; every resolution time 60 minutes),
     choose it on the work order type **Furnace repair**, then create a work order **No hot water** (Furnace repair,
     High) and assign its visit to Marcus Hill at 11:00: its row of the visits list carries the red badge **Past the
     work order's resolution target** once the hour has passed.
   - **Thermostat not responding**: Marcus Hill at 09:30, left Scheduled: at risk 15 minutes later (the monitor runs
     every five minutes), so record `04-at-risk` at least 25 minutes after 09:30.
   - **Annual furnace service**: Jamie Chen at 14:00; **Burner inspection**: Dana Brooks at 10:30; **No heat
     upstairs** unscheduled; **Radiator stays cold**: its only visit canceled with the note `Customer postponed.`
   - Two work orders without a visit, made while **Give each new work order an unscheduled visit** was unticked
     (tick it again): **Thermostat battery swap** and **Humidifier not working**.
   - History for the KPIs: five Furnace service work orders on the days before (visits assigned, En route, On site,
     then Completed for four and Incomplete for one), made on the visit pages.
   - Copy the tracking link of one of those visits while it is En route (the **Customer's link** row of its page)
     and set `VIDEO_EXPIRED_LINK` to it: `03-customers` opens it after the visit is over, for the expired page.
4. Record the clips in order: `03-customers`, `04-at-risk`, `05-visits`, `06-move`, `07-kpis`, `08-settings`.
   `03-customers` saves the settings with notices on, and gives No heat upstairs to Jamie Chen and sends it En route
   off camera (in a second tab that isn't recorded); `06-move` continues with that visit. A retake of one clip means
   restoring the copy and replaying the clips before it.

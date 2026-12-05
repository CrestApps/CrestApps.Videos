# Bookings in workflows

**Feature:** `CrestApps.OrchardCore.Bookings` (with `OrchardCore.Workflows`)

The ten booking events of the **Commerce** category of the workflow editor: **Booking Created**, **Booking
Confirmed**, **Booking Rescheduled**, **Booking Canceled**, **Booking Completed**, **Booking No-Show**, **Booking
Expired**, **Booking Payment Received**, **Booking Payment Failed** and **Booking Refunded**. The video builds a
workflow that emails the team when a booking is paid, runs it with an order, and explains the failed-payment and
refund events on slides. Selling bookings (`bookings`), the calendar of bookings (`bookings-on-the-calendar`) and the
store's other workflow events (`commerce-automation`) have their own videos. The video shows the admin and the
storefront only: no code or configuration files.

## Recording it again

Start from the site of `videos/bookings` on `public/main` (setup recipe **Online store**, site name **Contoso**, the
**Alpine Lakes Tour** with departures and a shipping-free checkout; behind a dead proxy). Enable **Workflows** and
**Email**. Under **Settings > Commerce > Offline Payments** (`/Admin/Settings/paylater`) turn on **Bank Transfer** and
write made-up payment instructions: the customer pays by bank transfer, so nothing reaches a payment provider. The
recording site sends no email: the workflow's email is never delivered, and the video shows the workflow run instead of
an inbox (see `shots.md`, Verify on screen, `run-2b`).

Seed data: a departure of the Alpine Lakes Tour about a month ahead with free seats, and the customer
`jamie` / `customer@example.com` (Jamie Chen), signed in by `Recorder prepare` (the recorder keeps the sign-in in
`state-jamie.json`, which is not committed). Nothing else: the workflow is made on camera.

Clips, in order: `03-events`, `04-payment`, `05-buy`, `05-run`. `04-payment` edits the workflow `03-events` creates, and
`05-run` records the payment of the order `05-buy` places (the order page's **Record Payment**, then the transaction's
**Record Payment** and its confirmation), so record the four in that order on one site and copy `App_Data` aside before
`03-events`. The cart must be empty before `05-buy`.

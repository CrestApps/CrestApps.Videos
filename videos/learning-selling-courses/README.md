# Learning: Selling Courses

**Feature:** `CrestApps.OrchardCore.Learning.Commerce`

Why a school sells its courses in the store, how the Product and Learning Product sections of a course fit together,
and how to do it: put a price on a course, choose what buying it grants (the course itself, another course, a learning
path, a number of access days, and the box for a course that asks for a key or an approval), follow a buyer from the
course page through the cart to My Learning, read the paid order and the access grant on the enrollment, and cancel
the order to see the access taken back. Seats for business accounts are the `learning-course-seats` video. The video
shows the admin and the storefront only: no code or configuration files. The title, description and tags YouTube shows
are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the store site the two Learning Commerce videos share, with fake data only (the company Contoso and
made-up people), so it needs no mask script.

1. `newsite learningstore OnlineStore` (site name **Contoso**, SQLite, user `admin`, Blue admin scheme), behind the
   dead proxy, so no payment provider is contacted.
2. Run the recipe **Learning setup** (Tools, Recipes), then enable **Learning Commerce**
   (`CrestApps.OrchardCore.Learning.Commerce`), **Learning Paths** (`CrestApps.OrchardCore.Learning.Programs`) and
   **Test payments** (`CrestApps.OrchardCore.Checkout.TestProvider`; or use the bank transfer method of Pay Later and
   record an offline payment on the transaction, as the `company-approvals` video does).
3. Seed the data of `shots.md`, "Seed data": the people, the three courses with their lessons, the learning path
   **Warehouse Onboarding**, and the price on **Forklift Operation**. The price and the grants of **Data Privacy
   Essentials** are made on camera.
4. Snapshot (`snap seeded`), narrate, and record the clips in order: `03-price`, `04-grants`, `05-buy`, `06-order`,
   `07-refund`. Keep the end state for `learning-course-seats`, which is recorded next on the same site.

The recording session completes this section with what it actually did.

What the recording session did:

- The site was prepared from the seed above, then the narration was adjusted where the live screen differs: there is no
  **Sell online** tick box (a course with no price is "not sold online", a hint under **Price**), so `price-1` says that
  the price is empty; the refund of `refund-1` is done with **Refund everything paid** unticked, because the order was
  paid by bank transfer (the store has no payment provider here) and an offline payment cannot be refunded online
  ("Nothing paid online for this transaction can be refunded" stops the cancel otherwise); and the enrollment of
  `refund-2` ends as **Withdrawn**.
- The course product needed a default currency on the content type settings (Course and Learning Path, ProductPart,
  Default currency USD), or the cart refuses the course ("can't be bought at this price or quantity"). It was set before
  recording, as was **Bank transfer** (Settings, Pay Later) because the checkout offers only the unconfigured card
  method in a Production site. In `buy-3` the administrator marks the transfer as paid off camera.
- Data Privacy Essentials takes both **Enrollment key** (Enroll) and **Add to Cart** on its page once it has a price.
- Possible bugs: the cart refuses a course with an empty default currency; a course bought by bank transfer is enrolled
  when the order is placed, before the payment is recorded; the account menu says **My Courses** while the page is
  **My learning**.

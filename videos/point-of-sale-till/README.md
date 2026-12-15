# Point of sale: a day at the till

**Feature:** `CrestApps.OrchardCore.PointOfSale` (Point of Sale)

The two ways to sell at the counter (the web register, or a till app on the commerce API), a day at the till step by
step, and what the manager sees in the admin: **Commerce > Point of Sale > Registers**, the open shift (**Sales** and
**Cash drawer** cards), a closed shift (**Counted**, **Difference**, **Departments**, the cash movements and the
closing note), the **Tips** card (**Added on card**, **Cash tips kept**, **Save Tips**), and the sales and returns as
orders. The till steps are narrated slides; the web register's own screens are in `point-of-sale-web-register`,
departments in `point-of-sale-departments`, and setting up a register in `point-of-sale`. The video shows the admin
only: no code or configuration files.

This package is the **next version** of the published video (`v1`, <https://youtu.be/HNvneGREEaE>). `published.json`
holds the `youtube` block, the length and the chapters of `v1` exactly as `public/main` has them: `video.json` on the
recording branch keeps that `youtube` block (the release makes this recording the next version and unlists the old one).

## Recording it again

Setup recipe **Online store** (`newsite <name> OnlineStore`), site name **Contoso**, Blue admin scheme, behind the dead
proxy. Enable **Point of Sale** and **Point of Sale Web Register**. The site of batch `1-12` videos
`point-of-sale-web-register` and `point-of-sale-departments` (register **Downtown till 1**, departments **Candy** and
**Coffee**) can be reused.

Seed data (exact values in `shots.md`): the register **Downtown till 1**, the cashier **Priya Patel**, one **closed**
shift (four sales in cash and by card, one amount in the Candy department, a bank run, a return, counted 1.48 short,
with a closing note, tips not yet declared) and one **open** shift with two sales. The closed shift's sales, return
and close are rung up through the commerce API with `videos/point-of-sale/seed.py` on `public/main` (outside the
capture); the department amount is rung up in the web register.

Clips, in order: `03-open`, `04-closed`, `05-tips` (saves the tips: snapshot before it), `06-sales`. Chapters 01, 02
and 07 are slides.

## What the recording session did

- Built an Online store site named Contoso (the sample store: `Product listing: online store sample` after deleting the
  setup recipe's Shop listing), turned on **Point of Sale**, **Point of Sale Web Register** and the OpenID features, and
  ran a recipe with the **Cashier** role (**Sell at a register**, **Access admin panel**) and the `till-app` client.
- Seeded by hand and by the commerce API: the store location **Downtown store**, the departments **Candy** and **Coffee**
  (key preset 1.50), the register **Downtown till 1** (Cashier may sell here) and the user `priya.patel`. Priya's shift
  was opened through the API, the 10.00 Candy amount was rung up and paid in cash in the web register, and
  `videos/point-of-sale/seed.py` (split in two, signed in as Priya) rang up the four sales, the bank run, the return
  and the close counted 1.48 short; then a second shift with two sales. The shifts list shows the user name
  `priya.patel`, because the site has no display names.
- The register menu items are under **Commerce > Point of Sale** only once that group is expanded; the clip opens
  them one level at a time.
- `05-tips` saves the tips, so restore the seeded copy before another take. The tax is 0.00 everywhere (no tax rules).

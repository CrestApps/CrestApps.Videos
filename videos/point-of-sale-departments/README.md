# Point of sale: departments and department keys

**Feature:** `CrestApps.OrchardCore.PointOfSale`

Where departments are set up and everything around them: adding a department with every field of its form, the list and
its On and Off status, programming a register's department keys (the key's label and preset amount, their order), the
two Point of Sale features, the permissions to sell and to manage registers, where department sales show on a shift
and on an order, the Report Builder data sets, and the deployment steps that move registers and departments to another
site. Ringing sales up at the register is in `point-of-sale-web-register`; registers, shifts and tips are in `point-of-sale-till`. The video shows the admin only: no code or configuration files. The title, description, tags and
chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only (the store Contoso, the cashier Marcus Hill). The full shot list is in `shots.md`.

1. Use the site of `point-of-sale-web-register` after its clips (one closed shift with department sales exists), or
   build it the same way: **Online store** setup recipe, site name **Contoso**, **Point of Sale** and **Point of Sale
   Web Register** enabled.
2. Enable **Taxation**'s categories used in the clip (a category **Groceries**), the **Report Builder**, and
   **Deployment**, and seed what "Seed data" in `shots.md` lists.
3. Copy the site's `App_Data` aside, narrate, and record the clips in order: `03-department`, `04-keys`, `05-access`,
   `06-sales`, `07-move`. `03-department` adds the department **Newspapers** that `04-keys` puts on a register.

The recording session completes this file with what it actually did.

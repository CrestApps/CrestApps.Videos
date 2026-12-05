# Field Service: Features, Sample Data, Permissions, Reports and Deployment

**Feature:** `CrestApps.OrchardCore.Dispatch` (and the other field service features)

What an administrator sets up around field service: which feature adds what (Work Orders, Service Agreements,
Dispatch, Technician Mobile, Field Service API, Assets, Fleet, Geo and the map providers), the Field service sample
recipe and the Get Started checklist, the permissions of work orders, service levels, agreements, dispatch, assets and territories, the Field
Service data sets of the Report Builder, the deployment plan steps, and the two OR-Tools solver features. The title,
description, tags and chapters YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only: the sample recipe's own records (Field Operations, Ana Field, Ben Ortega, Cam Doyle) and made-up
customers with 555 numbers. No outside service is contacted; the OR-Tools solvers are native code inside the site.

1. A fresh site of its own (Blank recipe, CrestApps.OrchardCore `de69f2ee7`), site name **Contoso Heating and Air**,
   time zone America/New_York, run with the dead proxy. Enable **Recipes**, **Deployment**, **Roles**, the CrestApps
   **Recipes** feature, the Report Builder (with Data Pipelines Core) and **Reports**. Keep this copy: it is the
   state `04-sample` starts from.
2. Record `04-sample` first. It runs **Field service sample** (`FieldServiceSample`) under Tools, Recipes (the
   recipe takes about a minute; the wait is cut off camera) and then opens Field Service, Dispatch Board, **Get
   Started**. Right after the sample the checklist says "Technicians: 0 . Linked to a user: 0", because the sample's
   workers have no Technician capability; the clip shows that line.
3. Seed off camera, on the site after the sample (keep that copy for the other clips):
   - tick **Technician** on Ana Field, Ben Ortega and Cam Doyle (Staff, edit, Capabilities card);
   - a rotation **Field week** for the three with the **Field day** template on all seven days, a schedule for
     Field Operations from Monday 2026-11-30 for two weeks with the rotations applied and published, a coverage
     requirement for the team (every day 08:00-16:00, at least 1, wanted 2), and a second schedule, left as a draft,
     for the week of 2026-12-14 (`08-or-tools` runs **Auto-Schedule** on it);
   - eight work orders, **Boiler service** and **No heat**, in Boston and Cambridge with pins: two completed on
     the two days before the recording day, three given to Ana Field on the recording day in a zigzag order (Boston
     08:00, Cambridge 10:30, Boston 13:30), three left unscheduled;
   - a role **Dispatcher** with no permissions, and an empty report **Field service overview** in the Report
     Builder (Settings tab, title, publish);
   - enable **Service Agreements** (`CrestApps.OrchardCore.WorkOrders.Agreements`, which turns on Agreements),
     **OR-Tools Dispatch** (`CrestApps.OrchardCore.OrTools.Dispatch`) and **OR-Tools Shift Scheduling**
     (`CrestApps.OrchardCore.OrTools.ShiftScheduling`).
4. Record `03-features`, `05-permissions`, `06-reports`, `07-deployment` and `08-or-tools` on that copy, restoring
   it between `06-reports` (the designer saves a draft as soon as a data set is added), `07-deployment` (the plan name
   must be free) and `08-or-tools` (the draft schedule must still be empty). The long scrolls of the features page
   and the roles' permission list are done off camera or with the search box. The assembled video plays the chapters
   in storyboard order.

# Learning: Setup, Roles and Course Categories

**Feature:** `CrestApps.OrchardCore.Learning`

Why training belongs in the site, how the Learning features, recipes and menu are organized, and how to get a site
ready for its first course: running the **Learning setup** recipe, the features it turns on, the six suggested roles
and what each Learning permission allows, giving a person a role, the **Course Categories** feature with its
taxonomy, and lesson files behind Secure Media with the **Learning public media** and **Learning course catalog**
recipes. Creating a course is the `learning-courses` video. The video shows the admin only: no code or configuration
files. The title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

The first video of the Learning batch: it is recorded on a fresh site, before any course exists, with fake data only
(the company Contoso and made-up people), so it needs no mask script.

1. `newsite learning Blank` (site name **Contoso**, SQLite, user `admin`, Blue admin scheme), time zone Pacific.
2. Seed the six people of `shots.md`, "Seed data", with no Learning role (the roles do not exist yet). Do **not** run
   any Learning recipe and do not enable any Learning feature: the recipe is run on camera.
3. Record the clips in order: `03-recipe`, `04-roles`, `05-categories`, `06-media`.
4. Off camera afterwards, give the other people their roles (see `_coverage/W8-seed.md`) and `snap` the site: the
   other videos of the batch (`learning-courses`, `learning-lessons`, `learning-course-outline-and-release-rules`)
   build on this end state.

What the recording session did:

- The site is `newsite learning Blank` with the time zone set to Pacific under Settings, General, and the six people
  created through Access Control, Users (password `Password1!`, email `<user name>@example.com`). A snapshot of that
  state is the starting point of every clip.
- Running the **Learning setup** recipe takes a few minutes (it enables the features, the roles and the Lucene
  index); the recorder waits for the success message off camera, so the cut keeps only the click and the result.
- Enabling **Course Categories** also turns on Taxonomies, so the page asks for a confirmation and may ask for the
  sign-in again; the recorder handles both off camera.

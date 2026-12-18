**Version 2** (#1626): the AI crawler rules are on Orchard Core's Robots page; see `shots.md`.

# AI crawler rules and IndexNow

**Feature:** `CrestApps.OrchardCore.Seo`

Why AI crawlers need separate rules and why search engines benefit from hearing about changes; the **AI crawlers**
and **IndexNow** tabs of the Advanced SEO settings; the four kinds of AI crawler (**AI search**, **Assistant fetch**,
**AI training**, **AI use tokens**) with **No rule**, **Allow** or **Disallow**, and the **Robots.txt** preview before
anything is chosen; a **Preset**, **Paths allowed crawlers may not read** and **Write content signals**; one
crawler's own policy in the **Crawlers** card and its **Now** column; adding a crawler that is not listed with **Add
crawler**; the site's `robots.txt` in the browser; turning on IndexNow, the key and its key file, **Make a new key when
saving**, **Send to**, and the notice shown while the site has no public address; what is sent and when (slides: the
site keeps no list of sends). Admin and front-end screens only; no network traffic is shown or faked.

## Recording it again

Fake data only (Contoso Hiking Club; the added crawler **ExampleBot** of **Example Labs**). No outside service: the
site is on `localhost`, so IndexNow sends nothing, which the IndexNow tab says on screen.

1. Site: the `seeded` snapshot of `seo-llms-txt-and-markdown` (`newsite seo Blog`, The Theme on the front end, Blue
   admin scheme). Code: CrestApps.OrchardCore `1ed4ec8c20`.
2. Features: `OrchardCore.Seo` (SEO; the AI crawler cards on its Robots page need it) and
   `CrestApps.OrchardCore.Seo` (Advanced SEO). Base URL empty in Settings, General.
3. Seed: nothing beyond that snapshot.
4. Clips in order: `03-kinds`, `04-preset` (saves), `05-crawler`, `06-add` (saves), `07-robots` (front end),
   `08-indexnow` (saves; opens the key file). Chapters `01`, `02` and `09` are slides. Restore `seeded` before each
   full take.

What the lane must verify on the live site before narrating: that the IndexNow notice shows (base URL not public), that
the key file link opens the key, and that nothing on the site lists IndexNow sends (no status, history or audit trail
entry): if the lane finds one, it shows it in `09` instead of inventing anything, and notes it in `DONE.md`.

What the recording session did (version 2):

- Site: `newsite seo Blog` (Contoso, Blue admin scheme), The Theme as the current site theme, `OrchardCore.Seo` and `CrestApps.OrchardCore.Seo` turned on, everything else at its defaults, Base URL empty. Code: CrestApps.OrchardCore `1a6fce4946` (#1626).
- Clips were recorded again in one run, each from the `seeded` state: `03-kinds`, `04-preset` (typing `Disallow: /members` in Orchard Core's Additional rules, saving), `05-crawler`, `06-add` (sets CCBot to Allow again off camera, adds ExampleBot and saves), `07-robots`, `08-indexnow` (saves; the key file link is shown, not opened).
- On screen: the menu path is Settings, Search, Search engine optimization, Robots; the cards are Rules (Orchard Core), AI crawlers, AI crawler list and Preview. The page keeps its place after a save (it scrolls to the top). IndexNow stays on the Advanced SEO page, tab IndexNow.
- Narration changed to match the screen: none beyond the storyboard text of this version.
- Native drop-down lists are not drawn by the capture: opening one shows the click and the value.
- The robots.txt is shown larger than the browser's default so it reads on screen; the text is the site's own.
- The site keeps no list, status or audit trail of IndexNow sends: chapter 09 stays a slide.

## Notes for the docs pull request

See `shots.md`, "Docs fixes": the manual does not say the AI crawlers tab needs Orchard Core's SEO feature, names
none of the Preset, Paths, Content signals or Now column, and its IndexNow section leaves out unpublished pages,
pages not sent, and the key controls. "Possible bugs": the key file link shows while IndexNow is off, when the file
is not served; a failed send leaves no trace on screen.

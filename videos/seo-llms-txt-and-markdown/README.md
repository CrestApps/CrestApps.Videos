# llms.txt and Markdown pages

**Feature:** `CrestApps.OrchardCore.Seo`

Why AI agents need a plain-text way into a site and what the llms.txt proposal offers; the **llms.txt** tab of the
Advanced SEO settings and its four cards; turning on **Serve /llms.txt**, **Serve /llms-full.txt**, **Serve Markdown
versions of pages** and **Point pages to their Markdown version**; the **Content** card (Title, Summary, Details, Key
links heading, Key links, Content types, Optional content types); the **Limits** card (Links per section, Pages in
llms-full.txt, Size of llms-full.txt, Cache time) and the **Preview**; opening `/llms.txt` and `/llms-full.txt` in the
browser; the Markdown version of a post (`.md` added to its address, with its front matter) and of the home page
(`/index.md`); publishing a change and seeing the file rebuilt at once; and keeping a page out with **Do not offer
this page to AI agents** on the Search Optimization part. Admin and front-end screens only: the files the site serves
are shown as the browser displays them; no code, settings file or page source. The overview of the AI visibility
features is `seo-ai-visibility`; the Search Optimization part in full is `seo-search-optimization-and-audits`.

## Recording it again

Fake data only (Contoso Hiking Club, four made-up blog posts). No outside service, no AI call.

1. Site: `newsite seo Blog` (site name **Contoso**), Blue admin scheme, **The Theme** made current on the front end.
   The batch site of `4-04-seo-llms-markdown`, shared with `seo-ai-crawlers-and-indexnow` (`4-05`). Code:
   CrestApps.OrchardCore `1ed4ec8c20`.
2. Features: `OrchardCore.Seo` (SEO) and `CrestApps.OrchardCore.Seo` (Advanced SEO). Add the **Search Optimization**
   part to **Blog Post** (off camera).
3. Seed (see `shots.md`): delete the recipe's sample post, edit **About**, create four blog posts in order. Leave the
   llms.txt settings at their defaults and the base URL empty. `snap seeded`.
4. Clips in order: `03-files`, `04-content`, `05-limits` (one continuous settings session, saved at the end of `05`),
   `06-open`, `07-markdown` (front end), `08-current`, `09-out` (admin, then front end). Chapters `01` and `02` are
   slides. `08` and `09` change data: restore `seeded` before each full take.

What the recording used, and what the screens look like on that commit:

- **Setup.** `newsite seo Blog` on a fresh build of `origin/main` at `1ed4ec8c20`, then the two features turned on from
  **Design**, **Features** (the page now applies a batch of switches with **Apply**), **The Default Theme** (TheTheme)
  made current on the front end, and the **Search Optimization** part added to **Blog Post** with **Add selected parts**.
- **Seed.** A `content` recipe imported off camera: the four posts (their modified times are two minutes apart, so
  **Planning a spring hike** is the newest and listed first) and the **About** article with its subtitle and body; the
  recipe's sample post deleted. Settings, General has no base URL, so every link in the files is
  `http://localhost:<port>/...`.
- **The tab.** Settings, Search, Search engine optimization, **Advanced SEO** opens on **Structured data** (the first
  tab, not "Pages"); **llms.txt** is the second. It is one card: the four boxes and the **Content** fields come under
  the heading **Files** (there is no card named Content), then **Limits**, then **Preview**. After **Save** the page
  comes back on **Structured data**: the clip clicks **llms.txt** again.
- **The pickers.** **Content types** and **Optional content types** both list Article, Blog, Blog Post, Category, Page,
  Tag and Taxonomy.
- **The files.** `/llms.txt`, `/llms-full.txt` and `.md` addresses open in the browser as text (no download). The
  recording zooms the text to 145%. `/index.md` is the Blog item made from its rendered page, so it lists the posts
  with their subtitle, tags and category labels.
- **Reload.** `/llms.txt` is sent with `Cache-Control: public, max-age=300`: `08-current` and `09-out` load it once
  before the change and reload it afterwards, as a person would.
- **Excluded page.** `/blog/volunteer-retreat.md` answers 404 with an empty page on this site, so the clip draws the
  caption "Not found (404)" over it.
- **Order.** `03-files` and `05-limits` start from `seeded`; `04-content` prefills the boxes, `05-limits` the boxes and
  the content fields (off camera); `05` saves; `06` to `09` start from the saved settings; `09` follows `08`.

## Notes for the docs pull request

See `shots.md`, "Docs fixes": the user manual's "Offer the site to AI agents" names none of the Content and Limits
fields, the **Point pages to their Markdown version** option, the rebuild on publish, or the **Do not offer this page
to AI agents** option, and its rule of what is offered leaves out the sitemap exclusion and that option.
"Possible bugs": the tab's hint says pages must be "in the sitemaps" where the code only skips pages excluded from
them.

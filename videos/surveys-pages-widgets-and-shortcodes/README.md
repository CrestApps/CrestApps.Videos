# Surveys in your pages

**Feature:** `CrestApps.OrchardCore.Surveys.Embedding`

The Survey Embedding feature: adding the **Survey** part to a content type, the editor's **Survey** card (Survey, Link, Show as, Button or link text), the three displays (**The survey in the page**, **A button**, **A link**) as a visitor sees them, the **Survey** widget in a zone, the `survey` shortcode in a text, and what a page shows when the survey or its link is closed.
The video shows the admin and the site only: no code or configuration files.

## Recording it again

Fresh **Blank** site named Contoso, behind the dead proxy, front end in TheTheme. Enable **Surveys**, **Survey Embedding**, **Title**, **HTML**, **Autoroute**, **Widgets**, **Layers** and **Shortcodes**; run the **Surveys: samples** recipe. Off camera: a content type **Page** (Title, Autoroute, HtmlBody; Creatable, Listable, Draftable), a published page **Tell us how we did**, a second published page **Our stores** with two paragraphs of text, a zone **Footer** and a layer **Always** under Design, Widgets, and the web link **Website** on **Customer satisfaction**.

Clips, in order: `03-part`, `04-pick`, `05-show`, `06-widget`, `07-shortcode`, `08-closed`.

## What the recording did

Site: Contoso on port 5507 with **Surveys**, **Survey Embedding**, **Widgets**, **Layers**, **Shortcodes** and **Autoroute** on, the front end in **TheTheme** with the zones **Content** and **Footer**, the layer **Always**, the sample surveys, a web link **Website** on **Customer satisfaction** (added off camera), and the published pages **Tell us how we did** and **Our stores** (type **Page**).
`03-part` adds the **Survey** part to **Page** (tick **Survey**, **Add Selected Parts**). `04-pick` picks **Customer satisfaction**, saves a draft (the page is saved once before **Link** lists the survey's links), then picks **Website**. `05-show` publishes the card, clicks **Start** on the public page (the survey opens on its own page with all its questions), then shows **A button** with the text **Rate your visit** and **A link**; the page was put back to **The survey in the page** off camera before `08-closed`. `06-widget` adds a **Survey** widget **Rate your visit** to the **Footer** zone on the layer **Always**, then edits it to use **Website** shown **As a button**; the button reads the survey title "How did we do?". The widget was removed from the site after the recording. `07-shortcode` reads the last part of the address of **Website**, types the shortcode between the two paragraphs of **Our stores** and publishes; the page shows the button in the text. `08-closed` closes **Website** from the Collect Responses actions menu (no confirmation in this build): the card and the footer button disappear; opening it again brings them back.
The public pages are shown in the administrator's own session, not a separate signed-out browser.
The editor's **Publish** takes several seconds on this machine; the wait is cut from the clips.

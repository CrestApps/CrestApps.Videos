# AI Answers from the Knowledge Base

**Feature:** `CrestApps.OrchardCore.KnowledgeBase`

How an AI assistant answers from the help articles: the two Knowledge Base tools on an AI profile's Capabilities tab (Search knowledge base, Get knowledge article), questions in the admin chat with the article's link, the Artificial Intelligence Chat widget on the Help center layer with the Query AI profile permission for Anonymous, how a visitor gets no answer from a staff article, and, as slides, the indexed knowledge base (content index, AI knowledge base index, AI data source, the Knowledge tab), which needs Elasticsearch or Azure AI Search. The video shows the admin and the site only: no code or configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Record last on the batch's shared site. The answers are real (the site's Azure OpenAI connection). Seed the AI profile **Help center assistant** with the instructions of `shots.md` and no tools; the tools, the chat widget on the Help center layer and the permission **Query AI profile** for the role **Authenticated** are made on camera (the tools refuse a caller who is not signed in, so the widget is shown to the customer `jamie`). The site has no Elasticsearch or Azure AI Search, so the indexed knowledge base (chapter 07) is slides.

Clips, in order: `03-tools`, `04-ask`, `05-public`.

What the recording did:

- The site is the batch's shared site after `knowledge-base-feedback-and-suggestions`. Before the clips (off camera): the AI
  profile **Help center assistant** with instructions that ask it to search the articles for every question, answer from
  what it finds and end with a Markdown link, the default deployments set under **Settings**, **Artificial
  Intelligence**, and the role **Editor** added to `admin` so that the admin can read the staff article **Refund
  exceptions**. The profile uses the site's own AI connection; no connection value is shown.
- `03-tools` opens the profile, shows its **Instructions**, then the **Capabilities** tab, searches for *knowledge* and
  ticks **Search knowledge base** and **Get knowledge article**. The profile is saved with the tools.
- `04-ask` opens a new chat from the profile's **Actions** menu and asks **How do I return an item?** (the answer ends
  with the link, which is opened and left) and **When may support refund after the 30 days?** (answered from the staff
  article). The waits for the answers are cut.
- `05-public` adds an **Artificial Intelligence Chat** widget in the zone **KnowledgeBaseTop** of the **Help center**
  layer, then edits the role **Authenticated** under **Access Control**, **Roles** and ticks **Query AI profile - help-center-assistant**
  (the permission **Query any AI profile** is shown unticked). The browser then signs in as `jamie` off camera: the chat
  button on the help center answers **How do I reset my password?** with the article's link, and the staff question finds
  no article. The widget and the permission stay on the site.
- The indexed knowledge base (chapter 07) is on slides: the site has no search server.


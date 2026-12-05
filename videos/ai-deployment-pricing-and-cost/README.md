# AI deployment pricing and estimated cost

**Feature:** `CrestApps.OrchardCore.AI.UsageAnalytics` (the Pricing card belongs to `CrestApps.OrchardCore.AI`, the Costs tab to `CrestApps.OrchardCore.Telephony`)

The **Pricing** card of an AI deployment (**Currency**, **Add Price**, one price per billed unit, the sliders button
with **Only above** and **Round up to**), the **Estimated cost** figures and the **Est. cost** column of the AI Usage
Analytics report, the **Estimated cost** and **Cost currency** fields of the AI completion usage data set, and the
**Costs** tab of the Telephony settings with the carrier's price per minute. Connections and deployments
(`ai-connections-deployments`) and the usage report itself (`ai-usage-analytics`) have their own videos and are named
in one clause only. The video shows the admin only: no code or configuration files.

## Recording it again

`newsite pricing Blank`, then enable AI Services, AI Chat, Azure OpenAI Chat, AI Usage Analytics, AI Chat Session
Analytics, Reports, the Report Builder and Telephony (`CrestApps.OrchardCore.AI`, `.AI.Chat`, `.OpenAI.Azure`,
`.AI.UsageAnalytics`, `.AI.Chat.Analytics`, `.Reports`, `.Reports.Builder`, `.Telephony`).

**A deployment is priced by its name.** The usage report finds a request's prices by the deployment name the request
carries, which is the model name sent to the provider. So the deployment made in the admin has the same **Name** and
**Model name** (here `gpt-4.1-mini`), and the site's configuration must not define a deployment of that name (a
configuration-based one is read-only and has no prices, and it shadows the admin one): remove that entry from the
site's own copy of its settings, before the site starts. A deployment whose name differs from its model name (such as
"Contoso chat") shows a dash in **Est. cost** even with prices.

Seed, outside the capture: the deployment above (no prices) and **Contoso speech to text** (model `whisper`, only
**Speech to text** ticked, never called); the profiles **Support assistant** and **Sales assistant** on the first and
**Drafts assistant** on a configuration-based deployment of another model (`gpt-4o`, so its rows show a dash), and seven
short two-turn chats on each (real Azure OpenAI answers). Then `snap seeded` and `restore seeded` before each full take.
Leave the **Pricing** card and the **Costs** tab empty: the prices are typed on camera (USD, input 2, output 8, cached
input 0.5, per 1M tokens, and 0.02 per phone minute; made-up numbers). The configuration deployments and connection
are listed on the Deployments page: a mask script outside the repository replaces their names in what is drawn (never
in the form fields, or Save would post the masked value).

Clips, in order: `03-pricing`, `04-units`, `05-report`, `06-carrier`. `05-report` needs the prices saved by
`03-pricing`. No phone provider is contacted: the Costs tab is a settings form. The provider reports no cached input
tokens on this site, so the Cached input line of the Pricing card is typed but never priced in the report.

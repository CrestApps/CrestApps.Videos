# Other AI Providers

**Feature:** `CrestApps.OrchardCore.OpenAI`, `CrestApps.OrchardCore.Ollama`, `CrestApps.OrchardCore.AzureAIInference` and `CrestApps.OrchardCore.AI.CustomLlm`

The OpenAI (and OpenAI-compatible), Ollama, Azure AI Inference and Custom LLM (WebSocket) providers: turning their
features on, their connections under **Artificial Intelligence > Provider Connections**, and a deployment with its
General, Model Capabilities and Pricing cards. The video shows the admin only: no code or configuration files. The
clips type made-up endpoints and keys; no provider is contacted.

This is the next version of the published video (v1, 3:27). It adds the Custom LLM (WebSocket) provider, the features
chapter and the cards the forms are grouped in, and follows today's labels.

## Recording it again

- Setup recipe **Blank** (`newsite providers Blank`), Blue admin scheme.
- Enable `CrestApps.OrchardCore.AI` and `CrestApps.OrchardCore.AI.ConnectionManagement` before recording. The four
  provider features (`CrestApps.OrchardCore.OpenAI`, `CrestApps.OrchardCore.Ollama`,
  `CrestApps.OrchardCore.AzureAIInference`, `CrestApps.OrchardCore.AI.CustomLlm`) are enabled on camera in
  `03-features`; `snap seeded` before that clip.
- Seed data: none before `03-features`. The OpenAI connection saved in `04-openai` (Contoso DeepSeek) is the one the
  deployment of `07-deployments` uses.
- Clip order: `03-features`, `04-openai`, `05-ollama`, `06-inference`, `07-deployments`.
- The published recorder scenes (`recorder/` on `public/main`) fit clips 04 to 07 after the selectors of the cards
  are checked; `03-features` and step `oll-2` have no scene yet.

## What the recording session did

- Recorded on a Blank site (Contoso) with **AI Services** and **AI Connection Management** on; the four provider
  features are enabled on camera in `03-features`. No model is called; every endpoint and key is made up, and the API
  key field is switched to dots before the shot.
- The site's own connection and deployment names (configuration-based) are replaced by a mask script outside the
  repository, so the lists show only "Contoso".
- Verified on screen: the **Custom LLM (WebSocket)** connection form has only **Title** and **Technical name** (the
  narration already says so; no Endpoint or API key editor, as the code review expected). That is a possible product
  gap (the card says "Your own server's wss:// address, and an API key it checks.") and is listed for the coordinator.
- The technical name filled from the title has no hyphen (`ContosoDeepseek`); the shot list's `contoso-deepseek` was
  a guess. The deployment's technical name is typed as `contoso-deepseek-chat`.
- `dpl-3`: **Text conversation**, **Streaming** and **Tool calling** are already ticked on a new OpenAI deployment, so
  the clip shows them instead of ticking them; vision stays unticked.
- Features list: **Enable** is a link, not a button.

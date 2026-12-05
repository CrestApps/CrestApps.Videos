# AI voice providers and the Voice Library

**Feature:** `CrestApps.OrchardCore.ElevenLabs` and `CrestApps.OrchardCore.Cartesia` (the Voice Library page belongs to `CrestApps.OrchardCore.AI`)

Turning on the **ElevenLabs** and **Cartesia** features, adding a speech deployment with its **API key** and optional
**Endpoint**, and the **Voice Library** page: choosing a text-to-speech deployment, **Search voices**, the list with a
sample player and **Copy Id**, **More Voices**, and the **Clone a voice** card. Deployments in general
(`ai-connections-deployments`), spoken conversations (`ai-realtime-voice`) and a profile's Voice and Speech settings
(the speaking style video) have their own videos. The video shows the admin only: no code or configuration files.

## Recording it again

`newsite voice Blank`, then enable AI Services and Azure OpenAI Chat (ids in `shots.md`). The dead proxy stays.

**What cannot be recorded:** the recording site has no ElevenLabs or Cartesia account and contacts no provider. The
features, the two deployment forms and the layout of the Voice Library are recorded as they are; the list of voices
stays empty and the page shows "The provider did not list its voices: ..." (step `lib-3` says so). Voices with their
sample players, **Copy Id**, **More Voices** and the result of **Clone** are described on slides (chapter 06) and in
narration over the empty card (chapter 07). Never type a real API key: the clips type a made-up value.

Seed data (exact values in `shots.md`): one text-to-speech deployment of a provider without a voice library
(`contoso-speech`, made in the admin on the Azure OpenAI provider and never called), so that `lib-1` can show the note
for such a provider. The ElevenLabs deployment is made on camera in `04-deployment`; a Cartesia deployment is made off
camera for `dep-5`.

Clips, in order: `03-features`, `04-deployment`, `05-library`, `07-clone`.

What the recording did: `restore seeded` before every take (the two features are off and only `contoso-speech` exists).
Typing the **Model name** fills the **Technical name** by itself, so the clip clears that box before typing
`contoso-elevenlabs`. The **API key** box is a plain text box: the recorder shows its characters as dots. The Cartesia
deployment of `dep-5` is made in a second browser tab that is not recorded. Choosing a deployment in the Voice Library
submits the page at once, and the error message then covers the search button, so the clip closes it before clicking
**Search**. `jamie-chen-sample.wav` (a silent file, ignored by Git) sits in this folder for the **Recording** box; it is
never uploaded. The deployment's and the connection's names are replaced on screen by a mask script outside the
repository.

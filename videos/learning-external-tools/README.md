# External Tools: Register an LTI Tool

**Feature:** `CrestApps.OrchardCore.Learning.Lti`

Why a course site connects outside learning tools, how the feature, the list of tools and the exchange of details
fit together, and how an administrator registers a tool: the sign-in server settings, the Tool, Client and Launch
cards field by field, the Privacy and Services card, the Platform Details to give the provider, the list with its
badges, turning a tool off, removing it, and the permission. Adding a tool's activities to a course is the
`learning-external-tool-activities` video. The video shows the admin only: no code or configuration files, and the
tool's key set never appears on screen. The title, description and tags YouTube shows are in `video.json`; the shot
list is in `shots.md`.

## Recording it again

The video is recorded on the site of the other Learning standards videos, with fake data only (the company
Contoso, a fictional tool at `lab.example.com`), so it needs no mask script.

1. Build CrestApps.OrchardCore's `src/Startup/CrestApps.OrchardCore.Cms.Web` and run it with `ORCHARD_APP_DATA`
   pointing at an empty folder outside both repositories, with `HTTP_PROXY`/`HTTPS_PROXY` set to
   `http://127.0.0.1:9` and `NO_PROXY=localhost,127.0.0.1`, so nothing reaches a provider.
2. Set the site up with the **Blank** recipe, site name **Contoso**, SQLite, user `admin`, and run the **Learning
   setup** recipe.
3. Enable **External Tools** (`CrestApps.OrchardCore.Learning.Lti`), which turns on the OpenID Authorization Server,
   OpenID Token Validation and Secrets, and OpenID Management Interface.
4. Make an RSA key pair off camera and keep its public key set ready: the tool is saved with a pasted key set,
   because the site cannot read a JWKS URL from an unreachable tool. The recorder fills the key-set field by script
   while it is out of frame.
5. Narrate, and record the clips in order: `03-server`, `04-register`, `05-privacy`, `06-platform`, then register
   the second tool **Publisher Exercises** off camera and record `07-list`. Keep the end state:
   `learning-external-tool-activities` builds on it.

The recording session completes this section with what it actually did.

### What the recording did

- The site is the base of batch `2-15` with the record store's state (Learning Record Store, OpenID Management
  Interface, Workflows, Deployment and the Report Builder on) and **External Tools** turned on (it enabled OpenID
  Authorization Server, Token Validation and Secrets). In this build the menu path is **Settings**, **OpenID Connect**,
  **Authorization Server** and **Token Validation**, not "Security".
- `03-server`: the token endpoint is already ticked when the feature is enabled, so the clip points at it and ticks
  only **Allow Client Credentials Flow**. The access token format is shown as it is (ASP.NET Core Data Protection),
  not JWT. **Authorization server tenant** on the validation page already holds `Default`, so the clip points at it
  and clicks **Save**; nothing is typed.
- The tool's public key set was made off camera (a throw-away RSA pair; the private key was discarded at once). The
  recorder puts it into the key set field by script while the card is out of frame, and the field's placeholder
  (a sample key set) is made invisible, so no key text is on screen. A scan of the frames found none.
- `05-privacy` starts with the fields of `04-register` filled off camera, because each clip is a new page, then
  scrolls to **Privacy and Services**. A select list is shown open as a list box. **Save** returns to the list of
  tools, which is where the site shows the message "The tool has been registered. Give it the platform details shown
  on its page."
- `06-platform` registers the same tool off camera first so that the clip starts on the list with the message; the
  Client card with the key set stays above the frame when the page jumps to **Platform Details**.
- `07-list`: **Publisher Exercises** was registered off camera before the clip. **Delete** opens a confirmation (a
  dialog with Cancel and Ok); it is cancelled. **Manage external tools** is not ticked for Learning Administrator.
- Length 5.6 minutes.

# Surveys: AI help

**Feature:** `CrestApps.OrchardCore.Surveys.AI`

Why AI help for surveys, the **Surveys AI** feature and the two items it adds to a survey's row menu, **Summarize Answers With AI** on a written question, **Translate With AI** with **Translate into** and **Replace existing translations**, **Suggest a Score With AI** on the grading page, and the survey tools (**List surveys**, **Get survey results**, **Create survey draft**) and the **Surveys Agent** on an AI profile's **Capabilities** tab. Designing, translating by hand, grading and results are in the other Surveys videos. The video shows the admin only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy with the live Azure OpenAI connection (the AI answers on screen are real, so they differ from take to take).
Features: **Surveys**, **Surveys AI**, **Orchard Core AI Agent**, **AI Chat**, **Localization** (cultures en-US and fr-FR). Run the recipe **Surveys: samples**. The site needs a default or utility chat deployment.

Seed data (the exact values are in `shots.md` of the content package): eight completed responses to **Customer satisfaction** with written answers to "What could we do better?"; the published quiz **Onboarding quiz** with one long text question a person grades and one completed response by Jamie Chen; the AI profile **Survey assistant** without any tool ticked.

Site details that matter: the AI answers come from the Azure OpenAI Chat feature (`CrestApps.OrchardCore.OpenAI.Azure`, enable it with the others) with the default chat deployment `gpt-4.1-mini` and the utility deployment set to `gpt-4o` in **Settings > Artificial Intelligence** (the nested call of **Create survey draft** is more reliable on it). Add the French (France) culture in **Settings > Localization** (the Translate page offers only the cultures the site supports). The respondent Jamie is a user named `jamie` with no display name field on this site, so the grading page shows `jamie`; the quiz landing page title reads "Quiz".

Things to know while recording:

- `04-summarize`: the summary reads the latest 200 answers and the page refuses an anonymous survey with too few answers; the AI text shows raw markdown asterisks (a known display gap). The card reads "Summary of 8 answers".
- `05-translate`: **Translate into** lists the one culture, **Replace existing translations** is a checkbox, and the result opens the survey's Translations page for `fr-FR` with the message "N texts were translated into the draft".
- `06-score`: the box **I used AI help to grade this answer** is ticked by the suggestion; saving the grades grades the response.
- `07-assistant`: **Create survey draft** hands the instructions to a second AI call and saves what it returns. The assistant may ask "Would you like me to create it?" in words first: the scene then sends "Yes, create it now." (an extra turn the narration does not mention) and clicks **Allow** if the chat asks. The prompt typed is "Create a draft survey called Delivery feedback with five questions about how a delivery went." because "Draft a survey..." made the assistant answer in text only. Before CrestApps.OrchardCore PR 1559 the nested call often wrote pages with no questions and the draft opened empty ("No questions yet"); the scene throws "The assistant saved an empty draft" in that case, so record the clip again. The take in this video was recorded on a build with that fix.
- Docs to follow the video: `user-manual/surveys/ai-help.md` (labels in sentence case; **Ask the assistant** should name the three tools, the category **Surveys**, the **Surveys Agent** and the **Orchard Core AI Agent** feature) and `modules/surveys/ai.md` (does not list the Surveys Agent).

Clips, in order: `03-enable` (record it before the feature is on, or disable Surveys AI first), `04-summarize`, `05-translate`, `06-score`, `07-assistant`. Copy the site's `App_Data` aside after seeding (`snap`) and restore it before another take: `05-translate` writes translations, `06-score` grades the response, and `07-assistant` creates a draft survey.

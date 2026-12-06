# Shot list: Surveys: logic

Written against `C:\cavideo\r4\oc-main` (CrestApps.OrchardCore `de69f2ee7`). Paths below are relative to
`src/Modules/CrestApps.OrchardCore.Surveys/` unless they start with `src/`.

## Site

- Setup recipe **Blank**, site name **Contoso**, SQLite, user `admin`, Blue admin scheme, behind the dead proxy.
  Nothing in this video contacts an outside service.
- Features (Tools, Features): **Surveys** (`CrestApps.OrchardCore.Surveys`).
- Sample data: run the recipe **Surveys: samples** (`SurveysSamples`,
  `src/Modules/CrestApps.OrchardCore.Surveys/Recipes/surveys-samples.recipe.json`; it is listed with the site's
  recipes, or import its file with `recipe`). It adds the published surveys **Customer satisfaction**, **Net Promoter
  Score** and **General knowledge quiz**, and the question bank **General knowledge**, so the lists are not empty.
- The Surveys admin pages are under `/Admin/surveys` (list), `/Admin/surveys/{id}/design` (designer),
  `/Admin/surveys/{id}/logic` (Logic Overview); the defaults are under Settings, Surveys.

## Seed data

Create the survey **Product feedback** from **Blank survey** and add, off camera (each saved with **Save Question** or **Save Page**, then **Save Draft**). No rule, branch or formula is seeded.

| Page (Code) | Type | Text (Code) | Values |
| --- | --- | --- | --- |
| About you (`about`) | Single choice | Do you own a Contoso product? (`q_owner`) | Choices: Yes, No. Required |
| About you | Single choice | Which product do you own? (`q_product`) | Choices: Trail Runner Shoe, Day Pack, Rain Jacket |
| Your product (`product`) | Rating | How satisfied are you with it? (`q_satisfied`) | 1 to 5, Stars. Required |
| Your product | Long text | What went wrong? (`q_wrong`) | |
| Your product | Multiple choice | Which features do you use? (`q_features`) | Choices: Pockets, Reflective strips, Waterproof lining |
| Support (`support`) | Yes or no | May we contact you about it? (`q_contact`) | |
| Support | Short text | What is your e-mail address? (`q_email`) | Expect: An e-mail address |
| Last words (`last`) | Long text | Anything else you want to tell us? (`q_else`) | |

**Survey Settings > Endings**: the default ending Title `Thank you`, Code `thanks`, Outcome **Completed**, Message `Thank you for your feedback.`; a second ending Title `Not a customer`, Code `not_customer`, Outcome **Screened out**, Message `This survey is for owners of a Contoso product. Thank you for your time.`, with no rule. In **Presentation** tick **Go straight to the first page**. Do not publish the survey.

## Per clip, per step

### `01-why` (slides: `slides.py`, no recording)

### `02-how` (slides: `slides.py`, no recording)

### `03-question` (the designer of Product feedback, question "What went wrong?")

Views: `Views/SurveyQuestionLogic.Edit.cshtml` (card **Logic**, `Drivers/SurveyQuestionDisplayDriver.cs`), rule builder strings in `Views/SurveyDesigner/Design.cshtml`

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `lg-1` | In **Surveys > Surveys** click **Design** on Product feedback. Click "What went wrong?". Scroll to the **Logic** card. Open **Shows**: **Always**, **Only when**, **Unless**. Pick **Only when**. | Shows at Only when; the builder says "No conditions: it always applies.". |
| `lg-2` | Click **Add condition**. In **Question** pick "How satisfied are you with it?", in **Comparison** pick **is at most**, in **Value** type `2`. | One condition line. |
| `lg-3` | Open the **Comparison** list again and scroll it slowly (is, is not, is one of, is none of, is not answered, is answered, contains, ..., is between); close it without changing. Open **Shows** to point at **Unless**; leave **Only when**. | The comparison list. |
| `lg-4` | Point at **Add condition**, **Add group** and the **All of these** / **Any of these** list. Click **Save Question** ("Saved."). In the outline the question shows the rule icon. | Saved; the icon in the outline. |
| `lg-5` | Hold on the outline: page 2 with the rating above the follow-up. No click. | The outline with both questions. |

### `04-more` (the same Logic card, then the question "What is your e-mail address?")

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `more-1` | Still on "What went wrong?": highlight **And this formula holds** and its hint "Optional, such as [age] >= 18. Checked on the server."; leave it empty. | The formula field and hint. |
| `more-2` | Click "What is your e-mail address?" (page Support). In **Logic**, under **Required when**, click **Add condition**: Question "May we contact you about it?", Comparison **is**, Value **Yes**. Highlight the hint "When set, this rule decides whether an answer is required.". | Required when with one condition. |
| `more-3` | Highlight **Can be answered when** and its hint "Otherwise the question shows read-only."; leave it empty. **Save Question**. | Saved. |

### `05-choice-page` (question "Which features do you use?", then the page Support)

Views: `Views/Shared/_SurveyChoiceRow.cshtml` (**Show this choice only when**), `Views/SurveyDesigner/_SurveyPageEditor.cshtml` (card **When the Page Shows**)

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `cp-1` | Click "Which features do you use?". In **Choices**, under the choice **Waterproof lining**, open **Show this choice only when** and click **Add condition**: Question "Which product do you own?", Comparison **is**, Value **Rain Jacket**. **Save Question**. | The choice with its rule. |
| `cp-2` | Click the page **Support** in the outline. In **When the Page Shows** set **Shows** to **Only when**, click **Add condition**: Question "How satisfied are you with it?", Comparison **is at most**, Value `2`. | The page rule. |
| `cp-3` | Highlight the hint "A page rule may read questions of earlier pages." and the field **And this formula holds**. Click **Save Page** ("Saved."). | The page saved. |

### `06-branches` (the page About you)

Views: `Views/SurveyDesigner/_SurveyPageEditor.cshtml` (card **Branches**), `Views/Shared/_SurveyBranchRow.cshtml`

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `br-1` | Click the page **About you**. Scroll to **Branches** (hint "When respondents leave the page, the first branch whose rule holds sends them to a later page or an ending."). Click **Add Branch**. | An empty branch row. |
| `br-2` | In the branch, click **Add condition**: Question "Do you own a Contoso product?", Comparison **is**, Value **No**. Point at the branch's own **And this formula holds** box (leave empty). Open **Go to**: the later pages and the endings are listed. Pick **Not a customer**. | The branch with rule and target. |
| `br-3` | Point at **Add Branch** again (do not click). Click **Save Page**, then scroll down and click **Save Draft**. | The draft saved. |

### `07-overview` (**Logic** in the survey's side menu: `/Admin/surveys/{id}/logic`)

Views: `Views/Surveys/Logic.cshtml`, `Views/Shared/_SurveyNav.cshtml`

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `ov-1` | Click **Logic** under **Build** in the side menu. The page **Logic Overview** opens with the line "How the draft decides what each respondent sees, in plain words. Change it in the designer." and one card for each page. Move down the cards About you, Your product, Support. | The cards with the rule lines. |
| `ov-2` | Scroll to the **Endings** card (Thank you, Not a customer). | The Endings card. |
| `ov-3` | Off camera before this step: in the designer, give "Which product do you own?" (page 1) the rule **Only when** "How satisfied are you with it?" **is at most** 2 (a question of a later page), **Save Question**, **Save Draft**. On camera: reload **Logic**; the card **Problems to Fix Before Publishing** shows at the top. Off camera after the step: remove that rule and save. | The problems card. |

### `08-try` (Preview of Product feedback)

Views: `Views/SurveyRunner/*.cshtml`, `Views/SurveyPage.Respond.cshtml`

| Step | On screen | Frame at the end |
| --- | --- | --- |
| `try-1` | Click **Preview**. Pick **Yes** and **Rain Jacket**, next page. Click the second star: "What went wrong?" appears; type `The zipper broke after a week.` The features list shows **Waterproof lining**. Next: the page **Support** shows. | The Support page. |
| `try-2` | Open **Preview** again (a fresh preview). Pick **No**, next: the ending **Not a customer** shows with its message. | The screened-out ending. |

## Verify on screen

- `lg-1`: the text the builder shows with no condition ("No conditions: it always applies.") and that the builder appears once **Only when** is chosen.
- `lg-2`: that **is at most** is offered for a rating question, and that **Value** is a text box (not a list) for it.
- `lg-3`: the comparisons offered for a rating; the narration lists a few as examples from the full set in `Design.cshtml`.
- `lg-4`: the control for **All of these** / **Any of these** (a list at the top of the group) and that it shows with one condition.
- `lg-5`: the claim that a hidden question loses its answer comes from `user-manual/surveys/logic.md`; check in a preview by answering, then raising the rating, then going back.
- `more-2`: that the **Value** of a Yes or no question is a list with **Yes** and **No**.
- `cp-1`: the summary line under a choice reads **Show this choice only when** (it reads **Hide this choice when** only for a rule saved in the Unless mode) and where it sits in the choice row.
- `br-2`: how **Go to** lists its targets (pages by title, endings by title; whether they are grouped).
- `ov-1`: the wording of the rule lines of the overview; the narration only says what kind of lines there are.
- `ov-3`: that a rule reading a later page's question is reported as a problem (if the question list of the builder does not offer later questions at all, produce a problem another way, such as a branch whose target page was deleted, and change the example in the narration to match).
- `try-2`: how a fresh preview is started when **Respondents may leave and come back** is on.

## Docs fixes

- `user-manual/surveys/logic.md`, "Logic overview": it says "Select **Logic overview** in the survey's menu"; the menu item is **Logic** and the page it opens is titled **Logic Overview**.
- `user-manual/surveys/logic.md`: buttons are written **Add branch** and **Add pool**; the screen has **Add Branch** and **Add Pool** (the rule builder's **Add condition** and **Add group** are as written).
- `user-manual/surveys/logic.md`: the menu line says "Surveys, Surveys, then Design"; add that the page rules, branches and pools are in the page editor, opened by clicking a page in the outline.

## Possible bugs

- `Views/SurveyDesigner/Design.cshtml`: the rule builder's buttons **Add condition** and **Add group** are sentence case next to Title Case buttons (**Add Branch**, **Add Pool**, **Add Ending**, **Add Choice**).
- `Views/Shared/_SurveyNav.cshtml` names the item **Logic** while the page is **Logic Overview** and the docs call the item "Logic overview": three names for one page.

## Docs embeds

- `user-manual/surveys/logic.md`: the whole video under the introduction; chapter `03` (short "Show a question only when") under "Show a question only when it applies"; chapter `06` ("Branches") under "Jump to a later page or an ending"; chapter `07` ("Logic overview") under "Logic overview".
- `modules/surveys/logic.md`: the whole video under the introduction.

"""The slides of the Surveys: survey settings and endings video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Questions are half of it", "How they are presented decides who finishes"),
    ("2", "People want to know", "How long it is, and whether they can go back"),
    ("check", "One place for the survey", "Survey Settings, under the designer"),
]

HOW = [
    ("1", "General tab", "General, Presentation and Navigation cards"),
    ("2", "Endings tab", "What respondents see after the last page"),
    ("3", "The page editor", "Options that apply to one page"),
    ("check", "Saved with the draft", "Save Draft keeps them; publishing shows them"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "How a survey feels to answer")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Survey Settings, the page editor, the draft")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

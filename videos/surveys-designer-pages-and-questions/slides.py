"""The slides of the Surveys: the designer video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Surveys grow", "Pages, questions, choices and rules add up"),
    ("2", "See the whole survey", "An outline of every page and question"),
    ("3", "Change one thing at a time", "One editor for the item you picked"),
    ("check", "Nothing live by accident", "You work in a draft until you publish"),
]

HOW = [
    ("1", "Pages and Questions", "The outline, with buttons to add and move"),
    ("2", "Editor", "The cards of the page or question you picked"),
    ("3", "Survey Settings", "Settings of the whole survey, under the designer"),
    ("check", "Save Draft", "Saves the settings and the open item"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Build a survey without losing your place")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Outline, editor, survey settings")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

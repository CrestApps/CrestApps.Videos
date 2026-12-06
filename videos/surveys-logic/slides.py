"""The slides of the Surveys: logic video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One survey, many people", "Not every question applies to everyone"),
    ("2", "Long surveys get abandoned", "Every question that does not apply costs answers"),
    ("3", "Rules pick what shows", "By the answers already given"),
    ("check", "Checked on the server", "A hidden question cannot be answered anyway"),
]

HOW = [
    ("1", "On a question", "The Logic card: shows, required, can be answered"),
    ("2", "On a choice or a page", "Show it only when a rule holds"),
    ("3", "Branches", "Leave a page for a later page or an ending"),
    ("check", "Logic Overview", "Every rule of the draft, in plain words"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Ask each person only what applies")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Rules on questions, choices and pages")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

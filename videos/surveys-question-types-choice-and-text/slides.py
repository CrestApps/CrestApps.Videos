"""The slides of the Surveys: choice and text questions video."""
from brand import bullets, slide_base

WHY = [
    ("1", "An answer has a shape", "One pick, several, an order, or free words"),
    ("2", "The wrong type costs you", "Answers you cannot count, or people who quit"),
    ("check", "A type for each shape", "And a settings card for each type"),
]

HOW = [
    ("1", "Question card", "Text, code, help and whether it is required"),
    ("2", "Choices or Rows", "For the types that list things"),
    ("3", "The type's settings card", "Named after the type, such as Ranking Settings"),
    ("check", "Validation", "Checks on what the respondent typed"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The right question for the answer you need")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Question, choices, type settings, validation")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

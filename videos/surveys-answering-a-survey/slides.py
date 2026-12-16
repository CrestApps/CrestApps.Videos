"""The slides of the Surveys: answering a survey video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Doubt loses responses", "Where do I start? Did my answers arrive?"),
    ("2", "Answered on screen", "In plain words, when the question comes up"),
    ("check", "You set the rules", "Going back, pausing, reviewing, changing"),
]

HOW = [
    ("1", "Three kinds of pages", "A start page, question pages, an ending"),
    ("2", "Before it begins", "A password, a statement, or nothing"),
    ("3", "After the ending", "Review, change, or see the totals"),
    ("check", "My Surveys", "Every response of a signed-in person"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Fewer questions, more responses")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Start, answer, finish")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

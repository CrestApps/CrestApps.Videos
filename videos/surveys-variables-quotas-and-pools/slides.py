"""The slides of the Surveys: variables, quotas and question pools video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Know where they came from", "A value the link carries, never typed"),
    ("2", "Enough is enough", "Stop once a group has answered in full"),
    ("check", "Not the same for everyone", "A random order, or a random draw of questions"),
]

HOW = [
    ("1", "Variables tab", "Hidden or calculated values of a response"),
    ("2", "Quotas tab", "A limit, a rule, and what to do when full"),
    ("3", "Page editor", "Question order and Question Pools"),
    ("check", "Question editor", "Keep its place, and Question pool"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "What a survey needs besides questions")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two tabs of Survey Settings, and the page editor")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

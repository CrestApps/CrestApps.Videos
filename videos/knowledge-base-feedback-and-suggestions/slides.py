"""The slides of the Knowledge Base Feedback and Article Suggestions video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Does it help?", "Without feedback, you cannot tell"),
    ("2", "Found too late", "Customers write before they search"),
    ("3", "Ask, and suggest", "One question; articles offered while writing"),
]

HOW = [
    ("1", "Was this helpful?", "Yes or No, and what was missing"),
    ("2", "Order and report", "Most helpful first; a report under Reports"),
    ("3", "Suggestions", "The portal's request form and the reply box"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Know what helps, and offer it in time")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One question, one report, two places")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

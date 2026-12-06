"""The slides of the Surveys: number, rating, grid and date questions video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Words are hard to count", "A typed number can be anything, in any unit"),
    ("2", "A fixed scale compares", "The same choices for everyone, month after month"),
    ("check", "A type for each measure", "Number, scale, grid or date, each with its card"),
]

HOW = [
    ("1", "Number", "Number, Slider and Constant sum"),
    ("2", "Rating", "Rating, Net Promoter Score, Customer satisfaction"),
    ("3", "Grid", "Matrix and Drop-down matrix"),
    ("check", "Date", "Date and time"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Answers you can count and compare")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Four groups in the Add a Question window")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

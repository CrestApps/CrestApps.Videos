"""The slides of the The Help Center video."""
from brand import bullets, slide_base

WHY = [
    ("1", "At any hour", "The reader finds the answer without asking"),
    ("2", "Two ways in", "Browse a topic, or type a few words"),
    ("3", "The right articles", "Most helpful first, only what you may open"),
]

HOW = [
    ("1", "Under /help", "The help center, and a page per article"),
    ("2", "Three widgets", "Search, categories and related articles"),
    ("3", "Help center layer", "Placed by the recipe; Design, Widgets"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Answers readers find on their own")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One page, three widgets")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

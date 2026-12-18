"""The slides of the SEO Expert video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Scores show what is wrong", "Every page, every check it fails"),
    ("2", "The writing is slow", "Titles, descriptions, direct answers"),
    ("check", "Drafts, never published", "You review the draft and publish it"),
]

HOW = [
    ("1", "A profile template", "Artificial intelligence, Profiles, Add profile"),
    ("2", "Search engine optimization", "Four tools read, three save drafts"),
    ("3", "Or the SEO agent", "The same tools, on an assistant you have"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Knowing what is wrong is half the work")
        bullets(image, WHY, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A profile template, its tools, and the SEO agent")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

"""The slides of the Surveys: AI help video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Hundreds of comments", "Somebody has to read them all"),
    ("2", "Hours of hand work", "Translating every text, grading every essay"),
    ("check", "AI does the first pass", "A summary, a translation, a score; you review"),
]

HOW = [
    ("1", "One feature", "Surveys AI, on the site's AI deployment"),
    ("2", "Two pages on each survey", "Summarize answers, and translate"),
    ("3", "A button for graders", "Suggests the points and a comment"),
    ("check", "Tools for assistants", "Three survey tools and the Surveys Agent"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The first pass, done for you")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One feature, three helpers, three tools")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

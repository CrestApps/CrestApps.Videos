"""The slides of the Search optimization and SEO audits video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The audit reads the page", "Title, headings and text, as a crawler does"),
    ("2", "You know the target", "The phrase to be found for, the questions answered"),
    ("check", "And what to leave out", "Main pages, AI files, the audit itself"),
]

HOW = [
    ("1", "Search Optimization part", "On a content type; fields on the SEO tab"),
    ("2", "The Audits tab", "When, which content types and checks, limits"),
    ("check", "Task and permissions", "SEO page audits; who sees and who audits"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "What only an editor knows")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A part, a settings tab, a background task")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

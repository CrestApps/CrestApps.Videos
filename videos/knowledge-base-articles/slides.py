"""The slides of the Knowledge Base Articles and Categories video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The same questions", "Passwords, invoices, returns, every day"),
    ("2", "Lost in a reply", "The next agent writes the answer again"),
    ("3", "Kept as an article", "Readers find it, agents link to it"),
]

HOW = [
    ("1", "Knowledge Article", "Title, summary, category and body"),
    ("2", "Categories", "Terms of a taxonomy, with sub-categories"),
    ("3", "Who can read it", "Everyone, signed-in people, or staff roles"),
    ("check", "The help center", "Published articles show under /help"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Write the answers once")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Articles, categories and readers")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

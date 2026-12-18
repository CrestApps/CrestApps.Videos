"""The slides of the llms.txt and Markdown pages video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Pages are built for people", "Menus, scripts and layout around the text"),
    ("2", "llms.txt", "One Markdown index at a known address"),
    ("3", "Written from your content", "The index, the full text, a Markdown page each"),
    ("check", "For agents that read it", "Assistants, coding tools, answer engines"),
]

HOW = [
    ("1", "The llms.txt tab", "Settings, Search, SEO, Advanced SEO"),
    ("2", "Three sections", "Files, Limits, Preview"),
    ("check", "Public pages only", "Published, viewable by anyone, indexable"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The text, without the page around it")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One tab, three sections")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

"""The slides of the content AI agents video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Many small jobs", "Hours, fields, menus, images, redirects"),
    ("2", "Each on its own screen", "And each screen works its own way"),
    ("check", "Say it in the admin chat", "Same rules as the screens; check the page"),
]

HOW = [
    ("1", "Content and its types", "Content Agent, Content Type Agent, Media"),
    ("2", "Structure, SEO, search", "Site Structure, SEO and Search Agents"),
    ("check", "Ticked on an AI profile", "Only tools whose features are on"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Small changes, many screens")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Each agent comes with its features")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

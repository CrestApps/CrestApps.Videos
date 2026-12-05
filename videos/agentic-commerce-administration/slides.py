"""The slides of the Agentic commerce for administrators video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A protocol is a feature", "It works only once the administrator turns it on"),
    ("2", "A key places orders", "Decide who may add platforms and change payments"),
    ("check", "Test and live stay apart", "Test payments on a test site only"),
]

HOW = [
    ("1", "Features", "Tools, Features, in the Commerce category"),
    ("2", "Permissions", "Platforms, settings, and agent feeds"),
    ("check", "Recipes, deployment, tasks", "Set up, move between sites, housekeeping"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "What the store owner cannot do alone")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Features, permissions, recipes and tasks")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

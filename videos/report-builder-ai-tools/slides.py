"""The slides of the Report AI Tools video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A report for every question", "Find it, set its period, read the right table"),
    ("2", "Building takes screens", "Design, share and clean up in the builder"),
    ("check", "One sentence in a chat", "With your own access; it asks before it deletes"),
]

HOW = [
    ("1", "Reports category", "List, describe, run, export; subscriptions"),
    ("2", "Report Builder category", "Data, designs, links, views and groups"),
    ("3", "Two agents", "Reports Agent and Report Builder Agent"),
    ("check", "The page's permission", "Sharing, emails and deletes ask first"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Reports one question away")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two categories of tools and two agents")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

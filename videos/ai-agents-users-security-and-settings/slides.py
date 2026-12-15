"""The slides of the admin AI agents video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Questions span pages", "Access, limits, what a workflow does"),
    ("2", "Spread over many screens", "Users, roles, settings, designers"),
    ("check", "Ask in the admin chat", "It reads the site, asks before access changes"),
]

HOW = [
    ("1", "Users, settings, tenants", "Plus the Workflow Agent"),
    ("2", "Deployment, design, security", "Recipes, the admin theme, protections"),
    ("check", "Most changes ask first", "Allow this action? before they run"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The answer behind many screens")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Seven agents, each with its features")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

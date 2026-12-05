"""The slides of the Field Service administration video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Different people, screens", "A dispatcher, a technician, an office manager"),
    ("2", "Separate features", "Each with its menu items and permissions"),
    ("check", "Set up once, copy", "Job types, checklists, territories, assets"),
]

HOW = [
    ("1", "Tools, Features", "Work Orders first, Dispatch on top"),
    ("2", "Roles", "Who sees, who dispatches, who changes settings"),
    ("check", "Reports and plans", "KPIs, the Report Builder, deployment"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Only the screens each company and each person needs")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Features, roles, reports and deployment plans")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

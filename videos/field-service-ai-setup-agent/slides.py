"""The slides of the Field Service Setup Agent video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Many small records", "Checklists, types, agreements, territories"),
    ("2", "Rules between them", "A type needs its checklist first"),
    ("check", "The agent knows the rules", "It reads, then saves with the page's checks"),
]

HOW = [
    ("1", "Field Service Setup Agent", "Under Agents, on the Capabilities tab"),
    ("2", "Field Service and Geo tools", "Settings, agreements, assets, territories"),
    ("check", "Agent or single tools", "Each asks for its page's permission"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Setup is many small forms")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One agent, two groups of tools")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

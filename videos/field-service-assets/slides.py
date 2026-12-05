"""The slides of the Assets video."""
from brand import bullets, slide_base

WHY = [
    ("1", "At the furnace", "Which model? Under warranty? What was done?"),
    ("2", "From memory, it is a guess", "Warranty work billed, billable work given away"),
    ("check", "A record for each unit", "Type, serial, owner, warranty, readings, history"),
]

HOW = [
    ("1", "Asset Types", "What a kind records, and its meters"),
    ("2", "Assets", "Each unit, owned by you or a customer"),
    ("check", "Parts and history", "Assets inside assets, and their work orders"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "What is it, whose is it, what was done before")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Asset types, assets and owners")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

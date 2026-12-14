"""The slides of the Store AI Agents: Catalog, Inventory and Marketing video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Many small jobs", "A sale, a delivery, a coupon"),
    ("2", "A page and a form for each", "Most of the time goes to finding it"),
    ("check", "Ask the assistant", "One sentence, on the same records"),
]

HOW = [
    ("1", "Three agents", "Catalog, Inventory and Marketing"),
    ("2", "Tools follow features", "Purchase Orders, Marketing"),
    ("check", "Ticked on an AI profile", "The Agents section of Capabilities"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One sentence instead of one more form")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "An agent per store feature, ticked on an AI profile")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

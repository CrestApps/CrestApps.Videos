"""The slides of the Field Service work orders and dispatch agents video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Small lookups all day", "Open work, who is free, what is missing"),
    ("2", "Each on its own page", "The list, the board, the checklist"),
    ("check", "Ask the assistant", "Same records, and it makes the change"),
]

HOW = [
    ("1", "Two agents", "Work Orders Agent and Dispatch Agent"),
    ("2", "Ticked on an AI profile", "The Agents section of Capabilities"),
    ("check", "Permissions still apply", "Per agent, and the person's own rights"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The answer is one question away")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Agents, their tools, and who may use them")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

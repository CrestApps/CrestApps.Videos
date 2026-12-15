"""The slides of the Workforce Requests AI Agent video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Requests all day", "Days off, balances, shift giveaways"),
    ("2", "Three pages each", "The request, the balance, the schedule"),
    ("check", "Ask the assistant", "Same records, and it asks before it acts"),
]

HOW = [
    ("1", "One agent", "Workforce Requests Agent"),
    ("2", "Ticked on an AI profile", "The Agents section of Capabilities"),
    ("check", "Permissions still apply", "The teams you manage, the pages' rights"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Every request needs three pages")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "An agent, its tools, and the person who asks")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

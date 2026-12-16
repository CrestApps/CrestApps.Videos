"""The slides of the My Work Agent video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Short questions", "My shifts, my vacation, a shift to pick up"),
    ("2", "A page for each", "And a few clicks more to ask or clock in"),
    ("check", "Ask the assistant", "It answers and acts from your own records"),
]

HOW = [
    ("1", "My Work Agent", "A specialist with its own tools"),
    ("2", "Ticked on an AI profile", "The Agents section of Capabilities"),
    ("3", "Tools follow the features", "Shifts, time off, the clock, pay"),
    ("check", "Always the person chatting", "With the permissions they have in My Work"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A question is quicker than a page")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "An agent, its tools, and the person who is chatting")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

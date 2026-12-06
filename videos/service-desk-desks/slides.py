"""The slides of the Service Desk: Desks video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Not one pile", "Customers, IT and HR are answered by different people"),
    ("2", "A desk of its own", "Its permissions decide who sees its tickets"),
    ("check", "Its own way of working", "A team, a clock, and what follows solving"),
]

HOW = [
    ("1", "Service Desk, Desks", "For people who manage ticket settings"),
    ("2", "Six cards", "From who it serves to the priority matrix"),
    ("check", "Cards from other features", "Time tracking, AI assistant, Contact Center queue"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Tickets that stay with their team")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A list and an editor of cards")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

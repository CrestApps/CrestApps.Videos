"""The slides of the Service Levels on Tickets video."""
from brand import bullets, slide_base

WHY = [
    ("1", "On each ticket", "Agents see what is due and when"),
    ("2", "Across all tickets", "Leads see what is late and what is next"),
    ("3", "Per customer", "A premium account brings its own targets"),
]

HOW = [
    ("1", "Which policy", "Agreement, account, category, type, then desk"),
    ("2", "What moves a timer", "Agent reply, requester reply, solving"),
    ("3", "Pause and see", "A status pauses; ticket, list and views show it"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "See what is due, and when")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Which policy, and what moves the timers")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

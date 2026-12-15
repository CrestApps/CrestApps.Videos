"""The slides of the Workforce Scheduling AI Agent video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Many small steps", "Start, add shifts, check coverage, publish"),
    ("2", "A page for each", "And a sick call needs an answer in minutes"),
    ("check", "Ask the assistant", "Same schedules, and it asks before it acts"),
]

HOW = [
    ("1", "One agent", "Workforce Scheduling Agent"),
    ("2", "Ticked on an AI profile", "The Agents section of Capabilities"),
    ("check", "Permissions still apply", "The teams you manage, the pages' rights"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A schedule is many small steps")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "An agent, its tools, and the person who asks")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

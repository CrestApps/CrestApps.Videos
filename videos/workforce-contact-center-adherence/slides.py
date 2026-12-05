"""The slides of the Contact Center Adherence video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Schedules need following", "A break at the wrong time leaves the queue short"),
    ("2", "Too much to watch", "Every agent's state against every shift"),
    ("check", "State against schedule", "Who is out right away, and numbers for every day"),
]

HOW = [
    ("1", "Contact Center Agents", "Every agent gets a worker to schedule"),
    ("2", "Workforce, Adherence", "Real-Time, Exceptions and Rule Sets"),
    ("check", "Sign-in punches and My Work", "Agents clocked in, and their own days"),
]

MORE = [
    ("1", "Report Builder", "Adherence days and Adherence segments"),
    ("2", "Agent Out Of Adherence", "A workflow event, once past the alert time"),
    ("3", "Who's out of adherence", "An AI tool for the teams you manage"),
    ("check", "Permissions", "View adherence, or manage rules and exceptions"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A schedule only works when people follow it")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Agents, the board, exceptions and rule sets")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("more-"):
        image = slide_base(chapter_title, label, "What else adherence feeds")
        bullets(image, MORE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

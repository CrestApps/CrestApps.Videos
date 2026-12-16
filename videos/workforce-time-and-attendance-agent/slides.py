"""The slides of the Time and Attendance AI Agent video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The same questions", "Open timesheets, missed punches, late starts"),
    ("2", "A list and a filter each", "Once for every team and every person"),
    ("check", "Ask the assistant", "It answers, and makes the change you ask for"),
]

HOW = [
    ("1", "Time and Attendance Agent", "Comes with Workforce and AI Agent"),
    ("2", "Ticked on an AI profile", "Capabilities tab, Agents section"),
    ("3", "Works as the person asking", "Their teams and their permissions"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The same questions, every pay period")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "An agent, its tools, and the person who asks")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

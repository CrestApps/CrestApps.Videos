"""The slides of the Service Level Warnings and Escalation video."""
from brand import bullets, slide_base

WHY = [
    ("1", "In time to act", "A miss found tomorrow is only a statistic"),
    ("2", "Checked every minute", "Each warning and each miss is raised once"),
    ("3", "You decide what follows", "Notify, escalate, reassign, report"),
]

HOW = [
    ("1", "Warning, then breach", "A share of the target, then all of it"),
    ("2", "Notify and automate", "The assignee or team is told; workflows start"),
    ("3", "Report and ask", "The compliance report and two AI tools"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Act before a target is missed")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Warning, breach, and what follows")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

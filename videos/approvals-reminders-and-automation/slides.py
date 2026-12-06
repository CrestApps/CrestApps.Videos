"""The slides of the Approvals: Reminders and Automation video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Told once", "A notice is read, then forgotten"),
    ("2", "Work is held up", "The pay run waits, and someone has to chase"),
    ("check", "Workflows follow up", "Remind approvers, and react to each decision"),
]

HOW = [
    ("1", "Events and tasks", "Start a workflow, or ask and decide from one"),
    ("2", "A reminder recipe", "A ready workflow, off until you enable it"),
    ("check", "The rest", "Preferences, roles, audit trail, reports, plans"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Nothing waits unnoticed")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Events, tasks and records")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

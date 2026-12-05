"""The slides of the Work Orders setup video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The same jobs, again", "A repair, an installation, a yearly service"),
    ("2", "By hand, details drift", "A check skipped, a part never invoiced"),
    ("check", "A type holds the job", "Duration, priority, checklists, lines, service level"),
]

HOW = [
    ("1", "Service Levels", "Under Content: respond and resolve, by priority"),
    ("2", "Checklists", "Questions answered on the job"),
    ("3", "Sub-Statuses", "Finer statuses, such as waiting for parts"),
    ("check", "Work Order Types", "Bring them together, with billing"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The same job, done the same way every time")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Three lists under Field Service, and service levels")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

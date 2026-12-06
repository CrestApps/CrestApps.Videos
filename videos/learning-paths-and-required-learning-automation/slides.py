"""The slides of the Learning Paths and Required Learning: Notifications, Workflows and Reports video."""
from brand import bullets, slide_base

WHY = [
    ("1", "You often want more", "A welcome, a supervisor's task, a chart"),
    ("2", "By hand it stops", "Exported lists, and messages someone forgets"),
    ("check", "The site reacts", "Notifications, workflows and report data sets"),
]

HOW = [
    ("1", "Notifications", "On each person's Notifications page"),
    ("2", "Workflows", "Events and tasks in the Learning category"),
    ("check", "Deployment and reports", "A step for rules; Learning programs data"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Let the site react to each change")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Where each piece is")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

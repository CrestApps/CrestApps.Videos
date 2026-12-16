"""The slides of the Timesheets in My Work video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Two people must agree", "The worker knows, the manager signs off"),
    ("2", "Hallway fixes go wrong", "A forgotten clock-out becomes wrong pay"),
    ("check", "Ask, decide, be told", "Each step happens in My Work"),
]

HOW = [
    ("1", "My Work, Timesheet", "For workers: from Open to Paid"),
    ("2", "My Work, Approvals", "For managers: timesheets, missed punches"),
    ("3", "My Work, Home", "Notifications about each step"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Two people have to agree on the hours")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Timesheet for workers, Approvals for managers")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

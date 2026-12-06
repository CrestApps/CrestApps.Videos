"""The slides of the Banking Automation and Deployment video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Daily chores", "Stale checks, and bank file batches to settle"),
    ("2", "Moments to trace", "Numbers seen or changed, checks edited, files sent"),
    ("check", "Three tools", "Workflows, the Audit Trail, deployment plans"),
]

HOW = [
    ("1", "Workflows", "Banking, Checks and Disbursements events, two tasks"),
    ("2", "Audit Trail", "Every banking event recorded unless turned off"),
    ("check", "Plans and reports", "Four deployment steps, three data sets"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Daily chores done, sensitive moments recorded")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Three admin tools you already know")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

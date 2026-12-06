"""The slides of the Payroll: Automation and Deployment video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The same clicks every period", "Open, calculate, submit, copy the journal"),
    ("2", "Other systems need to know", "Accounting, benefits, the bank"),
    ("check", "Steps that run on their own", "The approval still waits for a person"),
]

HOW = [
    ("1", "Workflow events and tasks", "Start on a step, open and calculate runs"),
    ("2", "Data pipelines", "The journal and pay inputs as CSV files"),
    ("3", "Webhooks", "Runs and statements, never an amount"),
    ("check", "Deployment and AI tools", "Copy the setup, ask about pay"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The same clicks every period")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Events, tasks, pipelines, webhooks and steps")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

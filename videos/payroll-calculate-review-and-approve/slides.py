"""The slides of the Payroll: Calculate, Review and Approve video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Mistakes are costly to undo", "Money to recover, taxes to correct"),
    ("2", "Worked out before paying", "Every statement, and what blocks it"),
    ("check", "A second person approves", "Only an approved run is paid"),
]

HOW = [
    ("1", "Calculate", "Draft statements, totals, blockers"),
    ("2", "Submit for Approval", "A request under Pay run approval"),
    ("3", "Approve or Reject", "On the run's page, by an approver"),
    ("check", "Statuses", "Draft, Calculated, Waiting, Approved"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A second pair of eyes")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Calculate, submit, decide")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

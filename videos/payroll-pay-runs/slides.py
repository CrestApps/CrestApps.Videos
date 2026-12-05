"""The slides of the Payroll Pay Runs video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The same work every period", "Hours, salaries, taxes and deductions"),
    ("2", "Spreadsheets go wrong", "One formula underpays someone, unchecked"),
    ("3", "One period in one place", "Who is paid, inputs, a statement each"),
    ("check", "Fixed steps", "Calculated, approved by another, then paid"),
]

HOW = [
    ("1", "Payroll, Pay Runs", "A schedule or chosen people, a period, a pay date"),
    ("2", "A type for each run", "Regular, supplemental, off-cycle and more"),
    ("3", "Inputs", "Hours and amounts for this run only"),
    ("check", "Statuses", "Draft, Calculated, Approved, Paid"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One period's pay in one place")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Runs, types, inputs and statuses")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

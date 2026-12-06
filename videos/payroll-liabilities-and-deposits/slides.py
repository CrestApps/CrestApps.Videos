"""The slides of the Payroll: Liabilities and Deposits video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Taxes are owed", "Employees' withholding and the employer's share"),
    ("2", "Due dates and penalties", "Adding up statements by hand is slow"),
    ("check", "Owed, due and deposited", "By agency and deposit period"),
]

HOW = [
    ("1", "Liabilities and Filings", "Needs the Manage payroll filings permission"),
    ("2", "From final statements", "Never typed in; a void takes taxes back out"),
    ("3", "Deposit schedules", "Per registration; unemployment by quarter"),
    ("check", "You pay, then record", "Payroll never moves the money"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Taxes owed on a schedule")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Statements, schedules and deposits")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

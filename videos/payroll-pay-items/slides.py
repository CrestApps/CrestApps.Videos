"""The slides of the Pay Items and the Pay Preview video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Amounts that repeat", "A contribution, a loan repayment, an allowance"),
    ("2", "Some stop on their own", "A loan that is repaid, a limit for the year"),
    ("check", "One pay item, every run", "Amount, dates and limits; previewed before a run"),
]

HOW = [
    ("1", "On the pay profile", "Staff, a profile, Pay, Open, then Pay Items"),
    ("2", "A pay code per item", "Earning or deduction, and how it is taxed"),
    ("3", "Preview the Next Pay", "The current pay period, worked out; nothing kept"),
    ("check", "Least net pay", "Settings, Payroll: deductions never go below it"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Amounts that repeat on every pay")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Pay items, the preview and one setting")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

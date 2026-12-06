"""The slides of the Tax Form Fields and Formulas video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A form is arithmetic", "Sales, less exempt sales, tax, plus a penalty"),
    ("2", "Read it and correct it", "Check a formula against the agency's instructions"),
    ("check", "Checked as you type", "A broken formula is caught before saving"),
]

HOW = [
    ("1", "Number, label, formula", "Read a field by its number in square brackets"),
    ("2", "Numbers, text, functions", "ROUND, IF, LEAST, GREATEST and comparisons"),
    ("check", "Functions of the source", "Sales tax returns, or Payroll's pay statements"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Arithmetic you can read and correct")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Fields, formulas and functions")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

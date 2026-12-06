"""The slides of the Payroll Filings video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Agencies want forms", "A return each quarter, and more at year end"),
    ("2", "By hand, it goes wrong", "One missed pay date and the return is off"),
    ("3", "Filled in from the pay", "Final statements and the deposits you recorded"),
    ("check", "You file, payroll records", "The day, the confirmation number, the status"),
]

HOW = [
    ("1", "Liabilities and Filings", "Under Payroll: Liabilities, Filings, Year End"),
    ("2", "The federal forms", "Forms 941, 940 and 945, W-2 and 1099-NEC"),
    ("3", "Registrations and forms", "Offered where the company is registered"),
    ("check", "Draft, Filed, Amended", "A filed form is corrected by an amendment"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "From pay statements to tax forms")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Forms, registrations and statuses")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

"""The slides of the Payroll Company Setup video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Every document names it", "Statements, paychecks and tax forms"),
    ("2", "Agencies know it by account", "Deposit schedules, and rates of its own"),
    ("check", "One page", "Pay runs, checks and filings read from it"),
]

HOW = [
    ("1", "Payroll, Management, Company", "Needs Manage payroll settings and employers"),
    ("2", "Six cards", "Company, contact, registrations, rates, address, bank"),
    ("3", "Built on Taxation", "Tax jurisdictions and income tax rules"),
    ("check", "Never choose an employer", "Every pay run and pay profile is the company's"),
]

USE = [
    ("1", "One office", "A federal and a state registration"),
    ("2", "Two accounts in one state", "Withholding and unemployment, each with its tax"),
    ("3", "A rate that changes", "One row a year under Assigned Rates"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The legal entity that pays your staff")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One page, six cards")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three companies, one page")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

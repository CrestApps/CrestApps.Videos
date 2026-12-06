"""The slides of the Payroll for Multiple Employers video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Your own company first", "One employer, set up once"),
    ("2", "Several legal entities", "Each with its tax ID, accounts, bank and filings"),
    ("3", "Kept apart", "One employer per pay run, no view across companies"),
    ("check", "Multiple Employers", "The employer on every page, permissions for each"),
]

HOW = [
    ("1", "Company becomes Employers", "A list with your company on it"),
    ("2", "An Employer field and filter", "On pay runs, pay profiles and the filing pages"),
    ("check", "Settings and roles", "New Employers card, permissions for each employer"),
]

USE = [
    ("1", "A group of companies", "An employer for each company, one payroll team"),
    ("2", "A payroll service", "An employer and a clerk role for each client"),
    ("3", "Paid by two companies", "One staff member, a pay profile for each employer"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One site, several companies")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Employers, filters and permissions")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to use it")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

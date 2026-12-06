"""The slides of the Tax Form Statements, Yearly Values and Checks video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Statements and totals", "A W-2 for each employee, a W-3 for the agency"),
    ("2", "Who and what is reported", "Statement fields, filing totals, printed texts"),
    ("check", "Values and checks", "Figures by year, and notes on a filing"),
]

HOW = [
    ("1", "Recipients, two lists", "On each recipient's statement, and On the filing"),
    ("2", "One person, or everyone", "A recipient field, or a filing field"),
    ("check", "Values, checks, statement", "On every form; the statement's printed texts"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Who is reported, what changes by year, what must be true")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Recipients, two lists of fields, values, checks")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

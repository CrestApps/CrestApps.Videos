"""The slides of the Payroll: My Pay video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The same questions", "Where is my stub, what was withheld"),
    ("2", "Private data by email", "Documents sent around, bank details retyped"),
    ("check", "Each person's own pay", "Statements, review, tax forms and details"),
]

HOW = [
    ("1", "The Pay section", "Staff, My Profile, for a linked staff member"),
    ("2", "Two permissions", "View own pay, and Manage own pay details"),
    ("check", "Your password each time", "Pages opened from it wait ten minutes"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Answers without asking payroll")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A private section of your staff profile")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

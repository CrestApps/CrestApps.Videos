"""The slides of the Tax Forms video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Agencies change forms", "A line is added, a rate changes in January"),
    ("2", "A form is a record", "Boxes and lines are fields, each with a formula"),
    ("3", "Prepared from your records", "Payroll and Tax Returns use your formulas"),
    ("check", "Change it yourself", "Edit a form, or add your own, in the admin"),
]

HOW = [
    ("1", "Commerce, Taxation", "Tax Forms: the list of every form"),
    ("2", "The form and its source", "Then Fields, Yearly Values and Checks"),
    ("3", "Forms with recipients", "Recipients and A Recipient's Statement"),
    ("check", "Three videos", "Settings here; formulas and statements next"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The forms you file, as records you can edit")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The list, the form and its cards")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

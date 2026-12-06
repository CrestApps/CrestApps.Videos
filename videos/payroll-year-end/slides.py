"""The slides of the Payroll Year End video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Forms for people too", "A statement for each employee and contractor"),
    ("2", "Only right when complete", "A half-done run makes the statements wrong"),
    ("3", "Closing the year", "Checks the runs, prepares forms, stops changes"),
    ("check", "Ready in My Pay", "Each person is told, and downloads the form"),
]

HOW = [
    ("1", "Year End", "One year at a time, and what blocks closing"),
    ("2", "Forms with statements", "W-2 and W-3, 1099-NEC and 1096"),
    ("3", "Drafts under Filings", "Review, file, then mark as filed"),
    ("check", "The wage file", "A data pipeline writes the EFW2 file"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A complete year, then the statements")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Year End, Filings and the wage file")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

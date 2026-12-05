"""The slides of the Pay Schedules and Pay Codes video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Two questions", "How often people are paid, and what each amount is for"),
    ("2", "A spreadsheet drifts", "Pay dates on weekends, rules nobody remembers"),
    ("check", "One place for both", "Schedules work out periods, codes carry the rules"),
]

HOW = [
    ("1", "Two lists", "Pay Schedules and Pay Codes, under Management"),
    ("2", "A pay schedule", "The cards Schedule and Pay Date"),
    ("check", "A pay code", "Pay Code, Calculation, Taxes, Limits and Rules"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "When people are paid, and for what")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two lists under Payroll, Management")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

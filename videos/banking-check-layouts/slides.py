"""The slides of the Check Layouts video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Check paper differs", "Blank or pre-printed, check on top, middle or bottom"),
    ("2", "Printers drift", "A little high or left, and the amount misses its box"),
    ("check", "One layout per paper", "Fields, signatures, check line and calibration"),
]

HOW = [
    ("1", "Banking, Check Layouts", "For people with Manage check layouts"),
    ("2", "One page, six cards", "Layout, designer, payer, signatures, line, calibration"),
    ("check", "A default per bank account", "Its checks print with the right layout"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Fit your checks to your paper")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One page, six cards")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

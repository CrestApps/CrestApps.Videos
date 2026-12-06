"""The slides of the Business Documents video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Documents that do not match", "No logo, another layout, numbers with no pattern"),
    ("2", "The same work, several times", "A look to set in every feature that prints"),
    ("check", "Printed one way", "On screen, in e-mail and as a PDF"),
]

HOW = [
    ("1", "Turned on by other features", "Invoicing, Receipts and others issue documents"),
    ("2", "Document Templates", "Logo, accent color, paper size and footer"),
    ("3", "Number Series", "How numbers are written, and when they restart"),
    ("check", "Business Documents PDF", "The PDF files, with page numbers"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Every paper looks like yours")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Templates and number series")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

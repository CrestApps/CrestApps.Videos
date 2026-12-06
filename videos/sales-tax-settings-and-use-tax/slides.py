"""The slides of the Sales Tax Settings and Use Tax video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Rounding adds up", "Line by line or on the total: a cent apart"),
    ("2", "Origin and product", "Known before any rule can apply"),
    ("check", "Use tax is owed too", "On what you buy for yourself, same return"),
]

HOW = [
    ("1", "Settings, Commerce", "Tax Calculation, Tax Origin, and TaxJar"),
    ("2", "The Taxation part", "Starting category, and what editors change"),
    ("check", "Use tax", "A tax type, with boxes on the returns"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The same tax on the cart, the order and the invoice")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two settings pages, one part, one tax type")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

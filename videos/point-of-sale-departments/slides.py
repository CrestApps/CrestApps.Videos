"""The slides of the Point of sale: departments and department keys video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Not everything is an item", "Loose candy, a newspaper, a lottery ticket"),
    ("2", "Amount, then department", "The right kind of goods, at the right tax"),
    ("check", "Only for the counter", "Departments never show in your online store"),
]

HOW = [
    ("1", "Departments", "Commerce, Point of Sale, Departments"),
    ("2", "Department Keys", "All of them, or the ones you program"),
    ("check", "Where sales go", "The shift, the order, the sales reports"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Not everything is an item")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Departments, keys and where the sales go")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

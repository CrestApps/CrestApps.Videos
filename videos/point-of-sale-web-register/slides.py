"""The slides of the Point of sale: the web register video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Most sales are an amount", "Candy, a coffee, a lottery ticket"),
    ("2", "A separate till drifts", "Apart from your store, its taxes and reports"),
    ("check", "A page of your admin", "Amounts by department, items by SKU, one store"),
]

HOW = [
    ("1", "Register and shift", "A till, and one person's time at it"),
    ("2", "Department", "Where an amount with no item is rung up"),
    ("3", "Ticket", "The sale being rung up; Total and Pay adds tax"),
    ("check", "Where it is", "Commerce, Point of Sale, Web Register"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Ring up by amount, in the same store")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Registers, shifts, departments and tickets")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

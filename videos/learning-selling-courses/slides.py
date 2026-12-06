"""The slides of the Learning: Selling Courses video."""
from brand import bullets, slide_base

WHY = [
    ("1", "People pay for training", "A course, a track, a year of access"),
    ("2", "Two systems, by hand", "Read the order, enroll, undo after a refund"),
    ("check", "A course is a product", "Paid orders enroll, refunds end access"),
]

HOW = [
    ("1", "Two sections on a course", "Product, and Learning Product"),
    ("2", "A price puts it on sale", "No price: the page keeps its Enroll button"),
    ("check", "The store does the rest", "Cart, checkout, payments and orders"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One order, one enrollment")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two sections on the course, and the store you have")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

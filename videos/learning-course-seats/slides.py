"""The slides of the Learning: Course Seats for Business Accounts video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One order, not one each", "The company pays and decides who gets a place"),
    ("2", "Lists by email", "Nobody knows how many places are left"),
    ("check", "Seats for the account", "Its admins hand them out and see the count"),
]

HOW = [
    ("1", "A course that grants seats", "A row in its Learning Product section"),
    ("2", "Bought by an account admin", "The paid order gives the account a pool"),
    ("3", "The Course seats page", "In the admin's account on the storefront"),
    ("check", "A seat is an enrollment", "Given at once, ended when taken back"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One order for a whole team")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A seat product, a pool of seats, the Course seats page")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

"""The slides of the Point of sale: a day at the till video."""
from brand import bullets, slide_base

APP = [
    ("1", "The web register", "A page of the admin, in the browser"),
    ("2", "A till app", "Built on the commerce API; does more"),
    ("3", "Same registers and shifts", "Everything says who did it"),
]

DAY = [
    ("1", "Open a shift", "Count the opening float"),
    ("2", "Sell, and take the payment", "Cash, card, a reader, a gift card, or a mix"),
    ("3", "Receipt, and cash in and out", "Print or email; banking, with a reason"),
    ("4", "Returns, then close", "Refund at the till; count the drawer"),
]

USES = [
    ("1", "A shop with a counter", "Online and in-store, one stock count"),
    ("2", "A stall, or several stores", "A tablet and a reader; a register each"),
    ("3", "An AI assistant", "Lists shifts, declares a shift's tips"),
]


def slide(step_id, chapter_title, label):
    n = int(step_id.split("-")[-1])
    kind = step_id.split("-")[0]
    pages = {"app": (APP, "Two ways to sell"), "day": (DAY, "A day at the till"), "use": (USES, "Where it fits")}

    if kind not in pages:
        raise SystemExit(f"No slide for {step_id}")

    items, title = pages[kind]
    image = slide_base(chapter_title, label, title)
    bullets(image, items, active={n - 1})
    return image

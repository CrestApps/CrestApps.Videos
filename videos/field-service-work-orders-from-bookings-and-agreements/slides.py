"""The slides of the Work Orders from Bookings, Calls and Service Agreements video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Work arrives many ways", "A booking, a call, a contract of visits"),
    ("2", "Typed in again, it slips", "Some are late, the recurring visit is missed"),
    ("check", "Each makes a work order", "For the right customer, with the right type"),
]

HOW = [
    ("1", "Bookings", "Appointment types listed on a work order type"),
    ("2", "Calls and messages", "The Create Work Order action of a disposition"),
    ("3", "Contacts and accounts", "Their work orders, and New work order"),
    ("check", "Service Agreements", "Agreements with an account that carry visits"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "No visit depends on someone remembering it")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Four places a work order can come from")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

"""The slides of the Store AI Agents: Orders, Payments, Fulfillment and Bookings video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Where is my order?", "Order, payment and shipments to read"),
    ("2", "Then the fix", "Ship, refund or a gift card"),
    ("check", "Ask the assistant", "It explains, then makes the change"),
]

HOW = [
    ("1", "Four agents", "Orders, Payments, Fulfillment, Bookings"),
    ("2", "Tools follow features", "Returns, Gift Cards, carriers"),
    ("check", "Ticked on an AI profile", "Risky actions ask you first"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Where is my order, answered in one place")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Four agents, and the features their tools need")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

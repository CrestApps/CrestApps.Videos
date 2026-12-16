"""The slides of the Fulfillment partners video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Another company makes it", "Every paid order has to reach that company"),
    ("2", "By hand, it goes wrong", "An order is forgotten, or sent twice"),
    ("3", "Sent once, and recorded", "To the partner that makes it, with its answer"),
    ("check", "No guessing", "An unclear answer goes to a person"),
]

HOW = [
    ("1", "One feature per company", "Fulfillment Partners, plus each partner's feature"),
    ("2", "The settings page", "Settings, Commerce, Fulfillment Partners"),
    ("3", "The order's card", "Fulfillment partners, on a paid order"),
    ("4", "One list", "Commerce, Fulfillment Requests"),
]

SEND = [
    ("1", "Send to Fulfillment Partners", "A button on the paid order's card"),
    ("2", "Only what the partner makes", "Bundles and pickup orders stay with the store"),
    ("3", "Set aside in Shipments", "A pending shipment noted Sent to the partner"),
    ("4", "Carrier and Tracking number", "Typed on that shipment, then Mark Shipped"),
]

STAT = [
    ("check", "Sent", "The partner has it, with its order number"),
    ("2", "Nothing to send, or waiting", "No items for this partner, or it asked to wait"),
    ("3", "Needs attention", "Not sent, or not certain; the card says why"),
    ("4", "Send Again", "Asks first when the partner may have the order"),
]

LISTS = {
    "why": (WHY, "The order has to reach the company that makes it", True),
    "how": (HOW, "A settings page, a card on the order, and one list", False),
    "send": (SEND, "The Fulfillment partners card of a paid order", False),
    "stat": (STAT, "What each partner answered", False),
}


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix not in LISTS:
        raise SystemExit(f"No slide for {step_id}")
    cards, subtitle, build = LISTS[prefix]
    image = slide_base(chapter_title, label, subtitle)
    bullets(image, cards, active=set(range(int(number))) if build else {int(number) - 1})
    return image

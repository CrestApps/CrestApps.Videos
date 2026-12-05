"""The slides of the Bookings in workflows video."""
from brand import bullets, slide_base

WHY = [
    ("1", "People away from the admin", "The guide, the front desk and the buyer"),
    ("2", "A different moment for each", "Confirmed, canceled, a failed payment, a refund"),
    ("check", "Events in Workflows", "An email, a text or any other task can follow"),
]

HOW = [
    ("1", "The Commerce category", "Booking events appear when Workflows is on"),
    ("2", "Seven follow the booking", "Created, Confirmed, Rescheduled, Canceled and more"),
    ("3", "Three follow the money", "Payment Received, Payment Failed and Refunded"),
]

MONEY = [
    ("1", "Booking Payment Failed", "The rest could not be charged to the kept card"),
    ("2", "Tried again, or not", "If not, the buyer pays from the invoice's pay link"),
    ("3", "Booking Refunded", "Money goes back on an order with confirmed bookings"),
]

USE = [
    ("1", "Meeting point", "Text the buyer when a booking is confirmed"),
    ("2", "Tell the guide", "An email when a booking is canceled or moved"),
    ("3", "A failed balance", "Email the buyer the pay link"),
    ("4", "Refunds", "Tell accounts the amount and the reason"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "The people who are not at the admin")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "Ten events in the Commerce category")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "money":
        image = slide_base(chapter_title, label, "The other two money events")
        bullets(image, MONEY, active={int(number) - 1})
        return image
    if prefix == "use":
        image = slide_base(chapter_title, label, "Four workflows to start from")
        bullets(image, USE, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

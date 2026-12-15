"""The slides of the Scheduling: workflows, AI and moving it video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Customers expect a word", "A confirmation, a reminder, a freed-up time"),
    ("2", "Chat and a second site", "Bookings at any hour, and the same setup elsewhere"),
    ("check", "Three connections", "Workflows, the AI assistant and deployment plans"),
]

RULES = [
    ("1", "Only what customers can book", "Types with Customers can book it themselves"),
    ("2", "Find and book", "Lists the types, finds open times, books one"),
    ("3", "Move or cancel with proof", "The manage code, or the email or phone booked with"),
    ("check", "Staff tools ask permission", "They work only for a signed-in person allowed to"),
]

CHECKS = [
    ("1", "The type and its resources", "Resources that take appointments"),
    ("2", "Hours and limits", "Hours cover the day, within notice and Book up to"),
    ("3", "Something is busy", "A blocked time or an event on a calendar"),
]

PAGE = [
    ("1", "On the appointment type", "Can be booked, self-service, a Booking page address"),
    ("2", "The feature is on", "Scheduling Self-Service under Tools, Features"),
]

SHIFTS = [
    ("1", "Choose the calendars", "The staff member's Shift calendars"),
    ("2", "The shifts name them", "Each Shift event lists them as an attendee"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Appointments rarely stand alone")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id == "ai-3":
        image = slide_base(chapter_title, label, "What the assistant can do")
        bullets(image, RULES)
        return image
    if step_id == "trouble-1":
        image = slide_base(chapter_title, label, "No times are offered")
        bullets(image, CHECKS)
        return image
    if step_id == "trouble-2":
        image = slide_base(chapter_title, label, "The booking page isn't found")
        bullets(image, PAGE)
        return image
    if step_id == "trouble-3":
        image = slide_base(chapter_title, label, "Staff on shifts")
        bullets(image, SHIFTS)
        return image
    raise SystemExit(f"No slide for {step_id}")

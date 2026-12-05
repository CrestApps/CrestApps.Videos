"""The slides of the Dispatch board video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A person, a day, a time", "Skills, shift, free time and distance"),
    ("2", "From memory, it breaks", "Double-booked, or across town twice"),
    ("check", "A visit for every job", "The right technician, booked once"),
]

HOW = [
    ("1", "Visits", "One trip to do a work order's job"),
    ("2", "Technicians", "Staff with the Technician capability, on shift"),
    ("3", "Dispatch Board and Visits", "Everyone's day, and every visit"),
    ("check", "Settings, Dispatch", "The arrival window and the ranking"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Skills, shifts, travel and no double-booking")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Visits, technicians, the board and the settings")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

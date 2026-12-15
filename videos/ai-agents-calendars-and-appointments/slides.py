"""The slides of the Calendar AI Agents: Meetings, Appointments and Visitor Booking video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Finding a time is slow", "Two calendars, a gap, an event, an invite"),
    ("2", "Visitors want a time too", "The booking page is one more step"),
    ("check", "Ask the assistant", "It finds the time and books it"),
]

HOW = [
    ("1", "Calendar Agent, Setup Agent", "Events, appointments and their setup"),
    ("2", "Visitor Help Agent", "Booking for people not signed in"),
    ("check", "Ticked on an AI profile", "Staff assistant, website assistant"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Finding a time is the slow part")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two agents for staff, one for visitors")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

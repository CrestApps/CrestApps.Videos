"""The slides of the Calendars on the dashboard, in follow-ups and in reports video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The day starts on dashboards", "Meetings that are not there are easy to miss"),
    ("2", "A promise to call back", "Belongs where the rest of the day is"),
    ("3", "Managers want numbers", "Appointments, no-shows and room use, in reports"),
]

HOW = [
    ("1", "The Calendar widget", "Calendars plus Orchard Core's Admin Dashboard"),
    ("2", "Add to my calendar", "On follow-up activities, when Calendars is on"),
    ("3", "Calendars and Scheduling", "Two data sources in the Report Builder"),
]

KNOW = [
    ("1", "Use calendars", "Without it, the widget shows a short message"),
    ("2", "Activity and event", "Cancel the activity, and its event is cancelled"),
    ("3", "View appointments", "For the scheduling data; the waitlist needs more"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "Where people already look")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "A widget, a tick box and two data sources")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "Permissions, and what follows what")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

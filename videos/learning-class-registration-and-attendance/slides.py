"""The slides of the Learning Classes: Registration, Waitlist and Attendance video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A fixed number of places", "Who gets one, who waits, who takes a freed place"),
    ("2", "Who came", "The course has to know, or the class stays open"),
    ("check", "Places, waitlist, roster", "Learners register; the instructor marks once"),
]

HOW = [
    ("1", "The class panel", "Sessions, dates, places left, in the course player"),
    ("2", "One place per class", "Registered, waiting, on the waitlist or offered"),
    ("check", "The roster", "Registered learners, the waitlist, attendance"),
]

NOTES = [
    ("1", "Notifications", "A place given, a session moved, a place free"),
    ("2", "A cancelled session", "Learners with a place are told, with the reason"),
    ("check", "Staff shifts", "A confirmed class is a Training segment"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Places, waiting, and who came")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The class panel and the roster")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("note-"):
        image = slide_base(chapter_title, label, "What people are told")
        bullets(image, NOTES, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

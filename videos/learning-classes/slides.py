"""The slides of the Learning Classes: Sessions Learners Attend video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Training at a set time", "A drill, a test, a workshop, with limited places"),
    ("2", "Tracked by hand", "A sign-up sheet, a waiting list, a tick per person"),
    ("check", "A class in the course", "Learners register; attendance completes the item"),
]

HOW = [
    ("1", "A course item", "Added to the course like a page or a video"),
    ("2", "Dated sessions", "Meetings, capacity, place, registration window"),
    ("check", "Kept by Scheduling", "An appointment type, instructors and rooms"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Training that happens at a set time")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Class, sessions, meetings and Scheduling")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

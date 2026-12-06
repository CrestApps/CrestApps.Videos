"""The slides of the Courses: Create a Course video."""
from brand import bullets, slide_base

WHY = [
    ("1", "More than lessons", "Who gets in, when, and what finishes it"),
    ("2", "Rules kept in emails", "Every enrollment becomes a question"),
    ("check", "Rules kept with the course", "Applied the same way for every learner"),
]

HOW = [
    ("1", "Learning, Courses", "A content item with drafts and Publish"),
    ("2", "A series of cards", "Course, Dates, Enrollment, Completion, Staff"),
    ("check", "This video: the course", "Lessons and the outline have their own"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Details, dates, enrollment, completion and staff")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Learning, Courses and the cards of the editor")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

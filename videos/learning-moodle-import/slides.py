"""The slides of the Moving Courses from Moodle video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Years of courses in Moodle", "Sections, pages, files, packages, quizzes"),
    ("2", "Rebuilding by hand", "Weeks of work, and no list of what was left"),
    ("check", "Import the course backup", "The course is built; the rest is reported"),
]

HOW = [
    ("1", "Learning Moodle Import", "A file format of Bulk Import"),
    ("2", "The Course import page", "One row for the course and each activity"),
    ("check", "Failed rows with reasons", "Not imported, or needs attention"),
]

BACKUP = [
    ("1", "Course reuse, Backup", "Older versions: Administration, Backup"),
    ("2", "Activities, blocks and files", "Leave users and attempts out"),
    ("check", "Download the backup file", "Zip and compressed tar archives both work"),
]

MAP = [
    ("1", "Course and sections", "Title, dates, category, code, outline"),
    ("2", "Lessons and packages", "Pages, files, links, text, SCORM and IMS"),
    ("3", "Quizzes, coursework, surveys", "Questions go into a question bank"),
    ("check", "Enrolment", "Open or with a key; the key is not imported"),
]


def slide(step_id, chapter_title, label):
    number = int(step_id[-1])
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Years of courses, moved without retyping")
        bullets(image, WHY, active=set(range(number)))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A file format of Bulk Import on the Course type")
        bullets(image, HOW, active={number - 1})
        return image
    if step_id.startswith("bak-"):
        image = slide_base(chapter_title, label, "One file with the .mbz extension")
        bullets(image, BACKUP, active={number - 1})
        return image
    if step_id.startswith("map-"):
        image = slide_base(chapter_title, label, "Moodle activities as course items")
        bullets(image, MAP, active={number - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

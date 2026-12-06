"""The slides of the cmi5 Courses: Packaged Lessons That Report Statements video."""
from brand import bullets, slide_base

WHY = [
    ("1", "SCORM stays in the page", "Every lesson must live inside the package"),
    ("2", "cmi5: assignable units", "Each AU reports statements to a record store"),
    ("check", "Imported like a package", "A registration per enrollment, rules enforced"),
]

HOW = [
    ("1", "Learning cmi5 Packages", "Turns on the Learning Record Store"),
    ("2", "The import page", "A zip file with the course structure at its root"),
    ("check", "Player and statements", "Launch each unit; Learning, Learning Statements"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Units that report what the learner did")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The feature, the item and the statements")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

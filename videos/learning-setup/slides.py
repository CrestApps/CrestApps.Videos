"""The slides of the Learning: Setup, Roles and Course Categories video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Training in three places", "Folders, spreadsheets and inboxes"),
    ("2", "No record, no protection", "Who finished? Who can open the file?"),
    ("check", "One site, clear roles", "Courses, enrollments and results together"),
]

HOW = [
    ("1", "Tools, Features", "Learning, Learner Pages, Self Enrollment"),
    ("2", "Tools, Recipes", "Learning setup: features, roles, catalog"),
    ("check", "The Learning menu", "Courses and Enrollments, by permission"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Turn a site into a school")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Features, recipes and the Learning menu")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

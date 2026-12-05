"""The slides of the Workforce Roles and Permissions video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Different jobs", "Workers, team managers, payroll, planners"),
    ("2", "Not everyone an admin", "Or anyone can change a punch or read a rate"),
    ("check", "A permission for each job", "Applied to the teams a manager manages"),
]

HOW = [
    ("1", "Roles hold permissions", "Under Access Control, Roles"),
    ("2", "One set per feature", "Listed while the feature is on"),
    ("3", "The manager of a team", "Decides which teams are covered"),
    ("check", "The whole workforce", "Every team, every managing permission"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Each person sees what fits the job")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Permissions, roles and teams")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

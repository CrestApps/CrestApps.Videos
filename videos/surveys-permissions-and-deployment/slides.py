"""The slides of the Surveys: permissions and deployment video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Answers are personal", "Not every author should read or export them"),
    ("2", "From test site to live site", "Without typing the survey again"),
    ("check", "A permission for each job", "Plus deployment steps and an audit trail"),
]

HOW = [
    ("1", "Permissions on the role", "Access Control, Roles, the Surveys section"),
    ("2", "Own or all", "Most permissions come in two sizes"),
    ("3", "Deployment steps", "One for each kind of survey record"),
    ("check", "Records and messages", "A sample recipe, audit trail, notifications"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Answers are personal")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Roles, plans, recipes and records")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

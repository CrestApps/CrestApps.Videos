"""The slides of the Learning Reports, Bulk Enrollment and Export video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The same questions", "Who finished, who stopped, what one person did"),
    ("2", "Too large for a form", "Hundreds of enrollments, or another site"),
    ("check", "Reports and bulk steps", "Read the records, enroll a list, export"),
]

HOW = [
    ("1", "Reports menu", "Operations, and Compliance and Audit"),
    ("2", "Two permissions", "View learning reports; Export learner records"),
    ("check", "Builder, pipelines, plans", "A data source and two steps"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Questions every month, work too large for a form")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Reports, a data source and two steps")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

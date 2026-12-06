"""The slides of the Enrollment by Cohort and Self Enrollment video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One at a time does not scale", "Teams change all year"),
    ("2", "Some courses are for anyone", "No manager should stand in the way"),
    ("check", "Cohorts and self enrollment", "Groups stay enrolled; learners enroll themselves"),
]

HOW = [
    ("1", "Enrollment by Cohort", "A Cohorts card on the course; Content, Cohorts"),
    ("2", "Self Enrollment", "An Enroll button on the course page"),
    ("check", "How learners enroll", "Closed, Open, Enrollment key or Approval"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Groups change, and learners can ask")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two features and one setting on the course")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

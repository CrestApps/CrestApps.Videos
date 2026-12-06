"""The slides of the Enrollments: Enroll, Find and Follow Learners video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Who takes the course", "By when, and for how long they keep access"),
    ("2", "Questions once it starts", "Who started, who is stuck, who finished"),
    ("check", "One enrollment record", "Status, dates, progress and history"),
]

HOW = [
    ("1", "Learning, Enrollments", "Manage enrollments, or View enrollments to read"),
    ("2", "Six statuses", "From Waiting for approval to Withdrawn"),
    ("check", "The enrollment page", "Progress, access grants and history"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One record per learner and course")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The list, the form and the enrollment page")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

"""The slides of the Education Credits and External Learning video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Hours of learning every year", "CPD hours, continuing education units and the like"),
    ("2", "Learning elsewhere too", "A conference, a workshop, another provider"),
    ("check", "One count for each person", "Courses post credits; outside learning is reviewed"),
]

HOW = [
    ("1", "Learning, Education Credits", "Credit types; each course says what it awards"),
    ("2", "My Education Credits", "Totals, entries and Record External Learning"),
    ("check", "Learning, External Learning", "Reviewers accept or reject; paths can ask credits"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One count for all the learning a person does")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Credit types, courses, learners and reviewers")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

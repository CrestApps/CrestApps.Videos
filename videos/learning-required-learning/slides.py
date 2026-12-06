"""The slides of the Required Learning: Rules, Due Dates and Reminders video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Training that is a must", "Safety, privacy, onboarding for every hire"),
    ("2", "One by one misses people", "Late joiners are skipped; nobody chases"),
    ("check", "A rule does the work", "Enrolls, sets a due date, reminds, tells the manager"),
]

HOW = [
    ("1", "Learning, Required Learning", "A course, a learning path or a certification path"),
    ("2", "An audience and people", "A group chosen by rules, plus people you name"),
    ("check", "People and Who It Covers", "Everyone's state, and a look before a run"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Training that everyone must finish")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Rules, audiences and people")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

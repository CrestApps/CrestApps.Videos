"""The slides of the Required Learning: People, Exemptions and Team Learning video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Who is done, who is late", "A rule is only useful if you can see it"),
    ("2", "Some already hold it", "Repeating wastes time; skipping leaves no record"),
    ("check", "States and exemptions", "A state per person, a reason, evidence"),
]

HOW = [
    ("1", "People page of a rule", "Learning, Required Learning, People"),
    ("2", "My required learning", "What is required of you, in your account"),
    ("check", "Learning, Team Learning", "The people who report to you"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Who is done, who is late, who is excused")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Staff, learners and managers")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

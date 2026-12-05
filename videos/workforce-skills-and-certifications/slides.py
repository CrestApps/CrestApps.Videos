"""The slides of the Skills and Certifications video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The right person", "A language, a machine, a licence for gas work"),
    ("2", "Kept in a spreadsheet", "And a licence runs out without anyone noticing"),
    ("3", "One list of skills", "Held by each person at a level from 1 to 5"),
    ("check", "Certificates that expire", "Reminders first, then the skill stops counting"),
]

HOW = [
    ("1", "Skills", "What a person can do: Content, Skills"),
    ("2", "Certification types", "A licence, and how long it lasts"),
    ("3", "Certificates", "One person holding one certification type"),
    ("check", "Required certification", "The skill counts only with a valid certificate"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Who can do what, and until when")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Skills, certification types and certificates")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

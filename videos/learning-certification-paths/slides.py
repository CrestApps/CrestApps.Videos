"""The slides of the Certification Paths: Earn a Certification by Learning video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Proof that runs out", "A license or a card proves training, for a while"),
    ("2", "Tracked by hand", "Notice completions, issue, remember renewals"),
    ("check", "A certification path", "The site issues the certificate and opens renewal"),
]

HOW = [
    ("1", "Content, Certification Types", "Three cards on the editor hold the path"),
    ("2", "Requirements", "Courses, assessments or education credits"),
    ("check", "People on This Path", "In progress, Certified, Renewal open, Lapsed, Revoked"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Proof of training that stays current")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A certification type, three cards and the people")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

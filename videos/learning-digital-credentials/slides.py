"""The slides of the Digital Credentials: Define and Award Open Badges video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Learners want proof", "For a profile, an employer or an auditor"),
    ("2", "A picture proves little", "Easy to copy, no way to see it was taken back"),
    ("check", "Signed Open Badges", "A public page says real, current, not revoked"),
]

HOW = [
    ("1", "Credential Definitions", "What was achieved and what awards it"),
    ("2", "Credential Awards", "One award each time a person earns one"),
    ("3", "My Credentials", "Learners download and share; anyone verifies"),
    ("check", "A key of the site's own", "Kept in Secrets; the site's base address"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Proof a learner can carry away")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Definitions, awards, and a key of the site's own")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

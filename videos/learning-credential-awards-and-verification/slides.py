"""The slides of the Credential Awards, My Credentials and Verification video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Some cases need a person", "Earned elsewhere, a mistake, a question"),
    ("2", "Three kinds of people", "Staff see, learners carry, strangers check"),
    ("check", "A page for each", "Awards list, My Credentials, verification page"),
]

HOW = [
    ("1", "Active, Expired or Revoked", "Who, when, and what awarded it"),
    ("2", "Learning, Credential Awards", "One permission to view, one to award and revoke"),
    ("check", "My Credentials", "User menu or account menu, with Learner Pages"),
]

BEHIND = [
    ("1", "Published for verifiers", "Issuer, achievements, keys and a status list"),
    ("2", "Revoked by themselves", "Certificate revoked, quiz voided or failed"),
    ("3", "Notifications", "Credential awarded and Credential revoked"),
    ("check", "Personal data erased", "Credentials revoked, details removed"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Staff, learners and everyone else")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Where awards live and who may touch them")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("behind-"):
        image = slide_base(chapter_title, label, "What happens without anyone clicking")
        bullets(image, BEHIND, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

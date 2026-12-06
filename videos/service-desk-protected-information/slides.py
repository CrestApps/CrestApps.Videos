"""The slides of the Protected Information on Tickets video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Secrets arrive anyway", "A VPN login, a license key, a door code"),
    ("2", "A message is the wrong place", "Read by all, copied into e-mails and exports"),
    ("check", "Kept apart and encrypted", "Shown after a password, for a few minutes"),
]

HOW = [
    ("1", "A label and a value", "The label is always visible, the value is hidden"),
    ("2", "From agents or requesters", "On the ticket, the portal or the web form"),
    ("3", "A permission for each desk", "View protected ticket information"),
    ("check", "Noted and cleaned up", "Every look is in History; desks can delete it later"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A password in a message is read by everyone")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A label, a value, a permission and a history")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

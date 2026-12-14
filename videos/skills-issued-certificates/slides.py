"""The slides of the Skills: Issued Certificates video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Trust is the point", "An employer, a customer or an inspector must believe it"),
    ("2", "Paper goes stale", "A copy still looks valid after it was withdrawn"),
    ("check", "Printed and provable", "Your design, a QR code, and a public page"),
]

HOW = [
    ("1", "Issued Certificates card", "On every certification type: numbers and design"),
    ("2", "Certificate Template", "A content item: page, colors, text and QR code"),
    ("check", "Content, Certificates", "Issued by other features, each with a code"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Printed from your design, proven on a public page")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A card, a template and a public page")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

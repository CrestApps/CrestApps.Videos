"""The slides of the Certificates: Print, Verify, Renew and Revoke video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Show it, check it", "A certificate must be shown and checked"),
    ("2", "Paper goes out of date", "Expired or withdrawn, and the paper does not say"),
    ("check", "Number, print, verification", "The page tells the state today"),
]

HOW = [
    ("1", "My Certifications", "Each holder's certificates and their pages"),
    ("2", "Verify a Certificate", "Public, by verification code or QR code"),
    ("check", "Certificate Template", "The printed design; renewal follows the path"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Proof anyone can check")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "My Certifications, the verification page, the template")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

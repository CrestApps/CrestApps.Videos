"""The slides of the Waivers and consent forms video."""
from brand import bullets, slide_base

WHY = [
    ("1", "People sign before they play", "Liability waivers, media consents, codes of conduct"),
    ("2", "The text changes", "Who signed the old wording, who must sign again"),
    ("check", "Versions and signatures", "Every signature keeps the exact text signed"),
]

HOW = [
    ("1", "The feature", "Waivers and Consent Forms, under Content"),
    ("2", "Waivers", "Text, versions, ways to sign, how often"),
    ("3", "Signed waivers", "Who it is for, who signed, does it count"),
    ("check", "My waivers", "In the user menu: sign for yourself or a child"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Who signed which text, and when")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Documents, signatures and My waivers")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

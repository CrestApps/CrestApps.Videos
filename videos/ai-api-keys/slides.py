"""The slides of the AI API Keys video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Programs cannot sign in", "A CRM, a build pipeline, a web page"),
    ("2", "A key, not a password", "Only the access you choose"),
    ("check", "Under your control", "Last used, an end date, and an off switch"),
]

HOW = [
    ("1", "Server key", "Secret: roles, and the areas you tick"),
    ("2", "Browser key", "Public: chosen profiles, from listed web sites"),
    ("check", "Where the keys are", "Artificial Intelligence, API Keys"),
]

TIPS = [
    ("1", "One key per program", "See who is calling, stop one without the others"),
    ("2", "As little as it needs", "Few areas, a small role, an end date"),
    ("check", "Keep server keys on servers", "Web pages and apps get a browser key"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Access for a program, not a person")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Server keys, browser keys, one list")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("tip-"):
        image = slide_base(chapter_title, label, "Using keys well")
        bullets(image, TIPS, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

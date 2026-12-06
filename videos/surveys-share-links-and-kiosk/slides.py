"""The slides of the Surveys: links, QR codes, kiosks and pages video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Many ways out", "A newsletter, a poster, a front desk tablet"),
    ("2", "One address for all", "And cannot be stopped by itself"),
    ("3", "A collector per way in", "Its own address, dates, limit and switch"),
    ("check", "Responses keep the source", "Filter lists and reports by it"),
]

HOW = [
    ("1", "Collect Responses", "In the menu of each survey"),
    ("2", "Web links and kiosks", "A public address, a QR code, a shared device"),
    ("3", "Invitations", "A personal link for each person"),
    ("check", "Survey Embedding", "A survey inside a page of your site"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One survey, many ways in")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Web links, kiosks, invitations and pages")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

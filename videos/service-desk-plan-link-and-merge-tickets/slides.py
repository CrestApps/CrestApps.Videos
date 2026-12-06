"""The slides of the Service Desk: Plan, Link and Merge Tickets video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Some tickets are jobs", "A start, an estimate, and who pays"),
    ("2", "Requests come in groups", "One outage, many tickets; the same one twice"),
    ("check", "Kept on the tickets", "Agents see it all, requesters get one answer"),
]

HOW = [
    ("1", "Planning card", "Impact, urgency, estimate, billing type"),
    ("2", "Links card", "Related records, and problems with incidents"),
    ("check", "Merge", "A duplicate goes into the ticket you keep"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One request rarely stands alone")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two cards at the side and a button on top")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

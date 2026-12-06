"""The slides of the Service Desk Reports video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A list shows today", "Not last month, and not the trend"),
    ("2", "Questions come every month", "How many, how fast, who, and at what cost"),
    ("check", "Reports from the records", "Counted from what the tickets recorded"),
]

HOW = [
    ("1", "On the Reports page", "With the Reports feature and Tickets"),
    ("2", "Three categories", "Operations, Agent Performance, Executive"),
    ("3", "Only what you may see", "View ticket reports, and your own tickets' scope"),
    ("check", "Your own reports", "The Tickets data source in the Report Builder"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A list shows tickets, a report shows the desk")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Eight reports in three categories")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

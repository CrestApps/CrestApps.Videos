"""The slides of the platform AI agents video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Plumbing jobs", "Connect data, notify systems, find faults"),
    ("2", "Lookups", "Where is it, who changed it, remind me"),
    ("check", "Ask in the admin chat", "It does the job and points to the page"),
]

HOW = [
    ("1", "Data and webhooks", "Data Connectors Agent, Webhooks Agent"),
    ("2", "Tenant hierarchy", "Parent Tenants and Tenant Hierarchy"),
    ("check", "The admin inbox", "Pages, audit trail, notifications"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Plumbing jobs, asked in plain words")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Five agents, and where they come from")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

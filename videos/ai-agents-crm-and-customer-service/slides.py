"""The slides of the CRM AI Agents: Activities, Leads, Setup and Customer Service video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The day is a list", "Activities, leads, tickets"),
    ("2", "A few clicks per item", "Find, open, pick the outcome, save"),
    ("check", "Say what happened", "The assistant updates the record"),
]

HOW = [
    ("1", "CRM Agent and Setup Agent", "Daily work, and configuration"),
    ("2", "Customer Service Agent", "Inbox, tickets, articles, deadlines"),
    ("check", "Ticked on an AI profile", "Calls and texts ask you first"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Say what happened, and the record is updated")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Daily work, setup, and customer service")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

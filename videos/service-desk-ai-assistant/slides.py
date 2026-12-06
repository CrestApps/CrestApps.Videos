"""The slides of the Service Desk AI Assistant video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The same answers, again", "Agents retype what they wrote last week"),
    ("2", "Long threads hide urgency", "Someone has to read it all to rank it"),
    ("check", "A draft and a summary", "Written by AI, checked and sent by a person"),
]

HOW = [
    ("1", "An AI profile", "Its instructions, knowledge and model"),
    ("2", "Service desk, then desk", "One profile for all, or another on a desk"),
    ("check", "A card on the ticket", "Suggest a Reply and Triage"),
]

DATA = [
    ("1", "The conversation", "Number, subject, latest replies and notes, names"),
    ("2", "To the profile's provider", "Pick a service whose terms fit your tickets"),
    ("check", "Never the secrets", "Protected information is not sent"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Less typing, faster sorting, the agent decides")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One profile, each desk, every ticket")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("data-"):
        image = slide_base(chapter_title, label, "Know what leaves the site")
        bullets(image, DATA, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")

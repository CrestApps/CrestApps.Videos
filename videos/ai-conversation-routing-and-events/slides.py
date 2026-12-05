"""The slides of the Route, Decline and Follow AI Conversations video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Not the same for everyone", "A VIP assistant for some, no call at all for others"),
    ("2", "Facts the AI does not have", "A tier, a block list, known before the first word"),
    ("check", "A workflow decides", "At the start, and it hears how the call went"),
]

HOW = [
    ("1", "AI Conversation Starting", "Runs before the assistant answers"),
    ("2", "Two tasks", "Use AI Profile and Decline Conversation"),
    ("check", "Contact Center Event", "Answered, answerer detected, handoff, ended"),
]

USE = [
    ("1", "Route by tier", "Gold customers get the VIP assistant"),
    ("2", "Respect a block list", "Decline calls and texts to closed numbers"),
    ("check", "Watch compliance", "A missed recording notice reaches a supervisor"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A decision made before the first word")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two tasks at the start, events along the call")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("uc-"):
        image = slide_base(chapter_title, label, "Three workflows to build")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
